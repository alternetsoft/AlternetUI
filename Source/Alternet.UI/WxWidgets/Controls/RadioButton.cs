using System;
using System.ComponentModel;

namespace Alternet.UI
{
    /// <summary>
    /// Enables the user to select a single option from a group of choices when
    /// paired with other <see cref="RadioButton"/> controls.
    /// </summary>
    /// <remarks>
    /// <para>
    /// When the user selects one radio button (also known as an option button)
    /// within a group, the others clear automatically.
    /// All <see cref="RadioButton"/> controls in a given container, such as a
    /// <see cref="Window"/>, constitute a group.
    /// To create multiple groups on one window, place each group in its own
    /// container, such as a <see cref="GroupBox"/>.
    /// </para>
    /// <para>
    /// <see cref="RadioButton"/> and <see cref="CheckBox"/> controls have a
    /// similar function: they offer choices a user can select or clear.
    /// The difference is that multiple <see cref="CheckBox"/> controls can be
    /// selected at the same time, but option buttons are mutually exclusive.
    /// </para>
    /// <para>
    /// Use the <see cref="IsChecked"/> property to get or set the state of a
    /// <see cref="RadioButton"/>.
    /// </para>
    /// <para>
    /// <see cref="RadioButton"/> works only on WxWidgets platform.
    /// For other platforms, use <see cref="XRadioButton"/> control instead.
    /// </para>
    /// </remarks>
    [ControlCategory(KnownControlCategory.Native)]
    public partial class RadioButton : ButtonBase, ICheckedProperty
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RadioButton"/> class.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public RadioButton(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RadioButton"/> class.
        /// </summary>
        public RadioButton()
        {
            ParentBackColor = true;
            ParentForeColor = true;
            HorizontalAlignment = HorizontalAlignment.Left;
            IsChecked = false;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RadioButton"/> class with the specified text.
        /// </summary>
        /// <param name="text"></param>
        public RadioButton(string text)
            : this()
        {
            Text = text;
        }

        /// <summary>
        /// Occurs when the value of the <see cref="IsChecked"/> property changes.
        /// </summary>
        public event EventHandler? CheckedChanged;

        /// <summary>
        /// Gets or sets a value indicating whether the control is checked.
        /// </summary>
        /// <value><c>true</c> if the radio button is checked; otherwise,
        /// <c>false</c>.</value>
        public virtual bool IsChecked
        {
            get
            {
                if (DisposingOrDisposed)
                    return false;
                return Handler.IsChecked;
            }

            set
            {
                if (DisposingOrDisposed)
                    return;
                if (IsChecked == value)
                    return;
                Handler.IsChecked = value;
                RaiseCheckedChanged();
            }
        }

        /// <summary>
        /// Gets a <see cref="IRadioButtonHandler"/> associated with this class.
        /// </summary>
        [Browsable(false)]
        public new IRadioButtonHandler Handler => (IRadioButtonHandler)base.Handler;

        [Browsable(false)]
        internal new string Title
        {
            get => base.Title;
            set => base.Title = value;
        }

        [Browsable(false)]
        internal new LayoutStyle? Layout
        {
            get => base.Layout;
            set => base.Layout = value;
        }

        bool ICheckedProperty.Checked { get => IsChecked; set => IsChecked = value; }

        /// <summary>
        /// Sets the value of the <see cref="IsChecked"/> property.
        /// </summary>
        /// <param name="isChecked">The new value.</param>
        public void SetChecked(bool isChecked)
        {
            IsChecked = isChecked;
        }

        /// <summary>
        /// Raises the <see cref="CheckedChanged"/> event and calls
        /// <see cref="OnCheckedChanged(EventArgs)"/>.
        /// </summary>
        public virtual void RaiseCheckedChanged()
        {
            if (DisposingOrDisposed)
                return;
            OnCheckedChanged(EventArgs.Empty);
            CheckedChanged?.Invoke(this, EventArgs.Empty);

            Post(() =>
            {
                if (IsChecked)
                {
                    foreach (var sinbling in Siblings)
                    {
                        if (sinbling is RadioButton radioButton)
                        {
                            radioButton.Handler.IsChecked = false;
                            radioButton.OnCheckedChanged(EventArgs.Empty);
                            radioButton.CheckedChanged?.Invoke(radioButton, EventArgs.Empty);
                        }
                    }
                }
            });
        }

        /// <inheritdoc/>
        protected override IControlHandler CreateHandler()
        {
            return new WxRadioButtonHandler();
        }

        /// <summary>
        /// Called when the value of the <see cref="IsChecked"/> property changes.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event
        /// data.</param>
        protected virtual void OnCheckedChanged(EventArgs e)
        {
        }
    }
}