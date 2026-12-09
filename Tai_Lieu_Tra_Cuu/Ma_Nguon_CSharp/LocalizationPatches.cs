using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;
using HarmonyLib;
using UnityEngine;

namespace PoEVietHoa
{
    internal sealed class OriginalMemorialPair
    {
        public string Name;
        public string Description;
    }

    internal sealed class TrackedMemorialContainer
    {
        public MemorialContainer Container;
        public List<OriginalMemorialPair> Originals;
    }

    internal sealed class TrackedCreditLabel
    {
        public UILabel Label;
        public int Index;
        public string OriginalText;
    }

    public static class LocalizationPatches
    {
        private static readonly FieldInfo s_StmInitializedField =
            AccessTools.Field(typeof(StringTableManager), "Initialized");
        private static readonly FieldInfo s_StmOnLanguageChangedField =
            AccessTools.Field(typeof(StringTableManager), "OnLanguageChanged");
        private static readonly MethodInfo s_GlossaryBuildEntriesMethod =
            AccessTools.Method(typeof(Glossary), "BuildEntries", Type.EmptyTypes);
        private static readonly FieldInfo s_CreditsObjectsField =
            AccessTools.Field(typeof(Credits), "m_CreditObjects");

        private static readonly Dictionary<int, TrackedMemorialContainer> s_TrackedMemorials =
            new Dictionary<int, TrackedMemorialContainer>();
        private static readonly List<TrackedCreditLabel> s_TrackedCredits =
            new List<TrackedCreditLabel>();

        private static bool s_InAudioFallback;

        /// <summary>
        /// Intercepts StringTableManager.GetText(string, int, Gender) in RAM while keeping
        /// StringTableManager.CurrentLanguage untouched on English (EnumLanguage == 0).
        /// NEVER modifies StringTableManager.FemaleVersionExists.
        /// </summary>
        [HarmonyPatch(typeof(StringTableManager), "GetText", new Type[] { typeof(string), typeof(int), typeof(Gender) })]
        private static class Patch_StringTableManager_GetText
        {
            private static bool Prefix(string stringTableFilename, int stringID, Gender gender, ref string __result)
            {
                if (ConfigManager.Mode == LocalizationMode.EN || !TranslationStore.IsLoaded)
                {
                    return true;
                }
                if (string.IsNullOrEmpty(stringTableFilename))
                {
                    return true;
                }
                if (s_StmInitializedField != null)
                {
                    object initObj = s_StmInitializedField.GetValue(null);
                    if (initObj is bool && !(bool)initObj)
                    {
                        return true;
                    }
                }

                string translated;
                if (TranslationStore.TryGetText(stringTableFilename, stringID, gender == Gender.Female, ConfigManager.Mode, out translated))
                {
                    if (StringTableManager.StringDebug)
                    {
                        translated = translated + " <" + Path.GetFileNameWithoutExtension(stringTableFilename) + ": " + stringID + ">";
                    }
                    __result = translated;
                    return false;
                }

                return true;
            }
        }

        /// <summary>
        /// Safety fallback on GameResources.GetDialogueAudio(string, int, bool useFemaleVersion):
        /// if a female-specific VO clip is not found (returns null), retry with useFemaleVersion = false
        /// so English voice-over is NEVER silenced.
        /// </summary>
        [HarmonyPatch(typeof(GameResources), "GetDialogueAudio", new Type[] { typeof(string), typeof(int), typeof(bool) })]
        private static class Patch_GameResources_GetDialogueAudio
        {
            private static void Postfix(string dialogName, int node, bool useFemaleVersion, ref VOAsset __result)
            {
                if (!useFemaleVersion || __result != null || s_InAudioFallback)
                {
                    return;
                }
                if (string.IsNullOrEmpty(dialogName))
                {
                    return;
                }

                s_InAudioFallback = true;
                try
                {
                    __result = GameResources.GetDialogueAudio(dialogName, node, false);
                }
                catch (Exception ex)
                {
                    ModLogger.Warn("GetDialogueAudio fallback warning: " + ex.Message);
                }
                finally
                {
                    s_InAudioFallback = false;
                }
            }
        }

