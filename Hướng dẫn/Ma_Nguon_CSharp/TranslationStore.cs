using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace PoEVietHoa
{
    public sealed class LocalizedPair
    {
        public readonly string DefaultText;
        public readonly string FemaleText;

        public LocalizedPair(string defaultText, string femaleText)
        {
            DefaultText = defaultText;
            FemaleText = femaleText;
        }
    }

    public sealed class DualModeEntry
    {
        public readonly LocalizedPair Vi100;
        public readonly LocalizedPair Vi50;

        public DualModeEntry(LocalizedPair vi100, LocalizedPair vi50)
        {
            Vi100 = vi100;
            Vi50 = vi50;
        }
    }

    public sealed class MemorialEntry
    {
        public readonly string Name;
        public readonly string Description;

        public MemorialEntry(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }

    public sealed class DualModeMemorial
    {
        public readonly MemorialEntry Vi100;
        public readonly MemorialEntry Vi50;

        public DualModeMemorial(MemorialEntry vi100, MemorialEntry vi50)
        {
            Vi100 = vi100;
            Vi50 = vi50;
        }
    }

    public sealed class DualModeCredit
    {
        public readonly string Vi100;
        public readonly string Vi50;

        public DualModeCredit(string vi100, string vi50)
        {
            Vi100 = vi100;
            Vi50 = vi50;
        }
    }

    /// <summary>
    /// Reads PVH1 gzip-compressed binary localization container into O(1) RAM dictionaries.
    ///
    /// Binary Format Specification (PVH1):
    ///   Header (16 bytes, uncompressed):
    ///     [0..3]   ASCII Magic "PVH1"
    ///     [4..5]   uint16 Version (= 1)
    ///     [6..7]   uint16 Flags (bit 0 = GZip compressed payload)
    ///     [8..11]  uint32 UncompressedSize
    ///     [12..15] uint32 PayloadCRC32 (IEEE 802.3 CRC32 of uncompressed payload)
    ///   Payload (GZip stream when Flags & 1 != 0, else raw):
    ///     string BuildTag, string BuildTimestampUtc
    ///     int32 TableCount
    ///       For each table:
    ///         string NormalizedRelPath (lowercase, '/', starts with "text/")
    ///         int32 EntryCount
    ///           For each entry:
    ///             int32 Id, byte Flags
    ///               bit 0 (0x01): vi100_default present
    ///               bit 1 (0x02): vi100_female present
    ///               bit 2 (0x04): vi50_default present
    ///               bit 3 (0x08): vi50_female present
    ///               bit 4 (0x10): vi50_inherits_vi100
    ///             strings in ascending bit order
    ///     int32 MemorialCount
    ///       For each memorial:
    ///         int32 Index, byte Flags (0x01=vi100_name, 0x02=vi100_desc, 0x04=vi50_name, 0x08=vi50_desc, 0x10=inherits)
    ///         strings in ascending bit order
    ///     int32 CreditCount
    ///       For each credit:
    ///         int32 Index, byte Flags (0x01=vi100_text, 0x02=vi50_text, 0x10=inherits)
    ///         strings in ascending bit order
    ///   String encoding: int32 byteLength + UTF-8 bytes.
    /// </summary>
    public static class TranslationStore
    {
        private const ushort ExpectedVersion = 1;
        private const ushort FlagGzip = 0x0001;

        private static readonly object s_Lock = new object();
        private static readonly uint[] s_CrcTable = BuildCrc32Table();

        private static Dictionary<string, Dictionary<int, DualModeEntry>> s_Tables =
            new Dictionary<string, Dictionary<int, DualModeEntry>>(StringComparer.Ordinal);
        private static Dictionary<string, Dictionary<int, DualModeEntry>> s_RawTableCache =
            new Dictionary<string, Dictionary<int, DualModeEntry>>(StringComparer.Ordinal);
        private static Dictionary<int, DualModeMemorial> s_Memorials =
            new Dictionary<int, DualModeMemorial>();
        private static Dictionary<int, DualModeCredit> s_Credits =
            new Dictionary<int, DualModeCredit>();

        public static bool IsLoaded { get; private set; }
        public static string BuildTag { get; private set; }
        public static string BuildTimestampUtc { get; private set; }
        public static int TableCount { get; private set; }
        public static int TotalEntryCount { get; private set; }
        public static int MemorialCount { get; private set; }
        public static int CreditCount { get; private set; }
        public static string LastError { get; private set; }

        public static bool Load(string pvhPath)
        {
            lock (s_Lock)
            {
                LastError = null;
                if (string.IsNullOrEmpty(pvhPath) || !File.Exists(pvhPath))
                {
                    LastError = "File not found: " + pvhPath;
                    ModLogger.Warn("TranslationStore.Load: " + LastError);
                    return false;
                }

                try
                {
                    byte[] rawBytes = File.ReadAllBytes(pvhPath);
                    if (rawBytes.Length < 16)
                    {
                        throw new InvalidDataException("PVH file too small (" + rawBytes.Length + " bytes).");
                    }
                    if (rawBytes[0] != (byte)'P' || rawBytes[1] != (byte)'V' ||
                        rawBytes[2] != (byte)'H' || rawBytes[3] != (byte)'1')
                    {
                        throw new InvalidDataException("Invalid PVH magic header (expected PVH1).");
                    }

                    ushort version = BitConverter.ToUInt16(rawBytes, 4);
                    ushort flags = BitConverter.ToUInt16(rawBytes, 6);
                    uint expectedUncompressed = BitConverter.ToUInt32(rawBytes, 8);
                    uint expectedCrc = BitConverter.ToUInt32(rawBytes, 12);

                    if (version != ExpectedVersion)
                    {
                        throw new InvalidDataException("Unsupported PVH version: " + version);
                    }

                    byte[] payload;
                    if ((flags & FlagGzip) != 0)
                    {
                        using (MemoryStream compressedStream = new MemoryStream(rawBytes, 16, rawBytes.Length - 16))
                        using (GZipStream gz = new GZipStream(compressedStream, CompressionMode.Decompress))
                        using (MemoryStream decompressed = new MemoryStream((int)Math.Min(expectedUncompressed, 64u * 1024u * 1024u)))
                        {
                            byte[] buf = new byte[65536];
                            int read;
                            while ((read = gz.Read(buf, 0, buf.Length)) > 0)
                            {
                                decompressed.Write(buf, 0, read);
                            }
                            payload = decompressed.ToArray();
                        }
                    }
                    else
                    {
                        payload = new byte[rawBytes.Length - 16];
                        Buffer.BlockCopy(rawBytes, 16, payload, 0, payload.Length);
                    }

                    if ((uint)payload.Length != expectedUncompressed)
                    {
                        throw new InvalidDataException(string.Format(
                            "PVH size mismatch: expected {0}, got {1}.", expectedUncompressed, payload.Length));
                    }

                    uint actualCrc = ComputeCrc32(payload);
                    if (actualCrc != expectedCrc)
                    {
                        throw new InvalidDataException(string.Format(
                            "PVH CRC32 mismatch: expected 0x{0:X8}, got 0x{1:X8}.", expectedCrc, actualCrc));
                    }

                    Dictionary<string, Dictionary<int, DualModeEntry>> tables;
                    Dictionary<int, DualModeMemorial> memorials;
                    Dictionary<int, DualModeCredit> credits;
                    string buildTag;
                    string buildTs;
                    int totalEntries;

                    ParsePayload(payload, out buildTag, out buildTs, out tables, out totalEntries, out memorials, out credits);

                    s_Tables = tables;
                    s_RawTableCache = new Dictionary<string, Dictionary<int, DualModeEntry>>(StringComparer.Ordinal);
                    s_Memorials = memorials;
                    s_Credits = credits;
                    BuildTag = buildTag;
                    BuildTimestampUtc = buildTs;
                    TableCount = tables.Count;
                    TotalEntryCount = totalEntries;
                    MemorialCount = memorials.Count;
                    CreditCount = credits.Count;
                    IsLoaded = true;

                    ModLogger.Info(string.Format(
                        "Loaded poe_viethoa.pvh [{0} | {1}]: {2} tables, {3} entries, {4} memorials, {5} credits ({6} bytes compressed -> {7} bytes raw).",
                        BuildTag, BuildTimestampUtc, TableCount, TotalEntryCount, MemorialCount, CreditCount, rawBytes.Length, payload.Length
                    ));
                    return true;
                }
                catch (Exception ex)
                {
                    LastError = ex.Message;
                    ModLogger.Error("TranslationStore.Load failed: " + ex);
                    return false;
                }
            }
        }

        private static void ParsePayload(
            byte[] payload,
            out string buildTag,
            out string buildTs,
            out Dictionary<string, Dictionary<int, DualModeEntry>> tables,
            out int totalEntries,
            out Dictionary<int, DualModeMemorial> memorials,
            out Dictionary<int, DualModeCredit> credits)
        {
            using (MemoryStream ms = new MemoryStream(payload, false))
            using (BinaryReader br = new BinaryReader(ms, Encoding.UTF8))
            {
                buildTag = ReadUtf8(br);
                buildTs = ReadUtf8(br);

                int tableCount = br.ReadInt32();
                tables = new Dictionary<string, Dictionary<int, DualModeEntry>>(tableCount, StringComparer.Ordinal);
                totalEntries = 0;

                for (int t = 0; t < tableCount; t++)
                {
                    string relPath = NormalizeTablePath(ReadUtf8(br));
                    int entryCount = br.ReadInt32();
                    Dictionary<int, DualModeEntry> dict = new Dictionary<int, DualModeEntry>(entryCount);

                    for (int e = 0; e < entryCount; e++)
                    {
                        int id = br.ReadInt32();
                        byte f = br.ReadByte();

                        string v100Def = (f & 0x01) != 0 ? ReadUtf8(br) : null;
                        string v100Fem = (f & 0x02) != 0 ? ReadUtf8(br) : null;
                        string v50Def = (f & 0x04) != 0 ? ReadUtf8(br) : null;
                        string v50Fem = (f & 0x08) != 0 ? ReadUtf8(br) : null;
                        bool inherits = (f & 0x10) != 0;

                        LocalizedPair p100 = (v100Def != null || v100Fem != null)
                            ? new LocalizedPair(v100Def, v100Fem)
                            : null;
                        LocalizedPair p50;
                        if (inherits)
                        {
                            p50 = p100;
                        }
                        else if (v50Def != null || v50Fem != null)
                        {
                            p50 = new LocalizedPair(v50Def, v50Fem);
                        }
                        else
                        {
                            p50 = p100;
                        }

                        dict[id] = new DualModeEntry(p100, p50);
                        totalEntries++;
                    }

                    tables[relPath] = dict;
                }

                int memCount = br.ReadInt32();
                memorials = new Dictionary<int, DualModeMemorial>(memCount);
                for (int i = 0; i < memCount; i++)
                {
                    int idx = br.ReadInt32();
                    byte f = br.ReadByte();

                    string n100 = (f & 0x01) != 0 ? ReadUtf8(br) : null;
                    string d100 = (f & 0x02) != 0 ? ReadUtf8(br) : null;
                    string n50 = (f & 0x04) != 0 ? ReadUtf8(br) : null;
                    string d50 = (f & 0x08) != 0 ? ReadUtf8(br) : null;
                    bool inherits = (f & 0x10) != 0;

                    MemorialEntry m100 = new MemorialEntry(n100, d100);
                    MemorialEntry m50 = inherits
                        ? m100
                        : new MemorialEntry(n50 != null ? n50 : n100, d50 != null ? d50 : d100);
                    memorials[idx] = new DualModeMemorial(m100, m50);
                }

                int credCount = br.ReadInt32();
                credits = new Dictionary<int, DualModeCredit>(credCount);
                for (int i = 0; i < credCount; i++)
                {
                    int idx = br.ReadInt32();
                    byte f = br.ReadByte();

                    string c100 = (f & 0x01) != 0 ? ReadUtf8(br) : null;
                    string c50 = (f & 0x02) != 0 ? ReadUtf8(br) : null;
                    bool inherits = (f & 0x10) != 0;

                    credits[idx] = new DualModeCredit(c100, inherits ? c100 : (c50 != null ? c50 : c100));
                }
            }
        }

        private static string ReadUtf8(BinaryReader br)
        {
            int len = br.ReadInt32();
            if (len <= 0)
            {
                return string.Empty;
            }
            byte[] bytes = br.ReadBytes(len);
            return Encoding.UTF8.GetString(bytes);
        }

        public static string NormalizeTablePath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }
            string s = path.Replace('\\', '/').Trim().ToLowerInvariant();
            while (s.Length > 0 && s[0] == '/')
            {
                s = s.Substring(1);
            }
            int localizedIdx = s.IndexOf("localized/", StringComparison.Ordinal);
            if (localizedIdx >= 0)
            {
                int textIdx = s.IndexOf("/text/", localizedIdx, StringComparison.Ordinal);
                if (textIdx >= 0)
                {
                    s = s.Substring(textIdx + 1);
                }
            }
            if (!s.StartsWith("text/", StringComparison.Ordinal))
            {
                s = "text/" + s;
            }
            return s;
        }

        public static bool TryGetText(string rawTablePath, int stringId, bool isFemale, LocalizationMode mode, out string translated)
        {
            translated = null;
            if (!IsLoaded || mode == LocalizationMode.EN || string.IsNullOrEmpty(rawTablePath))
            {
                return false;
            }

            Dictionary<int, DualModeEntry> tableDict;
            if (!s_RawTableCache.TryGetValue(rawTablePath, out tableDict))
            {
                string norm = NormalizeTablePath(rawTablePath);
                s_Tables.TryGetValue(norm, out tableDict);
                if (s_RawTableCache.Count < 4096)
                {
                    s_RawTableCache[rawTablePath] = tableDict;
                }
            }

            if (tableDict == null)
            {
                return false;
            }

            DualModeEntry entry;
            if (!tableDict.TryGetValue(stringId, out entry) || entry == null)
            {
                return false;
            }

            LocalizedPair pair = (mode == LocalizationMode.VI50) ? entry.Vi50 : entry.Vi100;
            if (pair == null)
            {
                return false;
            }

            if (isFemale && !string.IsNullOrEmpty(pair.FemaleText))
            {
                translated = pair.FemaleText;
                return true;
            }
            if (!string.IsNullOrEmpty(pair.DefaultText))
            {
                translated = pair.DefaultText;
                return true;
            }
            return false;
        }

        public static bool TryGetMemorial(int globalIndex, LocalizationMode mode, out string name, out string description)
        {
            name = null;
            description = null;
            if (!IsLoaded || mode == LocalizationMode.EN)
            {
                return false;
            }

            DualModeMemorial dual;
            if (!s_Memorials.TryGetValue(globalIndex, out dual) || dual == null)
            {
                return false;
            }

            MemorialEntry m = (mode == LocalizationMode.VI50) ? dual.Vi50 : dual.Vi100;
            if (m == null)
            {
                return false;
            }
            name = m.Name;
            description = m.Description;
            return !string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(description);
        }

        public static bool TryGetCredit(int index, LocalizationMode mode, out string text)
        {
            text = null;
            if (!IsLoaded || mode == LocalizationMode.EN)
            {
                return false;
            }

            DualModeCredit dual;
            if (!s_Credits.TryGetValue(index, out dual) || dual == null)
            {
                return false;
            }

            text = (mode == LocalizationMode.VI50) ? dual.Vi50 : dual.Vi100;
            return !string.IsNullOrEmpty(text);
        }

        private static uint[] BuildCrc32Table()
        {
            uint[] table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint c = i;
                for (int k = 0; k < 8; k++)
                {
                    c = ((c & 1u) != 0u) ? (0xEDB88320u ^ (c >> 1)) : (c >> 1);
                }
                table[i] = c;
            }
            return table;
        }

        private static uint ComputeCrc32(byte[] data)
        {
            uint crc = 0xFFFFFFFFu;
            for (int i = 0; i < data.Length; i++)
            {
                crc = s_CrcTable[(crc ^ data[i]) & 0xFFu] ^ (crc >> 8);
            }
            return crc ^ 0xFFFFFFFFu;
        }
    }
}
