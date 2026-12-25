using System;
using System.Collections.Generic;
using System.Globalization;
using HarmonyLib;
using UnityEngine;

namespace PoEVietHoa
{
    public static class OverlayUI
    {
        public static bool IsModalOpen
        {
            get { return s_ShowPanel || ShouldShowFirstRunPicker(); }
        }

        [HarmonyPatch(typeof(UICamera), "ProcessMouse", new Type[0])]
        private static class Patch_UICamera_ProcessMouse
        {
            private static bool Prefix()
            {
                return !IsModalOpen;
            }
        }
        private static bool s_ShowPanel;
        private static bool s_FirstRunDismissedThisSession;
        private static LocalizationMode s_FirstRunSelectedMode = LocalizationMode.VI100;
        private static string s_FirstRunSelectedFont = ConfigManager.DefaultFontId;
        private static bool s_FirstRunDefaultsSeeded;

        private static string s_ToastText;
        private static float s_ToastExpireTime;

        private static float s_PendingScaleValue = -1f;
        private static float s_PendingScaleChangeTime = -1f;
        private static Vector2 s_FontScrollPos;

        private static bool s_StylesReady;
        private static Font s_LastStyleFont;
        private static Font s_LastStyleBoldFont;
        private static Texture2D s_TexBackdrop;
        private static Texture2D s_TexPanelBg;
        private static Texture2D s_TexHeaderBg;
        private static Texture2D s_TexCardBg;
        private static Texture2D s_TexCardSelectedBg;
        private static Texture2D s_TexBorderBronze;
        private static Texture2D s_TexButtonNormal;
        private static Texture2D s_TexButtonHover;
        private static Texture2D s_TexButtonActive;
        private static Texture2D s_TexNoticeBg;

        private static GUIStyle s_TitleStyle;
        private static GUIStyle s_SubtitleStyle;
        private static GUIStyle s_SectionStyle;
        private static GUIStyle s_BodyStyle;
        private static GUIStyle s_MutedStyle;
        private static GUIStyle s_ButtonStyle;
        private static GUIStyle s_SelectedButtonStyle;
        private static GUIStyle s_NoticeStyle;
        private static GUIStyle s_ToastStyle;

        public static void ShowToast(string message)
        {
            s_ToastText = message;
            s_ToastExpireTime = Time.unscaledTime + 2.8f;
        }

        public static void HandleHotkeys()
        {
            // Flush debounced font scale slider change cleanly once user stops dragging
            if (s_PendingScaleValue > 0f && s_PendingScaleChangeTime > 0f &&
                (Time.unscaledTime - s_PendingScaleChangeTime) >= 0.25f &&
                !Input.GetMouseButton(0))
            {
                FontPackInfo active = FontManager.GetActivePack();
                if (active != null)
                {
                    ConfigManager.SetScaleForFont(active.Id, s_PendingScaleValue);
                    FontManager.ApplyActiveFontLive();
                }
                s_PendingScaleValue = -1f;
                s_PendingScaleChangeTime = -1f;
            }

            if (ConfigManager.ToggleMenuChord.IsTriggered())
            {
                s_ShowPanel = !s_ShowPanel;
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (s_ShowPanel)
                {
                    s_ShowPanel = false;
                    GameInput.HandleAllKeys();
                    return;
                }
                if (ShouldShowFirstRunPicker())
                {
                    s_FirstRunDismissedThisSession = true;
                    GameInput.HandleAllKeys();
                    return;
                }
            }

            if (IsModalOpen)
            {
                GameInput.HandleAllClicks();
                GameInput.HandleAllKeys();
                return;
            }

            if (UICamera.inputHasFocus)
            {
                return;
            }

            if (ConfigManager.QuickToggleChord.IsTriggered())
            {
                LocalizationMode next = (ConfigManager.Mode == LocalizationMode.EN)
                    ? ConfigManager.LastVietnameseMode
                    : LocalizationMode.EN;
                ModRuntime.ApplyModeChange(next, true, true);
                return;
            }

            if (ConfigManager.ReloadChord.IsTriggered())
            {
                ModRuntime.HotReloadAll();
            }
        }

