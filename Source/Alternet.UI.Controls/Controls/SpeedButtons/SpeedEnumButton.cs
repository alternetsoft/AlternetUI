using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

using Alternet.Drawing;
using Alternet.UI.Extensions;
using Alternet.UI.Localization;

namespace Alternet.UI
{
    /// <summary>
    /// Implements <see cref="SpeedButton"/> for selecting of the enum values.
    /// </summary>
    [ControlCategory(KnownControlCategory.MenusAndToolbars)]
    public partial class SpeedEnumButton : SpeedButtonWithListPopup, IReadOnlyProperty
    {
        /// <summary>
        /// Gets or sets a value indicating whether the drop-down
        /// image for the combo controls is shown by default.
        /// </summary>
        public static new bool DefaultShowDropDownImage = true;

        /// <summary>
        /// Gets or sets the default kind of popup window used by the control.
        /// </summary>
        public static new PickerPopupKind DefaultPopupKind = PickerPopupKind.ListBox;

        private Type? enumType;
        private bool isNullableEnum;
        private IEnumerable? excludeValues;
        private ListControlItem? cachedItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeedEnumButton"/> class.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public SpeedEnumButton(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeedEnumButton"/> class.
        /// </summary>
        public SpeedEnumButton()
        {
            ImageVisible = DefaultShowDropDownImage;
            PopupWindowTitle = CommonStrings.Default.WindowTitleSelectValue;
            PopupKind = DefaultPopupKind;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control is read-only.
        /// </summary>
        public virtual bool ReadOnly
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the type of the enumeration which values are shown in the popup.
        /// </summary>
        [Browsable(false)]
        public virtual Type? EnumType
        {
            get
            {
                return enumType;
            }

            set
            {
                if (value is null)
                {
                    enumType = null;
                    isNullableEnum = false;
                    ReloadItems();
                    return;
                }

                var isNullable = AssemblyUtils.IsNullableType(value);
                var realType = AssemblyUtils.GetRealType(value);

                if (enumType == realType && isNullableEnum == isNullable)
                    return;
                enumType = realType;
                isNullableEnum = isNullable;
                ReloadItems();
            }
        }

        /// <summary>
        /// Gets a value indicating whether the enumeration type is nullable.
        /// </summary>
        [Browsable(false)]
        public bool IsNullableEnum => isNullableEnum;

        /// <summary>
        /// Gets or sets value as <see cref="string"/>.
        /// </summary>
        [Browsable(false)]
        public override string Text
        {
            get
            {
                if (cachedItem is null)
                {
                    cachedItem = FindItemWithValue(Value);
                }

                if (cachedItem is not null)
                {
                    return GetValueAsString(cachedItem) ?? string.Empty;
                }

                return Value?.ToString() ?? string.Empty;
            }

            set
            {
            }
        }

        /// <inheritdoc/>
        public override object? Value
        {
            get => base.Value;
            set
            {
                cachedItem = null;
                base.Value = value;
            }
        }

        /// <summary>
        /// Gets or sets the values to be excluded from the popup list.
        /// </summary>
        [Browsable(false)]
        public virtual IEnumerable? ExcludeValues
        {
            get => excludeValues;

            set
            {
                if (excludeValues == value)
                    return;
                excludeValues = value;
                ReloadItems();
            }
        }

        /// <summary>
        /// Gets or sets a predicate used to determine whether a given enum element
        /// should be included in the popup list.
        /// </summary>
        /// <remarks>
        /// The predicate receives an item as input (which may be <c>null</c>) and returns <c>true</c>
        /// if the item should be included, or <c>false</c> otherwise.
        /// </remarks>
        /// <value>
        /// A delegate of type <see cref="Predicate{Object}"/> that returns <c>true</c>
        /// for items to include;
        /// otherwise, <c>false</c>. May be <c>null</c> to disable filtering.
        /// </value>
        [Browsable(false)]
        public virtual Predicate<object?>? IncludeValuePredicate { get; set; }

        /// <summary>
        /// Sets display text of the enum item.
        /// </summary>
        /// <param name="value">The value of the enum item.</param>
        /// <param name="text">The display text to assign.</param>
        /// <returns></returns>
        public virtual bool SetDisplayText(object? value, string text)
        {
            var item = FindItemWithValue(value);
            if (item is not null)
            {
                item.DisplayText = text;
                return true;
            }

            return false;
        }

        /// <inheritdoc/>
        public override string? GetValueAsString(object? d)
        {
            return base.GetValueAsString(d);
        }

        /// <summary>
        /// Sets the value and optionally updates the enumeration type.
        /// </summary>
        /// <param name="value">The new value to be assigned.</param>
        /// <param name="setEnumType">A boolean indicating whether to update the enumeration
        /// type based on the provided value. <see langword="true"/> to update
        /// the enumeration type; otherwise, <see langword="false"/>.</param>
        public virtual void SetValue(object value, bool setEnumType = true)
        {
            if (setEnumType)
                EnumType = value?.GetType();
            Value = value;
        }

        /// <inheritdoc/>
        public override void ReassignValue()
        {
            cachedItem = null;
            base.ReassignValue();
        }

        /// <inheritdoc/>
        public override void ShowPopup()
        {
            if (ReadOnly)
                return;
            base.ShowPopup();
        }

        /// <summary>
        /// Resets the cached item used for displaying the current value.
        /// </summary>
        protected virtual void ResetCachedValueItem()
        {
            cachedItem = null;
        }

        /// <inheritdoc/>
        protected override IListSource<ListControlItem> CreateItems()
        {
            if (enumType is null)
                return new ListSource<ListControlItem>();

            var collection = EnumUtils.GetEnumItemsAsListItems(
                enumType,
                GetValueAsString,
                (item) =>
                {
                    if (IncludeValuePredicate is not null)
                    {
                        var isIncluded = IncludeValuePredicate(item);
                        if (!isIncluded)
                            return false;
                    }

                    if (ExcludeValues is null)
                        return true;
                    foreach (var excludeValue in ExcludeValues)
                    {
                        if (excludeValue?.Equals(item) == true)
                            return false;
                    }

                    return true;
                });

            if (IsNullableEnum)
            {
                ListControlItem nullItem = new($"({CommonStrings.Default.NoValue})");
                collection?.Add(nullItem);
            }

            return new ListSource<ListControlItem>(collection);
        }
    }
}