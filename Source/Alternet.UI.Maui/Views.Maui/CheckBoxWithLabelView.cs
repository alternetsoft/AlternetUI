using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Maui.Extensions;

using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Alternet.Maui
{
    /// <summary>
    /// Represents a view that contains a checkbox and a label, allowing the user to toggle
    /// a boolean value and display associated text.
    /// </summary>
    public partial class CheckBoxWithLabelView : ContentView, Alternet.UI.IRaiseSystemColorsChanged
    {
        private readonly Switch checkBox;
        private readonly Label label;
        private readonly Grid grid;

        /// <summary>
        /// Defines bindable property for text.
        /// </summary>
        public static readonly BindableProperty TextProperty =
            BindableProperty.Create(
                nameof(Text),
                typeof(string),
                typeof(CheckBoxWithLabelView),
                string.Empty);

        /// <summary>
        /// Defines bindable property for checked state.
        /// </summary>
        public static readonly BindableProperty IsCheckedProperty =
            BindableProperty.Create(
                nameof(IsChecked),
                typeof(bool),
                typeof(CheckBoxWithLabelView),
                false,
                BindingMode.TwoWay);

        /// <summary>
        /// Gets or sets the text displayed next to the checkbox.
        /// </summary>
        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether the checkbox is checked.
        /// </summary>
        public bool IsChecked
        {
            get => (bool)GetValue(IsCheckedProperty);
            set => SetValue(IsCheckedProperty, value);
        }

        /// <summary>
        /// Gets inner <see cref="Switch"/> control.
        /// </summary>
        public Switch CheckBox => checkBox;

        /// <summary>
        /// Gets inner label control.
        /// </summary>
        public Label Label => label;

        /// <summary>
        /// Gets inner grid control.
        /// </summary>
        public Grid Container => grid;

        /// <summary>
        /// Gets or sets tooltip.
        /// </summary>
        public virtual object ToolTip
        {
            get
            {
                return ToolTipProperties.GetText(checkBox);
            }

            set
            {
                ToolTipProperties.SetText(checkBox, value);
                ToolTipProperties.SetText(label, value);
            }
        }

        /// <summary>
        /// Occurs when the checked state of the checkbox changes.
        /// </summary>
        public event EventHandler<CheckedChangedEventArgs>? CheckedChanged;

        /// <summary>
        /// Initializes a new instance of the <see cref="CheckBoxWithLabelView"/> class.
        /// </summary>
        public CheckBoxWithLabelView()
        {
            checkBox = new Switch();
            checkBox.SetBinding(Switch.IsToggledProperty,
                new Binding(nameof(IsChecked), source: this, mode: BindingMode.TwoWay));

            checkBox.Toggled += (s, e) =>
            {
                RaiseSystemColorsChanged();
                var args = new CheckedChangedEventArgs(e.Value);
                CheckedChanged?.Invoke(this, args);
            };

            label = new Label();

            label.SetBinding(Label.TextProperty,
                new Binding(nameof(Text), source: this));

            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (s, e) =>
            {
                IsChecked = !IsChecked;
            };

            label.GestureRecognizers.Add(tapGesture);

            checkBox.VerticalOptions = LayoutOptions.Center;
            checkBox.HorizontalOptions = LayoutOptions.Start;

            label.VerticalOptions = LayoutOptions.Center;
            label.HorizontalOptions = LayoutOptions.Start;
            label.LineBreakMode = LineBreakMode.WordWrap;

            Grid.SetColumn(checkBox, 1);
            Grid.SetRow(checkBox, 0);

            Grid.SetColumn(label, 0);
            Grid.SetRow(label, 0);

            grid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto },
                },

                ColumnSpacing = 5,

                Children =
                {
                    checkBox,
                    label,
                }
            };

            RaiseSystemColorsChanged();

            Content = grid;
        }

        /// <inheritdoc/>
        public void RaiseSystemColorsChanged()
        {
            if (Alternet.UI.App.IsAndroidOS)
            {
                var accentColor = Alternet.UI.ToggleSwitch.DefaultOnSwitchColor ?? Alternet.Drawing.DefaultColors.AccentColor;
                var isDark = Alternet.UI.App.IsDark;

                if (IsChecked)
                    checkBox.ThumbColor = accentColor.GetColor(isDark).ToMaui();
                else
                    checkBox.ThumbColor = Alternet.Drawing.Color.Gray.ToMaui();

                var backColor = isDark
                    ? Alternet.Drawing.Color.FromArgb(0xFF, 0x33, 0x33, 0x33)
                    : Alternet.Drawing.Color.FromArgb(0xFF, 0xDD, 0xDD, 0xDD);

                checkBox.OffColor = backColor.ToMaui();
                checkBox.OnColor = backColor.ToMaui();
            }
        }
    }
}