        /// <summary>
        /// Translates all 630 BackerMemorials tombstones in RAM after MemorialContainer.PopulateMemorials() runs,
        /// preserving English originals so live Mode switching (VI100 / VI50 / EN) works seamlessly.
        /// </summary>
        [HarmonyPatch(typeof(MemorialContainer), "PopulateMemorials", new Type[0])]
        private static class Patch_MemorialContainer_PopulateMemorials
        {
            private static void Postfix(MemorialContainer __instance)
            {
                if (__instance == null || __instance.m_Memorials == null || __instance.m_Memorials.Count == 0)
                {
                    return;
                }

                try
                {
                    int key = __instance.GetInstanceID();
                    TrackedMemorialContainer tracked;
                    if (!s_TrackedMemorials.TryGetValue(key, out tracked) || tracked == null ||
                        tracked.Originals.Count != __instance.m_Memorials.Count)
                    {
                        tracked = new TrackedMemorialContainer();
                        tracked.Container = __instance;
                        tracked.Originals = new List<OriginalMemorialPair>(__instance.m_Memorials.Count);
                        for (int i = 0; i < __instance.m_Memorials.Count; i++)
                        {
                            MemorialContainer.Memorial m = __instance.m_Memorials[i];
                            OriginalMemorialPair pair = new OriginalMemorialPair();
                            pair.Name = m != null ? m.Name : string.Empty;
                            pair.Description = m != null ? m.Description : string.Empty;
                            tracked.Originals.Add(pair);
                        }
                        s_TrackedMemorials[key] = tracked;
                    }

                    ApplyMemorialTranslations(tracked);
                }
                catch (Exception ex)
                {
                    ModLogger.Error("MemorialContainer.PopulateMemorials Postfix failed: " + ex);
                }
            }
        }

        /// <summary>
        /// Translates all 374 <localized_text> role headers in RAM after Credits.LoadCredits() builds m_CreditObjects.
        /// </summary>
        [HarmonyPatch(typeof(Credits), "LoadCredits", new Type[0])]
        private static class Patch_Credits_LoadCredits
        {
            private static void Postfix(Credits __instance)
            {
                if (__instance == null || s_CreditsObjectsField == null)
                {
                    return;
                }

                try
                {
                    List<GameObject> creditObjects = s_CreditsObjectsField.GetValue(__instance) as List<GameObject>;
                    if (creditObjects == null || creditObjects.Count == 0)
                    {
                        return;
                    }

                    UnityEngine.Object creditsAsset = Resources.Load("Data/UI/credits");
                    if (creditsAsset == null)
                    {
                        return;
                    }

                    XmlDocument doc = new XmlDocument();
                    doc.LoadXml(creditsAsset.ToString());
                    if (doc.DocumentElement == null)
                    {
                        return;
                    }

                    List<string> expectedLocalizedTexts = new List<string>(400);
                    XmlNodeList children = doc.DocumentElement.ChildNodes;
                    for (int i = 0; i < children.Count; i++)
                    {
                        XmlNode node = children[i];
                        if (node != null && string.Equals(node.Name, "localized_text", StringComparison.Ordinal))
                        {
                            string text = string.Empty;
                            for (int c = 0; c < node.ChildNodes.Count; c++)
                            {
                                text = node.ChildNodes[c].InnerText;
                            }
                            expectedLocalizedTexts.Add(text);
                        }
                    }

                    s_TrackedCredits.Clear();
                    int locIdx = 0;
                    for (int i = 0; i < creditObjects.Count && locIdx < expectedLocalizedTexts.Count; i++)
                    {
                        GameObject go = creditObjects[i];
                        if (go == null)
                        {
                            continue;
                        }
                        UILabel lbl = go.GetComponent<UILabel>();
                        if (lbl == null)
                        {
                            continue;
                        }
                        if (string.Equals(lbl.text, expectedLocalizedTexts[locIdx], StringComparison.Ordinal))
                        {
                            TrackedCreditLabel binding = new TrackedCreditLabel();
                            binding.Label = lbl;
                            binding.Index = locIdx;
                            binding.OriginalText = expectedLocalizedTexts[locIdx];
                            s_TrackedCredits.Add(binding);
                            locIdx++;
                        }
                    }

                    ApplyCreditTranslations();
                    ModLogger.Info("Credits.LoadCredits bound " + s_TrackedCredits.Count + "/" + expectedLocalizedTexts.Count + " localized_text headers.");
                }
                catch (Exception ex)
                {
                    ModLogger.Error("Credits.LoadCredits Postfix failed: " + ex);
                }
            }
        }