        private static bool IsCleanMainMenu()
        {
            try
            {
                if (!GameState.IsInMainMenu || GameState.IsLoading || GameState.IsInCharacterCreation)
                {
                    return false;
                }
                if (Credits.Active)
                {
                    return false;
                }
                if (UIMainMenuManager.Instance == null || !UIMainMenuManager.Instance.IsMenuActive())
                {
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool ShouldShowFirstRunPicker()
        {
            return !ConfigManager.FirstRunDone && !s_FirstRunDismissedThisSession && !s_ShowPanel && IsCleanMainMenu();
        }

        public static void Draw()
        {
            EnsureStyles();

            if (ShouldShowFirstRunPicker())
            {
                DrawFirstRunPicker();
            }
            else if (s_ShowPanel)
            {
                DrawControlPanel();
            }
            else if (ConfigManager.ShowMenuNotice && IsCleanMainMenu())
            {
                DrawMainMenuNotice();
            }

            if (!string.IsNullOrEmpty(s_ToastText))
            {
                if (Time.unscaledTime <= s_ToastExpireTime)
                {
                    DrawToast();
                }
                else
                {
                    s_ToastText = null;
                }
            }
        }

        private static void DrawMainMenuNotice()
        {
            const string noticeText = "Việt Hóa bởi AI — Hiệu chỉnh bởi VNT93 • Ctrl+F10: Tùy chọn";
            float width = Mathf.Min(Screen.width - 40f, 540f);
            float height = 28f;
            Rect rect = new Rect((Screen.width - width) * 0.5f, Screen.height - height - 10f, width, height);

            DrawBorderedBox(rect, s_TexNoticeBg, s_TexBorderBronze, 1f);
            if (GUI.Button(rect, noticeText, s_NoticeStyle))
            {
                s_ShowPanel = true;
            }
        }

        private static void DrawToast()
        {
            float width = Mathf.Min(Screen.width - 40f, 520f);
            float height = 34f;
            Rect rect = new Rect((Screen.width - width) * 0.5f, 18f, width, height);
            DrawBorderedBox(rect, s_TexHeaderBg, s_TexBorderBronze, 1.5f);
            GUI.Label(rect, s_ToastText, s_ToastStyle);
        }

        private static void DrawFirstRunPicker()
        {
            if (!s_FirstRunDefaultsSeeded)
            {
                s_FirstRunDefaultsSeeded = true;
                s_FirstRunSelectedMode = ConfigManager.Mode;
                FontPackInfo active = FontManager.GetActivePack();
                s_FirstRunSelectedFont = active != null ? active.Id : ConfigManager.DefaultFontId;
            }

            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), s_TexBackdrop);

            float w = Mathf.Min(Screen.width - 40f, 640f);
            float h = Mathf.Min(Screen.height - 40f, 500f);
            Rect win = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

            DrawBorderedBox(win, s_TexPanelBg, s_TexBorderBronze, 2f);
            GUI.DrawTexture(new Rect(win.x + 2f, win.y + 2f, win.width - 4f, 66f), s_TexHeaderBg);

            GUI.Label(new Rect(win.x + 16f, win.y + 10f, win.width - 32f, 28f),
                "PILLARS OF ETERNITY — BẢN VIỆT HÓA (VNT93)", s_TitleStyle);
            GUI.Label(new Rect(win.x + 16f, win.y + 38f, win.width - 32f, 24f),
                "Chọn chế độ ngôn ngữ & phông chữ cho lần đầu chạy (đổi lại bất kỳ lúc nào bằng Ctrl + F10)", s_SubtitleStyle);

            float y = win.y + 80f;
            float pad = 20f;
            float innerW = win.width - pad * 2f;

            GUI.Label(new Rect(win.x + pad, y, innerW, 22f), "1. Chế độ Việt hóa:", s_SectionStyle);
            y += 26f;

            float modeBtnW = (innerW - 16f) / 3f;
            if (DrawSelectableButton(new Rect(win.x + pad, y, modeBtnW, 38f), "TIẾNG VIỆT 100", s_FirstRunSelectedMode == LocalizationMode.VI100))
            {
                s_FirstRunSelectedMode = LocalizationMode.VI100;
            }
            if (DrawSelectableButton(new Rect(win.x + pad + modeBtnW + 8f, y, modeBtnW, 38f), "TIẾNG VIỆT 50", s_FirstRunSelectedMode == LocalizationMode.VI50))
            {
                s_FirstRunSelectedMode = LocalizationMode.VI50;
            }
            if (DrawSelectableButton(new Rect(win.x + pad + (modeBtnW + 8f) * 2f, y, modeBtnW, 38f), "ENGLISH (Gốc)", s_FirstRunSelectedMode == LocalizationMode.EN))
            {
                s_FirstRunSelectedMode = LocalizationMode.EN;
            }
            y += 44f;

            string modeDesc;
            if (s_FirstRunSelectedMode == LocalizationMode.VI100)
                modeDesc = "Việt hóa trọn vẹn 100%: cốt truyện, hội thoại, kỹ năng, trang bị, địa danh & bách khoa Eora bằng tiếng Việt hiện đại.";
            else if (s_FirstRunSelectedMode == LocalizationMode.VI50)
                modeDesc = "Việt hóa tự nhiên hội thoại & cốt truyện; giữ nguyên tiếng Anh tên Lớp, Kỹ năng, Trang bị, Địa danh & chế độ Theo lượt để tiện tra Wiki.";
            else
                modeDesc = "Hiển thị nguyên bản tiếng Anh (không sửa file gốc của game; nhấn F9 bất kỳ lúc nào để bật lại tiếng Việt).";
            GUI.Label(new Rect(win.x + pad, y, innerW, 40f), modeDesc, s_MutedStyle);
            y += 48f;

            GUI.Label(new Rect(win.x + pad, y, innerW, 22f), "2. Phông chữ hiển thị:", s_SectionStyle);
            y += 26f;

            IList<FontPackInfo> packs = FontManager.AvailablePacks;
            if (packs.Count == 0)
            {
                GUI.Label(new Rect(win.x + pad, y, innerW, 28f), "Chưa tìm thấy thư mục phông trong PoEVietHoa/fonts/", s_MutedStyle);
                y += 36f;
            }
            else
            {
                int shown = Math.Min(packs.Count, 3);
                float fontBtnW = (innerW - 8f * (shown - 1)) / shown;
                for (int i = 0; i < shown; i++)
                {
                    FontPackInfo p = packs[i];
                    bool isSel = string.Equals(s_FirstRunSelectedFont, p.Id, StringComparison.OrdinalIgnoreCase);
                    string caption = p.DisplayName;
                    if (string.Equals(p.Id, "EspinosaNova_VH", StringComparison.OrdinalIgnoreCase))
                    {
                        caption = "Espinosa Nova gốc Việt hóa";
                    }
                    if (DrawSelectableButton(new Rect(win.x + pad + i * (fontBtnW + 8f), y, fontBtnW, 38f), caption, isSel))
                    {
                        s_FirstRunSelectedFont = p.Id;
                    }
                }
                y += 44f;

                FontPackInfo selPack = FindPackById(s_FirstRunSelectedFont);
                string fontDesc = (selPack != null && !string.IsNullOrEmpty(selPack.Description))
                    ? selPack.Description
                    : "Phông chữ có đầy đủ 134 ký tự tiếng Việt chuẩn NFC.";
                GUI.Label(new Rect(win.x + pad, y, innerW, 38f), fontDesc, s_MutedStyle);
                y += 46f;
            }

            GUI.Label(new Rect(win.x + pad, win.y + win.height - 96f, innerW, 26f),
                "Phím tắt nhanh: Ctrl + F10 (Bảng tùy chọn) • F9 (Bật/Tắt nhanh EN/VI) • F11 (Tải lại bản dịch)", s_MutedStyle);

            float applyW = 240f;
            if (GUI.Button(new Rect(win.x + (win.width - applyW) * 0.5f, win.y + win.height - 58f, applyW, 40f),
                "Áp dụng & Lưu", s_SelectedButtonStyle))
            {
                ConfigManager.FirstRunDone = true;
                ConfigManager.Mode = s_FirstRunSelectedMode;
                if (s_FirstRunSelectedMode != LocalizationMode.EN)
                {
                    ConfigManager.LastVietnameseMode = s_FirstRunSelectedMode;
                }
                ConfigManager.Font = s_FirstRunSelectedFont;
                ConfigManager.Save();

                FontManager.ApplyActiveFontLive();
                LocalizationPatches.RefreshLiveLocalization();
                ShowToast("Đã lưu cài đặt: " + ConfigManager.GetModeDisplayName(ConfigManager.Mode));
            }
        }

        private static void DrawControlPanel()
        {
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), s_TexBackdrop);

