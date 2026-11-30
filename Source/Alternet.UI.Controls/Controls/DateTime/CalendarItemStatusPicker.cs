using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// A picker for <see cref="CalendarItem"/> status.
    /// It allows to select a <see cref="CalendarItemStatus"/> value from the list of known statuses
    /// which are listed in <see cref="KnownCalendarItemMarkers.Statuses"/>.
    /// </summary>
    public partial class CalendarItemStatusPicker : DrawingResourcePicker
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
        /// Initializes a new instance of the <see cref="CalendarItemStatusPicker"/> class.
        /// </summary>
        public CalendarItemStatusPicker()
        {
            PopupWindowTitle = Localized.WindowTitleSelectStatus;

            foreach (var item in KnownCalendarItemMarkers.Statuses)
            {
                Add(item);
            }
        }

        /// <summary>
        /// Gets or sets the selected <see cref="CalendarItemStatus"/> value.
        /// </summary>
        public new virtual CalendarItemStatus? Value
        {
            get => base.Value as CalendarItemStatus;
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
        public bool IsValueUnknownOrNull => Value is null || Value == KnownCalendarItemMarkers.StatusUnknown;

        /// <inheritdoc/>
        protected override void OnValueChanged(EventArgs e)
        {
            Label.ImageVisible = !IsValueUnknownOrNull;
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
        protected override string CoerceLabelText(string text)
        {
            if (IsValueUnknownOrNull)
                return string.Empty;

            return base.CoerceLabelText(text);
        }

        /// <inheritdoc/>
        protected override void OnClearButtonClick(object? sender, EventArgs e)
        {
            Value = KnownCalendarItemMarkers.StatusUnknown;
            base.OnClearButtonClick(sender, e);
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
