using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace PoEVietHoa
{
    internal static class SimpleManifestJson
    {
        public static Dictionary<string, object> ParseObject(string json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            int pos = 0;
            SkipWs(json, ref pos);
            if (pos >= json.Length || json[pos] != '{') return null;
            return ReadObject(json, ref pos);
        }

        private static void SkipWs(string s, ref int pos)
        {
            while (pos < s.Length)
            {
                char c = s[pos];
                if (c == ' ' || c == '\t' || c == '\r' || c == '\n' || c == '\uFEFF') pos++;
                else break;
            }
        }

        private static Dictionary<string, object> ReadObject(string s, ref int pos)
        {
            Dictionary<string, object> dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            pos++; // '{'
            SkipWs(s, ref pos);
            if (pos < s.Length && s[pos] == '}') { pos++; return dict; }

            while (pos < s.Length)
            {
                SkipWs(s, ref pos);
                if (pos >= s.Length || s[pos] != '"') break;
                string key = ReadString(s, ref pos);
                SkipWs(s, ref pos);
                if (pos >= s.Length || s[pos] != ':') break;
                pos++;
                object val = ReadValue(s, ref pos);
                dict[key] = val;
                SkipWs(s, ref pos);
                if (pos < s.Length && s[pos] == ',') { pos++; continue; }
                if (pos < s.Length && s[pos] == '}') { pos++; break; }
                break;
            }
            return dict;
        }

        private static object ReadValue(string s, ref int pos)
        {
            SkipWs(s, ref pos);
            if (pos >= s.Length) return null;
            char c = s[pos];
            if (c == '"') return ReadString(s, ref pos);
            if (c == '{') return ReadObject(s, ref pos);
            if (c == '[')
            {
                pos++;
                int depth = 1;
                while (pos < s.Length && depth > 0)
                {
                    if (s[pos] == '"') { ReadString(s, ref pos); continue; }
                    if (s[pos] == '[') depth++;
                    else if (s[pos] == ']') depth--;
                    pos++;
                }
                return null;
            }
            int start = pos;
            while (pos < s.Length && s[pos] != ',' && s[pos] != '}' && s[pos] != ']' &&
                   s[pos] != ' ' && s[pos] != '\t' && s[pos] != '\r' && s[pos] != '\n')
            {
                pos++;
            }
            string lit = s.Substring(start, pos - start);
            if (string.Equals(lit, "true", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(lit, "false", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(lit, "null", StringComparison.OrdinalIgnoreCase)) return null;
            float fv;
            if (float.TryParse(lit, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out fv))
            {
                return fv;
            }
            return lit;
        }

        private static string ReadString(string s, ref int pos)
        {
            StringBuilder sb = new StringBuilder();
            pos++; // opening '"'
            while (pos < s.Length)
            {
                char c = s[pos++];
                if (c == '"') break;
                if (c == '\\' && pos < s.Length)
                {
                    char esc = s[pos++];
                    switch (esc)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (pos + 4 <= s.Length)
                            {
                                string hex = s.Substring(pos, 4);
                                int code;
                                if (int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out code))
                                {
                                    sb.Append((char)code);
                                }
                                pos += 4;
                            }
                            break;
                        default: sb.Append(esc); break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        public static string GetString(Dictionary<string, object> dict, string key)
        {
            object v;
            if (dict != null && dict.TryGetValue(key, out v) && v is string) return (string)v;
            return null;
        }

        public static bool GetBool(Dictionary<string, object> dict, string key, bool def)
        {
            object v;
            if (dict != null && dict.TryGetValue(key, out v) && v is bool) return (bool)v;
            return def;
        }

        public static float GetFloat(Dictionary<string, object> dict, string key, float def)
        {
            object v;
            if (dict != null && dict.TryGetValue(key, out v) && v is float) return (float)v;
            return def;
        }

        public static Dictionary<string, object> GetObject(Dictionary<string, object> dict, string key)
        {
            object v;
            if (dict != null && dict.TryGetValue(key, out v)) return v as Dictionary<string, object>;
            return null;
        }
    }

    public enum FontFaceSlot
    {
        Regular = 0,
        Bold = 1,
        Italic = 2,
        BoldItalic = 3,
        Titling = 4,
        Capitular = 5
    }

    public sealed class FontPackInfo
    {
        public string Id;
        public string FolderPath;
        public string DisplayName;
        public string Description;
        public string License;
        public float RecommendedScale;
        public float CapitularScale;
        public float CapitularOffsetDelta;
        public float CapitularBannerOffsetDelta;
        public float CapitularIndentRatio;
        public float VerticalSpacingRatio;
        public bool BypassLnums;
        public bool BypassLigatures;
        public bool CapitularStripOverlay;
        public bool CapitularAsciiFrameFallback;
        public bool CapitularNativeTwoTone;
        public bool HasManifest;

        public string BundlePath;
        public string RegularPath;
        public string BoldPath;
        public string ItalicPath;
        public string BoldItalicPath;
        public string TitlingPath;
        public string CapitularPath;

        public Font RegularFont;
        public Font BoldFont;
        public Font ItalicFont;
        public Font BoldItalicFont;
        public Font TitlingFont;
        public Font CapitularFont;

        public bool LoadAttempted;
        public bool UnityFontsLoaded;
        public int LoadedFaceCount;
        public string LoadSource;

        public bool HasValidRegular
        {
            get { return FontManager.IsUsableDynamicFont(RegularFont); }
        }

        public Font ResolveFace(FontFaceSlot slot, out bool isDedicatedFace)
        {
            isDedicatedFace = false;
            switch (slot)
            {
                case FontFaceSlot.Bold:
                    if (FontManager.IsUsableDynamicFont(BoldFont)) { isDedicatedFace = true; return BoldFont; }
                    return FontManager.IsUsableDynamicFont(RegularFont) ? RegularFont : null;
                case FontFaceSlot.Italic:
                    if (FontManager.IsUsableDynamicFont(ItalicFont)) { isDedicatedFace = true; return ItalicFont; }
                    return FontManager.IsUsableDynamicFont(RegularFont) ? RegularFont : null;
                case FontFaceSlot.BoldItalic:
                    if (FontManager.IsUsableDynamicFont(BoldItalicFont)) { isDedicatedFace = true; return BoldItalicFont; }
                    if (FontManager.IsUsableDynamicFont(BoldFont)) { return BoldFont; }
                    if (FontManager.IsUsableDynamicFont(ItalicFont)) { return ItalicFont; }
                    return FontManager.IsUsableDynamicFont(RegularFont) ? RegularFont : null;
                case FontFaceSlot.Titling:
                    if (FontManager.IsUsableDynamicFont(TitlingFont)) { isDedicatedFace = true; return TitlingFont; }
                    if (FontManager.IsUsableDynamicFont(BoldFont)) { isDedicatedFace = true; return BoldFont; }
                    return FontManager.IsUsableDynamicFont(RegularFont) ? RegularFont : null;
                case FontFaceSlot.Capitular:
                    if (FontManager.IsUsableDynamicFont(CapitularFont)) { isDedicatedFace = true; return CapitularFont; }
                    if (FontManager.IsUsableDynamicFont(BoldFont)) { isDedicatedFace = true; return BoldFont; }
                    return FontManager.IsUsableDynamicFont(RegularFont) ? RegularFont : null;
                default:
                    if (FontManager.IsUsableDynamicFont(RegularFont)) { isDedicatedFace = true; return RegularFont; }
                    return null;
            }
        }
    }

    internal sealed class OriginalUIFontState
    {
        public Font DynamicFont;
        public FontStyle DynamicFontStyle;
        public int DynamicFontSize;
        public int VerticalSpacing;
        public Material Material;
        public string OrigFontName;
    }

    public static class FontManager
    {
        private static readonly List<FontPackInfo> s_Packs = new List<FontPackInfo>();
        private static readonly Dictionary<string, FontPackInfo> s_PackMap =
            new Dictionary<string, FontPackInfo>(StringComparer.OrdinalIgnoreCase);

        // Permanently pinned AssetBundles and loaded Font[] arrays keyed by full normalized bundle path.
        // Never unloaded, so scene transitions and F11 hot reloads never trigger CAB collisions or GC drops.
        private static readonly Dictionary<string, AssetBundle> s_LoadedBundlesByPath =
            new Dictionary<string, AssetBundle>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, Font[]> s_BundleFontsByPath =
            new Dictionary<string, Font[]>(StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<int, OriginalUIFontState> s_OriginalUIFonts =
            new Dictionary<int, OriginalUIFontState>();
        private static readonly Dictionary<int, Vector3> s_OriginalStandaloneLabelScales =
            new Dictionary<int, Vector3>();
        private static readonly Dictionary<long, Material> s_FaceMaterialCache =
            new Dictionary<long, Material>();
        private static readonly Dictionary<int, List<Material>> s_MaterialsByFontId =
            new Dictionary<int, List<Material>>();
        private static readonly HashSet<int> s_CapitularUIFontIds = new HashSet<int>();
        private static readonly FieldInfo s_UIFontDynamicOffsetField =
            typeof(UIFont).GetField("mDynamicFontOffset", BindingFlags.NonPublic | BindingFlags.Instance);
        private static bool s_InLoadingBannerFill;

        private static bool s_TextureRebuiltHooked;
        private static bool s_InTextureRebuilt;

        private static string s_FontsRootDir;
        private static bool s_OverlayFontResolved;
        private static Font s_CachedOverlayFont;
        private static Font s_CachedOverlayBoldFont;
        private static int s_LastSweepUIFontCount;
        private static string s_LastAppliedFontId;
        private static float s_LastAppliedScale = -1f;

        public static IList<FontPackInfo> AvailablePacks
        {
            get { return s_Packs; }
        }

        public static bool IsUsableDynamicFont(Font font)
        {
            return font != null && font.dynamic && font.material != null;
        }

        public static void ScanFontPacks(string fontsRootDir)
        {
            s_FontsRootDir = fontsRootDir;
            s_Packs.Clear();
            s_PackMap.Clear();

            if (string.IsNullOrEmpty(fontsRootDir) || !Directory.Exists(fontsRootDir))
            {
                ModLogger.Warn("FontManager.ScanFontPacks: fonts directory not found: " + fontsRootDir);
                return;
            }

            string[] dirs = Directory.GetDirectories(fontsRootDir);
            Array.Sort(dirs, StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < dirs.Length; i++)
            {
                string dir = dirs[i];
                string folderName = Path.GetFileName(dir);
                if (string.IsNullOrEmpty(folderName) || folderName.StartsWith(".", StringComparison.Ordinal))
                {
                    continue;
                }

                FontPackInfo pack = BuildPackInfo(dir, folderName);
                if (pack != null && (!string.IsNullOrEmpty(pack.BundlePath) || !string.IsNullOrEmpty(pack.RegularPath)))
                {
                    s_Packs.Add(pack);
                    s_PackMap[pack.Id] = pack;
                }
            }

            // Order EspinosaNova_VH first, BeVietnamPro second, then custom folders alphabetically.
            s_Packs.Sort(delegate(FontPackInfo a, FontPackInfo b)
            {
                int ra = GetPackSortRank(a.Id);
                int rb = GetPackSortRank(b.Id);
                if (ra != rb) return ra.CompareTo(rb);
                return string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
            });

            ModLogger.Info("FontManager scanned " + s_Packs.Count + " font pack(s) in " + fontsRootDir);
            for (int i = 0; i < s_Packs.Count; i++)
            {
                FontPackInfo p = s_Packs[i];
                ModLogger.Info(string.Format(
                    "  Pack [{0}] '{1}' (manifest={2}, bundle={3}, scale={4:0.00}, capScale={5:0.00}, capOff={6:0.000}/{7:0.000}, capInd={8:0.00}, vSpY={9:0.00}, bypassLnum={10}, bypassLig={11}, capNative={12}, capStrip={13})",
                    p.Id, p.DisplayName, p.HasManifest, !string.IsNullOrEmpty(p.BundlePath), p.RecommendedScale,
                    p.CapitularScale, p.CapitularOffsetDelta, p.CapitularBannerOffsetDelta, p.CapitularIndentRatio, p.VerticalSpacingRatio,
                    p.BypassLnums, p.BypassLigatures, p.CapitularNativeTwoTone, p.CapitularStripOverlay
                ));
            }
        }

        private static int GetPackSortRank(string id)
        {
            if (string.Equals(id, "EspinosaNova_VH", StringComparison.OrdinalIgnoreCase)) return 0;
            if (string.Equals(id, "BeVietnamPro", StringComparison.OrdinalIgnoreCase)) return 1;
            return 2;
        }

        private static FontPackInfo BuildPackInfo(string dir, string folderName)
        {
            FontPackInfo pack = new FontPackInfo();
            pack.Id = folderName;
            pack.FolderPath = dir;
            pack.DisplayName = folderName;
            pack.Description = "Phông chữ tùy chỉnh (" + folderName + ")";
            pack.License = "";
            pack.RecommendedScale = ConfigManager.DefaultScaleCustom;
            pack.CapitularScale = 0.85f;
            pack.CapitularOffsetDelta = 0.410f;
            pack.CapitularBannerOffsetDelta = 0.250f;
            pack.CapitularIndentRatio = 0.70f;
            pack.VerticalSpacingRatio = 0.24f;
            pack.BypassLnums = true;
            pack.BypassLigatures = true;
            pack.CapitularStripOverlay = true;
            pack.CapitularAsciiFrameFallback = false;
            pack.CapitularNativeTwoTone = false;

            if (string.Equals(folderName, "EspinosaNova_VH", StringComparison.OrdinalIgnoreCase))
            {
                pack.RecommendedScale = ConfigManager.DefaultScaleEspinosa;
                pack.CapitularScale = 0.96f;
                pack.CapitularOffsetDelta = 0.060f;
                pack.CapitularBannerOffsetDelta = 0.0f;
                pack.CapitularIndentRatio = 0.62f;
                pack.VerticalSpacingRatio = 0.0f;
            }
            else if (string.Equals(folderName, "BeVietnamPro", StringComparison.OrdinalIgnoreCase))
            {
                pack.RecommendedScale = ConfigManager.DefaultScaleBeVietnamPro;
                pack.CapitularScale = 0.84f;
                pack.CapitularOffsetDelta = 0.435f;
                pack.CapitularBannerOffsetDelta = 0.255f;
                pack.CapitularIndentRatio = 0.72f;
                pack.VerticalSpacingRatio = 0.28f;
            }

            string manifestPath = Path.Combine(dir, "font_manifest.json");
            if (File.Exists(manifestPath))
            {
                try
                {
                    string json = File.ReadAllText(manifestPath, Encoding.UTF8);
                    Dictionary<string, object> root = SimpleManifestJson.ParseObject(json);
                    if (root != null)
                    {
                        pack.HasManifest = true;
                        string jId = SimpleManifestJson.GetString(root, "id");
                        string jDisp = SimpleManifestJson.GetString(root, "displayName");
                        string jDesc = SimpleManifestJson.GetString(root, "description");
                        string jLic = SimpleManifestJson.GetString(root, "license");
                        string jBundle = SimpleManifestJson.GetString(root, "bundle");
                        float jScale = SimpleManifestJson.GetFloat(root, "scale", pack.RecommendedScale);

                        if (!string.IsNullOrEmpty(jId)) pack.Id = jId;
                        if (!string.IsNullOrEmpty(jDisp)) pack.DisplayName = jDisp;
                        if (!string.IsNullOrEmpty(jDesc)) pack.Description = jDesc;
                        if (!string.IsNullOrEmpty(jLic)) pack.License = jLic;
                        if (!string.IsNullOrEmpty(jBundle)) pack.BundlePath = ResolveOptionalFile(dir, jBundle);
                        if (jScale > 0.4f && jScale < 2.0f) pack.RecommendedScale = jScale;

                        // Re-apply known built-in defaults if manifest id matches a built-in pack
                        if (string.Equals(pack.Id, "EspinosaNova_VH", StringComparison.OrdinalIgnoreCase))
                        {
                            pack.CapitularScale = 0.96f;
                            pack.CapitularOffsetDelta = 0.060f;
                            pack.CapitularBannerOffsetDelta = 0.0f;
                            pack.CapitularIndentRatio = 0.62f;
                            pack.VerticalSpacingRatio = 0.0f;
                        }
                        else if (string.Equals(pack.Id, "BeVietnamPro", StringComparison.OrdinalIgnoreCase))
                        {
                            pack.CapitularScale = 0.84f;
                            pack.CapitularOffsetDelta = 0.435f;
                            pack.CapitularBannerOffsetDelta = 0.255f;
                            pack.CapitularIndentRatio = 0.72f;
                            pack.VerticalSpacingRatio = 0.28f;
                        }

                        float jCapScale = SimpleManifestJson.GetFloat(root, "capitularScale", pack.CapitularScale);
                        float jCapOff = SimpleManifestJson.GetFloat(root, "capitularOffsetDelta", pack.CapitularOffsetDelta);
                        float jCapBannerOff = SimpleManifestJson.GetFloat(root, "capitularBannerOffsetDelta", pack.CapitularBannerOffsetDelta);
                        float jCapInd = SimpleManifestJson.GetFloat(root, "capitularIndentRatio", pack.CapitularIndentRatio);
                        float jVSpace = SimpleManifestJson.GetFloat(root, "verticalSpacingRatio", pack.VerticalSpacingRatio);
                        if (jCapScale > 0.4f && jCapScale < 2.0f) pack.CapitularScale = jCapScale;
                        if (jCapOff >= -0.5f && jCapOff < 1.5f) pack.CapitularOffsetDelta = jCapOff;
                        if (jCapBannerOff >= -0.5f && jCapBannerOff < 1.5f) pack.CapitularBannerOffsetDelta = jCapBannerOff;
                        if (jCapInd >= 0.3f && jCapInd < 1.5f) pack.CapitularIndentRatio = jCapInd;
                        if (jVSpace >= 0.0f && jVSpace <= 1.0f) pack.VerticalSpacingRatio = jVSpace;

                        pack.BypassLnums = SimpleManifestJson.GetBool(root, "bypassLnums", true);
                        pack.BypassLigatures = SimpleManifestJson.GetBool(root, "bypassLigatures", true);
                        pack.CapitularStripOverlay = SimpleManifestJson.GetBool(root, "capitularStripOverlay", true);
                        pack.CapitularAsciiFrameFallback = SimpleManifestJson.GetBool(root, "capitularAsciiFrameFallback", false);
                        pack.CapitularNativeTwoTone = SimpleManifestJson.GetBool(root, "capitularNativeTwoTone", false);

                        Dictionary<string, object> files = SimpleManifestJson.GetObject(root, "files");
                        if (files != null)
                        {
                            pack.RegularPath = ResolveOptionalFile(dir, SimpleManifestJson.GetString(files, "regular"));
                            pack.BoldPath = ResolveOptionalFile(dir, SimpleManifestJson.GetString(files, "bold"));
                            pack.ItalicPath = ResolveOptionalFile(dir, SimpleManifestJson.GetString(files, "italic"));
                            pack.BoldItalicPath = ResolveOptionalFile(dir, SimpleManifestJson.GetString(files, "boldItalic"));
                            pack.TitlingPath = ResolveOptionalFile(dir, SimpleManifestJson.GetString(files, "titling"));
                            pack.CapitularPath = ResolveOptionalFile(dir, SimpleManifestJson.GetString(files, "capitular"));
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModLogger.Warn("Failed to parse font_manifest.json in " + dir + ": " + ex.Message);
                }
            }

            // Auto-detect pre-built native Unity AssetBundle (fonts.bundle) even if manifest omits "bundle"
            if (string.IsNullOrEmpty(pack.BundlePath))
            {
                pack.BundlePath = ResolveOptionalFile(dir, "fonts.bundle");
            }

            // Fill missing face paths via predictable filenames or custom-folder heuristics
            if (string.IsNullOrEmpty(pack.RegularPath)) pack.RegularPath = FindFaceFile(dir, "Regular", false, false);
            if (string.IsNullOrEmpty(pack.BoldPath)) pack.BoldPath = FindFaceFile(dir, "Bold", true, false);
            if (string.IsNullOrEmpty(pack.ItalicPath)) pack.ItalicPath = FindFaceFile(dir, "Italic", false, true);
            if (string.IsNullOrEmpty(pack.BoldItalicPath)) pack.BoldItalicPath = FindFaceFile(dir, "BoldItalic", true, true);
            if (string.IsNullOrEmpty(pack.TitlingPath)) pack.TitlingPath = FindExactFace(dir, "Titling");
            if (string.IsNullOrEmpty(pack.CapitularPath)) pack.CapitularPath = FindExactFace(dir, "CapitularIV");

            if (string.IsNullOrEmpty(pack.RegularPath))
            {
                string[] anyFonts = GetFontFiles(dir);
                if (anyFonts.Length > 0)
                {
                    pack.RegularPath = anyFonts[0];
                }
            }

            // Built-in safe fallbacks if a manifest wasn't present on known folders
            if (!pack.HasManifest && string.Equals(pack.Id, "EspinosaNova_VH", StringComparison.OrdinalIgnoreCase))
            {
                pack.DisplayName = "Espinosa Nova (Việt hóa)";
                pack.RecommendedScale = ConfigManager.DefaultScaleEspinosa;
                pack.BypassLnums = false;
                pack.BypassLigatures = false;
                pack.CapitularStripOverlay = false;
                pack.CapitularAsciiFrameFallback = false;
                pack.CapitularNativeTwoTone = true;
            }
            else if (!pack.HasManifest && string.Equals(pack.Id, "BeVietnamPro", StringComparison.OrdinalIgnoreCase))
            {
                pack.DisplayName = "Be Vietnam Pro";
                pack.RecommendedScale = ConfigManager.DefaultScaleBeVietnamPro;
                pack.BypassLnums = true;
                pack.BypassLigatures = true;
                pack.CapitularStripOverlay = true;
                pack.CapitularAsciiFrameFallback = false;
                pack.CapitularNativeTwoTone = false;
            }

            return pack;
        }

        private static string ResolveOptionalFile(string dir, string rel)
        {
            if (string.IsNullOrEmpty(rel))
            {
                return null;
            }
            string full = Path.Combine(dir, rel);
            return File.Exists(full) ? full : null;
        }

        private static string[] GetFontFiles(string dir)
        {
            List<string> list = new List<string>();
            string[] ttfs = Directory.GetFiles(dir, "*.ttf");
            string[] otfs = Directory.GetFiles(dir, "*.otf");
            list.AddRange(ttfs);
            list.AddRange(otfs);
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list.ToArray();
        }

        private static string FindExactFace(string dir, string stem)
        {
            string ttf = Path.Combine(dir, stem + ".ttf");
            if (File.Exists(ttf)) return ttf;
            string otf = Path.Combine(dir, stem + ".otf");
            if (File.Exists(otf)) return otf;
            return null;
        }

        private static string FindFaceFile(string dir, string exactStem, bool wantBold, bool wantItalic)
        {
            string exact = FindExactFace(dir, exactStem);
            if (!string.IsNullOrEmpty(exact))
            {
                return exact;
            }

            string[] files = GetFontFiles(dir);
            for (int i = 0; i < files.Length; i++)
            {
                string name = Path.GetFileNameWithoutExtension(files[i]).ToLowerInvariant();
                if (name.Contains("titling") || name.Contains("capitular") || name.Contains("ornament"))
                {
                    continue;
                }
                bool hasBold = name.Contains("bold") || name.Contains("semibold");
                bool hasItalic = name.Contains("italic") || name.Contains("oblique");
                if (wantBold == hasBold && wantItalic == hasItalic)
                {
                    return files[i];
                }
            }
            return null;
        }

        public static FontPackInfo GetActivePack()
        {
            FontPackInfo pack;
            if (!string.IsNullOrEmpty(ConfigManager.Font) && s_PackMap.TryGetValue(ConfigManager.Font, out pack))
            {
                return pack;
            }
            if (s_PackMap.TryGetValue(ConfigManager.DefaultFontId, out pack))
            {
                return pack;
            }
            return s_Packs.Count > 0 ? s_Packs[0] : null;
        }

        public static float GetActiveScale()
        {
            FontPackInfo pack = GetActivePack();
            if (pack == null)
            {
                return 1.0f;
            }
            return ConfigManager.GetScaleForFont(pack.Id, pack.RecommendedScale);
        }

        private static void EnsureTextureRebuiltHook()
        {
            if (s_TextureRebuiltHooked)
            {
                return;
            }
            s_TextureRebuiltHooked = true;
            try
            {
                Font.textureRebuilt += OnFontTextureRebuilt;
                ModLogger.Info("Subscribed to UnityEngine.Font.textureRebuilt for NGUI atlas sync.");
            }
            catch (Exception ex)
            {
                ModLogger.Warn("Failed to subscribe Font.textureRebuilt: " + ex.Message);
            }
        }

        private static void OnFontTextureRebuilt(Font rebuiltFont)
        {
            if (s_InTextureRebuilt || rebuiltFont == null)
            {
                return;
            }
            s_InTextureRebuilt = true;
            try
            {
                Material srcMat = rebuiltFont.material;
                Texture newTex = srcMat != null ? srcMat.mainTexture : null;
                if (newTex != null)
                {
                    List<Material> mats;
                    if (s_MaterialsByFontId.TryGetValue(rebuiltFont.GetInstanceID(), out mats) && mats != null)
                    {
                        for (int i = 0; i < mats.Count; i++)
                        {
                            Material m = mats[i];
                            if (m != null && m.mainTexture != newTex)
                            {
                                m.mainTexture = newTex;
                            }
                        }
                    }
                }
                UILabel.MarkAllChanged(rebuiltFont);
            }
            catch
            {
            }
            finally
            {
                s_InTextureRebuilt = false;
            }
        }

        public static void EnsureUnityFontsLoaded()
        {
            EnsureTextureRebuiltHook();

            FontPackInfo active = GetActivePack();
            if (active != null && !active.LoadAttempted)
            {
                LoadPackUnityFonts(active);
            }

            // Preload BeVietnamPro ONCE for crisp IMGUI overlay rendering and instant Ctrl+F10 switching.
            FontPackInfo bv;
            if (s_PackMap.TryGetValue("BeVietnamPro", out bv) && bv != null && !bv.LoadAttempted)
            {
                LoadPackUnityFonts(bv);
            }
        }

        public static void ReloadUnityFontsAndApply()
        {
            for (int i = 0; i < s_Packs.Count; i++)
            {
                s_Packs[i].LoadAttempted = false;
                s_Packs[i].UnityFontsLoaded = false;
            }
            s_FaceMaterialCache.Clear();
            s_MaterialsByFontId.Clear();
            s_CapitularUIFontIds.Clear();
            s_OverlayFontResolved = false;
            s_CachedOverlayFont = null;
            s_CachedOverlayBoldFont = null;
            s_LastAppliedFontId = null;
            s_LastAppliedScale = -1f;

            EnsureUnityFontsLoaded();
            ApplyActiveFontLive();
        }

        private static void LoadPackUnityFonts(FontPackInfo pack)
        {
            if (pack == null || pack.LoadAttempted)
            {
                return;
            }
            pack.LoadAttempted = true;

            bool usedBundle = false;
            bool usedMemoryBundle = false;

            // 1. Primary path: load pre-built native Unity 2019.4.41f1 AssetBundle (fonts.bundle)
            if (!string.IsNullOrEmpty(pack.BundlePath) && File.Exists(pack.BundlePath))
            {
                usedBundle = LoadPackFromAssetBundle(pack);
            }

            // 2. Fallback path (custom user-dropped .ttf/.otf folders without fonts.bundle):
            //    wrap loose font files into in-memory Unity 2019.4.41f1 AssetBundles via LoadFromMemory.
            if (!IsUsableDynamicFont(pack.RegularFont) && !string.IsNullOrEmpty(pack.RegularPath))
            {
                Font f = LoadCustomFontViaMemoryBundle(pack.RegularPath, "PoEVH_" + pack.Id + "_Regular", 20f, true);
                if (f != null) { pack.RegularFont = f; usedMemoryBundle = true; }
            }
            if (!IsUsableDynamicFont(pack.BoldFont) && !string.IsNullOrEmpty(pack.BoldPath))
            {
                Font f = LoadCustomFontViaMemoryBundle(pack.BoldPath, "PoEVH_" + pack.Id + "_Bold", 20f, true);
                if (f != null) { pack.BoldFont = f; usedMemoryBundle = true; }
            }
            if (!IsUsableDynamicFont(pack.ItalicFont) && !string.IsNullOrEmpty(pack.ItalicPath))
            {
                Font f = LoadCustomFontViaMemoryBundle(pack.ItalicPath, "PoEVH_" + pack.Id + "_Italic", 20f, true);
                if (f != null) { pack.ItalicFont = f; usedMemoryBundle = true; }
            }
            if (!IsUsableDynamicFont(pack.BoldItalicFont) && !string.IsNullOrEmpty(pack.BoldItalicPath))
            {
                Font f = LoadCustomFontViaMemoryBundle(pack.BoldItalicPath, "PoEVH_" + pack.Id + "_BoldItalic", 20f, true);
                if (f != null) { pack.BoldItalicFont = f; usedMemoryBundle = true; }
            }
            if (!IsUsableDynamicFont(pack.TitlingFont) && !string.IsNullOrEmpty(pack.TitlingPath))
            {
                Font f = LoadCustomFontViaMemoryBundle(pack.TitlingPath, "PoEVH_" + pack.Id + "_Titling", 20f, false);
                if (f != null) { pack.TitlingFont = f; usedMemoryBundle = true; }
            }
            if (!IsUsableDynamicFont(pack.CapitularFont) && !string.IsNullOrEmpty(pack.CapitularPath))
            {
                Font f = LoadCustomFontViaMemoryBundle(pack.CapitularPath, "PoEVH_" + pack.Id + "_CapitularIV", 150f, false);
                if (f != null) { pack.CapitularFont = f; usedMemoryBundle = true; }
            }

            int loaded = 0;
            if (IsUsableDynamicFont(pack.RegularFont)) loaded++;
            if (IsUsableDynamicFont(pack.BoldFont)) loaded++;
            if (IsUsableDynamicFont(pack.ItalicFont)) loaded++;
            if (IsUsableDynamicFont(pack.BoldItalicFont)) loaded++;
            if (IsUsableDynamicFont(pack.TitlingFont)) loaded++;
            if (IsUsableDynamicFont(pack.CapitularFont)) loaded++;

            pack.LoadedFaceCount = loaded;
            pack.UnityFontsLoaded = (loaded > 0 && IsUsableDynamicFont(pack.RegularFont));
            if (usedBundle && usedMemoryBundle) pack.LoadSource = "bundle+mem";
            else if (usedBundle) pack.LoadSource = "bundle";
            else if (usedMemoryBundle) pack.LoadSource = "mem-bundle";
            else pack.LoadSource = "none";

            if (pack.UnityFontsLoaded)
            {
                ModLogger.Info(string.Format(
                    "FontPack '{0}' ready: {1}/6 verified dynamic face(s) [source={2}].",
                    pack.Id, loaded, pack.LoadSource
                ));
            }
            else
            {
                ModLogger.Warn(string.Format(
                    "FontPack '{0}' failed validation ({1}/6 faces) — keeping vanilla PoE fonts active to prevent blank text.",
                    pack.Id, loaded
                ));
            }
        }

        private static bool LoadPackFromAssetBundle(FontPackInfo pack)
        {
            string absBundle = Path.GetFullPath(pack.BundlePath);
            try
            {
                AssetBundle bundle;
                Font[] allFonts;

                if (!s_LoadedBundlesByPath.TryGetValue(absBundle, out bundle) || bundle == null)
                {
                    bundle = AssetBundle.LoadFromFile(absBundle);
                    if (bundle == null)
                    {
                        ModLogger.Warn("AssetBundle.LoadFromFile returned null for '" + absBundle + "'.");
                        return false;
                    }
                    UnityFontBundleBuilder.PinForever(bundle);
                    s_LoadedBundlesByPath[absBundle] = bundle;

                    allFonts = bundle.LoadAllAssets<Font>();
                    if (allFonts != null)
                    {
                        for (int i = 0; i < allFonts.Length; i++)
                        {
                            UnityFontBundleBuilder.PinFontForever(allFonts[i]);
                        }
                    }
                    s_BundleFontsByPath[absBundle] = allFonts ?? new Font[0];
                    ModLogger.Info(string.Format(
                        "Loaded native AssetBundle '{0}' ({1} Font asset(s)).",
                        Path.GetFileName(absBundle),
                        allFonts != null ? allFonts.Length : 0
                    ));
                }
                else
                {
                    if (!s_BundleFontsByPath.TryGetValue(absBundle, out allFonts) || allFonts == null)
                    {
                        allFonts = bundle.LoadAllAssets<Font>() ?? new Font[0];
                        s_BundleFontsByPath[absBundle] = allFonts;
                    }
                }

                int assigned = 0;
                for (int i = 0; i < allFonts.Length; i++)
                {
                    Font f = allFonts[i];
                    if (f == null)
                    {
                        continue;
                    }
                    FontFaceSlot slot;
                    if (!TryClassifyBundleFontName(f.name, out slot))
                    {
                        continue;
                    }
                    bool requireLowerVn = (slot != FontFaceSlot.Titling && slot != FontFaceSlot.Capitular);
                    if (!ValidateLoadedFont(f, f.name, "bundle", requireLowerVn))
                    {
                        continue;
                    }
                    AssignSlot(pack, slot, f);
                    assigned++;
                }

                // Secondary lookup by short container asset name if any slot remained empty
                if (!IsUsableDynamicFont(pack.RegularFont))
                {
                    TryAssignByBundleAssetName(pack, bundle, "regular", FontFaceSlot.Regular, true, ref assigned);
                }
                if (!IsUsableDynamicFont(pack.BoldFont))
                {
                    TryAssignByBundleAssetName(pack, bundle, "bold", FontFaceSlot.Bold, true, ref assigned);
                }
                if (!IsUsableDynamicFont(pack.ItalicFont))
                {
                    TryAssignByBundleAssetName(pack, bundle, "italic", FontFaceSlot.Italic, true, ref assigned);
                }
                if (!IsUsableDynamicFont(pack.BoldItalicFont))
                {
                    TryAssignByBundleAssetName(pack, bundle, "bolditalic", FontFaceSlot.BoldItalic, true, ref assigned);
                }
                if (!IsUsableDynamicFont(pack.TitlingFont))
                {
                    TryAssignByBundleAssetName(pack, bundle, "titling", FontFaceSlot.Titling, false, ref assigned);
                }
                if (!IsUsableDynamicFont(pack.CapitularFont))
                {
                    TryAssignByBundleAssetName(pack, bundle, "capitulariv", FontFaceSlot.Capitular, false, ref assigned);
                }

                return assigned > 0;
            }
            catch (Exception ex)
            {
                ModLogger.Error("LoadPackFromAssetBundle failed for '" + absBundle + "': " + ex);
                return false;
            }
        }

        private static void TryAssignByBundleAssetName(
            FontPackInfo pack, AssetBundle bundle, string assetKey, FontFaceSlot slot, bool requireLowerVn, ref int assigned)
        {
            if (bundle == null)
            {
                return;
            }
            try
            {
                Font f = bundle.LoadAsset<Font>(assetKey);
                if (f != null && ValidateLoadedFont(f, f.name, "bundle-key:" + assetKey, requireLowerVn))
                {
                    UnityFontBundleBuilder.PinFontForever(f);
                    AssignSlot(pack, slot, f);
                    assigned++;
                }
            }
            catch
            {
            }
        }

        private static bool TryClassifyBundleFontName(string fontName, out FontFaceSlot slot)
        {
            slot = FontFaceSlot.Regular;
            if (string.IsNullOrEmpty(fontName))
            {
                return false;
            }
            string n = fontName.ToLowerInvariant();
            if (n.EndsWith("_bolditalic", StringComparison.Ordinal) || n.Contains("bolditalic"))
            {
                slot = FontFaceSlot.BoldItalic;
                return true;
            }
            if (n.EndsWith("_capitulariv", StringComparison.Ordinal) || n.Contains("capitular"))
            {
                slot = FontFaceSlot.Capitular;
                return true;
            }
            if (n.EndsWith("_titling", StringComparison.Ordinal) || n.Contains("titling"))
            {
                slot = FontFaceSlot.Titling;
                return true;
            }
            if (n.EndsWith("_bold", StringComparison.Ordinal) || n.EndsWith("-bold", StringComparison.Ordinal))
            {
                slot = FontFaceSlot.Bold;
                return true;
            }
            if (n.EndsWith("_italic", StringComparison.Ordinal) || n.EndsWith("-italic", StringComparison.Ordinal))
            {
                slot = FontFaceSlot.Italic;
                return true;
            }
            if (n.EndsWith("_regular", StringComparison.Ordinal) || n.EndsWith("-regular", StringComparison.Ordinal))
            {
                slot = FontFaceSlot.Regular;
                return true;
            }
            return false;
        }

        private static void AssignSlot(FontPackInfo pack, FontFaceSlot slot, Font font)
        {
            switch (slot)
            {
                case FontFaceSlot.Bold: pack.BoldFont = font; break;
                case FontFaceSlot.Italic: pack.ItalicFont = font; break;
                case FontFaceSlot.BoldItalic: pack.BoldItalicFont = font; break;
                case FontFaceSlot.Titling: pack.TitlingFont = font; break;
                case FontFaceSlot.Capitular: pack.CapitularFont = font; break;
                default: pack.RegularFont = font; break;
            }
        }

        private static Font LoadCustomFontViaMemoryBundle(
            string fullPath, string debugName, float defaultFontSize, bool requireLowerVn)
        {
            Font f = UnityFontBundleBuilder.LoadDynamicFontFromFile(fullPath, debugName, defaultFontSize);
            if (f == null)
            {
                return null;
            }
            if (!ValidateLoadedFont(f, debugName, "mem-bundle", requireLowerVn))
            {
                return null;
            }
            return f;
        }

        /// <summary>
        /// Strictly verifies a loaded UnityEngine.Font is a live dynamic FreeType font with
        /// valid material, Vietnamese glyphs, and an active rasterized GPU texture atlas.
        /// Never allows a broken/non-dynamic font through to NGUI or IMGUI.
        /// </summary>
        private static bool ValidateLoadedFont(Font f, string label, string source, bool requireLowerVn)
        {
            if (f == null)
            {
                ModLogger.Warn("  Rejected font '" + label + "' [" + source + "]: null Font object.");
                return false;
            }

            bool isDynamic = f.dynamic;
            Material mat = f.material;
            bool hasMat = (mat != null);
            bool hasA = f.HasCharacter('A');
            bool hasVnUpper = f.HasCharacter('\u0110'); // Đ
            bool hasVnUpperAccent = f.HasCharacter('\u1EA4'); // Ấ
            bool hasVnLower = f.HasCharacter('\u0111') && f.HasCharacter('\u1EC7'); // đ, ệ

            bool glyphOk = false;
            int texW = 0;
            int texH = 0;
            string shaderName = (hasMat && mat.shader != null) ? mat.shader.name : "(null)";

            if (isDynamic && hasMat)
            {
                try
                {
                    string probe = requireLowerVn ? "A\u0110\u1EA4\u0111\u1EC7" : "A\u0110\u1EA4";
                    f.RequestCharactersInTexture(probe, 20, FontStyle.Normal);

                    CharacterInfo ciA;
                    bool gotA = f.GetCharacterInfo('A', out ciA, 20, FontStyle.Normal);
                    bool gotVn = true;
                    if (hasVnUpper)
                    {
                        CharacterInfo ciVn;
                        gotVn = f.GetCharacterInfo('\u0110', out ciVn, 20, FontStyle.Normal);
                    }
                    glyphOk = gotA && gotVn;

                    Texture tex = mat.mainTexture;
                    if (tex != null)
                    {
                        texW = tex.width;
                        texH = tex.height;
                    }
                    // Pin again after first atlas creation so dynamic texture is protected forever
                    UnityFontBundleBuilder.PinFontForever(f);
                }
                catch (Exception ex)
                {
                    ModLogger.Warn("  Font rasterization probe error on '" + label + "': " + ex.Message);
                }
            }

            bool vnOk = hasVnUpper && (!requireLowerVn || hasVnLower);
            bool texOk = (texW > 0 && texH > 0);
            bool valid = isDynamic && hasMat && hasA && vnOk && glyphOk && texOk;

            if (valid)
            {
                ModLogger.Info(string.Format(
                    "  Verified font '{0}' [{1}] (dynamic={2}, shader='{3}', tex={4}x{5}, hasA={6}, hasVNUpper={7}, hasVNLower={8}, glyphOK={9})",
                    label, source, isDynamic, shaderName, texW, texH, hasA, hasVnUpper && hasVnUpperAccent, hasVnLower, glyphOk
                ));
            }
            else
            {
                ModLogger.Warn(string.Format(
                    "  REJECTED font '{0}' [{1}] (dynamic={2}, mat={3}, shader='{4}', tex={5}x{6}, hasA={7}, hasVNUpper={8}, hasVNLower={9}, glyphOK={10})",
                    label, source, isDynamic, hasMat, shaderName, texW, texH, hasA, hasVnUpper, hasVnLower, glyphOk
                ));
            }
            return valid;
        }

        public static Font GetOverlayFont()
        {
            if (s_OverlayFontResolved)
            {
                if (s_CachedOverlayFont == null || IsUsableDynamicFont(s_CachedOverlayFont))
                {
                    return s_CachedOverlayFont;
                }
                s_OverlayFontResolved = false;
            }

            EnsureUnityFontsLoaded();
            ResolveOverlayFontsOnce();
            return s_CachedOverlayFont;
        }

        public static Font GetOverlayBoldFont()
        {
            if (!s_OverlayFontResolved)
            {
                GetOverlayFont();
            }
            return IsUsableDynamicFont(s_CachedOverlayBoldFont) ? s_CachedOverlayBoldFont : null;
        }

        private static void ResolveOverlayFontsOnce()
        {
            s_OverlayFontResolved = true;
            s_CachedOverlayFont = null;
            s_CachedOverlayBoldFont = null;

            // Priority 1: BeVietnamPro from native AssetBundle (cleanest sans-serif for IMGUI overlay)
            FontPackInfo bv;
            if (s_PackMap.TryGetValue("BeVietnamPro", out bv) && bv != null && IsUsableDynamicFont(bv.RegularFont))
            {
                s_CachedOverlayFont = bv.RegularFont;
                if (IsUsableDynamicFont(bv.BoldFont))
                {
                    s_CachedOverlayBoldFont = bv.BoldFont;
                }
                ModLogger.Info("OverlayUI font locked to '" + s_CachedOverlayFont.name + "' (priority=BeVietnamPro).");
                return;
            }

            // Priority 2: Active font pack Regular
            FontPackInfo active = GetActivePack();
            if (active != null && IsUsableDynamicFont(active.RegularFont))
            {
                s_CachedOverlayFont = active.RegularFont;
                if (IsUsableDynamicFont(active.BoldFont))
                {
                    s_CachedOverlayBoldFont = active.BoldFont;
                }
                ModLogger.Info("OverlayUI font locked to '" + s_CachedOverlayFont.name + "' (priority=ActivePack).");
                return;
            }

            // Priority 3: Vanilla PoE EBGaramond-Regular (already embedded in sharedassets12 with 134/134 VN glyphs)
            Font vanillaVn = FindVanillaVietnameseFont();
            if (IsUsableDynamicFont(vanillaVn))
            {
                s_CachedOverlayFont = vanillaVn;
                ModLogger.Info("OverlayUI font locked to vanilla '" + s_CachedOverlayFont.name + "' (priority=VanillaEBGaramond).");
                return;
            }

            // Priority 4: OS dynamic font (Segoe UI / Tahoma / Arial)
            try
            {
                Font osFont = Font.CreateDynamicFontFromOSFont(new string[] { "Segoe UI", "Tahoma", "Arial" }, 14);
                if (osFont != null && ValidateLoadedFont(osFont, "OS_SegoeUI_Overlay", "os-font", true))
                {
                    UnityFontBundleBuilder.PinFontForever(osFont);
                    s_CachedOverlayFont = osFont;
                    ModLogger.Info("OverlayUI font locked to OS dynamic font '" + osFont.name + "' (priority=OSFont).");
                    return;
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("OS overlay fallback font failed: " + ex.Message);
            }

            // Priority 5: null -> OverlayUI keeps Unity GUI.skin.font untouched (never blank!)
            ModLogger.Warn("OverlayUI falling back to Unity GUI.skin.font (no verified dynamic VN font available).");
        }

        private static Font FindVanillaVietnameseFont()
        {
            try
            {
                Font[] all = Resources.FindObjectsOfTypeAll<Font>();
                if (all == null)
                {
                    return null;
                }
                Font fallbackCandidate = null;
                for (int i = 0; i < all.Length; i++)
                {
                    Font f = all[i];
                    if (!IsUsableDynamicFont(f))
                    {
                        continue;
                    }
                    if (!f.HasCharacter('\u0110') || !f.HasCharacter('\u1EC7'))
                    {
                        continue;
                    }
                    string n = f.name ?? string.Empty;
                    if (n.IndexOf("EBGaramond", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return f;
                    }
                    if (fallbackCandidate == null)
                    {
                        fallbackCandidate = f;
                    }
                }
                return fallbackCandidate;
            }
            catch
            {
                return null;
            }
        }

        internal static OriginalUIFontState CaptureOriginalState(UIFont uiFont)
        {
            if (uiFont == null)
            {
                return null;
            }
            int id = uiFont.GetInstanceID();
            OriginalUIFontState orig;
            if (s_OriginalUIFonts.TryGetValue(id, out orig))
            {
                return orig;
            }
            orig = new OriginalUIFontState();
            orig.DynamicFont = uiFont.dynamicFont;
            orig.DynamicFontStyle = uiFont.dynamicFontStyle;
            orig.DynamicFontSize = uiFont.dynamicFontSize;
            orig.VerticalSpacing = uiFont.verticalSpacing;
            orig.Material = uiFont.material;
            orig.OrigFontName = orig.DynamicFont != null ? orig.DynamicFont.name : (uiFont.name ?? string.Empty);
            s_OriginalUIFonts[id] = orig;
            return orig;
        }

        internal static void CaptureManagerBaseFonts(UIDynamicFontManager mgr)
        {
            if (mgr == null)
            {
                return;
            }
            CaptureOriginalState(mgr.EspRegular);
            CaptureOriginalState(mgr.EspTitling);
            CaptureOriginalState(mgr.EspCapitularIV);
            CaptureOriginalState(mgr.EspOrnaments);
            CaptureOriginalState(mgr.EspBlackShamrockBold);
            CaptureOriginalState(mgr.CyrillicReplacement);
            CaptureOriginalState(mgr.HangulReplacement);
        }

        internal static Material GetOrCreateFaceMaterial(Material templateMat, Font faceFont)
        {
            if (!IsUsableDynamicFont(faceFont))
            {
                return templateMat;
            }
            if (templateMat == null)
            {
                return faceFont.material;
            }

            long key = (((long)(uint)templateMat.GetInstanceID()) << 32) | ((long)(uint)faceFont.GetInstanceID());
            Material cached;
            if (s_FaceMaterialCache.TryGetValue(key, out cached) && cached != null)
            {
                if (faceFont.material != null && faceFont.material.mainTexture != null &&
                    cached.mainTexture != faceFont.material.mainTexture)
                {
                    cached.mainTexture = faceFont.material.mainTexture;
                }
                return cached;
            }

            Material cloned = new Material(templateMat);
            cloned.name = templateMat.name + "_" + faceFont.name;
            cloned.hideFlags = HideFlags.DontUnloadUnusedAsset;
            if (faceFont.material != null && faceFont.material.mainTexture != null)
            {
                cloned.mainTexture = faceFont.material.mainTexture;
            }
            s_FaceMaterialCache[key] = cloned;

            int fid = faceFont.GetInstanceID();
            List<Material> list;
            if (!s_MaterialsByFontId.TryGetValue(fid, out list))
            {
                list = new List<Material>();
                s_MaterialsByFontId[fid] = list;
            }
            list.Add(cloned);

            return cloned;
        }

        internal static FontFaceSlot MapFontClassAndStyle(UIDynamicFontManager.FontClass fclass, FontStyle style)
        {
#pragma warning disable 0618
            switch (fclass)
            {
                case UIDynamicFontManager.FontClass.ESP_CAPITULARIV:
                    return FontFaceSlot.Capitular;
                case UIDynamicFontManager.FontClass.ESP_TITLING:
                    return FontFaceSlot.Titling;
                case UIDynamicFontManager.FontClass.ESP_BLACKSHAMROCK_BOLD:
                case UIDynamicFontManager.FontClass.DEPRECATED_ESP_BOLD:
                    if (style == FontStyle.Italic || style == FontStyle.BoldAndItalic)
                    {
                        return FontFaceSlot.BoldItalic;
                    }
                    return FontFaceSlot.Bold;
                case UIDynamicFontManager.FontClass.DEPRECATED_ESP_BOLDITALIC:
                    return FontFaceSlot.BoldItalic;
                case UIDynamicFontManager.FontClass.DEPRECATED_ESP_ITALIC:
                    return FontFaceSlot.Italic;
                default:
                    if (style == FontStyle.BoldAndItalic) return FontFaceSlot.BoldItalic;
                    if (style == FontStyle.Bold) return FontFaceSlot.Bold;
                    if (style == FontStyle.Italic) return FontFaceSlot.Italic;
                    return FontFaceSlot.Regular;
            }
#pragma warning restore 0618
        }

        private static FontFaceSlot InferSlotFromOriginal(OriginalUIFontState orig)
        {
            string n = (orig.OrigFontName ?? string.Empty).ToLowerInvariant();
            if (n.Contains("capitular")) return FontFaceSlot.Capitular;
            if (n.Contains("titling")) return FontFaceSlot.Titling;
            if (n.Contains("bolditalic") || (n.Contains("bold") && n.Contains("italic"))) return FontFaceSlot.BoldItalic;
            if (n.Contains("bold") || n.Contains("blackshamrock"))
            {
                return (orig.DynamicFontStyle == FontStyle.Italic || orig.DynamicFontStyle == FontStyle.BoldAndItalic)
                    ? FontFaceSlot.BoldItalic
                    : FontFaceSlot.Bold;
            }
            if (n.Contains("italic")) return FontFaceSlot.Italic;

            if (orig.DynamicFontStyle == FontStyle.BoldAndItalic) return FontFaceSlot.BoldItalic;
            if (orig.DynamicFontStyle == FontStyle.Bold) return FontFaceSlot.Bold;
            if (orig.DynamicFontStyle == FontStyle.Italic) return FontFaceSlot.Italic;
            return FontFaceSlot.Regular;
        }

        private static bool IsOrnamentFont(OriginalUIFontState orig)
        {
            if (orig == null || string.IsNullOrEmpty(orig.OrigFontName))
            {
                return false;
            }
            return orig.OrigFontName.IndexOf("Ornament", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static void ApplyActiveFontLive()
        {
            try
            {
                EnsureUnityFontsLoaded();
                FontPackInfo active = GetActivePack();
                float scale = GetActiveScale();
                s_LastAppliedFontId = active != null ? active.Id : null;
                s_LastAppliedScale = scale;

                if (UIDynamicFontManager.Instance != null)
                {
                    CaptureManagerBaseFonts(UIDynamicFontManager.Instance);
                }

                // Clear cached dynamic fonts and reload all UIDynamicFontSize labels cleanly
                UIDynamicFontSize.ReloadAllFonts();

                // Also sweep all standalone UIFonts (including level12/level13 labels without UIDynamicFontSize)
                SweepStandaloneUIFonts();

                // Update all UICapitularLabel instances for the new font's capitular mode
                RefreshAllCapitularLabels();
            }
            catch (Exception ex)
            {
                ModLogger.Error("ApplyActiveFontLive failed: " + ex);
            }
        }

        public static void SweepStandaloneUIFontsIfNeeded()
        {
            UIFont[] all = Resources.FindObjectsOfTypeAll<UIFont>();
            FontPackInfo active = GetActivePack();
            string curId = active != null ? active.Id : null;
            float curScale = GetActiveScale();

            if (all != null && (all.Length != s_LastSweepUIFontCount ||
                !string.Equals(curId, s_LastAppliedFontId, StringComparison.OrdinalIgnoreCase) ||
                Math.Abs(curScale - s_LastAppliedScale) > 0.001f))
            {
                SweepStandaloneUIFonts();
            }
        }

        private static void RestoreOriginalStandaloneFonts(UIFont[] allFonts)
        {
            if (allFonts == null)
            {
                return;
            }
            HashSet<Font> restored = new HashSet<Font>();
            for (int i = 0; i < allFonts.Length; i++)
            {
                UIFont uiFont = allFonts[i];
                if (uiFont == null)
                {
                    continue;
                }
                OriginalUIFontState orig;
                if (s_OriginalUIFonts.TryGetValue(uiFont.GetInstanceID(), out orig) && orig != null && orig.DynamicFont != null)
                {
                    uiFont.dynamicFont = orig.DynamicFont;
                    uiFont.dynamicFontStyle = orig.DynamicFontStyle;
                    if (orig.DynamicFontSize > 0)
                    {
                        uiFont.dynamicFontSize = orig.DynamicFontSize;
                    }
                    uiFont.verticalSpacing = orig.VerticalSpacing;
                    if (orig.Material != null)
                    {
                        uiFont.material = orig.Material;
                    }
                    restored.Add(orig.DynamicFont);
                }
            }
            if (UILabel.AllLabels != null)
            {
                for (int i = 0; i < UILabel.AllLabels.Count; i++)
                {
                    UILabel lbl = UILabel.AllLabels[i];
                    if (lbl == null)
                    {
                        continue;
                    }
                    Vector3 origScale;
                    if (s_OriginalStandaloneLabelScales.TryGetValue(lbl.GetInstanceID(), out origScale))
                    {
                        lbl.transform.localScale = origScale;
                        if (lbl.font != null)
                        {
                            lbl.material = lbl.font.material;
                        }
                        lbl.MarkAsChanged();
                    }
                }
            }
            foreach (Font f in restored)
            {
                if (f != null)
                {
                    UILabel.MarkAllChanged(f);
                }
            }
        }

        public static void SweepStandaloneUIFonts()
        {
            EnsureUnityFontsLoaded();
            FontPackInfo active = GetActivePack();

            UIFont[] allFonts = Resources.FindObjectsOfTypeAll<UIFont>();
            if (allFonts == null)
            {
                return;
            }

            s_LastSweepUIFontCount = allFonts.Length;
            s_LastAppliedFontId = active != null ? active.Id : null;
            float scale = GetActiveScale();
            s_LastAppliedScale = scale;

            // Strict safety guard: if active pack has NO verified dynamic fonts, NEVER overwrite vanilla UIFonts!
            if (active == null || !active.HasValidRegular)
            {
                RestoreOriginalStandaloneFonts(allFonts);
                return;
            }

            UIDynamicFontManager mgr = UIDynamicFontManager.Instance;
            if (mgr != null)
            {
                CaptureManagerBaseFonts(mgr);
            }
            Transform containerTransform = (mgr != null && mgr.FontContainer != null) ? mgr.FontContainer.transform : null;

            HashSet<Font> touchedUnityFonts = new HashSet<Font>();

            for (int i = 0; i < allFonts.Length; i++)
            {
                UIFont uiFont = allFonts[i];
                if (uiFont == null || !uiFont.isDynamic)
                {
                    continue;
                }

                // Skip dynamic clones inside FontContainer; those are handled directly by UIDynamicFontManager.Get
                if (containerTransform != null && uiFont.transform != null && uiFont.transform.parent == containerTransform)
                {
                    continue;
                }

                OriginalUIFontState orig = CaptureOriginalState(uiFont);
                if (orig == null || IsOrnamentFont(orig))
                {
                    continue;
                }

                FontFaceSlot slot = InferSlotFromOriginal(orig);
                bool isDedicated;
                Font targetFace = active.ResolveFace(slot, out isDedicated);
                if (!IsUsableDynamicFont(targetFace))
                {
                    continue;
                }

                FontStyle targetStyle = isDedicated ? FontStyle.Normal : orig.DynamicFontStyle;
                Material targetMat = GetOrCreateFaceMaterial(orig.Material, targetFace);

                // Avoid mutating base template UIFont's size on UIDynamicFontManager itself,
                // while still scaling truly standalone scene UIFonts cleanly from saved orig size.
                bool isManagerBase = (mgr != null && (
                    uiFont == mgr.EspRegular || uiFont == mgr.EspTitling ||
                    uiFont == mgr.EspCapitularIV || uiFont == mgr.EspBlackShamrockBold ||
                    uiFont == mgr.CyrillicReplacement || uiFont == mgr.HangulReplacement));

                uiFont.dynamicFont = targetFace;
                uiFont.dynamicFontStyle = targetStyle;
                if (targetMat != null)
                {
                    uiFont.material = targetMat;
                }
                if (!isManagerBase && orig.DynamicFontSize > 0)
                {
                    float slotScale = scale;
                    if (slot == FontFaceSlot.Capitular && active.CapitularScale > 0.1f)
                    {
                        float userRatio = (active.RecommendedScale > 0.01f) ? (scale / active.RecommendedScale) : 1.0f;
                        slotScale = active.CapitularScale * userRatio;
                    }
                    uiFont.dynamicFontSize = Mathf.Max(8, Mathf.RoundToInt(orig.DynamicFontSize * slotScale));
                    int targetSpY = orig.VerticalSpacing + ComputeExtraVerticalSpacing(active, slot, uiFont.dynamicFontSize);
                    if (uiFont.verticalSpacing != targetSpY)
                    {
                        uiFont.verticalSpacing = targetSpY;
                    }
                }

                RegisterUIFontSlot(uiFont, slot);

                touchedUnityFonts.Add(targetFace);
            }

            // Refresh standalone UILabels (especially the 6 labels in level12/level13 without UIDynamicFontSize)
            if (UILabel.AllLabels != null)
            {
                for (int i = 0; i < UILabel.AllLabels.Count; i++)
                {
                    UILabel lbl = UILabel.AllLabels[i];
                    if (lbl == null || lbl.font == null || !lbl.font.isDynamic)
                    {
                        continue;
                    }
                    if (lbl.GetComponent<UIDynamicFontSize>() != null)
                    {
                        continue;
                    }

                    int lid = lbl.GetInstanceID();
                    Vector3 origScale;
                    if (!s_OriginalStandaloneLabelScales.TryGetValue(lid, out origScale))
                    {
                        origScale = lbl.transform.localScale;
                        s_OriginalStandaloneLabelScales[lid] = origScale;
                    }

                    OriginalUIFontState fOrig;
                    if (s_OriginalUIFonts.TryGetValue(lbl.font.GetInstanceID(), out fOrig) && !IsOrnamentFont(fOrig))
                    {
                        lbl.transform.localScale = new Vector3(
                            Mathf.Round(origScale.x * scale),
                            Mathf.Round(origScale.y * scale),
                            origScale.z
                        );
                        lbl.material = lbl.font.material;
                        lbl.MarkAsChanged();
                    }
                }
            }

            foreach (Font f in touchedUnityFonts)
            {
                if (f != null)
                {
                    UILabel.MarkAllChanged(f);
                }
            }
        }

        internal static void RegisterUIFontSlot(UIFont uiFont, FontFaceSlot slot)
        {
            if (uiFont == null)
            {
                return;
            }
            int id = uiFont.GetInstanceID();
            if (slot == FontFaceSlot.Capitular)
            {
                s_CapitularUIFontIds.Add(id);
            }
            else
            {
                s_CapitularUIFontIds.Remove(id);
            }
        }

        internal static bool IsCapitularUIFont(UIFont uiFont)
        {
            if (uiFont == null)
            {
                return false;
            }
            while (uiFont.replacement != null)
            {
                uiFont = uiFont.replacement;
            }
            return s_CapitularUIFontIds.Contains(uiFont.GetInstanceID());
        }

        internal static bool IsLoadingScreenBannerLabel(UILabel lbl)
        {
            if (lbl == null)
            {
                return false;
            }
            if (lbl.GetComponentInParent<UILoadingScreen>() != null)
            {
                return true;
            }
            UICapitularLabel cap = lbl.GetComponentInParent<UICapitularLabel>();
            if (cap != null && cap.TextLabel != null)
            {
                UIWidget.Pivot p = cap.TextLabel.pivot;
                if (p == UIWidget.Pivot.BottomLeft || p == UIWidget.Pivot.Bottom || p == UIWidget.Pivot.BottomRight)
                {
                    return true;
                }
            }
            return false;
        }

        internal static void BeginLoadingBannerFill(UILabel lbl, out OnFillBannerState state)
        {
            state = new OnFillBannerState();
            if (lbl == null || s_UIFontDynamicOffsetField == null)
            {
                return;
            }
            UIFont uiFont = lbl.font;
            if (uiFont == null)
            {
                return;
            }
            while (uiFont.replacement != null)
            {
                uiFont = uiFont.replacement;
            }
            if (!s_CapitularUIFontIds.Contains(uiFont.GetInstanceID()))
            {
                return;
            }
            if (!IsLoadingScreenBannerLabel(lbl))
            {
                return;
            }
            FontPackInfo active = GetActivePack();
            if (active == null || !active.HasValidRegular)
            {
                return;
            }
            int sz = uiFont.dynamicFontSize;
            if (sz <= 0)
            {
                return;
            }

            float diff = (active.CapitularBannerOffsetDelta - active.CapitularOffsetDelta) * (float)sz;
            s_InLoadingBannerFill = true;
            state.Active = true;
            state.Font = uiFont;
            state.RestoreDelta = -diff;
            if (Mathf.Abs(diff) > 0.0001f)
            {
                try
                {
                    float cur = (float)s_UIFontDynamicOffsetField.GetValue(uiFont);
                    s_UIFontDynamicOffsetField.SetValue(uiFont, cur + diff);
                }
                catch
                {
                }
            }
        }

        internal static void EndLoadingBannerFill(OnFillBannerState state)
        {
            if (!state.Active)
            {
                return;
            }
            s_InLoadingBannerFill = false;
            if (state.Font != null && s_UIFontDynamicOffsetField != null && Mathf.Abs(state.RestoreDelta) > 0.0001f)
            {
                try
                {
                    float cur = (float)s_UIFontDynamicOffsetField.GetValue(state.Font);
                    s_UIFontDynamicOffsetField.SetValue(state.Font, cur + state.RestoreDelta);
                }
                catch
                {
                }
            }
        }

        internal static void ApplyCapitularFontOffset(UIFont uiFont)
        {
            if (uiFont == null || s_UIFontDynamicOffsetField == null)
            {
                return;
            }
            if (uiFont.replacement != null || uiFont.dynamicFont == null)
            {
                return;
            }
            if (!s_CapitularUIFontIds.Contains(uiFont.GetInstanceID()))
            {
                return;
            }
            FontPackInfo active = GetActivePack();
            if (active == null || !active.HasValidRegular)
            {
                return;
            }
            int sz = uiFont.dynamicFontSize;
            if (sz <= 0)
            {
                return;
            }

            // Use body drop-cap offset for ALL book pages / scripted interactions / descriptions regardless
            // of font size (95 or 150), and switch to banner offset ONLY while filling UILoadingScreen labels.
            float deltaRatio = s_InLoadingBannerFill ? active.CapitularBannerOffsetDelta : active.CapitularOffsetDelta;
            if (Mathf.Abs(deltaRatio) <= 0.0001f)
            {
                return;
            }
            try
            {
                float curOffset = (float)s_UIFontDynamicOffsetField.GetValue(uiFont);
                s_UIFontDynamicOffsetField.SetValue(uiFont, curOffset + deltaRatio * (float)sz);
            }
            catch
            {
            }
        }

        internal static int ComputeExtraVerticalSpacing(FontPackInfo pack, FontFaceSlot slot, int fontSize)
        {
            if (pack == null || slot == FontFaceSlot.Capitular || fontSize <= 0 || pack.VerticalSpacingRatio <= 0.001f)
            {
                return 0;
            }
            return Mathf.Max(1, Mathf.RoundToInt(fontSize * pack.VerticalSpacingRatio));
        }

        public static void RefreshAllCapitularLabels()
        {
            try
            {
                UICapitularLabel[] labels = UnityEngine.Object.FindObjectsOfType<UICapitularLabel>();
                if (labels == null)
                {
                    return;
                }
                for (int i = 0; i < labels.Length; i++)
                {
                    if (labels[i] != null)
                    {
                        ApplyCapitularRule(labels[i]);
                        ApplyCapitularIndent(labels[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RefreshAllCapitularLabels warning: " + ex.Message);
            }
        }

        internal static void ApplyCapitularIndent(UICapitularLabel instance)
        {
            // IMPORTANT: NEVER mutate CapitalLabel.transform.localPosition or localScale here!
            // Mutating CapitalLabel.localPosition.y shrinks UIDraggablePanel's bounds.max.y and causes
            // ResetPosition() to yank Line 1 above the top clip divider. Vertical drop-cap alignment is
            // handled cleanly via UIFont.mDynamicFontOffset inside UIFont.Request() Postfix instead.
            if (instance == null || !instance.IlluminationEnabled || instance.TextLabel == null)
            {
                return;
            }

            UILabel capLbl = instance.CapitalLabel != null ? instance.CapitalLabel : instance.LowerLabel;
            if (capLbl == null)
            {
                return;
            }

            string capText = capLbl.text;
            if (string.IsNullOrEmpty(capText) || capText[0] == '\u0002')
            {
                return;
            }

            FontPackInfo active = GetActivePack();
            if (active == null || !active.HasValidRegular || active.CapitularIndentRatio <= 0.55f)
            {
                return;
            }

            float capScaleY = capLbl.transform.localScale.y;
            if (capScaleY <= 1f)
            {
                return;
            }

            int desiredIndentFirst = Mathf.Max(instance.TextLabel.indentFirst, Mathf.FloorToInt(capScaleY * active.CapitularIndentRatio));
            if (instance.TextLabel.indentFirst != desiredIndentFirst)
            {
                instance.TextLabel.indentFirst = desiredIndentFirst;
            }
        }

        internal static void ApplyCapitularRule(UICapitularLabel instance)
        {
            if (instance == null || !instance.IlluminationEnabled)
            {
                return;
            }
            if (instance.CapitalLabel == null)
            {
                return;
            }

            string capText = instance.CapitalLabel.text;
            if (string.IsNullOrEmpty(capText) || capText[0] == '\u0002')
            {
                if (instance.LowerLabel != null) instance.LowerLabel.text = string.Empty;
                if (instance.LowerLabel2 != null) instance.LowerLabel2.text = string.Empty;
                return;
            }

            FontPackInfo active = GetActivePack();
            if (active == null || !active.HasValidRegular)
            {
                return;
            }

            char capChar = capText[0];
            string lowerTarget = string.Empty;

            if (active.CapitularStripOverlay)
            {
                // BeVietnamPro / custom fonts: clear overlay labels so a giant lowercase glyph
                // is NEVER drawn on top of the uppercase initial in 3 colors.
                lowerTarget = string.Empty;
            }
            else if (active.CapitularNativeTwoTone)
            {
                // EspinosaNova_VH: CapitularIV.ttf has all 134/134 Vietnamese uppercase+lowercase 2-tone pairs!
                // Unblock vanilla's ASCII-only check so accented initials render their full colored woodcut fill.
                char lowerCh = char.ToLowerInvariant(capChar);
                if (IsUsableDynamicFont(active.CapitularFont) && active.CapitularFont.HasCharacter(lowerCh))
                {
                    lowerTarget = lowerCh.ToString();
                }
                else
                {
                    lowerTarget = FoldVietnameseToAsciiLower(capChar);
                }
            }
            else if (active.CapitularAsciiFrameFallback)
            {
                // Fold accented Vietnamese initial to ASCII lowercase (Đ->d, Ở->o, Ấ->a, Ư->u, Ơ->o, etc.)
                lowerTarget = FoldVietnameseToAsciiLower(capChar);
            }
            else
            {
                return;
            }

            if (instance.LowerLabel != null && !string.Equals(instance.LowerLabel.text, lowerTarget, StringComparison.Ordinal))
            {
                instance.LowerLabel.text = lowerTarget;
            }
            if (instance.LowerLabel2 != null && !string.Equals(instance.LowerLabel2.text, lowerTarget, StringComparison.Ordinal))
            {
                instance.LowerLabel2.text = lowerTarget;
            }
        }

        public static string FoldVietnameseToAsciiLower(char c)
        {
            char lc = char.ToLowerInvariant(c);
            if (lc >= 'a' && lc <= 'z')
            {
                return lc.ToString();
            }
            switch (lc)
            {
                case '\u0111': return "d"; // đ
                case '\u00e0': case '\u00e1': case '\u1ea3': case '\u00e3': case '\u1ea1':
                case '\u0103': case '\u1eb1': case '\u1eaf': case '\u1eb3': case '\u1eb5': case '\u1eb7':
                case '\u00e2': case '\u1ea7': case '\u1ea5': case '\u1ea9': case '\u1eab': case '\u1ead':
                    return "a";
                case '\u00e8': case '\u00e9': case '\u1ebb': case '\u1ebd': case '\u1eb9':
                case '\u00ea': case '\u1ec1': case '\u1ebf': case '\u1ec3': case '\u1ec5': case '\u1ec7':
                    return "e";
                case '\u00ec': case '\u00ed': case '\u1ec9': case '\u0129': case '\u1ecb':
                    return "i";
                case '\u00f2': case '\u00f3': case '\u1ecf': case '\u00f5': case '\u1ecd':
                case '\u00f4': case '\u1ed3': case '\u1ed1': case '\u1ed5': case '\u1ed7': case '\u1ed9':
                case '\u01a1': case '\u1edd': case '\u1edb': case '\u1edf': case '\u1ee1': case '\u1ee3':
                    return "o";
                case '\u00f9': case '\u00fa': case '\u1ee7': case '\u0169': case '\u1ee5':
                case '\u01b0': case '\u1eeb': case '\u1ee9': case '\u1eed': case '\u1eef': case '\u1ef1':
                    return "u";
                case '\u1ef3': case '\u00fd': case '\u1ef7': case '\u1ef9': case '\u1ef5':
                    return "y";
                default:
                    return string.Empty;
            }
        }
    }

    internal struct DynamicFontRequestState
    {
        public UIDynamicFontManager.FontClass OrigClass;
        public FontStyle OrigStyle;
    }

    internal struct OnFillBannerState
    {
        public bool Active;
        public UIFont Font;
        public float RestoreDelta;
    }

    public static class FontPatches
    {
        [HarmonyPatch(typeof(UIDynamicFontManager), "Awake", new Type[0])]
        private static class Patch_UIDynamicFontManager_Awake
        {
            private static void Postfix(UIDynamicFontManager __instance)
            {
                try
                {
                    ModRuntime.EnsureControllerAlive();
                    FontManager.CaptureManagerBaseFonts(__instance);
                    FontManager.EnsureUnityFontsLoaded();
                    FontManager.SweepStandaloneUIFonts();
                }
                catch (Exception ex)
                {
                    ModLogger.Error("UIDynamicFontManager.Awake Postfix failed: " + ex);
                }
            }
        }

        [HarmonyPatch(typeof(UIMainMenuManager), "Awake", new Type[0])]
        private static class Patch_UIMainMenuManager_Awake
        {
            private static void Postfix()
            {
                try
                {
                    ModRuntime.EnsureControllerAlive();
                    FontManager.EnsureUnityFontsLoaded();
                    FontManager.SweepStandaloneUIFonts();
                    FontManager.RefreshAllCapitularLabels();
                }
                catch (Exception ex)
                {
                    ModLogger.Error("UIMainMenuManager.Awake Postfix failed: " + ex);
                }
            }
        }

        [HarmonyPatch(typeof(UIDynamicFontManager), "Get", new Type[]
        {
            typeof(UIDynamicFontManager.FontClass),
            typeof(FontStyle),
            typeof(int),
            typeof(bool),
            typeof(bool)
        })]
        private static class Patch_UIDynamicFontManager_Get
        {
            private static void Prefix(
                UIDynamicFontManager __instance,
                UIDynamicFontManager.FontClass font,
                FontStyle style,
                ref int size,
                out DynamicFontRequestState __state)
            {
                __state = new DynamicFontRequestState();
                __state.OrigClass = font;
                __state.OrigStyle = style;

                if (font == UIDynamicFontManager.FontClass.ESP_ORNAMENTS)
                {
                    return;
                }

                FontManager.CaptureManagerBaseFonts(__instance);
                FontManager.EnsureUnityFontsLoaded();

                FontPackInfo active = FontManager.GetActivePack();
                if (active == null || !active.HasValidRegular)
                {
                    return;
                }

                float scale = FontManager.GetActiveScale();
                if (font == UIDynamicFontManager.FontClass.ESP_CAPITULARIV && active.CapitularScale > 0.1f)
                {
                    float userRatio = (active.RecommendedScale > 0.01f) ? (scale / active.RecommendedScale) : 1.0f;
                    scale = active.CapitularScale * userRatio;
                }
                if (size > 0 && Math.Abs(scale - 1.0f) > 0.001f)
                {
                    size = Mathf.Max(8, Mathf.RoundToInt(size * scale));
                }
            }

            private static void Postfix(
                UIDynamicFontManager __instance,
                DynamicFontRequestState __state,
                ref UIFont __result)
            {
                if (__result == null || __state.OrigClass == UIDynamicFontManager.FontClass.ESP_ORNAMENTS)
                {
                    return;
                }

                FontPackInfo active = FontManager.GetActivePack();
                if (active == null || !active.HasValidRegular)
                {
                    return;
                }

                OriginalUIFontState origResult = FontManager.CaptureOriginalState(__result);
                FontFaceSlot slot = FontManager.MapFontClassAndStyle(__state.OrigClass, __state.OrigStyle);
                bool isDedicated;
                Font faceFont = active.ResolveFace(slot, out isDedicated);
                if (!FontManager.IsUsableDynamicFont(faceFont))
                {
                    return;
                }

                // Resolve clean template material from the matching original vanilla base font
                Material templateMat = origResult != null ? origResult.Material : __result.material;
                if (__instance != null)
                {
                    UIFont matchingBase = null;
                    switch (__state.OrigClass)
                    {
                        case UIDynamicFontManager.FontClass.ESP_CAPITULARIV:
                            matchingBase = __instance.EspCapitularIV;
                            break;
                        case UIDynamicFontManager.FontClass.ESP_TITLING:
                            matchingBase = __instance.EspTitling;
                            break;
#pragma warning disable 0618
                        case UIDynamicFontManager.FontClass.ESP_BLACKSHAMROCK_BOLD:
                        case UIDynamicFontManager.FontClass.DEPRECATED_ESP_BOLD:
#pragma warning restore 0618
                            matchingBase = __instance.EspBlackShamrockBold != null ? __instance.EspBlackShamrockBold : __instance.EspRegular;
                            break;
                        default:
                            matchingBase = __instance.EspRegular;
                            break;
                    }
                    if (matchingBase != null)
                    {
                        OriginalUIFontState baseOrig = FontManager.CaptureOriginalState(matchingBase);
                        if (baseOrig != null && baseOrig.Material != null)
                        {
                            templateMat = baseOrig.Material;
                        }
                    }
                }

                __result.dynamicFont = faceFont;
                // ALWAYS set FontStyle.Normal when mapping to true Bold/Italic/BoldItalic .ttf faces
                // to prevent Unity FreeType double-bold / double-italic artifacts.
                __result.dynamicFontStyle = isDedicated ? FontStyle.Normal : __state.OrigStyle;
                Material faceMat = FontManager.GetOrCreateFaceMaterial(templateMat, faceFont);
                if (faceMat != null)
                {
                    __result.material = faceMat;
                }

                int baseSpY = (origResult != null) ? origResult.VerticalSpacing : 0;
                int targetSpY = baseSpY + FontManager.ComputeExtraVerticalSpacing(active, slot, __result.dynamicFontSize);
                if (__result.verticalSpacing != targetSpY)
                {
                    __result.verticalSpacing = targetSpY;
                }

                FontManager.RegisterUIFontSlot(__result, slot);
            }
        }

        [HarmonyPatch(typeof(UIFont), "Request", new Type[] { typeof(string) })]
        private static class Patch_UIFont_Request
        {
            private static void Postfix(UIFont __instance, string text)
            {
                if (string.IsNullOrEmpty(text))
                {
                    return;
                }
                FontManager.ApplyCapitularFontOffset(__instance);
            }
        }

        [HarmonyPatch(typeof(UILabel), "OnFill", new Type[]
        {
            typeof(BetterList<Vector3>),
            typeof(BetterList<Vector2>),
            typeof(BetterList<Color32>)
        })]
        private static class Patch_UILabel_OnFill
        {
            private static void Prefix(UILabel __instance, out OnFillBannerState __state)
            {
                FontManager.BeginLoadingBannerFill(__instance, out __state);
            }

            private static void Postfix(OnFillBannerState __state)
            {
                FontManager.EndLoadingBannerFill(__state);
            }
        }

        [HarmonyPatch(typeof(UIFont), "CalculatePrintedSize", new Type[]
        {
            typeof(string),
            typeof(bool),
            typeof(UIFont.SymbolStyle)
        })]
        private static class Patch_UIFont_CalculatePrintedSize
        {
            private static void Postfix(UIFont __instance, ref Vector2 __result)
            {
                if (__instance == null || __result.y <= 1.001f)
                {
                    return;
                }
                int spY = __instance.verticalSpacing;
                if (spY <= 0)
                {
                    return;
                }
                int sz = __instance.size;
                if (sz <= 0)
                {
                    return;
                }
                // Strip the trailing line-gap NGUI appends after the final line so single-line
                // centered buttons and mShrinkToFit headers keep exact vanilla vertical bounds.
                float trailing = (float)spY / (float)sz;
                __result.y = Mathf.Max(1.0f, __result.y - trailing);
            }
        }

        [HarmonyPatch(typeof(UIFont), "DoLnumReplacement", new Type[] { typeof(string) })]
        private static class Patch_UIFont_DoLnumReplacement
        {
            private static bool Prefix(string text, ref string __result)
            {
                FontPackInfo active = FontManager.GetActivePack();
                if (active != null && active.HasValidRegular && active.BypassLnums)
                {
                    __result = text;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(UIFont), "DoLigatureReplacement", new Type[] { typeof(string), typeof(bool) })]
        private static class Patch_UIFont_DoLigatureReplacement
        {
            private static bool Prefix(string text, ref string __result)
            {
                FontPackInfo active = FontManager.GetActivePack();
                if (active != null && active.HasValidRegular && active.BypassLigatures)
                {
                    __result = text;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(UICapitularLabel), "set_text", new Type[] { typeof(string) })]
        private static class Patch_UICapitularLabel_SetText
        {
            private static void Postfix(UICapitularLabel __instance)
            {
                FontManager.ApplyCapitularRule(__instance);
                FontManager.ApplyCapitularIndent(__instance);
            }
        }

        [HarmonyPatch(typeof(UICapitularLabel), "RefreshLabels", new Type[0])]
        private static class Patch_UICapitularLabel_RefreshLabels
        {
            private static void Postfix(UICapitularLabel __instance)
            {
                FontManager.ApplyCapitularRule(__instance);
                FontManager.ApplyCapitularIndent(__instance);
            }
        }

        [HarmonyPatch(typeof(UICapitularLabel), "Update", new Type[0])]
        private static class Patch_UICapitularLabel_Update
        {
            private static void Postfix(UICapitularLabel __instance)
            {
                FontManager.ApplyCapitularIndent(__instance);
            }
        }
    }
}