            float w = Mathf.Min(Screen.width - 40f, 660f);
            float h = Mathf.Min(Screen.height - 40f, 540f);
            Rect win = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

            DrawBorderedBox(win, s_TexPanelBg, s_TexBorderBronze, 2f);
            GUI.DrawTexture(new Rect(win.x + 2f, win.y + 2f, win.width - 4f, 58f), s_TexHeaderBg);

            GUI.Label(new Rect(win.x + 16f, win.y + 8f, win.width - 90f, 26f),
                "TÙY CHỌN VIỆT HÓA — PILLARS OF ETERNITY", s_TitleStyle);
            GUI.Label(new Rect(win.x + 16f, win.y + 34f, win.width - 90f, 20f),
                "Dịch bởi AI — Hiệu chỉnh bởi VNT93 • Bản dịch hoàn toàn miễn phí", s_SubtitleStyle);

            if (GUI.Button(new Rect(win.x + win.width - 78f, win.y + 14f, 62f, 30f), "Đóng", s_ButtonStyle))
            {
                s_ShowPanel = false;
                return;
            }

            float pad = 20f;
            float innerW = win.width - pad * 2f;
            float y = win.y + 72f;

            // 1. Mode selector
            GUI.Label(new Rect(win.x + pad, y, innerW, 22f), "Chế độ ngôn ngữ (đổi trực tiếp trong game):", s_SectionStyle);
            y += 26f;

