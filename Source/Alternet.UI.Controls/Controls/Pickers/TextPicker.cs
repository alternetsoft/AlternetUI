using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

using Alternet.Drawing;
using Alternet.UI.Localization;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a generic control that allows to edit text.
    /// This is different from <see cref="TextBox"/> control, which is a native control of the operating system.
    /// <see cref="TextPicker"/> is derived from <see cref="SpeedButton"/> and creates a text editing interface
    /// when it is clicked or activated. This allows to use <see cref="TextPicker"/> in toolbars
    /// and other places where a native control cannot be used.
    /// </summary>
    /// <remarks>
    /// This control also has a drop down list box, which allows to select items
    /// from the list or enter a new value. The list box is shown as a popup window when
    /// the user clicks on the drop down button which is hidden by default.
    /// </remarks>
    [ControlCategory(KnownControlCategory.Common)]
    public partial class TextPicker : EditableListPicker
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TextPicker"/> class.
        /// </summary>
        public TextPicker()
        {
            ImageVisible = false;
        }
    }

    /// <summary>
    /// Represents a generic control that allows to edit text and has an image as a label.
    /// </summary>
    [ControlCategory(KnownControlCategory.Editors)]
    public partial class TextPickerAndImage : GenericControlAndImage<TextPicker>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TextPickerAndImage"/> class
        /// </summary>
        public TextPickerAndImage()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TextPickerAndImage"/> class
        /// with the specified image which is displayed as a label.
        /// </summary>
        /// <param name="image">The image to display as a label.</param>
        public TextPickerAndImage(SvgImage? image)
        {
            Label.SvgImage = image;
        }
    }

    /// <summary>
    /// Represents a generic control that allows to edit text and has an image as a label.
    /// </summary>
    [ControlCategory(KnownControlCategory.Editors)]
    public partial class MultilineTextPickerAndImage : GenericControlAndImage<MultilineTextPicker>
    {
        /// <summary>
        /// Gets the default top margin for the image in the <see cref="MultilineTextPickerAndImage"/> control.
        /// </summary>
        public static float DefaultImageMarginTopIncrement => 4;

        /// <summary>
        /// Initializes a new instance of the <see cref="MultilineTextPickerAndImage"/> class
        /// </summary>
        public MultilineTextPickerAndImage()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultilineTextPickerAndImage"/> class
        /// with the specified image which is displayed as a label.
        /// </summary>
        /// <param name="image">The image to display as a label.</param>
        public MultilineTextPickerAndImage(SvgImage? image)
            : this()
        {
            Label.SvgImage = image;
        }

        /// <inheritdoc/>
        protected override void Initialize()
        {
            base.Initialize();
            Label.VerticalAlignment = VerticalAlignment.Top;
            Label.MarginTop += DefaultImageMarginTopIncrement;
        }
    }

    /// <summary>
    /// Represents a generic control that allows to edit text and has a button.
    /// </summary>
    public partial class TextPickerAndButton : GenericControlAndButton<TextPicker>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TextPickerAndButton"/> class
        /// with the specified type of the main child control.
        /// </summary>
        public TextPickerAndButton(Type? typeOfControl)
            : base(typeOfControl)
        {
            MainControl.ValueHelper.ValidatorReporter = InnerPicture;
            MainControl.TextChanged += OnMainControlTextChanged;
            MainControl.ValueHelper.AutoShowError = true;
            MainControl.VerticalAlignment = VerticalAlignment.Center;
            AutoBackColor = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TextPickerAndButton"/> class.
        /// </summary>
        public TextPickerAndButton()
            : this(typeOfControl: null)
        {
        }

        /// <summary>
        /// Occurs when the <see cref="IsEditable"/> property value changes.
        /// </summary>
        public event EventHandler? IsEditableChanged;

        /// <summary>
        /// Gets main child control.
        /// </summary>
        [Browsable(false)]
        public new TextPicker MainControl => (TextPicker)base.MainControl;

        /// <summary>
        /// Gets or sets <see cref="AbstractControl.Text"/> property of the main child control.
        /// </summary>
        [Browsable(true)]
        public override string Text
        {
            get
            {
                return TextBox.Text;
            }

            set
            {
                TextBox.Text = value;
            }
        }

        /// <summary>
        /// Gets or sets empty text hint displayed in the control when the text is empty.
        /// </summary>
        public string? EmptyTextHint
        {
            get => TextBox.EmptyTextHint;
            set => TextBox.EmptyTextHint = value;
        }

        /// <summary>
        /// Gets or sets whether error reporter is automatically shown/hidden when
        /// error state is changed.
        /// </summary>
        public virtual bool AutoShowError
        {
            get => MainControl.ValueHelper.AutoShowError;

            set
            {
                MainControl.ValueHelper.AutoShowError = value;
            }
        }

        /// <summary>
        /// Gets or sets a value that enables or disables editing of the text in
        /// text box area of the control.
        /// </summary>
        /// <value><c>true</c> if the text in the control can be edited;
        /// otherwise <c>false</c>.</value>
        [Category(KnownMemberCategory.Appearance)]
        [DefaultValue(true)]
        public virtual bool IsEditable
        {
            get
            {
                return !UseSubstituteControl;
            }

            set
            {
                if (IsEditable == value)
                    return;
                UseSubstituteControl = !value;
                IsEditableChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Gets or sets a value specifying the style of the control.
        /// </summary>
        /// <returns>
        /// One of the <see cref="ComboBoxStyle" /> values.
        /// </returns>
        [Category(KnownMemberCategory.Appearance)]
        [DefaultValue(ComboBoxStyle.DropDown)]
        [RefreshProperties(RefreshProperties.Repaint)]
        [Browsable(false)]
        public virtual ComboBoxStyle DropDownStyle
        {
            get
            {
                if (IsEditable)
                    return ComboBoxStyle.DropDown;
                else
                    return ComboBoxStyle.DropDownList;
            }

            set
            {
                if (DropDownStyle == value)
                    return;
                switch (value)
                {
                    case ComboBoxStyle.DropDown:
                        IsEditable = true;
                        break;
                    case ComboBoxStyle.DropDownList:
                        IsEditable = false;
                        break;
                }
            }
        }

        /// <summary>
        /// Gets main child control, same as <see cref="MainControl"/>.
        /// </summary>
        [Browsable(false)]
        public TextPicker TextBox => (TextPicker)base.MainControl;

        /// <summary>
        /// Gets whether <see cref="Text"/> is null or empty.
        /// </summary>
        [Browsable(false)]
        public virtual bool IsNullOrEmpty => string.IsNullOrEmpty(Text);

        /// <summary>
        /// Gets whether <see cref="Text"/> is null or white space.
        /// </summary>
        [Browsable(false)]
        public virtual bool IsNullOrWhiteSpace => string.IsNullOrWhiteSpace(Text);

        /// <summary>
        /// Gets or sets init arguments which are used when <see cref="InputType"/>
        /// property is assigned.
        /// </summary>
        [Browsable(false)]
        public virtual TextBoxInitializeEventArgs? InputTypeArgs
        {
            get => TextBox.ValueHelper.InputTypeArgs;
            set => TextBox.ValueHelper.InputTypeArgs = value;
        }

        /// <summary>
        /// Gets or sets input type. Default is Null.
        /// </summary>
        public virtual KnownInputType? InputType
        {
            get
            {
                return TextBox.ValueHelper.InputType;
            }

            set
            {
                TextBox.ValueHelper.InputType = value;
            }
        }

        /// <summary>
        /// Initializes this control for the filter editing.
        /// </summary>
        public virtual void InitFilterEdit(
            SvgImage? image = null,
            string? emptyTextHint = null,
            UI.KnownButton? clearButton = null)
        {
            InitWithImageAndClearButton(
                image ?? KnownSvgImages.ImgFilter,
                emptyTextHint ?? EmptyTextHints.FilterEdit,
                clearButton);
        }

        /// <summary>
        /// Initializes the control with a specified image and configures a clear button,
        /// setting the provided hint text for empty input.
        /// </summary>
        /// <remarks>When the button is clicked, the text box is cleared and focus is set to the text box.
        /// The clear button is positioned on the right side of the control.</remarks>
        /// <param name="clearButton">The button to use for clearing the text box. If null,
        /// a default cancel button is used.</param>
        /// <param name="image">The SVG image to display on the left side of the control.</param>
        /// <param name="emptyTextHint">The hint text to display in the text box when it is empty.
        /// Provides guidance to the user about the expected
        /// input.</param>
        public virtual void InitWithImageAndClearButton(
            SvgImage image,
            string emptyTextHint,
            UI.KnownButton? clearButton = null)
        {
            TextBox.IsPassword = false;
            TextBox.EmptyTextHint = emptyTextHint;

            IsToolTipShownOnInnerPictureClick = false;
            IsButtonLeft = false;

            InnerPictureToolTipMessageIcon = null;
            InnerPictureSvg = image;
            InnerPicture.Dock = DockStyle.LeftAutoSize;
            InnerPicture.Margin = TextBoxUtils.GetInnerTextBoxPictureMargin(isRight: false);
            InnerPictureVisible = true;
            InnerPictureImageVisible = true;
            InnerPicture.CanSelect = true;

            var button = SetSingleButton(clearButton ?? UI.KnownButton.TextBoxClear);

            if (button is not null)
            {
                button.ToolTip = CommonStrings.Default.ButtonClear;

                ButtonClick -= OnClearButtonClick;
                ButtonClick += OnClearButtonClick;

                TextBox.TextChanged -= OnTextChanged;
                TextBox.TextChanged += OnTextChanged;

                UpadateButtonVisibility();

                void OnTextChanged(object? s, EventArgs e)
                {
                    Post(() =>
                    {
                        UpadateButtonVisibility();
                    });
                }

                void UpadateButtonVisibility()
                {
                    button.Visible = !string.IsNullOrEmpty(TextBox.Text);
                }

                void OnClearButtonClick(object? s, ControlAndButtonClickEventArgs e)
                {
                    if (e.ButtonId != button.UniqueId)
                        return;

                    MainControl.CancelEdit();
                    Text = string.Empty;
                }
            }
        }

        /// <summary>
        /// Adds a clear button to the control, which clears the text in the main child control when clicked.
        /// </summary>
        /// <param name="clearButton">The button to use for clearing the text box.
        /// If null, a default cancel button is used.</param>
        public virtual SpeedButton AddClearButton(UI.KnownButton? clearButton = null)
        {
            var button = AddButton(clearButton ?? UI.KnownButton.TextBoxClear, OnClearButtonClick);
            return button;

            void OnClearButtonClick(object? s, EventArgs e)
            {
                MainControl.CancelEdit();
                Text = string.Empty;
            }
        }

        /// <summary>
        /// Initializes this control for the search text editing.
        /// </summary>
        /// <param name="image">The search image to display on the left side of the control.</param>
        /// <param name="emptyTextHint">The hint text to display when the text box is empty.</param>
        /// <param name="clearButton">The button to use for clearing the text box.</param>
        public virtual void InitSearchEdit(
            SvgImage? image = null,
            string? emptyTextHint = null,
            UI.KnownButton? clearButton = null)
        {
            InitWithImageAndClearButton(
                image ?? KnownSvgImages.ImgSearch, emptyTextHint ?? EmptyTextHints.FindEdit, clearButton);
        }

        /// <summary>
        /// Sets appropriate error text using the specified parameters.
        /// </summary>
        /// <param name="typeCode">The numeric type code.</param>
        /// <param name="prm">The additional parameters.</param>
        public virtual void SetErrorText(
            NumericTypeCode typeCode,
            InitAsNumericEditParams? prm = null)
        {
            if (AssemblyUtils.IsTypeCodeFloat((TypeCode)typeCode))
            {
                if (prm?.UnsignedFloat ?? false)
                {
                    TextBox.ValueHelper.SetErrorText(ValueValidatorKnownError.UnsignedFloatIsExpected);
                }
                else
                {
                    TextBox.ValueHelper.SetErrorText(ValueValidatorKnownError.FloatIsExpected);
                }
            }
            else
            {
                if (AssemblyUtils.IsTypeCodeUnsignedInt((TypeCode)typeCode))
                {
                    TextBox.ValueHelper.SetErrorText(ValueValidatorKnownError.UnsignedNumberIsExpected);
                }
                else
                {
                    TextBox.ValueHelper.SetErrorText(ValueValidatorKnownError.NumberIsExpected);
                }
            }
        }

        /// <summary>
        /// Initializes this control as a numeric editor with the specified parameters.
        /// </summary>
        /// <param name="typeCode">The numeric type code.</param>
        /// <param name="prm">The additional parameters.</param>
        public virtual void InitAsNumericEdit(
            NumericTypeCode typeCode,
            InitAsNumericEditParams? prm = null)
        {
            var type = AssemblyUtils.TypeFromTypeCode((TypeCode)typeCode);

            TextBox.ValueHelper.Options |= TextBoxOptions.DefaultValidation;
            TextBox.ValueHelper.DataType = type;
            if (prm?.UseCharValidator ?? false)
                CharValidator = Alternet.UI.CharValidator.CreateValidator(type);

            SetErrorText(typeCode, prm);
        }

        /// <summary>
        /// Initializes this control as the <see cref="int"/> editor.
        /// </summary>
        /// <param name="useCharValidator"></param>
        public virtual void InitAsInt32Edit(bool useCharValidator = false)
        {
            TextBox.ValueHelper.Options |= TextBoxOptions.DefaultValidation;
            TextBox.ValueHelper.DataType = typeof(int);
            if (useCharValidator)
                TextBox.ValueHelper.UseCharValidator<int>();
            TextBox.ValueHelper.SetErrorText(ValueValidatorKnownError.NumberIsExpected);
        }

        /// <summary>
        /// Initializes this control for the password editing.
        /// </summary>
        public virtual void InitPasswordEdit()
        {
            TextBox.IsPassword = true;
            SetSingleButton(UI.KnownButton.TextBoxShowPassword);
            TextBox.EmptyTextHint = EmptyTextHints.PasswordEdit;
            IsButtonLeft = false;

            void TogglePasswordButtonClick(object? s, EventArgs e)
            {
                TextBox.IsPassword = !TextBox.IsPassword;
                if (TextBox.IsPassword)
                {
                    this.ButtonOverride = UI.KnownButton.TextBoxShowPassword;
                }
                else
                {
                    this.ButtonOverride = UI.KnownButton.TextBoxHidePassword;
                }
            }

            this.ButtonClick -= TogglePasswordButtonClick;
            this.ButtonClick += TogglePasswordButtonClick;
        }

        /// <inheritdoc/>
        protected override GenericControl CreateControl(Type? typeOfControl)
        {
            if (typeOfControl != null)
            {
                if (Activator.CreateInstance(typeOfControl) is TextPicker result)
                    return result;
            }

            return new TextPicker();
        }

        /// <summary>
        /// Called when text is changed in the main child control.
        /// </summary>
        protected virtual void MainControlTextChanged()
        {
            OnTextChanged(EventArgs.Empty);
        }

        private void OnMainControlTextChanged(object? sender, EventArgs e)
        {
            MainControlTextChanged();
        }

        /// <summary>
        /// Defines configuration parameters for initializing a numeric editing control.
        /// Used to customize behavior such as validation logic and numeric format constraints.
        /// </summary>
        public struct InitAsNumericEditParams
        {
            /// <summary>
            /// Gets the default instance of <see cref="InitAsNumericEditParams"/>.
            /// </summary>
            public static readonly InitAsNumericEditParams Default = new();

            /// <summary>
            /// Indicates whether the numeric control should accept only unsigned
            /// floating-point values (i.e. no negative sign).
            /// </summary>
            public bool UnsignedFloat;

            /// <summary>
            /// Determines whether character-level input validation should be applied
            /// during editing.
            /// For example, restricts input to digits and a single decimal separator.
            /// </summary>
            public bool UseCharValidator;

            /// <summary>
            /// Initializes a new instance of the <see cref="InitAsNumericEditParams"/>
            /// structure with default settings.
            /// </summary>
            public InitAsNumericEditParams()
            {
            }

            /// <summary>
            /// Gets <see cref="InitAsNumericEditParams"/> with the specified value
            /// of the <see cref="UseCharValidator"/> property.
            /// </summary>
            /// <param name="useCharValidator">Value of the
            /// <see cref="UseCharValidator"/> property.</param>
            /// <returns></returns>
            public static InitAsNumericEditParams WithCharValidator(bool useCharValidator)
            {
                if (useCharValidator)
                {
                    return new()
                    {
                        UseCharValidator = true,
                    };
                }
                else
                {
                    return Default;
                }
            }
        }
    }

    /// <summary>
    /// Represents a generic control that allows to edit search text.
    /// Search image is shown on the left side of the control
    /// and a clear button is shown on the right side of the control.
    /// </summary>
    [ControlCategory(KnownControlCategory.Editors)]
    public class SearchTextPicker : TextPickerAndButton
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SearchTextPicker"/> class.
        /// </summary>
        public SearchTextPicker()
        {
            InnerOuterBorder = InnerOuterSelector.Outer;
            RoundCorners();
            HasBorder = true;
            IgnoreTransparency = true;
            InitSearchEdit();
        }
    }
}
