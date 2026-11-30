using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// A picker for <see cref="CalendarItem"/> category.
    /// It allows to select a <see cref="CalendarItemCategory"/> value from the list of known categories
    /// which are listed in <see cref="KnownCalendarItemMarkers.Categories"/>.
    /// </summary>
    public partial class CalendarItemCategoryPicker : DrawingResourcePicker
    {
        /// <summary>
        /// Occurs when the gear button of the picker is clicked.
        /// </summary>
        public static event EventHandler<HandledEventArgs>? DefaultGearButtonClick;

        /// <summary>
        /// Gets or sets a value indicating whether the gear button is visible by default.
        /// </summary>
        public static bool DefaultGearButtonVisible { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the gear button is enabled by default.
        /// </summary>
        public static bool DefaultGearButtonEnabled { get; set; } = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItemCategoryPicker"/> class.
        /// </summary>
        public CalendarItemCategoryPicker()
        {
            PopupWindowTitle = Localized.WindowTitleSelectCategory;

            foreach (var item in KnownCalendarItemMarkers.Categories)
            {
                Add(item);
            }
        }

        /// <summary>
        /// Gets or sets the selected <see cref="CalendarItemCategory"/> value.
        /// </summary>
        public new virtual CalendarItemCategory? Value
        {
            get => base.Value as CalendarItemCategory;
            set
            {
                base.Value = value;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the <see cref="Value"/> is null
        /// or equal to <see cref="KnownCalendarItemMarkers.CategoryNone"/>.
        /// </summary>
        [Browsable(false)]
        public bool IsValueNoneOrNull => Value is null || Value == KnownCalendarItemMarkers.CategoryNone;

        /// <inheritdoc/>
        protected override void OnValueChanged(EventArgs e)
        {
            Label.ImageVisible = !IsValueNoneOrNull;
            base.OnValueChanged(e);
        }

        /// <inheritdoc/>
        protected override void InitPopup(PopupColorListBox popup)
        {
            base.InitPopup(popup);
            if (DefaultGearButtonVisible)
                RequireGearButton();

            if (!DefaultGearButtonEnabled)
                GearButton?.IsEnabled = false;
            RequireClearButton();
        }

        /// <inheritdoc/>
        protected override void OnClearButtonClick(object? sender, EventArgs e)
        {
            Value = KnownCalendarItemMarkers.CategoryNone;
            base.OnClearButtonClick(sender, e);
        }

        /// <inheritdoc/>
        protected override string CoerceLabelText(string text)
        {
            if (IsValueNoneOrNull)
                return string.Empty;

            return base.CoerceLabelText(text);
        }

        /// <inheritdoc/>
        protected override void OnGearButtonClick(object? sender, EventArgs e)
        {
            var handledEventArgs = new HandledEventArgs();

            DefaultGearButtonClick?.Invoke(sender, handledEventArgs);

            if (handledEventArgs.Handled)
                return;

            base.OnGearButtonClick(sender, handledEventArgs);
        }
    }
}