            float modeBtnW = (innerW - 16f) / 3f;
            if (DrawSelectableButton(new Rect(win.x + pad, y, modeBtnW, 34f), "TIẾNG VIỆT 100", ConfigManager.Mode == LocalizationMode.VI100))
            {
                ModRuntime.ApplyModeChange(LocalizationMode.VI100, false, true);
            }
            if (DrawSelectableButton(new Rect(win.x + pad + modeBtnW + 8f, y, modeBtnW, 34f), "TIẾNG VIỆT 50", ConfigManager.Mode == LocalizationMode.VI50))
            {
                ModRuntime.ApplyModeChange(LocalizationMode.VI50, false, true);
            }
            if (DrawSelectableButton(new Rect(win.x + pad + (modeBtnW + 8f) * 2f, y, modeBtnW, 34f), "ENGLISH (Gốc)", ConfigManager.Mode == LocalizationMode.EN))
            {
                ModRuntime.ApplyModeChange(LocalizationMode.EN, false, true);
            }
            y += 46f;

            // 2. Font selector (auto-lists all folders in PoEVietHoa/fonts/)
            GUI.Label(new Rect(win.x + pad, y, innerW, 22f), "Phông chữ (tự động quét thư mục PoEVietHoa/fonts/):", s_SectionStyle);
            y += 26f;

            IList<FontPackInfo> packs = FontManager.AvailablePacks;
            FontPackInfo activePack = FontManager.GetActivePack();
            float listHeight = 104f;
            Rect viewRect = new Rect(win.x + pad, y, innerW, listHeight);
            DrawBorderedBox(viewRect, s_TexCardBg, s_TexBorderBronze, 1f);

            float rowH = 32f;
            Rect contentRect = new Rect(0f, 0f, innerW - 22f, Math.Max(listHeight - 4f, packs.Count * (rowH + 4f) + 6f));
            s_FontScrollPos = GUI.BeginScrollView(new Rect(viewRect.x + 2f, viewRect.y + 2f, viewRect.width - 4f, viewRect.height - 4f), s_FontScrollPos, contentRect);
            for (int i = 0; i < packs.Count; i++)
            {
                FontPackInfo p = packs[i];
                bool isSel = activePack != null && string.Equals(activePack.Id, p.Id, StringComparison.OrdinalIgnoreCase);
                string tag = p.HasManifest ? "" : " [Tùy chỉnh]";
                if (p.LoadAttempted && !p.HasValidRegular)
                {
                    tag += " [Lỗi font]";
                }
                string label = p.DisplayName + tag;
                if (DrawSelectableButton(new Rect(4f, 4f + i * (rowH + 4f), contentRect.width - 8f, rowH), label, isSel))
                {
                    ModRuntime.ApplyFontChange(p.Id, false, true);
                    activePack = FontManager.GetActivePack();
                }
            }
            GUI.EndScrollView();
            y += listHeight + 12f;

