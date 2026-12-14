using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

using Alternet.Drawing;

namespace Alternet.UI
{
    public partial class PanelSettings
    {
        /// <summary>
        /// Creates or updates a checkbox control for the specified item.
        /// </summary>
        /// <param name="sender">The <see cref="PanelSettings"/> instance that is sending the request.</param>
        /// <param name="item">Item to convert.</param>
        /// <param name="control">The existing control which properties should
        /// be updated using item's properties. Can be null, in this case new control
        /// need to be created.</param>
        /// <returns>The control used to represent <see cref="PanelSettingsItem"/>.</returns>
        public static object? CreateOrUpdateCheckBox(
            PanelSettings sender,
            PanelSettingsItem item,
            object? control)
        {
            var args = item.CreateArg;
            var isRadioButton = args is not null && args.CustomFlags["IsRadioButton"];

            XCheckBox checkBox;

            if (isRadioButton)
            {
                checkBox = CreateOrUpdateControl<XRadioButton>(sender, item, control);
            }
            else
            {
                if (sender.UseToggleSwitch ?? DefaultUseToggleSwitch)
                    checkBox = CreateOrUpdateControl<ToggleSwitch>(sender, item, control);
                else
                    checkBox = CreateOrUpdateControl<XCheckBox>(sender, item, control);
            }

            checkBox.Item.CheckBoxMargin = DefaultCheckImageMargin;

            UpdateText(sender, item, checkBox);

            CounterGuard guard = new();

            ValueToControl();

            checkBox.CheckedChanged -= ControlValueChanged;
            checkBox.CheckedChanged += ControlValueChanged;

            item.ValueChanged -= ItemValueChanged;
            item.ValueChanged += ItemValueChanged;

            void ValueToControl()
            {
                if (item.DisposingOrDisposed || checkBox.DisposingOrDisposed)
                    return;

                guard.Execute(() =>
                {
                    if (item.Value is bool isChecked)
                    {
                        checkBox.Checked = isChecked;
                    }
                    else
                    {
                        checkBox.Checked = false;
                    }
                });
            }

            void ControlValueChanged(object? sender, EventArgs e)
            {
                if (item.DisposingOrDisposed || checkBox.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    item.Value = checkBox.IsChecked;
                });
            }

            void ItemValueChanged(object? sender, EventArgs e)
            {
                ValueToControl();
            }

            return checkBox;
        }

        /// <summary>
        /// Creates or updates a color edit control for the specified item.
        /// </summary>
        /// <param name="sender">The <see cref="PanelSettings"/> instance that is sending the request.</param>
        /// <param name="item">Item to convert.</param>
        /// <param name="control">The existing control which properties should
        /// be updated using item's properties. Can be null, in this case new control
        /// need to be created.</param>
        /// <returns>The control used to represent <see cref="PanelSettingsItem"/>.</returns>
        public static object? CreateOrUpdateColorEdit(
            PanelSettings sender,
            PanelSettingsItem item,
            object? control)
        {
            var result = CreateOrUpdateControlAndLabel<ColorPickerAndButton>(sender, item, control);
            result.LabelToControl = StackPanelOrientation.Vertical;
            UpdateText(sender, item, result.Label);

            var colorEditor = result.MainControl;

            colorEditor.HasBtnComboBox = false;
            colorEditor.Buttons.Visible = false;

            var args = item.CreateArg;
            var hasEmptyColor = args is not null && args.CustomFlags["HasEmptyColor"];
            var hasTransparentColor = args is not null && args.CustomFlags["HasTransparentColor"];
            var hasNullColor = args is not null && args.CustomFlags["HasNullColor"];

            if (hasEmptyColor)
            {
                colorEditor.MainControl.ListBox.AddEmptyColor();
            }

            if (hasTransparentColor)
            {
                colorEditor.MainControl.ListBox.AddTransparentColor();
            }

            if (hasNullColor)
            {
                colorEditor.MainControl.ListBox.AddNullColor();
            }

            colorEditor.ButtonClick -= ButtonClick;
            colorEditor.ButtonClick += ButtonClick;

            CounterGuard guard = new();

            ValueToControl();

            colorEditor.ColorPicker.ValueChanged -= ControlValueChanged;
            colorEditor.ColorPicker.ValueChanged += ControlValueChanged;