        private static void ApplyMemorialTranslations(TrackedMemorialContainer tracked)
        {
            if (tracked == null || tracked.Container == null || tracked.Container.m_Memorials == null)
            {
                return;
            }

            LocalizationMode mode = ConfigManager.Mode;
            int count = Math.Min(tracked.Container.m_Memorials.Count, tracked.Originals.Count);
            for (int i = 0; i < count; i++)
            {
                MemorialContainer.Memorial mem = tracked.Container.m_Memorials[i];
                OriginalMemorialPair orig = tracked.Originals[i];
                if (mem == null || orig == null)
                {
                    continue;
                }

                if (mode == LocalizationMode.EN)
                {
                    mem.Name = orig.Name;
                    mem.Description = orig.Description;
                }
                else
                {
                    int globalIdx = tracked.Container.StartingIndex + i;
                    string trName;
                    string trDesc;
                    if (TranslationStore.TryGetMemorial(globalIdx, mode, out trName, out trDesc))
                    {
                        mem.Name = !string.IsNullOrEmpty(trName) ? trName : orig.Name;
                        mem.Description = !string.IsNullOrEmpty(trDesc) ? trDesc : orig.Description;
                    }
                    else
                    {
                        mem.Name = orig.Name;
                        mem.Description = orig.Description;
                    }
                }
            }
        }

        private static void ApplyCreditTranslations()
        {
            LocalizationMode mode = ConfigManager.Mode;
            for (int i = s_TrackedCredits.Count - 1; i >= 0; i--)
            {
                TrackedCreditLabel item = s_TrackedCredits[i];
                if (item == null || item.Label == null)
                {
                    s_TrackedCredits.RemoveAt(i);
                    continue;
                }

                if (mode == LocalizationMode.EN)
                {
                    item.Label.text = item.OriginalText;
                }
                else
                {
                    string translated;
                    if (TranslationStore.TryGetCredit(item.Index, mode, out translated))
                    {
                        item.Label.text = translated;
                    }
                    else
                    {
                        item.Label.text = item.OriginalText;
                    }
                }
            }
        }

        public static void RefreshLiveLocalization()
        {
            try
            {
                bool glossaryRefreshed = false;

                if (s_StmOnLanguageChangedField != null)
                {
                    Delegate del = s_StmOnLanguageChangedField.GetValue(null) as Delegate;
                    if (del != null)
                    {
                        Delegate[] list = del.GetInvocationList();
                        for (int i = 0; i < list.Length; i++)
                        {
                            try
                            {
                                list[i].DynamicInvoke(new object[] { StringTableManager.CurrentLanguage });
                                if (list[i].Target is Glossary)
                                {
                                    glossaryRefreshed = true;
                                }
                            }
                            catch (Exception ex)
                            {
                                ModLogger.Warn("OnLanguageChanged listener warning: " + ex.Message);
                            }
                        }
                    }
                }

                if (!glossaryRefreshed && Glossary.Instance != null && s_GlossaryBuildEntriesMethod != null)
                {
                    try
                    {
                        s_GlossaryBuildEntriesMethod.Invoke(Glossary.Instance, null);
                    }
                    catch (Exception ex)
                    {
                        ModLogger.Warn("Glossary.BuildEntries invoke warning: " + ex.Message);
                    }
                }

                // Refresh tracked MemorialContainers
                List<int> deadKeys = null;
                foreach (KeyValuePair<int, TrackedMemorialContainer> kvp in s_TrackedMemorials)
                {
                    if (kvp.Value == null || kvp.Value.Container == null)
                    {
                        if (deadKeys == null) deadKeys = new List<int>();
                        deadKeys.Add(kvp.Key);
                    }
                    else
                    {
                        ApplyMemorialTranslations(kvp.Value);
                    }
                }
                if (deadKeys != null)
                {
                    for (int i = 0; i < deadKeys.Count; i++)
                    {
                        s_TrackedMemorials.Remove(deadKeys[i]);
                    }
                }

                // Refresh tracked Credits
                ApplyCreditTranslations();

                // Re-apply capitular drop-cap rules on active labels
                FontManager.RefreshAllCapitularLabels();
            }
            catch (Exception ex)
            {
                ModLogger.Error("RefreshLiveLocalization failed: " + ex);
            }
        }
    }
}
