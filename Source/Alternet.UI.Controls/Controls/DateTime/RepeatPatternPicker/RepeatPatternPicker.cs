using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

using Alternet.Drawing;
using Alternet.UI.Localization;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a control that allows users to select a repeat pattern for an event or task.
    /// </summary>
    [ControlCategory(KnownControlCategory.DateTime)]
    public partial class RepeatPatternPicker : TransparentPanel, IReadOnlyProperty
    {
        /// <summary>
        /// Gets or sets the default minimum margin between child controls
        /// in the <see cref="RepeatPatternPicker"/> control.
        /// </summary>
        public static Thickness DefaultMinChildMargin = 5;

        /// <summary>
        /// Gets or sets a value indicating whether the drop-down image for
        /// the combo controls is shown by default.
        /// </summary>
        public static bool DefaultShowDropDownImage = false;

        /// <summary>
        /// Gets or sets the default time unit text format used for displaying durations
        /// in the duration label of the <see cref="RepeatPatternPicker"/> control.
        /// </summary>
        public static DateUtils.TimePeriodUnitTextFormat DefaultTimeUnitTextFormat
            = DateUtils.TimePeriodUnitTextFormat.Short;

        /// <summary>
        /// Gets or sets the default date format used for displaying dates
        /// in the <see cref="RepeatPatternPicker"/> control.
        /// </summary>
        public static string DefaultDateFormat = "D";

        /// <summary>
        /// Gets the default padding for the <see cref="RepeatPatternPicker"/> control.
        /// </summary>
        public static readonly Thickness DefaultPadding = 5;

        private readonly DateTimeIntervalPicker intervalPicker = new();
        private readonly GenericSectionPanel intervalPanel = new();
        private readonly LinkLabel editExcludedDatesLinkLabel = new(Localized.CalendarItemLabelExcludeDates);
        private readonly GenericControlAndImage<DatePicker> startPicker = new(KnownSvgImages.ImgCalendar);
        private readonly GenericSectionPanel seriesPatternPanel = new(CommonStrings.Default.SeriesPattern);      
        private readonly GenericSectionPanel seriesRangePanel = new(CommonStrings.Default.SeriesRange);
        private readonly TransparentPanel endDatePanel = new ();
        private readonly GenericControlAndLabel<DatePicker, Label> untilDatePicker = new();
        private readonly XRadioButtonAndSuffix endsNeverRadioButton;
        private readonly XRadioButtonAndSuffix untilRadioButton;
        private readonly XRadioButtonAndSuffix endsAfterOccurrenceRadioButton;
        private readonly XIntPickerWithLabels occurrencePicker = new();
        private readonly CardPanelHeader seriesPatternHeader = new();
        private readonly XCardPanel seriesPatternCardPanel = new();
        private readonly DailyPatternPicker dailyPicker;
        private readonly WeeklyPatternPicker weeklyPicker;
        private readonly MonthlyPatternPicker monthlyPicker;
        private readonly YearlyPatternPicker yearlyPicker;
        private readonly OncePatternPicker oncePicker;
        private readonly RepeatPatternRule data;

        private IFormatProvider? formatProvider;
        private int valueToControlsSuspendCounter;
        private bool valuesTransparent = false;
        private bool readOnly;

        /// <summary>
        /// Initializes a new instance of the <see cref="RepeatPatternPicker"/> class.
        /// </summary>
        public RepeatPatternPicker()
        {
            startPicker.MainControl.UseSingleBottomBorder();
            untilDatePicker.MainControl.UseSingleBottomBorder();
            occurrencePicker.IntPicker.UseSingleBottomBorder();

            Layout = LayoutStyle.Vertical;
            Padding = DefaultPadding;
            MinChildMargin = DefaultMinChildMargin;

            data = CreateRule();

            intervalPicker.Parent = intervalPanel;

            // Start on date

            startPicker.Parent = seriesRangePanel;

            // End on date

            var endDateControlsPanel = new TransparentPanel();
            endDateControlsPanel.Layout = LayoutStyle.Vertical;

            untilDatePicker.Label.Text = Localized.UntilDatePrefix;
            untilDatePicker.Label.InputTransparent = true;
            untilDatePicker.MainControl.ImageVisible = DefaultShowDropDownImage;
            
            untilRadioButton = new(untilDatePicker);
            untilRadioButton.Parent = endDateControlsPanel;
            untilDatePicker.Click += (s, e) => untilRadioButton.IsChecked = true;

            // Ends after occurrence

            occurrencePicker.PrefixText = Localized.After;

            endsAfterOccurrenceRadioButton = new(occurrencePicker);
            endsAfterOccurrenceRadioButton.MarginTop = DefaultMinChildMargin.Top;
            endsAfterOccurrenceRadioButton.Parent = endDateControlsPanel;
            occurrencePicker.Click += (s, e) => endsAfterOccurrenceRadioButton.IsChecked = true;

            // Ends never

            endsNeverRadioButton = new();
            endsNeverRadioButton.MarginTop = DefaultMinChildMargin.Top;
            endsNeverRadioButton.SuffixControl.Text = CommonStrings.Default.Never;
            endsNeverRadioButton.Parent = endDateControlsPanel;

            // End panels

            endDatePanel.SetLayout(LayoutStyle.Horizontal);

            endDateControlsPanel.Parent = endDatePanel;
            endDatePanel.Parent = seriesRangePanel;

            // Other

            XRadioButton[] radioButtons = {
                untilRadioButton.MainControl,
                endsAfterOccurrenceRadioButton.MainControl,
                endsNeverRadioButton.MainControl };

            untilRadioButton.MainControl.RadioSiblings = radioButtons;
            endsAfterOccurrenceRadioButton.MainControl.RadioSiblings = radioButtons;
            endsNeverRadioButton.MainControl.RadioSiblings = radioButtons;

            oncePicker = CreateOncePatternPicker();
            dailyPicker = CreateDailyPatternPicker();
            weeklyPicker = CreateWeeklyPatternPicker();
            monthlyPicker = CreateMonthlyPatternPicker();
            yearlyPicker = CreateYearlyPatternPicker();

            seriesPatternHeader.ActiveTabHasBorder = true;
            seriesPatternHeader.TabHasBorder = true;
            seriesPatternHeader.HasInteriorBorder = false;
            seriesPatternHeader.ActiveTabTheme = SpeedButton.KnownTheme.CheckBorder;
            seriesPatternHeader.TabTheme = SpeedButton.KnownTheme.Default;
            seriesPatternHeader.CardPanel = seriesPatternCardPanel;

            seriesRangePanel.Visible = false;

            void AddPage(string title, GenericControl control)
            {
                var index = seriesPatternCardPanel.Add(title, control);
                seriesPatternHeader.Add(title, seriesPatternCardPanel[index].UniqueId);
            }

            AddPage(GetLocalizedText(ScheduleRepeatPattern.Once), oncePicker);
            AddPage(GetLocalizedText(ScheduleRepeatPattern.Daily), dailyPicker);
            AddPage(GetLocalizedText(ScheduleRepeatPattern.Weekly), weeklyPicker);
            AddPage(GetLocalizedText(ScheduleRepeatPattern.Monthly), monthlyPicker);
            AddPage(GetLocalizedText(ScheduleRepeatPattern.Yearly), yearlyPicker);

            HasBorder = false;

            editExcludedDatesLinkLabel.HasBorder = false;
            editExcludedDatesLinkLabel.Parent = seriesRangePanel;
            editExcludedDatesLinkLabel.LinkClicked += OnEditExcludedDatesLinkLabelClick;

            seriesPatternHeader.Parent = seriesPatternPanel;
            seriesPatternCardPanel.Parent = seriesPatternPanel;

            seriesPatternPanel.Parent = this;
            intervalPanel.Parent = this;
            seriesRangePanel.Parent = this;

            seriesPatternHeader.TabClick += OnTabControlSelectedIndexChanged;

            DateFormat = DefaultDateFormat;

            ValueToControls();

            data.TransactionEnded += OnValuePropertyChanged;

            intervalPicker.ValueChanged += OnIntervalPickerValueChanged;
            startPicker.MainControl.ValueChanged += OnStartPickerChanged;
            untilDatePicker.MainControl.ValueChanged += OnEndDatePickerChanged;
            occurrencePicker.ValueChanged += OnOccurrencePickerValueChanged;
            endsNeverRadioButton.CheckedChanged += OnEndsNeverRadioChanged;
            untilRadioButton.CheckedChanged += OnEndsOnRadioButton;
            endsAfterOccurrenceRadioButton.CheckedChanged += OnEndsAfterOccurrenceRadioChanged;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="RepeatPatternPicker"/> control is read-only.
        /// </summary>
        public virtual bool ReadOnly
        {
            get
            {
                return readOnly;
            }
            set
            {
                if (readOnly == value)
                    return;
                readOnly = value;
                dailyPicker.ReadOnly = readOnly;
                weeklyPicker.ReadOnly = readOnly;
                monthlyPicker.ReadOnly = readOnly;
                yearlyPicker.ReadOnly = readOnly;
                oncePicker.ReadOnly = readOnly;
                startPicker.MainControl.ReadOnly = readOnly;
                untilDatePicker.MainControl.ReadOnly = readOnly;
                endsNeverRadioButton.MainControl.ReadOnly = readOnly;
                untilRadioButton.MainControl.ReadOnly = readOnly;
                endsAfterOccurrenceRadioButton.MainControl.ReadOnly = readOnly;
                occurrencePicker.IntPicker.ReadOnly = readOnly;
                seriesPatternHeader.ReadOnly = readOnly;
            }
        }

        /// <summary>
        /// Wraps the specified event handler with logic to suspend and resume property change notifications
        /// </summary>
        /// <param name="handler">The event handler to wrap.</param>
        /// <returns>A new event handler that suspends and resumes property change notifications.</returns>
        public EventHandler WithValueToControlsSuspended(EventHandler handler)
        {
            return (s, e) =>
            {
                valueToControlsSuspendCounter++;
                try
                {
                    handler(s, e);
                }
                finally
                {
                    valueToControlsSuspendCounter--;
                }
            };
        }

        /// <summary>
        /// Occurs when the selected repeat pattern changes.
        /// </summary>
        public event EventHandler? ValueChanged;

        /// <summary>
        /// Gets the panel which contains the <see cref="TabControl"/> used for selecting the repeat pattern.
        /// </summary>
        [Browsable(false)]
        public GenericSectionPanel SeriesPatternPanel => seriesPatternPanel;

        /// <summary>
        /// Gets or sets a value indicating whether the collapse buttons
        /// are displayed in the <see cref="RepeatPatternPicker"/> control.
        /// </summary>
        public virtual bool ShowCollapseButtons
        {
            get
            {
                return seriesPatternPanel.HeaderToolBar.CollapseButton.Visible;
            }

            set
            {
                seriesPatternPanel.HeaderToolBar.CollapseButton.Visible = value;
                seriesRangePanel.HeaderToolBar.CollapseButton.Visible = value;
                intervalPanel.HeaderToolBar.CollapseButton.Visible = value;
            }
        }

        /// <summary>
        /// Gets the inner <see cref="TabControl"/> used for selecting the repeat pattern.
        /// Its pages contain controls for selecting specific repeat pattern rules.
        /// </summary>
        [Browsable(false)]
        public CardPanelHeader SeriesPatternHeader => seriesPatternHeader;

        /// <summary>
        /// Gets the start date panel which contains controls for specifying
        /// the start date and time of the repeat pattern.
        /// </summary>
        [Browsable(false)]
        public TransparentPanel SeriesRangePanel => seriesRangePanel;

        /// <summary>
        /// Gets the end date panel which contains controls for specifying the end date of the repeat pattern.
        /// </summary>
        [Browsable(false)]
        public TransparentPanel EndDatePanel => endDatePanel;

        /// <summary>
        /// Gets or sets a value indicating whether the values of the inner controls are transparent.
        /// </summary>
        public virtual bool ValuesTransparent
        {
            get => valuesTransparent;
            set
            {
                if (valuesTransparent == value)
                    return;
                valuesTransparent = value;
                startPicker.MainControl.TextTransparent = value;
                untilDatePicker.MainControl.TextTransparent = value;
                occurrencePicker.IntPicker.TextPicker.TextTransparent = value;
                dailyPicker.ValuesTransparent = value;
                weeklyPicker.ValuesTransparent = value;
                monthlyPicker.ValuesTransparent = value;
                yearlyPicker.ValuesTransparent = value;
                intervalPicker.TextTransparent = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the borders of inner panels are shown
        /// in the <see cref="RepeatPatternPicker"/> control.
        /// </summary>
        public virtual bool ShowPanelBorders
        {
            get
            {
                return seriesRangePanel.HasBorder;
            }

            set
            {
                seriesRangePanel.HasBorder = value;
                seriesPatternPanel.HasBorder = value;
                intervalPanel.HasBorder = value;
            }
        }

        /// <summary>
        /// Gets or sets the format provider used for culture-specific formatting of date and time values.
        /// </summary>
        public virtual IFormatProvider? FormatProvider
        {
            get => formatProvider;
            set
            {
                if (value == formatProvider) return;

                formatProvider = value;
                startPicker.MainControl.FormatProvider = value;
                untilDatePicker.MainControl.FormatProvider = value;
                dailyPicker.FormatProvider = value;
                weeklyPicker.FormatProvider = value;
                monthlyPicker.FormatProvider = value;
                yearlyPicker.FormatProvider = value;
                oncePicker.FormatProvider = value;
                intervalPicker.FormatProvider = value;
            }
        }

        /// <summary>
        /// Gets the start date picker control used for selecting the start date and time of the repeat pattern.
        /// </summary>
        [Browsable(false)]
        public GenericControlAndImage<DatePicker> StartPicker => startPicker;

        /// <summary>
        /// Gets the <see cref="DailyPatternPicker"/> control for selecting a daily repeat pattern.
        /// </summary>
        [Browsable(false)]
        public DailyPatternPicker DailyPicker => dailyPicker;

        /// <summary>
        /// Gets the <see cref="WeeklyPatternPicker"/> control for selecting a weekly repeat pattern.
        /// </summary>
        [Browsable(false)]
        public WeeklyPatternPicker WeeklyPicker => weeklyPicker;

        /// <summary>
        /// Gets the <see cref="MonthlyPatternPicker"/> control for selecting a monthly repeat pattern.
        /// </summary>
        [Browsable(false)]
        public MonthlyPatternPicker MonthlyPicker => monthlyPicker;

        /// <summary>
        /// Gets the <see cref="YearlyPatternPicker"/> control for selecting a yearly repeat pattern.
        /// </summary>
        [Browsable(false)]
        public YearlyPatternPicker YearlyPicker => yearlyPicker;

        /// <summary>
        /// Gets the control for selecting "no repeat" pattern.
        /// </summary>
        [Browsable(false)]
        public OncePatternPicker OncePicker => oncePicker;

        /// <summary>
        /// Provides access to the <see cref="RepeatPatternRule"/> representing the selected repeat
        /// pattern and its associated rules. Setter of this property doesn't change the instance of the value,
        /// but rather assigns the properties of the provided
        /// <see cref="RepeatPatternRule"/> instance to the current instance.
        /// </summary>
        [Browsable(false)]
        public virtual RepeatPatternRule Value
        {
            get
            {
                return data;
            }

            set
            {
                data.Assign(value);
            }
        }

        /// <summary>
        /// Gets or sets the date format used for displaying dates
        /// in the <see cref="RepeatPatternPicker"/> control.
        /// </summary>
        public virtual string? DateFormat
        {
            get => startPicker.MainControl.Format;
            set
            {
                startPicker.MainControl.Format = value;
                untilDatePicker.MainControl.Format = value;
                intervalPicker.Format = value;
            }
        }

        /// <summary>
        /// Gets or sets the selected repeat pattern.
        /// </summary>
        public virtual ScheduleRepeatPattern SelectedPattern
        {
            get
            {
                return data.Kind;
            }

            set
            {
                data.Kind = value;
            }
        }

        /// <summary>
        /// Shows the editor for excluded dates in the repeat pattern.
        /// This method opens a collection editor window allowing users to add or remove excluded dates
        /// from the repeat pattern.
        /// </summary>
        public virtual void ShowExcludedDatesEditor(
            AbstractControl? control = null, HVDropDownAlignment? position = null)
        {
            IListEditSource source = new DatesListEditSource(
                Value,
                () => Value.ExcludedDates,
                applyItems: items =>
                {
                    Value.ExcludedDates = items;
                });

            bool showAsWindow = false;

            if (showAsWindow)
                ShowAsWindow();
            else
                ShowAsInnerPopup();

            void ShowAsInnerPopup()
            {
                if (InnerPopupContainer is null)
                    ShowAsWindow();

                var popup = PanelDateCollectionEditor.Popup;
                popup.MainControl.DataSource = source;
                popup.MainControl.Reset();
                popup.AfterHide -= OnPopupAfterHide;
                popup.AfterHide += OnPopupAfterHide;

                popup.MinimumSize = (350, 450);
                popup.MainControl.MinimumSize = 0;

                popup.BottomToolBarPanel.Visible = false;
                popup.MainControl.ButtonClose.ClickAction = () =>
                {
                    popup.HidePopup(ModalResult.Accepted);
                };

                popup.Title = CommonStrings.Default.WindowTitleExcludedDatesEditor;

                popup.ShowPopup(control ?? editExcludedDatesLinkLabel, position);

                void OnPopupAfterHide(object? sender, EventArgs e)
                {
                    popup.AfterHide -= OnPopupAfterHide;
                }
            }

            void ShowAsWindow()
            {
                WindowCollectionEditor.ShowCollectionEditor<WindowDateCollectionEditor>(source, OnCreate);
            }

            void OnCreate(WindowDateCollectionEditor e)
            {
                e.Title = CommonStrings.Default.WindowTitleExcludedDatesEditor;
            }
        }

        /// <summary>
        /// Called to update the control values based on the current
        /// state of the <see cref="RepeatPatternRule"/> instance.
        /// </summary>
        public virtual void ValueToControls()
        {
            if (valueToControlsSuspendCounter > 0)
                return;

            valueToControlsSuspendCounter++;

            try
            {
                DoInsideUpdateAndLayout(() =>
                {
                    var tabIndex = (int)SelectedPattern;
                    seriesPatternHeader.SelectedTabIndex = tabIndex;

                    startPicker.MainControl.AsDateOnly = data.ValidFromDate;
                    untilDatePicker.MainControl.AsDateOnly = data.ValidToDate;

                    untilRadioButton.IsChecked = data.EndCondition == RepeatPatternEndCondition.OnDate;
                    endsAfterOccurrenceRadioButton.IsChecked
                        = data.EndCondition == RepeatPatternEndCondition.AfterOccurrence;
                    endsNeverRadioButton.IsChecked = data.EndCondition == RepeatPatternEndCondition.Never;

                    occurrencePicker.Value = data.OccurrenceCount;
                    UpdateOccurrenceText();

                    dailyPicker.ValueToControls();
                    weeklyPicker.ValueToControls();
                    monthlyPicker.ValueToControls();
                    yearlyPicker.ValueToControls();
                    oncePicker.ValueToControls();

                    var pickerKind = GetKind(Value.IsAllDay, Value.IsRepeated);

                    intervalPicker.Kind = pickerKind ?? DateTimePickerKind.DateTime;
                    intervalPicker.Value = Value.Once.Interval;
                    intervalPanel.Visible = pickerKind.HasValue;
                    intervalPanel.Title = DateUtils.GetIntervalHeaderText(pickerKind);
                });
            }
            finally
            {
                valueToControlsSuspendCounter--;
            }
        }

        /// <summary>
        /// Gets picker kind based on the specified all-day and repeated flags.
        /// </summary>
        /// <param name="allDay">A value indicating whether the event is an all-day event.</param>
        /// <param name="repeated">A value indicating whether the event is repeated.</param>
        /// <returns>The corresponding <see cref="DateTimePickerKind"/> value, or <c>null</c>
        /// if no suitable kind is found.</returns>
        protected static DateTimePickerKind? GetKind(bool allDay, bool repeated)
        {
            if (allDay)
            {
                if (repeated)
                {
                    return null;
                }
                else
                {
                    return DateTimePickerKind.Date;
                }
            }
            else
            {
                if (repeated)
                {
                    return DateTimePickerKind.Time;
                }
                else
                {
                    return DateTimePickerKind.DateTime;
                }
            }
        }

        /// <summary>
        /// Called when the selected index of the inner tab control changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void OnTabControlSelectedIndexChanged(object? sender, EventArgs e)
        {
            var index = seriesPatternHeader.SelectedTabIndex;

            var newPattern = ScheduleRepeatPattern.Once;

            if (index >= 0 && index <= (int)ScheduleRepeatPattern.Yearly)
                newPattern = (ScheduleRepeatPattern)index;

            bool isRepeatPattern = newPattern != ScheduleRepeatPattern.Once;

            DoInsideUpdateAndLayout(() =>
            {
                SelectedPattern = newPattern;

                seriesRangePanel.Visible = isRepeatPattern;
            });
        }

        /// <summary>
        /// Updates the suffix text of the occurrence picker based on the current occurrence count.
        /// </summary>
        protected virtual void UpdateOccurrenceText()
        {
            occurrencePicker.SuffixText = data.OccurrenceCount == 1
                ? CommonStrings.Default.Occurrence : CommonStrings.Default.Occurrences;
        }

        /// <summary>
        /// Called when a property of the repeat pattern rule changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PropertyChangedEventArgs"/> instance containing the event data.</param>
        protected virtual void OnValuePropertyChanged(object? sender, EventArgs e)
        {
            ValueToControls();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Called when the "Edit Excluded Dates" link label is clicked.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="CancelEventArgs"/> instance containing the event data.</param>
        protected virtual void OnEditExcludedDatesLinkLabelClick(object? sender, CancelEventArgs e)
        {
            ShowExcludedDatesEditor();
        }

        /// <summary>
        /// Gets the localized text for the specified repeat pattern.
        /// </summary>
        /// <param name="pattern">The repeat pattern.</param>
        /// <returns>The localized text for the specified repeat pattern.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the specified pattern
        /// is not a valid <see cref="ScheduleRepeatPattern"/> value.</exception>
        public virtual string GetLocalizedText(ScheduleRepeatPattern pattern)
        {
            switch (pattern)
            {
                case ScheduleRepeatPattern.Once:
                    return Localized.ScheduleRepeatPatternOnce;
                case ScheduleRepeatPattern.Daily:
                    return Localized.ScheduleRepeatPatternDaily;
                case ScheduleRepeatPattern.Weekly:
                    return Localized.ScheduleRepeatPatternWeekly;
                case ScheduleRepeatPattern.Monthly:
                    return Localized.ScheduleRepeatPatternMonthly;
                case ScheduleRepeatPattern.Yearly:
                    return Localized.ScheduleRepeatPatternYearly;
                default:
                    throw new ArgumentOutOfRangeException(nameof(pattern), pattern, null);
            }
        }

        /// <summary>
        /// Creates a new instance of the <see cref="RepeatPatternRule"/> class.
        /// </summary>
        /// <returns> A new instance of the <see cref="RepeatPatternRule"/> class. </returns>
        protected virtual RepeatPatternRule CreateRule() => new();

        /// <summary>
        /// Creates a new instance of the <see cref="DailyPatternPicker"/> control.
        /// </summary>
        /// <returns> A new instance of the <see cref="DailyPatternPicker"/> control. </returns>
        protected virtual DailyPatternPicker CreateDailyPatternPicker() => new(data.Daily);

        /// <summary>
        /// Creates a new instance of the <see cref="OncePatternPicker"/> control.
        /// </summary>
        /// <returns> A new instance of the <see cref="OncePatternPicker"/> control. </returns>
        protected virtual OncePatternPicker CreateOncePatternPicker() => new(data.Once);

        /// <summary>
        /// Creates a new instance of the <see cref="WeeklyPatternPicker"/> control.
        /// </summary>
        /// <returns> A new instance of the <see cref="WeeklyPatternPicker"/> control. </returns>
        protected virtual WeeklyPatternPicker CreateWeeklyPatternPicker() => new(data.Weekly);

        /// <summary>
        /// Creates a new instance of the <see cref="MonthlyPatternPicker"/> control.
        /// </summary>
        /// <returns> A new instance of the <see cref="MonthlyPatternPicker"/> control. </returns>
        protected virtual MonthlyPatternPicker CreateMonthlyPatternPicker() => new(data.Monthly);

        /// <summary>
        /// Creates a new instance of the <see cref="YearlyPatternPicker"/> control.
        /// </summary>
        /// <returns> A new instance of the <see cref="YearlyPatternPicker"/> control. </returns>
        protected virtual YearlyPatternPicker CreateYearlyPatternPicker() => new(data.Yearly);

        /// <summary>
        /// Handles the ValueChanged event of the <see cref="StartPicker"/> control.
        /// </summary>
        protected virtual void OnStartPickerChanged(object? s, EventArgs e)
        {
            data.DoInsideSuspendedPropertyChanged(() =>
            {
                data.ValidFromDate = startPicker.MainControl.AsDateOnlyOrToday;
            });
        }

        /// <summary>
        /// Handles the ValueChanged event of the end date picker control.
        /// </summary>
        /// <param name="s"> The source of the event. </param>
        /// <param name="e"> The <see cref="EventArgs"/> instance containing the event data. </param>
        protected virtual void OnEndDatePickerChanged(object? s, EventArgs e)
        {
            data.ValidToDate = untilDatePicker.MainControl.AsDateOnlyOrToday;
        }

        /// <summary>
        /// Handles the ValueChanged event of the occurrence picker controlt
        /// </summary>
        /// <param name="s"> The source of the event. </param>
        /// <param name="e"> The <see cref="EventArgs"/> instance containing the event data. </param>
        protected virtual void OnOccurrencePickerValueChanged(object? s, EventArgs e)
        {
            data.OccurrenceCount = occurrencePicker.Value;
            UpdateOccurrenceText();
        }

        /// <summary>
        /// Handles the CheckedChanged event of the "Ends Never" radio button control.
        /// </summary>
        /// <param name="s"> The source of the event. </param>
        /// <param name="e"> The <see cref="EventArgs"/> instance containing the event data. </param>
        protected virtual void OnEndsNeverRadioChanged(object? s, EventArgs e)
        {
            if (endsNeverRadioButton.IsChecked)
            {
                data.EndCondition = RepeatPatternEndCondition.Never;
            }
        }

        /// <summary>
        /// Handles the CheckedChanged event of the "Ends On" radio button control.
        /// </summary>
        /// <param name="s"> The source of the event. </param>
        /// <param name="e"> The <see cref="EventArgs"/> instance containing the event data. </param>
        protected virtual void OnEndsOnRadioButton(object? s, EventArgs e)
        {
            if (untilRadioButton.IsChecked)
            {
                data.EndCondition = RepeatPatternEndCondition.OnDate;
            }
        }

        /// <summary>
        /// Handles the CheckedChanged event of the "Ends After Occurrence" radio button control.
        /// </summary>
        /// <param name="s"> The source of the event. </param>
        /// <param name="e"> The <see cref="EventArgs"/> instance containing the event data. </param>
        protected virtual void OnEndsAfterOccurrenceRadioChanged(object? s, EventArgs e)
        {
            if (endsAfterOccurrenceRadioButton.IsChecked)
            {
                data.EndCondition = RepeatPatternEndCondition.AfterOccurrence;
            }
        }

        /// <summary>
        /// Called when the interval picker changes the value.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void OnIntervalPickerValueChanged(object? sender, EventArgs e)
        {
            Value.Once.Interval = intervalPicker.Value;
        }
    }

    /// <summary>
    /// Represents a scrollable version of the <see cref="RepeatPatternPicker"/> control.
    /// </summary>
    public class ScrollableRepeatPatternPicker : ScrollViewer<RepeatPatternPicker>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ScrollableRepeatPatternPicker"/> class.
        /// </summary>
        public ScrollableRepeatPatternPicker()
        {
            ScrolledControl.HasBorder = false;
        }

        /// <summary>
        /// Occurs when the selected repeat pattern changes in the inner <see cref="RepeatPatternPicker"/> control.
        /// </summary>
        public event EventHandler? ValueChanged
        {
            add => ScrolledControl.ValueChanged += value;
            remove => ScrolledControl.ValueChanged -= value;
        }

        /// <summary>
        /// Gets the <see cref="RepeatPatternRule"/> instance representing
        /// the selected repeat pattern and its associated rules.
        /// </summary>
        public RepeatPatternRule Value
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
}