            // 3. Live font scale slider
            string activeId = activePack != null ? activePack.Id : ConfigManager.DefaultFontId;
            float manifestDef = activePack != null ? activePack.RecommendedScale : ConfigManager.DefaultScaleCustom;
            float currentScale = s_PendingScaleValue > 0f ? s_PendingScaleValue : ConfigManager.GetScaleForFont(activeId, manifestDef);

            GUI.Label(new Rect(win.x + pad, y, innerW - 120f, 22f),
                string.Format(CultureInfo.InvariantCulture, "Tỷ lệ cỡ chữ ({0}): {1:0.00}x",
                    activePack != null ? activePack.DisplayName : activeId, currentScale),
                s_SectionStyle);

            if (GUI.Button(new Rect(win.x + pad + innerW - 110f, y - 2f, 110f, 24f), "Mặc định", s_ButtonStyle))
            {
                float defScale = ConfigManager.GetDefaultScaleForFont(activeId, manifestDef);
                s_PendingScaleValue = -1f;
                s_PendingScaleChangeTime = -1f;
                ConfigManager.SetScaleForFont(activeId, defScale);
                FontManager.ApplyActiveFontLive();
                ShowToast(string.Format(CultureInfo.InvariantCulture, "Đặt lại cỡ chữ: {0:0.00}x", defScale));
            }
            y += 28f;

            float sliderVal = GUI.HorizontalSlider(new Rect(win.x + pad, y, innerW, 20f), currentScale, 0.70f, 1.30f);
            float rounded = (float)Math.Round(sliderVal, 2);
            if (Math.Abs(rounded - currentScale) >= 0.01f)
            {
                s_PendingScaleValue = rounded;
                s_PendingScaleChangeTime = Time.unscaledTime;
            }
            y += 28f;

            // 4. Notice toggle
            bool showNotice = GUI.Toggle(new Rect(win.x + pad, y, innerW, 24f), ConfigManager.ShowMenuNotice,
                "  Hiện dòng thông báo VNT93 ở Menu chính", s_BodyStyle);
            if (showNotice != ConfigManager.ShowMenuNotice)
            {
                ConfigManager.ShowMenuNotice = showNotice;
            }
            y += 32f;

            // 5. Shortcut legend & data status
            Rect infoBox = new Rect(win.x + pad, y, innerW, 66f);
            DrawBorderedBox(infoBox, s_TexCardBg, s_TexBorderBronze, 1f);
            GUI.Label(new Rect(infoBox.x + 10f, infoBox.y + 6f, infoBox.width - 20f, 24f),
                string.Format("Phím tắt: {0} (Mở/Đóng bảng) • {1} (Đổi nhanh EN/VI) • {2} (Tải lại) • ESC (Đóng)",
                    ConfigManager.ToggleMenuKeyRaw, ConfigManager.QuickToggleKeyRaw, ConfigManager.ReloadKeyRaw),
                s_MutedStyle);

            string statsLine = TranslationStore.IsLoaded
                ? string.Format("Dữ liệu: {0} bảng • {1} chuỗi • {2} bia mộ • {3} credits [{4}]",
                    TranslationStore.TableCount, TranslationStore.TotalEntryCount,
                    TranslationStore.MemorialCount, TranslationStore.CreditCount, TranslationStore.BuildTag)
                : ("Chưa nạp được poe_viethoa.pvh: " + (TranslationStore.LastError ?? "Không rõ"));
            GUI.Label(new Rect(infoBox.x + 10f, infoBox.y + 34f, infoBox.width - 20f, 24f), statsLine, s_MutedStyle);

