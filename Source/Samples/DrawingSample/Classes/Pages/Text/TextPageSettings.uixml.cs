using Alternet.Drawing;
using Alternet.UI;

using System;

namespace DrawingSample
{
    partial class TextPageSettings : Panel
    {
        private readonly Label horzAlignLabel = new("Horz Align:");
        private readonly Label vertAlignLabel = new("Vert Align:");
        private readonly Label trimmingLabel = new("Trimming:");
        private readonly Label wrappingLabel = new("Wrapping:");
        private readonly EnumPicker horizontalAlignmentComboBox = new();
        private readonly EnumPicker verticalAlignmentComboBox = new();
        private readonly EnumPicker wrappingComboBox = new();
        private readonly EnumPicker trimmingComboBox = new();

        public TextPageSettings()
        {
            DoInsideLayout(() =>
            {
                InitializeComponent();

                var labels = Group(horzAlignLabel, vertAlignLabel, trimmingLabel, wrappingLabel);
                var comboBoxes = Group(
                    horizontalAlignmentComboBox,
                    verticalAlignmentComboBox,
                    trimmingComboBox,
                    wrappingComboBox);

                Group(trimmingComboBox).Enabled(false);

                labels.Margin(new(0, 5, 10, 5)).VerticalAlignment(VerticalAlignment.Center);
                comboBoxes.Margin(new(0, 5, 0, 5));

                var gridControls = ControlSet.GridFromColumns(labels, comboBoxes);

                propertyGrid.Visible = DebugUtils.IsDebugDefined;

                propGrid.Setup(gridControls);
            });
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
        }

        public void Initialize(TextPage page)
        {
            DataContext = page;

            AddProperty(
                page.textFormat,
                nameof(TextFormat.PaddingTop));

            AddProperty(
                page.textFormat,
                nameof(TextFormat.PaddingBottom));

            AddProperty(
                page.textFormat,
                nameof(TextFormat.PaddingLeft));

            AddProperty(
                page.textFormat,
                nameof(TextFormat.PaddingRight));

            AddProperty(
                page.textFormat,
                nameof(TextFormat.Distance));

            var colorArgs = new CustomEventArgs();
            colorArgs.CustomFlags["HasTransparentColor"] = true;
            colorArgs.CustomFlags["HasNullColor"] = true;

            AddProperty(
                page.textFormat,
                nameof(TextFormat.TextBackColor),
                null,
                colorArgs);

            PanelSettingsItem AddProperty(object obj, string name, string? label = null, CustomEventArgs? e = null)
            {
                return propertyGrid.AddInput(label ?? name, obj, name, e);
            }

            toggleTextButton.Click += (s, e) =>
            {
                page.ShortText = !page.ShortText;
            };

            wrappingComboBox.EnumType = typeof(TextWrapping);
            trimmingComboBox.EnumType = typeof(TextTrimming);
            verticalAlignmentComboBox.EnumType = typeof(TextVerticalAlignment);
            horizontalAlignmentComboBox.EnumType = typeof(TextHorizontalAlignment);

            horizontalAlignmentComboBox.Value = page.HorizontalAlignment;
            horizontalAlignmentComboBox.ValueChanged += (s, e) =>
            {
                page.HorizontalAlignment =
                    horizontalAlignmentComboBox.ValueAs<TextHorizontalAlignment>();
            };

            verticalAlignmentComboBox.Value = page.VerticalAlignment;
            verticalAlignmentComboBox.ValueChanged += (s, e) =>
            {
                page.VerticalAlignment
                    = verticalAlignmentComboBox.ValueAs<TextVerticalAlignment>();
            };

            wrappingComboBox.Value = page.Wrapping;
            wrappingComboBox.ExcludeValues = new[] { TextWrapping.Character };
            wrappingComboBox.ValueChanged += (s, e) =>
            {
                page.Wrapping = wrappingComboBox.ValueAs<TextWrapping>();
            };

            trimmingComboBox.Value = page.Trimming;
            trimmingComboBox.ValueChanged += (s, e) =>
            {
                page.Trimming = trimmingComboBox.ValueAs<TextTrimming>();
            };

            fontSizeSlider.Value = (int)page.FontSize;
            fontSizeSlider.ValueChanged += (s, e) =>
            {
                page.FontSize = fontSizeSlider.Value;
            };

            boldCheckBox.IsChecked = page.Bold;
            boldCheckBox.CheckedChanged += (s, e) =>
            {
                page.Bold = boldCheckBox.IsChecked;
            };

            italicCheckBox.IsChecked = page.Italic;
            italicCheckBox.CheckedChanged += (s, e) =>
            {
                page.Italic = italicCheckBox.IsChecked;
            };

            underlinedCheckBox.IsChecked = page.Underlined;
            underlinedCheckBox.CheckedChanged += (s, e) =>
            {
                page.Underlined = underlinedCheckBox.IsChecked;
            };

            strikethroughCheckBox.IsChecked = page.Strikethrough;
            strikethroughCheckBox.CheckedChanged += (s, e) =>
            {
                page.Strikethrough = strikethroughCheckBox.IsChecked;
            };

            textWidthLimitEnabledCheckBox.IsChecked = page.TextWidthLimitEnabled;
            textWidthLimitEnabledCheckBox.CheckedChanged += (s, e) =>
            {
                page.TextWidthLimitEnabled = textWidthLimitEnabledCheckBox.IsChecked;
            };

            textHeightSetCheckBox.IsChecked = page.TextHeightSet;
            textHeightSetCheckBox.CheckedChanged += (s, e) =>
            {
                page.TextHeightSet = textHeightSetCheckBox.IsChecked;
            };

            textWidthLimitSlider.Minimum = page.MinTextWidthLimit;
            textWidthLimitSlider.Maximum = page.MaxTextWidthLimit;
            textWidthLimitSlider.Value = page.TextWidthLimit;
            textWidthLimitSlider.ValueChanged += (s, e) =>
            {
                page.TextWidthLimit = textWidthLimitSlider.Value;
            };

            textHeightValueSlider.Minimum = page.MinTextHeightValue;
            textHeightValueSlider.Maximum = page.MaxTextHeightValue;
            textHeightValueSlider.Value = page.TextHeightValue;
            textHeightValueSlider.ValueChanged += (s, e) =>
            {
                page.TextHeightValue = textHeightValueSlider.Value;
            };

            customFontFamilyComboBox.Value = page.CustomFontFamilyName;
            customFontFamilyComboBox.ValueChanged += (s, e) =>
            {
                page.CustomFontFamilyName = customFontFamilyComboBox.ValueAs<string>()
                    ?? Control.DefaultFont.Name;
            };

            GetChildrenRecursive().Action<XSlider>((c) => c.ClearTicks());
        }
    }
}