            item.ValueChanged -= ItemValueChanged;
            item.ValueChanged += ItemValueChanged;

            void ButtonClick(object? sender, ControlAndButtonClickEventArgs e)
            {
                if (item.DisposingOrDisposed || colorEditor.DisposingOrDisposed)
                    return;

                colorEditor.ColorPicker.ShowColorPopup();
            }

            void ValueToControl()
            {
                if (item.DisposingOrDisposed || colorEditor.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    if (item.Value is Color colorValue)
                        colorEditor.ColorPicker.Value = colorValue;
                    else
                        if (item.Value is ThemedColor themedColorValue)
                            colorEditor.ColorPicker.Value = themedColorValue.GetColor(sender);
                        else
                        {
                            colorEditor.ColorPicker.Value = null;
                        }
                });
            }

            void ItemValueChanged(object? sender, EventArgs e)
            {
                ValueToControl();
            }

            void ControlValueChanged(object? s, EventArgs e)
            {
                if (item.DisposingOrDisposed || colorEditor.DisposingOrDisposed)
                    return;

                guard.Execute(() =>
                {
                    var newColor = colorEditor.ColorPicker.Value;

                    if (item.ValueType == typeof(ThemedColor))
                    {
                        if (item.Value is null)
                        {
                            if (newColor is not null)
                                item.Value = new ThemedColor(newColor);
                            else
                                item.Value = null;
                        }
                        else
                        {
                            if (newColor is not null)
                                (item.Value as ThemedColor)?.SetColor(sender.IsDarkBackground, newColor);
                            else
                                item.Value = null;
                        }
                    }
                    else
                        item.Value = colorEditor.ColorPicker.Value;
                });
            }