            // 6. Action buttons footer
            float btnY = win.y + win.height - 48f;
            float btnW = (innerW - 16f) / 3f;
            if (GUI.Button(new Rect(win.x + pad, btnY, btnW, 34f), "Tải lại bản dịch (F11)", s_ButtonStyle))
            {
                ModRuntime.HotReloadAll();
            }
            if (GUI.Button(new Rect(win.x + pad + btnW + 8f, btnY, btnW, 34f), "Lưu cấu hình", s_SelectedButtonStyle))
            {
                if (s_PendingScaleValue > 0f && activePack != null)
                {
                    ConfigManager.SetScaleForFont(activePack.Id, s_PendingScaleValue);
                    s_PendingScaleValue = -1f;
                    s_PendingScaleChangeTime = -1f;
                    FontManager.ApplyActiveFontLive();
                }
                ConfigManager.FirstRunDone = true;
                ConfigManager.Save();
                ShowToast("Đã lưu cấu hình vào PoEVietHoa/config.ini");
            }
            if (GUI.Button(new Rect(win.x + pad + (btnW + 8f) * 2f, btnY, btnW, 34f), "Đóng (ESC)", s_ButtonStyle))
            {
                s_ShowPanel = false;
            }
        }

        private static bool DrawSelectableButton(Rect rect, string text, bool selected)
        {
            return GUI.Button(rect, text, selected ? s_SelectedButtonStyle : s_ButtonStyle);
        }

        private static void DrawBorderedBox(Rect rect, Texture2D fill, Texture2D border, float borderThickness)
        {
            GUI.DrawTexture(rect, border);
            Rect inner = new Rect(
                rect.x + borderThickness,
                rect.y + borderThickness,
                rect.width - borderThickness * 2f,
                rect.height - borderThickness * 2f
            );
            GUI.DrawTexture(inner, fill);
        }

