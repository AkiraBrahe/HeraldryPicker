using BattleTech;
using BattleTech.Data;
using BattleTech.UI;
using BattleTech.UI.TMProWrapper;
using HeraldryPicker.Widgets;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HeraldryPicker.Features
{
    internal static class HeraldryPicker
    {
        #region UI Setup

        /// <summary>
        /// Adds a heraldry tab to the crest selector and sets up the UI to toggle between the two panels.
        /// </summary>
        internal static void AddHeraldryTab(HeraldryCreatorPanel panel)
        {
            var crestSelector = panel.crestPicker.gameObject;
            if (crestSelector.transform.parent.Find("uixPrfPanl_companyHeraldrySelector") == null)
            {
                var heraldrySelector = Object.Instantiate(crestSelector.gameObject, crestSelector.transform.parent);
                heraldrySelector.name = "uixPrfPanl_companyHeraldrySelector";
                heraldrySelector.SetActive(false);

                var loadingNotif = heraldrySelector.transform.Find("Representation/loading-Notif")?.gameObject;
                if (loadingNotif != null)
                {
                    var messageText = loadingNotif.transform.Find("loadElementLayout/messageText")?.GetComponent<LocalizableText>();
                    messageText?.text = "LOADING HERALDRIES";
                }

                var pickerWidget = heraldrySelector.AddComponent<HeraldryPickerWidget>();
                pickerWidget.listParent = heraldrySelector.transform.Find("Representation/content-layout/crestsScrollview-list/Viewport/Content-crestItems") as RectTransform;
                pickerWidget.loadingNotification = loadingNotif;

                SetupTabs(crestSelector, heraldrySelector, pickerWidget, panel);
            }
        }

        /// <summary>
        /// Sets up the heraldry tab and crest tab buttons to toggle between the two panels.
        /// </summary>
        private static void SetupTabs(GameObject crestSelector, GameObject heraldrySelector, HeraldryPickerWidget pickerWidget, HeraldryCreatorPanel panelInstance)
        {
            var crestText = crestSelector.transform.Find("Representation/title-layout/crests_text")?.GetComponent<LocalizableText>();
            var heraldryText = heraldrySelector.transform.Find("Representation/title-layout/crests_text")?.GetComponent<LocalizableText>();

            if (crestText != null && heraldryText != null)
            {
                crestText.text = "Crests\n<size=50%>Heraldries</size>";
                heraldryText.text = "Heraldries\n<size=50%>Crests</size>";

                var crestTabButton = crestText.GetComponent<Button>() ?? crestText.gameObject.AddComponent<Button>();
                crestTabButton.onClick.RemoveAllListeners();
                crestTabButton.onClick.AddListener(() =>
                {
                    crestSelector.SetActive(false);
                    heraldrySelector.SetActive(true);

                    var spinner = heraldrySelector.GetComponentInChildren<UISpinner>(true);
                    if (spinner != null)
                    {
                        spinner.enabled = false;
                        spinner.enabled = true;
                    }

                    if (pickerWidget.listParent.childCount == 0)
                    {
                        pickerWidget.SetData(panelInstance.dataManager, panelInstance.activeDef?.Description?.Id ?? string.Empty, null);
                    }
                });

                var heraldryTabButton = heraldryText.GetComponent<Button>() ?? heraldryText.gameObject.AddComponent<Button>();
                heraldryTabButton.onClick.RemoveAllListeners();
                heraldryTabButton.onClick.AddListener(() =>
                {
                    crestSelector.SetActive(true);
                    heraldrySelector.SetActive(false);
                });
            }
        }

        /// <summary>
        /// Sets up the faction filter dropdown in the heraldry selector.
        /// </summary>
        internal static void SetupFactionFilter(HeraldryCreatorPanel panel)
        {
            var heraldrySelector = panel.transform.Find("Representation/uixPrfPanl_companyHeraldrySelector").gameObject;
            if (heraldrySelector == null) return;

            var heraldryPicker = heraldrySelector.GetComponent<HeraldryPickerWidget>();
            if (heraldryPicker == null) return;

            var squareGo = heraldrySelector.transform.Find("Representation/title-layout/square")?.gameObject;
            var dropdownGo = heraldrySelector.transform.Find("Representation/content-layout/filterDropdown-unused")?.gameObject;
            var fieldGo = dropdownGo?.transform.Find("uixPrfField_dropdown")?.gameObject;
            var dropdown = dropdownGo?.GetComponentInChildren<HBS_Dropdown>(true);
            if (squareGo == null || dropdownGo == null || fieldGo == null || dropdown == null) return;

            var squareButton = squareGo.GetComponent<Button>() ?? squareGo.AddComponent<Button>();
            squareButton.onClick.RemoveAllListeners();
            squareButton.onClick.AddListener(() => dropdownGo.SetActive(!dropdownGo.activeSelf));

            dropdownGo.SetActive(true);
            fieldGo.SetActive(true);

            heraldryPicker.filterDropdown = dropdown;
            heraldryPicker.counterText = AddCounter(dropdownGo.transform, heraldrySelector.transform);
        }

        /// <summary>
        /// Adds a counter text to the faction filter dropdown to display the number of heraldries available.
        /// </summary>
        private static LocalizableText AddCounter(Transform parent, Transform searchRoot)
        {
            if (parent != null)
            {
                var counterGo = new GameObject("heraldryCounter");
                counterGo.transform.SetParent(parent, false);
                var counterText = counterGo.AddComponent<LocalizableText>();

                var originalText = searchRoot.Find("Representation/title-layout/crests_text")?.GetComponent<LocalizableText>();
                if (originalText != null)
                {
                    counterText.font = originalText.font;
                    counterText.fontSize = 20;
                    counterText.alignment = TextAlignmentOptions.MidlineRight;
                }

                var rectTransform = counterGo.GetComponent<RectTransform>();
                rectTransform.anchorMin = new Vector2(1, 0.5f);
                rectTransform.anchorMax = new Vector2(1, 0.5f);
                rectTransform.pivot = new Vector2(1, 0.5f);
                rectTransform.anchoredPosition = new Vector2(-20, 0);
                return counterText;
            }

            return null;
        }

        #endregion

        #region State Management

        /// <summary>
        /// Starts a coroutine from the creator panel to set up the heraldry picker even when not visible.
        /// </summary>
        internal static void SetData(HeraldryCrestPickerWidget widget, DataManager dataManager, string selectedCrestId, UnityAction crestSelectedCallback)
        {
            widget.dataManager = dataManager;
            widget.crestSelectedCB = crestSelectedCallback;
            widget.initialSelectedCrestID = selectedCrestId;

            var panel = widget.GetComponentInParent<HeraldryCreatorPanel>();
            if (panel != null)
            {
                panel.StartCoroutine(widget.InitCrests());
            }
            else
            {
                widget.StartCoroutine(widget.InitCrests());
            }
        }

        /// <summary>
        /// Resets the heraldry picker to its initial state.
        /// </summary>
        internal static void ResetSelection(HeraldryCreatorPanel panel)
        {
            var heraldryPickerWidget = panel.GetComponentInChildren<HeraldryPickerWidget>(true);
            heraldryPickerWidget?.ResetSelection();
        }

        #endregion

        #region Data Persistence Fixes

        /// <summary>
        /// Prevents overwriting a custom crest selection when refreshing the heraldry.
        /// </summary>
        internal static IEnumerable<CodeInstruction> PreventCustomCrestOverwrite(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            return new CodeMatcher(instructions, il)
                .Advance(6).CreateLabel(out var skipLabel)
                .Start().InsertAndAdvance(
                    new CodeInstruction(OpCodes.Ldarg_0),
                    new CodeInstruction(OpCodes.Ldfld, typeof(HeraldryCreatorPanel).GetField("crestPicker", BindingFlags.Instance | BindingFlags.NonPublic)),
                    new CodeInstruction(OpCodes.Ldfld, typeof(HeraldryCrestPickerWidget).GetField("selectedCrest", BindingFlags.Instance | BindingFlags.NonPublic)),
                    new CodeInstruction(OpCodes.Brfalse, skipLabel))
                .InstructionEnumeration();
        }

        /// <summary>
        /// Ensures the correct crest ID is saved when applying a crest from a heraldry.
        /// </summary>
        internal static IEnumerable<CodeInstruction> SaveCustomCrest(IEnumerable<CodeInstruction> instructions, ILGenerator il)
        {
            return new CodeMatcher(instructions, il)
                .MatchForward(false,
                    new CodeMatch(i => i.opcode == OpCodes.Ldfld && i.operand is FieldInfo fi && fi.Name == "crestPicker"),
                    new CodeMatch(i => i.opcode == OpCodes.Callvirt && i.operand is MethodInfo mi && mi.Name == "get_selectedCrestId"))
                .SetOperandAndAdvance(typeof(HeraldryCreatorPanel).GetField("activeDef", BindingFlags.Instance | BindingFlags.NonPublic))
                .SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldfld, typeof(HeraldryDef).GetField("textureLogoID", BindingFlags.Instance | BindingFlags.Public)))
                .InstructionEnumeration();
        }

        #endregion
    }
}