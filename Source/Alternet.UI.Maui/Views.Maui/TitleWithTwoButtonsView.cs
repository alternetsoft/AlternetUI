#region Copyright (c) 2025 Alternet Software
/*
    AlterNET Code Editor Library

    Copyright (c) 2025 Alternet Software
    ALL RIGHTS RESERVED

    http://www.alternetsoft.com
    contact@alternetsoft.com
*/
#endregion Copyright (c) 2025 Alternet Software

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Maui.Extensions;

using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Alternet.Maui
{
    /// <summary>
    /// Implements title with label and two buttons.
    /// By default buttons are 'Settings' and 'Show keyboard'.
    /// </summary>
    public partial class TitleWithTwoButtonsView : BaseContentView
    {
        /// <summary>
        /// Gets or sets default padding for the buttons in the title view.
        /// </summary>
        public static Thickness DefaultButtonPadding = new(5, 5, 5, 5);

        /// <summary>
        /// Gets or sets default margin for the buttons in the title view.
        /// </summary>
        public static Thickness DefaultButtonMargin = new(5, 5, 5, 5);

        /// <summary>
        /// Gets or sets default margin for the grid in the title view.
        /// </summary>
        public static Thickness DefaultGridMargin = new(5, 5, 5, 5);

        private readonly Label label = new()
        {
            Margin = DefaultButtonMargin,
            FontAttributes = FontAttributes.Bold,
            VerticalTextAlignment = TextAlignment.Center,
        };

        private readonly ImageButton backButton = new()
        {
            Margin = DefaultButtonMargin,
            Padding = DefaultButtonPadding,
            IsVisible = true,
        };

        private readonly ImageButton settingsButton = new()
        {
            Margin = DefaultButtonMargin,
            Padding = DefaultButtonPadding,
            IsVisible = false,
        };

        private readonly ImageButton keyboardButton = new()
        {
            Margin = DefaultButtonMargin,
            Padding = DefaultButtonPadding,
            IsVisible = false,
        };

        private readonly Grid grid = new()
        {
            Margin = DefaultGridMargin,
        };

        static TitleWithTwoButtonsView()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TitleWithTwoButtonsView"/> class.
        /// </summary>
        public TitleWithTwoButtonsView()
        {
            BackButton.IsVisible = false;

            Grid.SetColumn(label, 1);
            Grid.SetColumn(backButton, 0);
            Grid.SetColumn(keyboardButton, 2);
            Grid.SetColumn(settingsButton, 3);

            grid.RowDefinitions = new()
            {
                new RowDefinition() { Height = new GridLength(1, GridUnitType.Star) },
            };

            grid.ColumnDefinitions = new()
            {
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) },
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) },
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Auto) },
            };

            grid.Children.Add(label);

            label.VerticalOptions = LayoutOptions.Center;

            ToolTipProperties.SetText(settingsButton, "Show settings");

            settingsButton.BorderWidth = 0;
            settingsButton.Aspect = Aspect.Center;
            settingsButton.HorizontalOptions = LayoutOptions.End;
            settingsButton.VerticalOptions = LayoutOptions.Center;

            ToolTipProperties.SetText(keyboardButton, "Toggle keyboard visibility");
            keyboardButton.Aspect = Aspect.Center;
            keyboardButton.BorderWidth = 0;
            keyboardButton.HorizontalOptions = LayoutOptions.End;
            keyboardButton.VerticalOptions = LayoutOptions.Center;

            ToolTipProperties.SetText(backButton, "Return to the previous page");
            backButton.Aspect = Aspect.Center;
            backButton.BorderWidth = 0;
            backButton.HorizontalOptions = LayoutOptions.End;
            backButton.VerticalOptions = LayoutOptions.Center;

            BackButton.Clicked += (s, e) =>
            {
                if (UseBackButtonDefaultAction)
                {
                    if (Navigation?.NavigationStack.Count > 1)
                        Navigation?.PopAsync();
                }
            };

            SetButtonImages();

            grid.Children.Add(settingsButton);
            grid.Children.Add(keyboardButton);
            grid.Children.Add(backButton);

            Content = grid;
        }

        /// <summary>
        /// Sets the images for the buttons in the title view.
        /// </summary>
        /// <param name="color">The color to apply to the images.</param>
        public virtual void SetButtonImages(Alternet.Drawing.Color? color = null)
        {
            int size = SimpleToolBarView.GetDefaultImageSize() + 8;

            Alternet.UI.MauiUtils
                .SetButtonImage(keyboardButton, Alternet.UI.KnownSvgImages.ImgKeyboard, size, color: color);
            Alternet.UI.MauiUtils
                .SetButtonImage(backButton, Alternet.UI.KnownSvgImages.ImgArrowLeft, size, color: color);
            Alternet.UI.MauiUtils
                .SetButtonImage(settingsButton, Alternet.UI.KnownSvgImages.ImgGear, size, color: color);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TitleWithTwoButtonsView"/> class
        /// with the specified parameters.
        /// </summary>
        /// <param name="title">Title text.</param>
        /// <param name="parentView">Parent view to which this title is attached.</param>
        public TitleWithTwoButtonsView(string title, VisualElement parentView)
            : this()
        {
            label.Text = title;
            if (Alternet.UI.App.IsWindowsOS)
                SetBinding(WidthRequestProperty, new Binding("Width", source: parentView));
        }

        /// <summary>
        /// Occurs when settings button is clicked.
        /// </summary>
        public event EventHandler? SettingsButtonClick
        {
            add
            {
                settingsButton.Clicked += value;
            }

            remove
            {
                settingsButton.Clicked -= value;
            }
        }

        /// <summary>
        /// Gets 'Show Settings' button.
        /// </summary>
        public ImageButton SettingsButton => settingsButton;

        /// <summary>
        /// Gets 'Back' button.
        /// </summary>
        public ImageButton BackButton => backButton;

        /// <summary>
        /// Gets 'Show Keyboard' button.
        /// </summary>
        public ImageButton KeyboardButton => keyboardButton;

        /// <summary>
        /// Gets or sets a value indicating whether the default action of the back button is used.
        /// </summary>
        public bool UseBackButtonDefaultAction { get; set; } = true;

        /// <summary>
        /// Gets label view which contains title text.
        /// </summary>
        public Label Label => label;
    }
}
