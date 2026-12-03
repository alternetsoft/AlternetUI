using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

using Alternet.Drawing;
using Alternet.UI.Localization;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a control that allows users to edit <see cref="CalendarItem"/>
    /// properties in a user-friendly manner.
    /// </summary>
    [ControlCategory(KnownControlCategory.DateTime)]
    public partial class CalendarItemPicker : TransparentPanel
    {
        /// <summary>
        /// Represents the default images used in the <see cref="CalendarItemPicker"/> control.
        /// This is a static class that provides default images for the control.
        /// </summary>
        public static class DefaultImages
        {
            /// <summary>
            /// Gets or sets the default title image for the <see cref="CalendarItemPicker"/> control.
            /// </summary>
            public static SvgImage? Title { get; set; }

            /// <summary>
            /// Gets or sets the default description image for the <see cref="CalendarItemPicker"/> control.
            /// </summary>
            public static SvgImage? Description { get; set; }

            /// <summary>
            /// Gets or sets the default category image for the <see cref="CalendarItemPicker"/> control.
            /// </summary>
            public static SvgImage? Category { get; set; }

            /// <summary>
            /// Gets or sets the default status image for the <see cref="CalendarItemPicker"/> control.
            /// </summary>
            public static SvgImage? Status { get; set; }

            /// <summary>
            /// Gets or sets the default location image for the <see cref="CalendarItemPicker"/> control.
            /// </summary>
            public static SvgImage? Location { get; set; }
        }

        /// <summary>
        /// Gets the default padding for the <see cref="CalendarItemPicker"/> control.
        /// </summary>
        public static readonly Thickness DefaultPadding = 5;

        /// <summary>
        /// Gets or sets the default margin between child controls in the <see cref="CalendarItemPicker"/>.
        /// </summary>
        public static Thickness DefaultMinChildMargin = 5;

        /// <summary>
        /// Gets or sets the default minimum width for the <see cref="CalendarItemPicker"/> control.
        /// </summary>
        public static float DefaultMinWidth = 350;

        /// <summary>
        /// Gets or sets the default maximum width for the <see cref="CalendarItemPicker"/> control.
        /// </summary>
        public static float? DefaultMaxWidth = 350;

        private readonly GenericSectionPanel detailsPanel = new(Localized.CalendarItemLabelDetails);
        private readonly GenericSectionPanel alarmPanel = new();
        private readonly GenericSectionPanel descriptionPanel = new(Localized.CalendarItemLabelDescription);

        /// <summary>
        /// Gets the <see cref="TextPicker"/> that is used to edit the title
        /// of the <see cref="CalendarItem"/> being edited.
        /// </summary>
        private readonly TextPickerAndImage titlePicker = new(DefaultImages.Title ?? KnownSvgImages.ImgSmallPen);

        private readonly MultilineTextPickerAndImage descriptionPicker
            = new(DefaultImages.Description ?? KnownSvgImages.ImgFormatAlignLeft);

        private readonly TextPickerAndImage locationPicker
            = new(DefaultImages.Location ?? KnownSvgImages.ImgLocation);

        private readonly GenericControlAndImage<CalendarItemCategoryPicker> categoryPicker
            = new(DefaultImages.Category ?? KnownSvgImages.ImgTag);

        private readonly GenericControlAndImage<CalendarItemStatusPicker> statusPicker
            = new(DefaultImages.Status ?? KnownSvgImages.ImgWorkOutline);

        private readonly RepeatPatternPicker rulePicker = new();
        private readonly CalendarAlarmPicker alarmPicker = new();
        private readonly ToggleSwitch fullDayDurationSwitch = new(Localized.FullDayDuration);
        private readonly PictureBox enabledTitlePicture;
        private readonly PictureBox soundTitlePicture;

        private CalendarItem? calendarItem;
        private bool valuesTransparent = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItemPicker"/> class.
        /// </summary>
        public CalendarItemPicker()
        {
            InnerPopupContainer = this;

            titlePicker.MainControl.UseSingleBottomBorder();
            locationPicker.MainControl.UseSingleBottomBorder();
            categoryPicker.MainControl.UseSingleBottomBorder();
            statusPicker.MainControl.UseSingleBottomBorder();

            MinWidth = DefaultMinWidth;
            MaxWidth = DefaultMaxWidth;
            Layout = LayoutStyle.Vertical;
            Padding = DefaultPadding;

            detailsPanel.Margin = DefaultMinChildMargin;
            descriptionPanel.Margin = DefaultMinChildMargin;
            alarmPanel.Margin = DefaultMinChildMargin;
            alarmPanel.IsCollapsed = true;
            alarmPanel.TitleFormat = "{0}: {1}";

            enabledTitlePicture = alarmPanel.HeaderToolBar.AddPictureCore(KnownSvgImages.ImgBell);
            enabledTitlePicture.Enabled = false;
            soundTitlePicture = alarmPanel.HeaderToolBar.AddPictureCore(KnownSvgImages.ImgHeadphones);
            soundTitlePicture.Enabled = false;

            ValueToControls();

            alarmPicker.Visible = false;
            alarmPicker.Parent = alarmPanel;

            categoryPicker.MainControl.EmptyTextHint = Localized.AddCategory + "...";
            statusPicker.MainControl.EmptyTextHint = Localized.AddStatus + "...";
            titlePicker.MainControl.EmptyTextHint = Localized.AddTitle + "...";
            descriptionPicker.MainControl.EmptyTextHint = Localized.AddDescription + "...";
            locationPicker.MainControl.EmptyTextHint = Localized.AddLocation + "...";

            titlePicker.Parent = detailsPanel;
            categoryPicker.Parent = detailsPanel;
            statusPicker.Parent = detailsPanel;

            rulePicker.Padding = 0;

            locationPicker.Parent = detailsPanel;
            descriptionPicker.Parent = descriptionPanel;
            fullDayDurationSwitch.Parent = detailsPanel;

            rulePicker.SeriesPatternPanel.IsCollapsed = true;
            rulePicker.SeriesPatternPanel.TitleFormat = "{0}: {1}";

            UpdateDescriptionPanel();

            detailsPanel.Parent = this;
            alarmPanel.Parent = this;
            rulePicker.Parent = this;
            descriptionPanel.Parent = this;

            fullDayDurationSwitch.CheckedChanged += OnFullDayDurationSwitchCheckedChanged;
            titlePicker.MainControl.ValueChanged += OnTitlePickerValueChanged;
            locationPicker.MainControl.ValueChanged += OnLocationPickerValueChanged;
            descriptionPicker.MainControl.ValueChanged += OnDescriptionPickerValueChanged;
            categoryPicker.MainControl.ValueChanged += OnCategoryPickerValueChanged;
            statusPicker.MainControl.ValueChanged += OnStatusPickerValueChanged;
            rulePicker.ValueChanged += OnRulePickerValueChanged;
            alarmPicker.ValueChanged += OnAlarmPickerValueChanged;
        }

        /// <summary>
        /// Occurs when the <see cref="CalendarItem"/> being edited has changed.
        /// </summary>
        public event EventHandler? ValueChanged;

        /// <summary>
        /// Gets the <see cref="GenericSectionPanel"/> that contains the controls for editing
        /// the details of the <see cref="CalendarItem"/>.
        /// </summary>
        [Browsable(false)]
        public GenericSectionPanel DetailsPanel => detailsPanel;

        /// <summary>
        /// Gets the <see cref="GenericSectionPanel"/> that contains the controls for editing
        /// the alarms of the <see cref="CalendarItem"/>.
        /// </summary>
        [Browsable(false)]
        public GenericSectionPanel AlarmPanel => alarmPanel;

        /// <summary>
        /// Gets the <see cref="RepeatPatternPicker"/> that is used to edit the recurrence rule.
        /// </summary>
        [Browsable(false)]
        public RepeatPatternPicker RulePicker => rulePicker;

        /// <summary>
        /// Gets or sets a value indicating whether the values are transparent
        /// in the inner controls of <see cref="CalendarItemPicker"/>.
        /// </summary>
        public virtual bool ValuesTransparent
        {
            get
            {
                return valuesTransparent;
            }

            set
            {
                if (valuesTransparent == value)
                    return;
                valuesTransparent = value;

                DoInsideUpdate(() =>
                {
                    descriptionPicker.MainControl.TextTransparent = value;
                    locationPicker.MainControl.TextTransparent = value;
                    titlePicker.MainControl.TextTransparent = value;
                    rulePicker.ValuesTransparent = value;
                    alarmPicker.ValuesTransparent = value;
                    categoryPicker.MainControl.TextTransparent = value;
                    statusPicker.MainControl.TextTransparent = value;
                });
            }
        }

        /// <summary>
        /// Gets the <see cref="CalendarAlarmPicker"/> that is used to edit the alarms
        /// associated with the <see cref="CalendarItem"/>.
        /// </summary>
        [Browsable(false)]
        public CalendarAlarmPicker AlarmPicker => alarmPicker;

        /// <summary>
        /// Gets the <see cref="TextPicker"/> that is used to edit the title
        /// of the <see cref="CalendarItem"/> being edited.
        /// </summary>
        [Browsable(false)]
        public TextPickerAndImage TitlePicker => titlePicker;

        /// <summary>
        /// Gets the <see cref="MultilineTextPickerAndImage"/> that is used to edit
        /// the description of the <see cref="CalendarItem"/> being edited.
        /// </summary>
        [Browsable(false)]
        public MultilineTextPickerAndImage DescriptionPicker => descriptionPicker;

        /// <summary>
        /// Gets the <see cref="TextPicker"/> that is used to edit the location
        /// of the <see cref="CalendarItem"/> being edited.
        /// </summary>
        [Browsable(false)]
        public TextPickerAndImage LocationPicker => locationPicker;

        /// <summary>
        /// Gets the <see cref="DrawingResourcePicker"/> that is used to select
        /// the category of the <see cref="CalendarItem"/> being edited.
        /// </summary>
        [Browsable(false)]
        public GenericControlAndImage<CalendarItemCategoryPicker> CategoryPicker => categoryPicker;

        /// <summary>
        /// Gets the <see cref="DrawingResourcePicker"/> used to select the status
        /// of the <see cref="CalendarItem"/> being edited.
        /// </summary>
        [Browsable(false)]
        public GenericControlAndImage<CalendarItemStatusPicker> StatusPicker => statusPicker;

        /// <summary>
        /// Gets or sets the <see cref="CalendarItem"/> that is being edited by the picker.
        /// </summary>
        [Browsable(false)]
        public virtual CalendarItem Value
        {
            get
            {
                if (calendarItem == null)
                {
                    calendarItem = CreateCalendarItem();
                    calendarItem.PropertyChanged += OnCalendarItemChanged;
                }

                return calendarItem;
            }

            set
            {
                if (calendarItem == value)
                    return;
                value ??= CreateCalendarItem();

                if (calendarItem != null)
                {
                    calendarItem.TransactionEnded -= OnCalendarItemChanged;
                }

                calendarItem = value;
                calendarItem.TransactionEnded += OnCalendarItemChanged;
                ValueToControls();
            }
        }

        /// <summary>
        /// Updates the controls of the picker to reflect the current values
        /// of the <see cref="CalendarItem"/> being edited.
        /// </summary>
        public virtual void ValueToControls()
        {
            DoInsideUpdateAndLayout(() =>
            {
                fullDayDurationSwitch.IsChecked = Value.IsAllDay;
                titlePicker.MainControl.Text = Value.Text ?? string.Empty;
                descriptionPicker.MainControl.Text = Value.Description ?? string.Empty;
                locationPicker.MainControl.Text = Value.Location?.ToString() ?? string.Empty;
                statusPicker.MainControl.Value = Value.Status ?? KnownCalendarItemMarkers.StatusUnknown;
                categoryPicker.MainControl.Value = Value.Category ?? KnownCalendarItemMarkers.CategoryNone;
                rulePicker.Value = Value.Rule;
                alarmPicker.Value = Value.AlarmInfo;

                UpdateAlarmPanelTitle();

                rulePicker.SeriesPatternPanel.TitleFormatArgs = new object[]
                {
                    Localized.SeriesPattern,
                    rulePicker.GetLocalizedText(Value.Rule.Kind),
                };

                if (Value.Rule.IsRepeated)
                {
                    rulePicker.SeriesPatternPanel.IsCollapsed = false;
                }
                else
                {
                    rulePicker.SeriesPatternPanel.IsCollapsed = true;
                }

                UpdateDescriptionPanel();
            });
        }

        /// <summary>
        /// Updates the title of the alarm panel based on the current alarm settings.
        /// </summary>
        public virtual void UpdateAlarmPanelTitle()
        {
            alarmPanel.TitleFormatArgs = new object[] {
                Localized.CalendarItemLabelReminder,
                alarmPicker.TimePeriodPicker.Value,
            };

            enabledTitlePicture.Visible = Value.AlarmInfo.Enabled;
            soundTitlePicture.Visible = Value.AlarmInfo.PlaySound;
        }

        /// <summary>
        /// Called when a property of the <see cref="CalendarItem"/> being edited has changed.
        /// This method can be overridden in derived classes to provide custom behavior when a property changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnCalendarItemChanged(object? sender, EventArgs e)
        {
            if (DisposingOrDisposed)
                return;
            ValueToControls();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <inheritdoc/>
        protected override void DisposeManaged()
        {
            if (calendarItem != null)
                calendarItem.TransactionEnded -= OnCalendarItemChanged;

            base.DisposeManaged();
        }

        /// <summary>
        /// Updates the description panel based on the current state of the <see cref="CalendarItem"/> being edited.
        /// </summary>
        protected virtual void UpdateDescriptionPanel()
        {
            if (Value.HasDescription)
                descriptionPanel.IsCollapsed = true;
            else
                descriptionPanel.IsCollapsed = false;
        }

        /// <summary>
        /// Called when the value of the title picker changes.
        /// This method updates the <see cref="CalendarItem.Text"/> property
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnTitlePickerValueChanged(object? s, EventArgs e)
        {
            Value.Text = titlePicker.MainControl.Text;
        }

        /// <summary>
        /// Called when the value of the location picker changes.
        /// This method updates the <see cref="CalendarItem.Location"/> property
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnLocationPickerValueChanged(object? s, EventArgs e)
        {
            Value.Location = locationPicker.MainControl.Text;
        }

        /// <summary>
        /// Called when the value of the description picker changes.
        /// This method updates the <see cref="CalendarItem.Description"/> property
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnDescriptionPickerValueChanged(object? s, EventArgs e)
        {
            Value.Description = descriptionPicker.MainControl.Text;
        }

        /// <summary>
        /// Called when the "Full Day Duration" switch is checked or unchecked.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void OnFullDayDurationSwitchCheckedChanged(object? sender, EventArgs e)
        {
            Value.IsAllDay = fullDayDurationSwitch.IsChecked;
        }

        /// <summary>
        /// Called when the value of the category picker changes.
        /// This method updates the <see cref="CalendarItem.Category"/> property
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnCategoryPickerValueChanged(object? s, EventArgs e)
        {
            var newValue = categoryPicker.MainControl.Value;
            Value.Category = newValue ?? KnownCalendarItemMarkers.CategoryNone;
        }

        /// <summary>
        /// Called when the value of the status picker changes.
        /// This method updates the <see cref="CalendarItem.Status"/> property
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnStatusPickerValueChanged(object? s, EventArgs e)
        {
            var newValue = statusPicker.MainControl.Value;
            Value.Status = newValue ?? KnownCalendarItemMarkers.StatusUnknown;
        }

        /// <summary>
        /// Called when the value of the rule picker changes.
        /// This method updates the <see cref="CalendarItem.Rule"/> property
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnRulePickerValueChanged(object? s, EventArgs e)
        {
            Value.Rule = rulePicker.Value;
        }

        /// <summary>
        /// Called when the value of the alarm picker changes.
        /// This method updates the <see cref="CalendarItem.AlarmInfo"/> property
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnAlarmPickerValueChanged(object? s, EventArgs e)
        {
            Value.AlarmInfo = alarmPicker.Value;
        }

        /// <summary>
        /// Creates a new instance of <see cref="CalendarItem"/>. This method can be overridden
        /// in derived classes to provide a custom implementation of <see cref="CalendarItem"/>.
        /// </summary>
        /// <returns>A new instance of <see cref="CalendarItem"/>.</returns>
        protected virtual CalendarItem CreateCalendarItem()
        {
            return new CalendarItem();
        }
    }

    /// <summary>
    /// Represents a scrollable version of the <see cref="CalendarItemPicker"/> control.
    /// </summary>
    public class ScrollableCalendarItemPicker : ScrollViewer<CalendarItemPicker>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScrollableCalendarItemPicker"/> class.
        /// </summary>
        public ScrollableCalendarItemPicker()
        {
            ScrolledControl.HasBorder = false;
        }

        /// <summary>
        /// Occurs when the selected calendar item changes in the inner <see cref="CalendarItemPicker"/> control.
        /// </summary>
        public event EventHandler? ValueChanged
        {
            add => ScrolledControl.ValueChanged += value;
            remove => ScrolledControl.ValueChanged -= value;
        }

        /// <summary>
        /// Gets the <see cref="CalendarItem"/> instance representing
        /// the selected calendar item and its associated rules.
        /// </summary>
        public CalendarItem Value
        {
            get
            {
                return ScrolledControl.Value;
            }

            set
            {
                ScrolledControl.Value = value;
            }
        }
    }

    /// <summary>
    /// Represents a list source for excluded dates in the <see cref="CalendarItemPicker"/> control.
    /// </summary>
    public class DatesListEditSource : ListEditSource
    {
        private readonly Func<IEnumerable<DateOnly>> getItems;
        private readonly Action<IEnumerable<DateOnly>> applyItems;

        /// <summary>
        /// Initializes a new instance of the <see cref="DatesListEditSource"/> class
        /// with the specified <see cref="CalendarItem"/>.
        /// </summary>
        /// <param name="getItems">A function that returns the items.</param>
        /// <param name="applyItems">An action that applies the items.</param>
        /// <param name="instance">The instance of the object that contains the items.</param>
        public DatesListEditSource(
            object instance,
            Func<IEnumerable<DateOnly>> getItems,
            Action<IEnumerable<DateOnly>> applyItems)
        {
            this.getItems = getItems;
            this.applyItems = applyItems;
            Instance = instance;
        }

        /// <inheritdoc/>
        public override IEnumerable? RootItems
        {
            get
            {
                return getItems();
            }
        }


        /// <inheritdoc/>
        public override object? CreateNewItem()
        {
            return DateUtils.Today;
        }

        /// <inheritdoc/>
        public override void ApplyData(IEnumerableTree tree)
        {
            var items = EnumerableUtils.GetItems<DateOnly>(tree);

            applyItems(items);
        }

        /// <inheritdoc/>
        public override object CloneItem(object item)
        {
            return item;
        }
    }
}
