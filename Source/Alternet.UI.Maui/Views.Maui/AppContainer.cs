using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Alternet.Maui
{
    /// <summary>
    /// 
    /// </summary>
    public partial class AppContainer : Grid
    {
        private readonly AbsoluteLayout absoluteLayout = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="AppContainer"/> class.
        /// </summary>
        public AppContainer()
        {
            RowDefinitions =
            [
                new RowDefinition { Height = GridLength.Star },
            ];

            Grid.SetRow(absoluteLayout, 0);
            Add(absoluteLayout);
        }

        /// <summary>
        /// Gets the absolute layout.
        /// </summary>
        public AbsoluteLayout AbsoluteLayout => absoluteLayout;
    }
}