            return result;
        }

        /// <summary>
        /// Creates or updates an enum edit control for the specified item.
        /// </summary>
        /// <param name="sender">The <see cref="PanelSettings"/> instance that is sending the request.</param>
        /// <param name="item">Item to convert.</param>
        /// <param name="control">The existing control which properties should
        /// be updated using item's properties. Can be null, in this case new control
        /// need to be created.</param>
        /// <returns>The control used to represent <see cref="PanelSettingsItem"/>.</returns>
        public static object? CreateOrUpdateEnumEdit(
            PanelSettings sender,
            PanelSettingsItem item,
            object? control)
        {
            var result = CreateOrUpdateControlAndLabel<EnumPickerAndButton>(sender, item, control);
            result.LabelToControl = StackPanelOrientation.Vertical;
            result.MainControl.HasBtnComboBox = false;
            result.MainControl.Buttons.Visible = false;
            UpdateText(sender, item, result.Label);

            var enumEditor = result.MainControl;
            enumEditor.ButtonClick -= ButtonClick;
            enumEditor.ButtonClick += ButtonClick;

            if (item.ValueType is not null)
                enumEditor.EnumPicker.EnumType = item.ValueType;

            CounterGuard guard = new();

            ValueToControl();

            enumEditor.EnumPicker.ValueChanged -= ControlValueChanged;
            enumEditor.EnumPicker.ValueChanged += ControlValueChanged;

            item.ValueChanged -= ItemValueChanged;
            item.ValueChanged += ItemValueChanged;

            void ValueToControl()
            {
                if (item.DisposingOrDisposed || enumEditor.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    enumEditor.EnumPicker.Value = item.Value;
                    enumEditor.MainControl.ReassignValue();
                });
            }

            void ItemValueChanged(object? sender, EventArgs e)
            {
                ValueToControl();
            }

            void ButtonClick(object? sender, ControlAndButtonClickEventArgs e)
            {
                if (item.DisposingOrDisposed || enumEditor.DisposingOrDisposed)
                    return;
                enumEditor.EnumPicker.ShowPopup();
            }

            void ControlValueChanged(object? sender, EventArgs e)
            {
                if (item.DisposingOrDisposed || enumEditor.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    item.Value = enumEditor.EnumPicker.Value;
                });
            }

            return result;
        }

        /// <summary>
        /// Creates or updates a time edit control for the specified item.
        /// </summary>
        /// <param name="sender">The <see cref="PanelSettings"/> instance that is sending the request.</param>
        /// <param name="item">Item to convert.</param>
        /// <param name="control">The existing control which properties should
        /// be updated using item's properties. Can be null, in this case new control
        /// need to be created.</param>
        /// <returns>The control used to represent <see cref="PanelSettingsItem"/>.</returns>
        public static object? CreateOrUpdateTimeEdit(
            PanelSettings sender,
            PanelSettingsItem item,
            object? control)
        {
            var result = CreateOrUpdateControlAndLabel<TimePicker>(sender, item, control);
            result.LabelToControl = StackPanelOrientation.Vertical;
            UpdateText(sender, item, result.Label);

            var timeEditor = result.MainControl;

            CounterGuard guard = new();
            ValueToControl();

            timeEditor.ValueChanged -= ControlValueChanged;
            timeEditor.ValueChanged += ControlValueChanged;

            item.ValueChanged -= ItemValueChanged;
            item.ValueChanged += ItemValueChanged;

            void ValueToControl()
            {
                if (item.DisposingOrDisposed || timeEditor.DisposingOrDisposed)
                    return;

                guard.Execute(() =>
                {
                    if (item.Value is DateTime dateTimeValue)
                        timeEditor.Value = dateTimeValue;
                    else
                        if (item.Value is TimeOnly timeOnlyValue)
                            timeEditor.AsTimeOnly = timeOnlyValue;
                        else
                            timeEditor.Value = DateTime.Now;
                });
            }

            void ItemValueChanged(object? sender, EventArgs e)
            {
                ValueToControl();
            }

            void ControlValueChanged(object? sender, EventArgs e)
            {
                guard.Execute(() =>
                {
                    if (item.DisposingOrDisposed || timeEditor.DisposingOrDisposed)
                        return;

                    item.Value = timeEditor.AsTimeOnly;
                });
            }

            return result;
        }

        /// <summary>
        /// Creates or updates an integer picker or text box control for the specified item.
        /// Boolean flag "UseUpDown" in <see cref="PanelSettingsItem.CreateArg"/>
        /// is used to determine which control to create.
        /// </summary>
        /// <param name="sender">The <see cref="PanelSettings"/> instance that is sending the request.</param>
        /// <param name="item">Item to convert.</param>
        /// <param name="control">The existing control which properties should be updated using item's properties.
        /// Can be null, in this case new control need to be created.</param>
        /// <returns>The control used to represent <see cref="PanelSettingsItem"/>.</returns>
        public static object? CreateOrUpdateIntPickerOrTextBox(
            PanelSettings sender,
            PanelSettingsItem item,
            object? control)
        {
            var useUpDown = item.CreateArg?.CustomFlags["UseUpDown"] ?? false;

            if (useUpDown)
            {
                return ItemToControlMethods.CreateOrUpdateIntPicker(sender, item, control);
            }
            else
            {
                return ItemToControlMethods.CreateOrUpdateTextBox(sender, item, control);
            }
        }

        /// <summary>
        /// Creates or updates an integer picker control for the specified item.
        /// </summary>
        /// <param name="sender">The <see cref="PanelSettings"/> instance that is sending the request.</param>
        /// <param name="item">Item to convert.</param>
        /// <param name="control">The existing control which properties should
        /// be updated using item's properties. Can be null, in this case new control
        /// need to be created.</param>
        /// <returns>The control used to represent <see cref="PanelSettingsItem"/>.</returns>
        public static object? CreateOrUpdateIntPicker(
            PanelSettings sender,
            PanelSettingsItem item,
            object? control)
        {
            var result = CreateOrUpdateControlAndLabel<XIntPicker>(sender, item, control);
            result.LabelToControl = StackPanelOrientation.Vertical;
            UpdateText(sender, item, result.Label);

            var intPicker = result.MainControl;

            CounterGuard guard = new();
            ValueToControl();

            intPicker.ValueChanged -= ControlValueChanged;
            intPicker.ValueChanged += ControlValueChanged;

            item.ValueChanged -= ItemValueChanged;
            item.ValueChanged += ItemValueChanged;

            void ValueToControl()
            {
                if (item.DisposingOrDisposed || intPicker.DisposingOrDisposed)
                    return;

                guard.Execute(() =>
                {
                    intPicker.Value = IntUtils.AsInt(item.Value) ?? 0;
                });
            }

            void ControlValueChanged(object? sender, EventArgs e)
            {
                if (item.DisposingOrDisposed || intPicker.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    item.Value = intPicker.Value;
                });
            }

            void ItemValueChanged(object? sender, EventArgs e)
            {
                ValueToControl();
            }

            return result;
        }

        /// <summary>
        /// Creates or updates a date edit control for the specified item.
        /// </summary>
        /// <param name="sender">The <see cref="PanelSettings"/> instance that is sending the request.</param>
        /// <param name="item">Item to convert.</param>
        /// <param name="control">The existing control which properties should
        /// be updated using item's properties. Can be null, in this case new control
        /// need to be created.</param>
        /// <returns>The control used to represent <see cref="PanelSettingsItem"/>.</returns>
        public static object? CreateOrUpdateDateEdit(
            PanelSettings sender,
            PanelSettingsItem item,
            object? control)
        {
            var result = CreateOrUpdateControlAndLabel<DatePicker>(sender, item, control);
            result.LabelToControl = StackPanelOrientation.Vertical;
            UpdateText(sender, item, result.Label);

            var dateEditor = result.MainControl;

            CounterGuard guard = new();

            ValueToControl();

            dateEditor.ValueChanged -= OnControlValueChanged;
            dateEditor.ValueChanged += OnControlValueChanged;

            item.ValueChanged -= OnItemValueChanged;
            item.ValueChanged += OnItemValueChanged;

            void OnControlValueChanged(object? sender, EventArgs e)
            {
                if (item.DisposingOrDisposed || dateEditor.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    item.Value = dateEditor.AsDateOnly;
                });
            }

            void OnItemValueChanged(object? sender, EventArgs e)
            {
                ValueToControl();
            }

            void ValueToControl()
            {
                if (item.DisposingOrDisposed || dateEditor.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    if (item.Value is DateTime dateTimeValue)
                        dateEditor.Value = dateTimeValue;
                    else
                        if (item.Value is DateOnly dateOnlyValue)
                            dateEditor.AsDateOnly = dateOnlyValue;
                        else
                            dateEditor.Value = null;
                });
            }

            return result;
        }

        /// <summary>
        /// Creates or updates a DateTime edit control for the specified item.
        /// </summary>
        /// <param name="sender">The <see cref="PanelSettings"/> instance that is sending the request.</param>
        /// <param name="item">Item to convert.</param>
        /// <param name="control">The existing control which properties should
        /// be updated using item's properties. Can be null, in this case new control
        /// need to be created.</param>
        /// <returns>The control used to represent <see cref="PanelSettingsItem"/>.</returns>
        public static object? CreateOrUpdateDateTimeEdit(
            PanelSettings sender,
            PanelSettingsItem item,
            object? control)
        {
            var args = item.CreateArg;
            var kind = (args?.CustomAttr["Kind"] as DateTimePickerKind?) ?? DateTimePickerKind.DateTime;

            if (kind == DateTimePickerKind.Date)
            {
                return CreateOrUpdateDateEdit(sender, item, control);
            }

            if (kind == DateTimePickerKind.Time)
            {
                return CreateOrUpdateTimeEdit(sender, item, control);
            }

            var result = CreateOrUpdateControlAndLabel<DateTimePicker>(sender, item, control);
            result.LabelToControl = StackPanelOrientation.Vertical;
            UpdateText(sender, item, result.Label);

            var editor = result.MainControl;

            editor.Kind = kind;

            CounterGuard guard = new();
            ValueToControl();

            editor.ValueChanged -= ValueChanged;
            editor.ValueChanged += ValueChanged;

            item.ValueChanged -= ItemValueChanged;
            item.ValueChanged += ItemValueChanged;

            void ValueToControl()
            {
                if (item.DisposingOrDisposed || editor.DisposingOrDisposed)
                    return;

                guard.Execute(() =>
                {
                    if (item.Value is DateTime dateTimeValue)
                        editor.Value = dateTimeValue;
                    else
                        editor.Value = null;
                });
            }

            void ValueChanged(object? sender, EventArgs e)
            {
                if (item.DisposingOrDisposed || editor.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    item.Value = editor.Value;
                });
            }

            void ItemValueChanged(object? sender, EventArgs e)
            {
                ValueToControl();
            }

            return result;
        }

        /// <summary>
        /// Creates or updates an input control for the specified item.
        /// </summary>
        /// <param name="sender">The <see cref="PanelSettings"/> instance that is sending the request.</param>
        /// <param name="item">Item to convert.</param>
        /// <param name="control">The existing control which properties should
        /// be updated using item's properties. Can be null, in this case new control
        /// need to be created.</param>
        /// <returns>The control used to represent <see cref="PanelSettingsItem"/>.</returns>
        public static object? CreateOrUpdateTextBox(
            PanelSettings sender,
            PanelSettingsItem item,
            object? control)
        {
            CounterGuard guard = new();

            var args = item.CreateArg;
            var checkBoxInLabel = args is not null && args.CustomFlags["CheckBoxInLabel"];
            var useMemo = args is not null && args.CustomFlags["IsMultiline"];
            var minHeight = args?.CustomAttr["MinHeight"] as int?;
            var maxHeight = args?.CustomAttr["MaxHeight"] as int?;
            var maxWidth = args?.CustomAttr["MaxWidth"] as int?;

            GenericControlAndLabel<TextPickerAndButton, GenericControl>? result;

            result = control as GenericControlAndLabel<TextPickerAndButton, GenericControl>;

            if (result is null)
            {
                var typeOfTextBox = useMemo ? typeof(TextPickerAndButton) : typeof(TextPickerAndButton);

                if (checkBoxInLabel)
                {
                    result = new GenericControlAndLabel<TextPickerAndButton, GenericControl>(
                        typeof(XCheckBox), typeOfTextBox);

                    if (result.Label is XCheckBox checkBox)
                    {
                        checkBox.Item.CheckBoxMargin = DefaultCheckImageMargin;
                    }
                }
                else
                {
                    result = new GenericControlAndLabel<TextPickerAndButton, GenericControl>(
                        typeof(Label), typeOfTextBox);
                    result.MainControl.MainControl.Multiline = useMemo;
                }
            }

            if (minHeight.HasValue)
            {
                result.MainControl.MainControl.MinHeight = minHeight.Value;
            }

            if (maxHeight.HasValue)
            {
                result.MainControl.MainControl.MaxHeight = maxHeight.Value;
            }

            if (maxWidth.HasValue)
            {
                result.MainControl.MainControl.MaxWidth = maxWidth.Value;
            }

            UpdateCommonProps(sender, item, result);

            result.LabelToControl = StackPanelOrientation.Vertical;
            UpdateText(sender, item, result.Label);

            var textBox = result.MainControl;
            textBox.HasBtnComboBox = false;
            textBox.Buttons.Visible = false;

            textBox.MainControl.ValueHelper.SetValidator(item.ValueType, false);
            textBox.MainControl.ValueHelper.AutoShowError = true;
            textBox.MainControl.ValueHelper.Options |= TextBoxOptions.DefaultValidation;
            textBox.MainControl.ValueHelper.IsRequired = GetFlagIsRequired(item.CreateArg);

            ValueToControl();

            textBox.DelayedTextChanged -= ControlValueChanged;
            textBox.DelayedTextChanged += ControlValueChanged;

            item.ValueChanged -= ItemValueChanged;
            item.ValueChanged += ItemValueChanged;

            void ValueToControl()
            {
                if (item.DisposingOrDisposed || textBox.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    textBox.MainControl.ValueHelper.TextAsValue = item.Value;
                });
            }

            void ItemValueChanged(object? sender, EventArgs e)
            {
                ValueToControl();
            }

            void ControlValueChanged(object? control, EventArgs e)
            {
                if (item.DisposingOrDisposed || textBox.DisposingOrDisposed)
                    return;
                guard.Execute(() =>
                {
                    var previousValue = item.Value;

                    try
                    {
                        if (item.ValueType is not null && item.ValueType != typeof(string))
                        {
                            var dictionary = sender.TypeConverters ?? DefaultTypeConverters;

                            var found = dictionary.TryGetValue(item.ValueType, out var converter);

                            if (found && converter is not null)
                            {
                                var converterInstance = Activator.CreateInstance(converter);

                                if (converterInstance is TypeConverter typeConverter)
                                {
                                    var convertedValue = typeConverter.ConvertFromString(textBox.MainControl.Text);
                                    item.Value = convertedValue;
                                    return;
                                }
                            }
                        }

                        item.Value = textBox.MainControl.ValueHelper.TextAsValue;
                    }
                    catch (Exception ex)
                    {
                        item.Value = previousValue;
                        sender.RaiseProcessException(new ThrowExceptionEventArgs(ex));
                    }
                });
            }

            return result;
        }
    }
}