        private static FontPackInfo FindPackById(string id)
        {
            IList<FontPackInfo> packs = FontManager.AvailablePacks;
            for (int i = 0; i < packs.Count; i++)
            {
                if (string.Equals(packs[i].Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    return packs[i];
                }
            }
            return null;
        }

        private static void EnsureStyles()
        {
            Font desiredFont = FontManager.GetOverlayFont();
            if (desiredFont != null && !FontManager.IsUsableDynamicFont(desiredFont))
            {
                desiredFont = null;
            }
            Font desiredBoldFont = FontManager.GetOverlayBoldFont();
            if (desiredBoldFont != null && !FontManager.IsUsableDynamicFont(desiredBoldFont))
            {
                desiredBoldFont = null;
            }

            if (s_StylesReady && s_LastStyleFont == desiredFont && s_LastStyleBoldFont == desiredBoldFont && s_TexPanelBg != null)
            {
                return;
            }
            s_StylesReady = true;
            s_LastStyleFont = desiredFont;
            s_LastStyleBoldFont = desiredBoldFont;

            if (s_TexBackdrop == null) s_TexBackdrop = MakeSolidTex(new Color(0.04f, 0.03f, 0.02f, 0.72f));
            if (s_TexPanelBg == null) s_TexPanelBg = MakeSolidTex(new Color(0.14f, 0.11f, 0.08f, 0.96f));
            if (s_TexHeaderBg == null) s_TexHeaderBg = MakeSolidTex(new Color(0.20f, 0.15f, 0.10f, 0.98f));
            if (s_TexCardBg == null) s_TexCardBg = MakeSolidTex(new Color(0.10f, 0.08f, 0.06f, 0.92f));
            if (s_TexCardSelectedBg == null) s_TexCardSelectedBg = MakeSolidTex(new Color(0.42f, 0.29f, 0.14f, 0.98f));
            if (s_TexBorderBronze == null) s_TexBorderBronze = MakeSolidTex(new Color(0.62f, 0.46f, 0.24f, 0.95f));
            if (s_TexButtonNormal == null) s_TexButtonNormal = MakeSolidTex(new Color(0.22f, 0.17f, 0.12f, 0.95f));
            if (s_TexButtonHover == null) s_TexButtonHover = MakeSolidTex(new Color(0.32f, 0.24f, 0.15f, 0.98f));
            if (s_TexButtonActive == null) s_TexButtonActive = MakeSolidTex(new Color(0.48f, 0.34f, 0.16f, 1.0f));
            if (s_TexNoticeBg == null) s_TexNoticeBg = MakeSolidTex(new Color(0.11f, 0.08f, 0.06f, 0.82f));

            Color parchmentText = new Color(0.95f, 0.90f, 0.78f, 1f);
            Color goldAccent = new Color(0.95f, 0.78f, 0.42f, 1f);
            Color mutedParchment = new Color(0.80f, 0.74f, 0.62f, 1f);

            // When a dedicated bold dynamic font is available, use FontStyle.Normal to avoid synthetic double-bold.
            Font headerFont = desiredBoldFont != null ? desiredBoldFont : desiredFont;
            FontStyle headerStyle = desiredBoldFont != null ? FontStyle.Normal : FontStyle.Bold;

            s_TitleStyle = new GUIStyle(GUI.skin.label);
            if (headerFont != null) s_TitleStyle.font = headerFont;
            s_TitleStyle.fontSize = 16;
            s_TitleStyle.fontStyle = headerStyle;
            s_TitleStyle.normal.textColor = goldAccent;
            s_TitleStyle.alignment = TextAnchor.MiddleLeft;

            s_SubtitleStyle = new GUIStyle(GUI.skin.label);
            if (desiredFont != null) s_SubtitleStyle.font = desiredFont;
            s_SubtitleStyle.fontSize = 12;
            s_SubtitleStyle.normal.textColor = mutedParchment;
            s_SubtitleStyle.alignment = TextAnchor.MiddleLeft;

            s_SectionStyle = new GUIStyle(GUI.skin.label);
            if (headerFont != null) s_SectionStyle.font = headerFont;
            s_SectionStyle.fontSize = 13;
            s_SectionStyle.fontStyle = headerStyle;
            s_SectionStyle.normal.textColor = parchmentText;

            s_BodyStyle = new GUIStyle(GUI.skin.toggle);
            if (desiredFont != null) s_BodyStyle.font = desiredFont;
            s_BodyStyle.fontSize = 13;
            s_BodyStyle.normal.textColor = parchmentText;
            s_BodyStyle.onNormal.textColor = goldAccent;
            s_BodyStyle.hover.textColor = goldAccent;
            s_BodyStyle.onHover.textColor = goldAccent;

            s_MutedStyle = new GUIStyle(GUI.skin.label);
            if (desiredFont != null) s_MutedStyle.font = desiredFont;
            s_MutedStyle.fontSize = 12;
            s_MutedStyle.wordWrap = true;
            s_MutedStyle.normal.textColor = mutedParchment;

            s_ButtonStyle = new GUIStyle(GUI.skin.button);
            if (desiredFont != null) s_ButtonStyle.font = desiredFont;
            s_ButtonStyle.fontSize = 13;
            s_ButtonStyle.alignment = TextAnchor.MiddleCenter;
            s_ButtonStyle.normal.background = s_TexButtonNormal;
            s_ButtonStyle.normal.textColor = parchmentText;
            s_ButtonStyle.hover.background = s_TexButtonHover;
            s_ButtonStyle.hover.textColor = Color.white;
            s_ButtonStyle.active.background = s_TexButtonActive;
            s_ButtonStyle.active.textColor = Color.white;

            s_SelectedButtonStyle = new GUIStyle(s_ButtonStyle);
            if (headerFont != null) s_SelectedButtonStyle.font = headerFont;
            s_SelectedButtonStyle.fontStyle = headerStyle;
            s_SelectedButtonStyle.normal.background = s_TexCardSelectedBg;
            s_SelectedButtonStyle.normal.textColor = Color.white;
            s_SelectedButtonStyle.hover.background = s_TexButtonActive;
            s_SelectedButtonStyle.hover.textColor = Color.white;

            s_NoticeStyle = new GUIStyle(GUI.skin.label);
            if (desiredFont != null) s_NoticeStyle.font = desiredFont;
            s_NoticeStyle.fontSize = 12;
            s_NoticeStyle.alignment = TextAnchor.MiddleCenter;
            s_NoticeStyle.normal.textColor = parchmentText;
            s_NoticeStyle.hover.textColor = goldAccent;

            s_ToastStyle = new GUIStyle(GUI.skin.label);
            if (headerFont != null) s_ToastStyle.font = headerFont;
            s_ToastStyle.fontSize = 13;
            s_ToastStyle.fontStyle = headerStyle;
            s_ToastStyle.alignment = TextAnchor.MiddleCenter;
            s_ToastStyle.normal.textColor = goldAccent;
        }

        private static Texture2D MakeSolidTex(Color c)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, c);
            tex.Apply();
            tex.hideFlags = HideFlags.HideAndDontSave;
            return tex;
        }
    }
}
