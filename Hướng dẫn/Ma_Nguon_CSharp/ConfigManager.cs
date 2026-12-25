using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace PoEVietHoa
{
    public enum LocalizationMode
    {
        VI100 = 0,
        VI50 = 1,
        EN = 2
    }

    public struct KeyChord
    {
        public bool Ctrl;
        public bool Shift;
        public bool Alt;
        public KeyCode Key;

        public bool IsTriggered()
        {
            if (Key == KeyCode.None)
            {
                return false;
            }
            if (!Input.GetKeyDown(Key))
            {
                return false;
            }
            bool ctrlDown = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            bool shiftDown = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            bool altDown = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);

            if (Ctrl && !ctrlDown) return false;
            if (!Ctrl && ctrlDown) return false;
            if (Shift && !shiftDown) return false;
            if (!Shift && shiftDown) return false;
            if (Alt && !altDown) return false;
            if (!Alt && altDown) return false;

            return true;
        }
    }

    public static class ConfigManager
    {
        public const string DefaultFontId = "EspinosaNova_VH";
        public const float DefaultScaleEspinosa = 1.00f;
        public const float DefaultScaleBeVietnamPro = 0.87f;
        public const float DefaultScaleCustom = 0.90f;

        private static string s_ConfigPath;

        public static LocalizationMode Mode = LocalizationMode.VI100;
        public static LocalizationMode LastVietnameseMode = LocalizationMode.VI100;
        public static string Font = DefaultFontId;
        public static float FontScaleEspinosa = DefaultScaleEspinosa;
        public static float FontScaleBeVietnamPro = DefaultScaleBeVietnamPro;
        public static float FontScaleCustom = DefaultScaleCustom;
        public static bool ShowMenuNotice = true;
        public static bool FirstRunDone = false;

        public static string ToggleMenuKeyRaw = "Ctrl+F10";
        public static string QuickToggleKeyRaw = "F9";
        public static string ReloadKeyRaw = "F11";

        public static KeyChord ToggleMenuChord;
        public static KeyChord QuickToggleChord;
        public static KeyChord ReloadChord;

        static ConfigManager()
        {
            RebuildChords();
        }

        public static void Load(string modDir)
        {
            s_ConfigPath = Path.Combine(modDir, "config.ini");

            Mode = LocalizationMode.VI100;
            Font = DefaultFontId;
            FontScaleEspinosa = DefaultScaleEspinosa;
            FontScaleBeVietnamPro = DefaultScaleBeVietnamPro;
            FontScaleCustom = DefaultScaleCustom;
            ShowMenuNotice = true;
            FirstRunDone = false;
            ToggleMenuKeyRaw = "Ctrl+F10";
            QuickToggleKeyRaw = "F9";
            ReloadKeyRaw = "F11";

            if (!File.Exists(s_ConfigPath))
            {
                RebuildChords();
                Save();
                ModLogger.Info("Created default config.ini at " + s_ConfigPath);
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(s_ConfigPath, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string raw = lines[i];
                    if (string.IsNullOrEmpty(raw))
                    {
                        continue;
                    }
                    string line = raw.Trim();
                    if (line.Length == 0 || line[0] == '#' || line[0] == ';' || line[0] == '[')
                    {
                        continue;
                    }
                    int eq = line.IndexOf('=');
                    if (eq <= 0)
                    {
                        continue;
                    }
                    string key = line.Substring(0, eq).Trim();
                    string val = line.Substring(eq + 1).Trim();
                    ApplyKeyValue(key, val);
                }

                if (Mode == LocalizationMode.VI100 || Mode == LocalizationMode.VI50)
                {
                    LastVietnameseMode = Mode;
                }
                RebuildChords();
                ModLogger.Info(string.Format(
                    "Loaded config.ini: Mode={0}, Font={1}, Scales=({2:0.00}/{3:0.00}/{4:0.00}), ShowMenuNotice={5}, FirstRunDone={6}",
                    Mode, Font, FontScaleEspinosa, FontScaleBeVietnamPro, FontScaleCustom, ShowMenuNotice, FirstRunDone
                ));
            }
            catch (Exception ex)
            {
                ModLogger.Error("Failed to read config.ini: " + ex);
                RebuildChords();
            }
        }

        private static void ApplyKeyValue(string key, string val)
        {
            if (string.Equals(key, "Mode", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(val, "VI50", StringComparison.OrdinalIgnoreCase))
                    Mode = LocalizationMode.VI50;
                else if (string.Equals(val, "EN", StringComparison.OrdinalIgnoreCase))
                    Mode = LocalizationMode.EN;
                else
                    Mode = LocalizationMode.VI100;
            }
            else if (string.Equals(key, "Font", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(val))
                {
                    Font = val;
                }
            }
            else if (string.Equals(key, "FontScaleEspinosa", StringComparison.OrdinalIgnoreCase))
            {
                FontScaleEspinosa = ParseClampedFloat(val, DefaultScaleEspinosa, 0.60f, 1.50f);
            }
            else if (string.Equals(key, "FontScaleBeVietnamPro", StringComparison.OrdinalIgnoreCase))
            {
                FontScaleBeVietnamPro = ParseClampedFloat(val, DefaultScaleBeVietnamPro, 0.60f, 1.50f);
            }
            else if (string.Equals(key, "FontScaleCustom", StringComparison.OrdinalIgnoreCase))
            {
                FontScaleCustom = ParseClampedFloat(val, DefaultScaleCustom, 0.60f, 1.50f);
            }
            else if (string.Equals(key, "ShowMenuNotice", StringComparison.OrdinalIgnoreCase))
            {
                ShowMenuNotice = ParseBool(val, true);
            }
            else if (string.Equals(key, "FirstRunDone", StringComparison.OrdinalIgnoreCase))
            {
                FirstRunDone = ParseBool(val, false);
            }
            else if (string.Equals(key, "ToggleMenuKey", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(val)) ToggleMenuKeyRaw = val;
            }
            else if (string.Equals(key, "QuickToggleKey", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(val)) QuickToggleKeyRaw = val;
            }
            else if (string.Equals(key, "ReloadKey", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(val)) ReloadKeyRaw = val;
            }
        }

        public static void Save()
        {
            if (string.IsNullOrEmpty(s_ConfigPath))
            {
                return;
            }
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("# Pillars of Eternity — Vietnamese Localization (PoEVietHoa) Configuration");
                sb.AppendLine("# Mode: VI100 | VI50 | EN");
                sb.AppendLine("[General]");
                sb.AppendLine("Mode=" + Mode.ToString());
                sb.AppendLine("Font=" + (string.IsNullOrEmpty(Font) ? DefaultFontId : Font));
                sb.AppendLine("FontScaleEspinosa=" + FontScaleEspinosa.ToString("0.00", CultureInfo.InvariantCulture));
                sb.AppendLine("FontScaleBeVietnamPro=" + FontScaleBeVietnamPro.ToString("0.00", CultureInfo.InvariantCulture));
                sb.AppendLine("FontScaleCustom=" + FontScaleCustom.ToString("0.00", CultureInfo.InvariantCulture));
                sb.AppendLine("ShowMenuNotice=" + (ShowMenuNotice ? "true" : "false"));
                sb.AppendLine("FirstRunDone=" + (FirstRunDone ? "true" : "false"));
                sb.AppendLine("ToggleMenuKey=" + ToggleMenuKeyRaw);
                sb.AppendLine("QuickToggleKey=" + QuickToggleKeyRaw);
                sb.AppendLine("ReloadKey=" + ReloadKeyRaw);

                File.WriteAllText(s_ConfigPath, sb.ToString(), new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                ModLogger.Error("Failed to save config.ini: " + ex);
            }
        }

        public static float GetScaleForFont(string fontId, float manifestDefault)
        {
            if (string.Equals(fontId, "EspinosaNova_VH", StringComparison.OrdinalIgnoreCase))
            {
                return FontScaleEspinosa;
            }
            if (string.Equals(fontId, "BeVietnamPro", StringComparison.OrdinalIgnoreCase))
            {
                return FontScaleBeVietnamPro;
            }
            if (FontScaleCustom > 0.59f && FontScaleCustom < 1.51f)
            {
                return FontScaleCustom;
            }
            return manifestDefault > 0.5f ? manifestDefault : DefaultScaleCustom;
        }

        public static void SetScaleForFont(string fontId, float value)
        {
            float clamped = Mathf.Clamp((float)Math.Round(value, 2), 0.60f, 1.50f);
            if (string.Equals(fontId, "EspinosaNova_VH", StringComparison.OrdinalIgnoreCase))
            {
                FontScaleEspinosa = clamped;
            }
            else if (string.Equals(fontId, "BeVietnamPro", StringComparison.OrdinalIgnoreCase))
            {
                FontScaleBeVietnamPro = clamped;
            }
            else
            {
                FontScaleCustom = clamped;
            }
        }

        public static float GetDefaultScaleForFont(string fontId, float manifestDefault)
        {
            if (string.Equals(fontId, "EspinosaNova_VH", StringComparison.OrdinalIgnoreCase))
            {
                return DefaultScaleEspinosa;
            }
            if (string.Equals(fontId, "BeVietnamPro", StringComparison.OrdinalIgnoreCase))
            {
                return DefaultScaleBeVietnamPro;
            }
            return manifestDefault > 0.5f ? manifestDefault : DefaultScaleCustom;
        }

        public static string GetModeDisplayName(LocalizationMode mode)
        {
            switch (mode)
            {
                case LocalizationMode.VI100: return "TIẾNG VIỆT 100";
                case LocalizationMode.VI50: return "TIẾNG VIỆT 50";
                default: return "ENGLISH (Gốc)";
            }
        }

        private static void RebuildChords()
        {
            ToggleMenuChord = ParseKeyChord(ToggleMenuKeyRaw, true, false, false, KeyCode.F10);
            QuickToggleChord = ParseKeyChord(QuickToggleKeyRaw, false, false, false, KeyCode.F9);
            ReloadChord = ParseKeyChord(ReloadKeyRaw, false, false, false, KeyCode.F11);
        }

        public static KeyChord ParseKeyChord(string spec, bool defCtrl, bool defShift, bool defAlt, KeyCode defKey)
        {
            KeyChord chord = new KeyChord();
            chord.Ctrl = defCtrl;
            chord.Shift = defShift;
            chord.Alt = defAlt;
            chord.Key = defKey;

            if (string.IsNullOrEmpty(spec))
            {
                return chord;
            }

            bool ctrl = false;
            bool shift = false;
            bool alt = false;
            KeyCode parsedKey = KeyCode.None;

            string[] parts = spec.Split('+');
            for (int i = 0; i < parts.Length; i++)
            {
                string tok = parts[i].Trim();
                if (string.Equals(tok, "Ctrl", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(tok, "Control", StringComparison.OrdinalIgnoreCase))
                {
                    ctrl = true;
                }
                else if (string.Equals(tok, "Shift", StringComparison.OrdinalIgnoreCase))
                {
                    shift = true;
                }
                else if (string.Equals(tok, "Alt", StringComparison.OrdinalIgnoreCase))
                {
                    alt = true;
                }
                else if (tok.Length > 0)
                {
                    try
                    {
                        parsedKey = (KeyCode)Enum.Parse(typeof(KeyCode), tok, true);
                    }
                    catch
                    {
                        parsedKey = KeyCode.None;
                    }
                }
            }

            if (parsedKey != KeyCode.None)
            {
                chord.Ctrl = ctrl;
                chord.Shift = shift;
                chord.Alt = alt;
                chord.Key = parsedKey;
            }
            return chord;
        }

        private static float ParseClampedFloat(string val, float fallback, float min, float max)
        {
            float parsed;
            if (float.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed))
            {
                if (parsed < min) return min;
                if (parsed > max) return max;
                return parsed;
            }
            return fallback;
        }

        private static bool ParseBool(string val, bool fallback)
        {
            if (string.Equals(val, "true", StringComparison.OrdinalIgnoreCase) || val == "1" ||
                string.Equals(val, "yes", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if (string.Equals(val, "false", StringComparison.OrdinalIgnoreCase) || val == "0" ||
                string.Equals(val, "no", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            return fallback;
        }
    }
}
