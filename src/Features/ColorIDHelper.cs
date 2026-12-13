using BattleTech.Rendering.MechCustomization;
using BattleTech.UI;
using BattleTech.UI.TMProWrapper;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace HeraldryPicker.Features
{
    internal static class ColorIDHelper
    {
        #region UI Setup

        /// <summary>
        /// Shows the selected color name in the header of the color selectors.
        /// </summary>
        internal static void SetColorHeaderName(HorizontalScrollSelectorColor selector, int index, ColorSwatch option)
        {
            if (index != 3) return;

            var mainColorHeader = selector.transform.Find("mainColorHeader");
            if (mainColorHeader != null)
            {
                var headerText = mainColorHeader.Find("text").GetComponent<LocalizableText>();
                headerText?.text = $"{headerText.text.Split(':')[0]}: {option.name}";
            }
        }

        /// <summary>
        /// Shows the color name on each swatch of the color selectors.
        /// </summary>
        internal static void SetColorSwatchName(HorizontalScrollSelectorColor selector, int index, ColorSwatch option)
        {
            var colorSwatch = selector.colorTrackers[index].gameObject;
            var textComponent = colorSwatch?.GetComponentInChildren<Text>();

            if (textComponent == null)
            {
                GameObject textWidget = new("ColorID");
                textWidget.transform.SetParent(colorSwatch.transform, false);

                textComponent = textWidget.AddComponent<Text>();
                textComponent.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                textComponent.fontStyle = FontStyle.Bold;
                textComponent.fontSize = 10;
                textComponent.alignment = TextAnchor.MiddleCenter;
                textComponent.verticalOverflow = VerticalWrapMode.Overflow;

                var outline = textComponent.gameObject.AddComponent<Outline>();
                outline.effectColor = Color.black;
                outline.effectDistance = new Vector2(1f, -1f);

                var rectTransform = textComponent.GetComponent<RectTransform>();
                var parentRect = colorSwatch.transform.parent.GetComponent<RectTransform>();
                rectTransform.anchorMin = Vector2.zero; rectTransform.anchorMax = Vector2.one;
                rectTransform.offsetMin = Vector2.zero; rectTransform.offsetMax = Vector2.zero;
                rectTransform.sizeDelta = parentRect.sizeDelta - new Vector2(5f, 5f);
            }

            string displayText;
            if (option.name.StartsWith("Bright"))
            {
                string[] parts = option.name.Split('_');
                string colorName = parts[0].Replace("Bright", "").Substring(0, 2);
                displayText = colorName + parts[1];
            }
            else
            {
                displayText = option.name.Substring(option.name.IndexOf('_') + 1);
            }

            textComponent.text = displayText;
        }

        #endregion

        #region Color Picker Widget Fix

        private static readonly Dictionary<HeraldryColorPickerWidget, Coroutine> runningCoroutines = [];

        /// <summary>
        /// Sets the data for the color picker widget and starts a coroutine to reset the color options after a delay.
        /// </summary>
        /// <remarks>
        /// Same logic as the original SetData(), but tracks running coroutines to ensure that only one is active at a time so that the color options are reset correctly.
        /// </remarks>
        internal static void SetData(HeraldryColorPickerWidget widget, string selectedPrimaryColorId, string selectedSecondaryColorId, string selectedAccentColorId, UnityAction onColorChanged)
        {
            if (runningCoroutines.TryGetValue(widget, out var coroutine) && coroutine != null)
            {
                widget.StopCoroutine(coroutine);
                runningCoroutines.Remove(widget);
            }

            widget.selectedPrimaryColorId = selectedPrimaryColorId;
            widget.selectedSecondaryColorId = selectedSecondaryColorId;
            widget.selectedAccentColorId = selectedAccentColorId;
            widget.OnColorChangedCB = onColorChanged;

            var newCoroutine = widget.StartCoroutine(ResetColorOptions(widget, widget.LoadColorOptions));
            runningCoroutines[widget] = newCoroutine;
        }

        /// <summary>
        /// Resets the color options of the color picker widget after a delay.
        /// </summary>
        /// <remarks>
        /// Same logic as the original ResetColorOptions(), but static so it can be called from outside the class.
        /// </remarks>
        private static IEnumerator ResetColorOptions(HeraldryColorPickerWidget widget, UnityAction onComplete = null)
        {
            var primary = widget.primaryColorPicker;
            var secondary = widget.secondaryColorPicker;
            var accent = widget.accentColorPicker;

            primary.onValueChanged = (UnityAction)System.Delegate.Remove(primary.onValueChanged, new UnityAction(widget.RefreshSelectedColors));
            secondary.onValueChanged = (UnityAction)System.Delegate.Remove(secondary.onValueChanged, new UnityAction(widget.RefreshSelectedColors));
            accent.onValueChanged = (UnityAction)System.Delegate.Remove(accent.onValueChanged, new UnityAction(widget.RefreshSelectedColors));
            primary.ClearOptions();
            secondary.ClearOptions();
            accent.ClearOptions();
            widget.selectedPrimaryColor = HeraldryColorPickerWidget.primarySwatches[0];
            widget.selectedSecondaryColor = HeraldryColorPickerWidget.secondarySwatches[0];
            widget.selectedAccentColor = HeraldryColorPickerWidget.accentSwatches[0];
            yield return new WaitForSeconds(0.5f);
            onComplete?.Invoke();

            runningCoroutines.Remove(widget);
        }

        #endregion
    }
}
