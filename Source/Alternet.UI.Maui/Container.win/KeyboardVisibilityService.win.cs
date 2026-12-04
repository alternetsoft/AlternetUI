using System;
using System.Collections.Generic;
using System.Text;

using Alternet.UI;

#if WINDOWS
using Windows.UI.ViewManagement;

namespace Alternet.Maui
{
    /// <summary>
    /// Provides functionality to monitor the visibility of the on-screen keyboard on Windows platforms.
    /// </summary>
    public partial class KeyboardVisibilityService : DisposableObject, IKeyboardVisibilityService, IDisposable
    {
        /// <inheritdoc/>
        public event EventHandler<KeyboardVisibleChangedEventArgs>? KeyboardVisibleChanged;

        /// <inheritdoc/>
        public virtual bool IsVisible { get; private set; }

        /// <inheritdoc/>
        public virtual double Height { get; private set; }

        private readonly InputPane? pane;

        /// <summary>
        /// Initializes a new instance of the <see cref="KeyboardVisibilityService"/> class.
        /// </summary>
        public KeyboardVisibilityService()
        {
            try
            {
                pane = InputPane.GetForCurrentView();
                pane.Showing += OnPaneShowing;
                pane.Hiding += OnPaneHiding;
            }
            catch
            {
            }
        }

        /// <summary>
        /// Raises the <see cref="KeyboardVisibleChanged"/> event with the specified event arguments.
        /// </summary>
        /// <param name="e">The event arguments. Optional. If not specified,
        /// defaults to the current keyboard visibility state.</param>
        public virtual void RaiseKeyboardVisibleChanged(KeyboardVisibleChangedEventArgs? e)
        {
            KeyboardVisibleChanged?.Invoke(this, e ?? new KeyboardVisibleChangedEventArgs(IsVisible, Height));
        }

        /// <inheritdoc/>
        protected override void DisposeManaged()
        {
            if (pane != null)
            {
                pane.Showing -= OnPaneShowing;
                pane.Hiding -= OnPaneHiding;
            }

            base.DisposeManaged();
        }

        /// <summary>
        /// Handles the <see cref="InputPane.Showing"/> event,
        /// indicating that the on-screen keyboard is about to be shown.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="args">The event data.</param>
        protected virtual void OnPaneShowing(InputPane sender, InputPaneVisibilityEventArgs args)
        {
            IsVisible = true;
            // OccludedRect.Height is in effective pixels; convert to DIPs if necessary
            var height = sender.OccludedRect.Height;
            Height = height;
            KeyboardVisibleChanged?.Invoke(this, new KeyboardVisibleChangedEventArgs(true, height));
        }

        /// <summary>
        /// Handles the <see cref="InputPane.Hiding"/> event,
        /// indicating that the on-screen keyboard is about to be hidden.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="args">The event data.</param>
        protected virtual void OnPaneHiding(InputPane sender, InputPaneVisibilityEventArgs args)
        {
            IsVisible = false;
            Height = 0;
            KeyboardVisibleChanged?.Invoke(this, new KeyboardVisibleChangedEventArgs(false, 0));
        }
    }
}

#endif
