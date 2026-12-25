# Pillars of Eternity v3.10.0 — PoEVietHoa RAM Mod (Source Code)

- **Author:** AI & VNT93 (100% Free Localization)
- **License:** MIT License
- **Target Engine:** Unity `2019.4.41f1` x64 (`MonoBleedingEdge`), *Pillars of Eternity* `v3.10.0` (Base + The White March I & II + Turn-Based Mode)
- **Loader:** UnityDoorstop v4.x (`winhttp.dll` + `doorstop_config.ini`) + Lib.Harmony `2.3.3.0` (`0Harmony.dll`)
- **Zero Vanilla Modifications & 100% Offline:** Never modifies any vanilla game file, contains zero `.exe` files, and makes zero network requests.

## Source Files

1. `DoorstopEntrypoint.cs` — `Doorstop.Entrypoint.Start()`, `AppDomain.AssemblyResolve` for `PoEVietHoa/0Harmony.dll`, `Assembly-CSharp` load bootstrap, `PoEVietHoaController` (`DontDestroyOnLoad`), and `PoEVietHoa/poe_viethoa.log` logger.
2. `ConfigManager.cs` — UTF-8 `PoEVietHoa/config.ini` persistence (`Mode`, `Font`, per-font scale multipliers, `ShowMenuNotice`, `FirstRunDone`, keybinds).
3. `TranslationStore.cs` — `PVH1` GZip + CRC32 binary loader into O(1) dictionaries for both `VI100` & `VI50`, supporting `DefaultText` + `FemaleText`, `BackerMemorials` (630 entries), `Credits` (374 headers), and live `F11` hot-reload.
4. `LocalizationPatches.cs` — Harmony patches for `StringTableManager.GetText(string, int, Gender)`, `GameResources.GetDialogueAudio(string, int, bool)` (female VO fallback), `MemorialContainer.PopulateMemorials()`, `Credits.LoadCredits()`, and live `OnLanguageChanged` + `Glossary.BuildEntries()` refresh.
5. `UnityFontBundleBuilder.cs` — Pure-C# Unity `2019.4.41f1` `UnityFS v7 + SerializedFile v21` in-memory `AssetBundle` builder (with exact `2019.4.41f1` TypeTrees for `ClassID 142/128/21/28`, `m_ConvertCase=-2`, `GUI/Text Shader`, and SFNT `head`/`hhea` metrics) so custom user-dropped `.ttf`/`.otf` folders load via `AssetBundle.LoadFromMemory()` as true dynamic Unity FreeType fonts.
6. `FontPatches.cs` — Native `AssetBundle.LoadFromFile()` loader for `fonts.bundle` (with permanent `DontUnloadUnusedAsset` + `DontDestroyOnLoad` pinning and duplicate-CAB hot-reload protection), runtime `UnityFontBundleBuilder` fallback for custom folders, strict runtime dynamic font + GPU atlas validation (`IsUsableDynamicFont` + `RequestCharactersInTexture` probe), `Font.textureRebuilt` NGUI material atlas synchronization, `UIDynamicFontManager.Get` + standalone `UIFont` sweep, `FontStyle.Normal` guard against double-bold/italic, conditional `DoLnumReplacement`/`DoLigatureReplacement` bypass, and 3-mode `UICapitularLabel` drop-cap handler.
7. `OverlayUI.cs` — Parchment/bronze IMGUI First-Launch Picker, `Ctrl + F10` control panel, `F9` quick EN/VI toggle, `F11` hot reload, and toggleable VNT93 Main Menu notice using one-shot cached verified Vietnamese dynamic fonts (with vanilla `EBGaramond-Regular` / OS font / `GUI.skin.font` fallback).

## Build Instructions (Windows .NET Framework 4.x `csc.exe`)

Run the automated build script:
```powershell
python "_Du_Lieu_Lam_Viec\scripts\build_mod.py"
```

Or invoke `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` directly using `/nostdlib+ /optimize+ /warnaserror+ /langversion:5` referencing `PillarsOfEternity_Data\Managed\*.dll` and `PoEVietHoa\0Harmony.dll`.

## Verification

Verify every `[HarmonyPatch]` target type, method name, and parameter signature against `Assembly-CSharp.dll`:
```powershell
python "_Du_Lieu_Lam_Viec\scripts\verify_harmony_targets.py"
```
