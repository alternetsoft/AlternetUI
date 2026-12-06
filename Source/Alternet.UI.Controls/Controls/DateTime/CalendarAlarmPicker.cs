using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

using Alternet.UI.Localization;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a control that allows the user to select a calendar alarm.
    /// </summary>
    [ControlCategory(KnownControlCategory.DateTime)]
    public partial class CalendarAlarmPicker : TransparentPanel
    {
        /// <summary>
        /// Gets or sets the default visibility of the sound file picker
        /// in the <see cref="CalendarAlarmPicker"/> control.
        /// </summary>
        public static bool DefaultSoundFilePickerVisible = true;

        /// <summary>
        /// Gets or sets the default distance between controls in the <see cref="CalendarAlarmPicker"/> control.
        /// </summary>
        public static float DefaultControlDistance = 5;

        /// <summary>
        /// Gets or sets the default minimum width for the controls in the <see cref="CalendarAlarmPicker"/> control.
        /// </summary>
        public static float DefaultMinControlWidth = 200;

        /// <summary>
        /// Gets or sets the default initial folder for sound files
        /// in the <see cref="CalendarAlarmPicker"/> control.
        /// If this property is not set, on Windows it defaults to the Media folder.
        /// </summary>
        public static string? DefaultSoundsInitialFolder;

        private readonly CalendarAlarmInfo data;
        private readonly FileNamePicker soundFilePicker = new();
        private readonly TimePeriodPicker timePeriodPicker = new();
        private readonly PictureBox periodImage = new();
        private readonly PictureBox soundImage = new();
        private readonly ToggleSwitch playSoundCheckBox = new(CommonStrings.Default.PlaySound);

        private bool valueChanging;
        private bool valuesTransparent = false;

        private readonly TransparentPanel periodRowPanel = new()
        {
            Layout = LayoutStyle.Horizontal,
        };

        private readonly TransparentPanel playCheckBoxRowPanel = new()
        {
            Layout = LayoutStyle.Horizontal,
        };

        private readonly TransparentPanel soundRowPanel = new()
        {
            Layout = LayoutStyle.Horizontal,
        };

        static CalendarAlarmPicker()
        {
            if (App.IsMaui)
            {
                DefaultSoundFilePickerVisible = false;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarAlarmPicker"/> class
        /// with the specified <see cref="CalendarAlarmInfo"/> data.
        /// </summary>
        /// <param name="data"></param>
        public CalendarAlarmPicker(CalendarAlarmInfo data)
        {
            soundRowPanel.Visible = DefaultSoundFilePickerVisible;

            soundFilePicker.UseSingleBottomBorder();
            timePeriodPicker.UseSingleBottomBorder();

            Layout = LayoutStyle.Vertical;

            this.data = data;
            data.PropertyChanged += (s, e) => OnValueChanged(e);
            
            soundFilePicker.OpenFileProps.Filter = FileMaskUtils.FileDialogFilterSoundFiles;
            soundFilePicker.OpenFileProps.Title = CommonStrings.Default.WindowTitleSelectSoundFile;
            soundFilePicker.HorizontalAlignment = HorizontalAlignment.Fill;

            periodImage.SvgImage = KnownSvgImages.ImgHourglass;
            periodImage.MarginRight = DefaultControlDistance;
            soundImage.SvgImage = KnownSvgImages.ImgHeadphones;
            soundImage.MarginRight = DefaultControlDistance;

            periodImage.Parent = periodRowPanel;
            soundImage.Parent = soundRowPanel;

            timePeriodPicker.AddNoneItem(Localized.CalendarItemLabelDontRemindMe);
            timePeriodPicker.SetItemText(TimeSpan.Zero, Localized.CalendarItemLabelAtTimeOfEvent);

            timePeriodPicker.SetItemTextFormat(Localized.CalendarItemAlarmTimePeriodFormat);

            timePeriodPicker.HorizontalAlignment = HorizontalAlignment.Fill;
            timePeriodPicker.Parent = periodRowPanel;
            soundFilePicker.Parent = soundRowPanel;

            soundFilePicker.MainControl.EmptyTextHint = CommonStrings.Default.DefaultSound;
            soundFilePicker.MainControl.IsEditable = false;

            soundFilePicker.AddClearButton();

            soundFilePicker.MinWidth = DefaultMinControlWidth;
            timePeriodPicker.MinWidth = DefaultMinControlWidth;

            var initialFolder = DefaultSoundsInitialFolder;

            if (App.IsWindowsOS)
            {
                initialFolder ??= MswUtils.GetMediaFolder();
            }

            soundFilePicker.OpenFileProps.InitialDirectory = initialFolder;

            periodRowPanel.HorizontalAlignment = HorizontalAlignment.Fill;
            periodRowPanel.MarginBottom = DefaultControlDistance;

            playSoundCheckBox.Parent = playCheckBoxRowPanel;
            playSoundCheckBox.PaddingLeft = 0;

            playCheckBoxRowPanel.HorizontalAlignment = HorizontalAlignment.Fill;

            soundRowPanel.MarginTop = DefaultControlDistance;
            soundRowPanel.HorizontalAlignment = HorizontalAlignment.Fill;

            periodRowPanel.Parent = this;
            soundRowPanel.Parent = this;
            playCheckBoxRowPanel.Parent = this;

            ValueToControls();

            timePeriodPicker.ValueChanged += OnTimePeriodPickerChanged;
            playSoundCheckBox.CheckedChanged += OnPlaySoundCheckBoxChanged;
            soundFilePicker.MainControl.TextChanged += OnSoundFilePickerTextChanged;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarAlarmPicker"/> class.
        /// </summary>
        public CalendarAlarmPicker()
            : this(new ())
        {
        }

        /// <summary>
        /// Occurs when the <see cref="Value"/> property changes.
        /// </summary>
        public event EventHandler? ValueChanged;

        /// <summary>
        /// Gets the <see cref="FileNamePicker"/> control used for
        /// selecting a sound file in the <see cref="CalendarAlarmPicker"/>.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FileNamePicker SoundFilePicker => soundFilePicker;

        /// <summary>
        /// Gets the <see cref="TimePeriodPicker"/> control used for selecting
        /// a time period in the <see cref="CalendarAlarmPicker"/>.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TimePeriodPicker TimePeriodPicker => timePeriodPicker;

        /// <summary>
        /// Gets the <see cref="PictureBox"/> control that displays the
        /// period image in the <see cref="CalendarAlarmPicker"/>.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PictureBox PeriodImage => periodImage;

        /// <summary>
        /// Gets the <see cref="PictureBox"/> control that displays
        /// the sound image in the <see cref="CalendarAlarmPicker"/>.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PictureBox SoundImage => soundImage;

        /// <summary>
        /// Gets or sets a value indicating whether the values of the controls
        /// in the <see cref="CalendarAlarmPicker"/> are transparent.
        /// </summary>
        public virtual bool ValuesTransparent
        {
            get => valuesTransparent;
            set
            {
                if (valuesTransparent == value)
                    return;
                valuesTransparent = value;
                timePeriodPicker.TextTransparent = value;
                soundFilePicker.MainControl.TextTransparent = value;
            }
        }

        /// <summary>
        /// Gets the <see cref="XCheckBox"/> control that allows users to enable or disable sound playback.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public XCheckBox PlaySoundCheckBox => playSoundCheckBox;

        /// <summary>
        /// Gets the first row panel of the <see cref="CalendarAlarmPicker"/>,
        /// which contains the period image and time period picker.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TransparentPanel PeriodRowPanel => periodRowPanel;

        /// <summary>
        /// Gets the second row panel of the <see cref="CalendarAlarmPicker"/>, which contains the play sound checkbox.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TransparentPanel PlayCheckBoxRowPanel => playCheckBoxRowPanel;

        /// <summary>
        /// Gets the third row panel of the <see cref="CalendarAlarmPicker"/>,
        /// which contains the sound image and sound file picker.
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TransparentPanel SoundRowPanel => soundRowPanel;

        /// <summary>
        /// Gets or sets the <see cref="CalendarAlarmInfo"/> data of the <see cref="CalendarAlarmPicker"/> control.
        /// </summary>
        public virtual CalendarAlarmInfo Value
        {
            get => data;
            set
            {
                data.Assign(value);
            }
        }

        /// <summary>
        /// Updates the controls in the <see cref="CalendarAlarmPicker"/> to reflect the current <see cref="Value"/>.
        /// </summary>
        public virtual void ValueToControls()
        {
            playSoundCheckBox.Checked = data.PlaySound;            
            soundFilePicker.MainControl.Text = data.SoundPath ?? string.Empty;
            soundFilePicker.IsEnabled = data.PlaySound;
            soundImage.IsEnabled = data.PlaySound;

            if (data.Enabled)
            {
                timePeriodPicker.Value = new(data.Advance);
            }
            else
            {
                timePeriodPicker.Value = TimePeriod.None;
            }
        }

        /// <summary>
        /// Called when the value of the <see cref="TimePeriodPicker"/> changes.
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void OnTimePeriodPickerChanged(object? s, EventArgs e)
        {
            var value = timePeriodPicker.Value;
            data.Advance = value.Value ?? TimeSpan.Zero;
            data.Enabled = !value.IsNull;
        }

        /// <summary>
        /// Called when the value of the <see cref="PlaySoundCheckBox"/> changes.
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void OnPlaySoundCheckBoxChanged(object? s, EventArgs e)
        {
            data.PlaySound = playSoundCheckBox.Checked;
        }

        /// <summary>
        /// Called when the text of the <see cref="SoundFilePicker"/> changes.
        /// </summary>
        /// <param name="s">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected virtual void OnSoundFilePickerTextChanged(object? s, EventArgs e)
        {
            data.SoundPath = soundFilePicker.MainControl.Text;
        }

        /// <summary>
        /// Raises the <see cref="ValueChanged"/> event when the <see cref="Value"/> property changes.
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnValueChanged(PropertyChangedEventArgs e)
        {
            if (valueChanging)
                return;

            valueChanging = true;
            try
            {
                ValueToControls();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
            finally
            {
                valueChanging = false;
            }
        }
    }
}
