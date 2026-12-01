using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a control that allows users to select a month and day.
    /// </summary>
    [ControlCategory(KnownControlCategory.DateTime)]
    public partial class MonthAndDayPicker : TransparentPanel, IReadOnlyProperty
    {
        /// <summary>
        /// The default margin between the label and the picker control.
        /// </summary>
        public static float DefaultLabelAndPickerMargin = 5;

        private readonly MonthPicker monthPicker = new();
        private readonly XIntPicker dayPicker = new();
        private readonly Label label = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="MonthAndDayPicker"/> class.
        /// </summary>
        public MonthAndDayPicker()
        {
            monthPicker.UseSingleBottomBorder();
            dayPicker.UseSingleBottomBorder();

            Layout = LayoutStyle.Horizontal;

            label.Visible = false;
            label.VerticalAlignment = VerticalAlignment.Center;
            label.MarginRight = DefaultLabelAndPickerMargin;
            label.InputTransparent = true;
            label.Parent = this;

            monthPicker.Parent = this;

            dayPicker.Minimum = 1;
            dayPicker.Maximum = 31;
            dayPicker.Parent = this;
        }

        /// <summary>
        /// Gets the <see cref="MonthPicker"/> control used for selecting the month.
        /// </summary>
        public MonthPicker MonthPicker => monthPicker;

        /// <summary>
        /// Gets the <see cref="XIntPicker"/> control used for selecting the day.
        /// </summary>
        public XIntPicker DayPicker => dayPicker;

        /// <summary>
        /// Gets the <see cref="Label"/> control used for displaying a label for the picker.
        /// </summary>
        public Label Label => label;

        /// <summary>
        /// Gets or sets a value indicating whether the control is read-only.
        /// </summary>
        public virtual bool ReadOnly
        {
            get => monthPicker.ReadOnly && dayPicker.ReadOnly;
            set
            {
                monthPicker.ReadOnly = value;
                dayPicker.ReadOnly = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the values of the month and day pickers are transparent.
        /// </summary>
        public virtual bool ValuesTransparent
        {
            get => monthPicker.TextTransparent;
            set
            {
                if (ValuesTransparent == value)
                    return;
                monthPicker.TextTransparent = value;
                dayPicker.TextPicker.TextTransparent = value;
            }
        }
    }
}
