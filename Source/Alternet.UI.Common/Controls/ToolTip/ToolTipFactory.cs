using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a method that retrieves the tooltip content for a specified control.
    /// </summary>
    /// <param name="control">The control for which to obtain the tooltip content.
    /// Can be null to indicate no control is specified.</param>
    /// <param name="defaultToolTip">The default tooltip content to use if no custom tooltip is provided.</param>
    /// <returns>An object representing the tooltip content for the specified control,
    /// or null if no tooltip is available.</returns>
    public delegate object? GetControlToolTipDelegate(AbstractControl control, object? defaultToolTip);

    /// <summary>
    /// Contains static methods and properties which allow to change tooltips behavior.
    /// </summary>
    public static class ToolTipFactory
    {
        /// <summary>
        /// Gets or sets the delegate used to provide a custom tooltip for controls.
        /// </summary>
        /// <remarks>Assign this property to override the default tooltip behavior for controls. If not
        /// set, the standard tooltip logic is used. This property is typically used to supply context-specific or
        /// dynamic tooltip content at runtime.</remarks>
        public static GetControlToolTipDelegate? GetControlToolTipOverride { get; set; }

        private static IToolTipFactoryHandler? handler;
        private static WeakReferenceValue<AbstractControl> lastContainerWithToolTip = new();
        private static WeakReferenceValue<AbstractControl> lastControlWithToolTip = new();
        private static ObjectUniqueId? lastToolTipId;
        private static IControlNotification? notification;

        /// <summary>
        /// Occurs when an overlay tooltip is about to be displayed, allowing
        /// subscribers to modify, suppress or show the tooltip.
        /// </summary>
        /// <remarks>This event is triggered before an overlay tooltip is shown.
        /// Subscribers can handle the event to customize the tooltip's content,
        /// show it in a different way, or prevent
        /// it from being displayed by setting the <see cref="HandledEventArgs.Handled"/>
        /// property to <see langword="true"/>.</remarks>
        public static event EventHandler<HandledEventArgs<ShowInOverlayParams>>? OverlayToolTipShowing;

        /// <summary>
        /// Occurs when the overlay tooltip should be hidden.
        /// </summary>
        /// <remarks>This event is triggered to notify subscribers that the overlay tooltip
        /// should be removed from view. Subscribers can handle this event to perform
        /// any necessary cleanup or UI updates related to the tooltip.</remarks>
        public static event EventHandler? OverlayToolTipHide;

        /// <summary>
        /// Gets or sets font used for overlay tooltips.
        /// If <see langword="null"/> (default) is specified,
        /// <see cref="AbstractControl.DefaultFont"/> is used.
        /// </summary>
        public static Font? OverlayToolTipFont { get; set; }

        /// <summary>
        /// Gets or sets the offset, in dips, applied to the position of overlay tooltips.
        /// </summary>
        public static int OverlayToolTipOffset { get; set; } = 16;

        /// <summary>
        /// Gets or sets the last <see cref="UserControl"/> that displayed a tooltip.
        /// Typically, this property is managed internally and should not be changed manually.
        /// </summary>
        public static AbstractControl? LastContainerWithToolTip
        {
            get => lastContainerWithToolTip.Value;
            set => lastContainerWithToolTip.Value = value;
        }

        /// <summary>
        /// Gets or sets the last control that displayed a tooltip.
        /// Typically, this property is managed internally and should not be changed manually.
        /// </summary>
        public static AbstractControl? LastControlWithToolTip
        {
            get => lastControlWithToolTip.Value;
            set => lastControlWithToolTip.Value = value;
        }

        /// <summary>
        /// Gets or sets the unique identifier of the last tooltip displayed.
        /// Typically, this property is managed internally and should not be changed manually.
        /// </summary>
        public static ObjectUniqueId? LastToolTipId
        {
            get => lastToolTipId;
            set => lastToolTipId = value;
        }

        /// <summary>
        /// Gets or sets handler.
        /// </summary>
        public static IToolTipFactoryHandler Handler
        {
            get => handler ??= App.Handler?.CreateToolTipFactoryHandler() ?? new DummyToolTipFactoryHandler();

            set => handler = value;
        }

        /// <summary>
        /// Hides all currently displayed tooltips, including those shown in overlays and global tooltips.
        /// This method only hides tooltips that are shown by the library and does not affect tooltips
        /// displayed by the operating system.
        /// </summary>
        public static void HideToolTips()
        {
            ToolTipFactory.HideLastShownInOverlay();
            ToolTipWindow.HideGlobalToolTip();
        }

        /// <summary>
        /// Hides the last tooltip displayed in the overlay, if one is currently shown.
        /// Do not call this method directly; use <see cref="ToolTipFactory.HideToolTips"/> instead.
        /// </summary>
        /// <remarks>This method removes the overlay associated with the last shown tooltip
        /// and resets the internal state tracking the tooltip and its associated control.
        /// If no tooltip is currently shown, the method has no effect.</remarks>
        public static void HideLastShownInOverlay()
        {
            OverlayToolTipHide?.Invoke(null, EventArgs.Empty);

            var lastControl = LastContainerWithToolTip;

            if (lastControl is not null)
            {
                lastControl.RemoveOverlay(LastToolTipId);
                LastContainerWithToolTip = null;
            }

            LastControlWithToolTip = null;
            LastToolTipId = null;
        }

        /// <summary>
        /// Binds tooltips to overlay controls, enabling the display of tooltips
        /// for controls within an overlay container.
        /// </summary>
        /// <remarks>This method sets up a global notification mechanism to handle
        /// tooltip display for controls. When a control is hovered over, the tooltip
        /// is displayed in an overlay if the control is part of an overlay container.
        /// If the control is not part of an overlay container, any previously shown tooltip in the
        /// overlay is hidden.</remarks>
        public static void BindOverlayToolTips()
        {
            if (notification != null)
                return;

            var subscriber = new ControlSubscriber();
            notification = subscriber;

            subscriber.AfterControlMouseMove += (s, e) =>
            {
                if (LastControlWithToolTip == s)
                    return;
                ToolTipFactory.HideToolTips();
            };

            subscriber.AfterControlMouseHover += (s, e) =>
            {
                if (s is not AbstractControl control)
                    return;

                if (!control.ShowToolTipOnMouseHover)
                    return;

                var overlayParent = ControlUtils.GetParentPlatformUserControl(control);

                var toolTip = ToolTipFactory.GetControlToolTip(control);

                if (toolTip is not null)
                {
                    if (overlayParent is not null)
                    {
                        if (App.IsMaui)
                        {
                            ControlFactory.PopupEntryHandler?.CloseAllPopupEntries();
                        }

                        ShowInOverlay(control, overlayParent, toolTip);
                    }
                }
            };

            AbstractControl.AddGlobalNotification(notification);
        }

        /// <summary>
        /// Unbinds and removes any active overlay tooltips from the user interface.
        /// </summary>
        /// <remarks>This method hides the currently displayed overlay tooltip,
        /// if any, and removes the global notification associated with overlay tooltips.
        /// After calling this method, no overlay tooltips will be displayed
        /// until they are explicitly re-bound.</remarks>
        public static void UnbindOverlayToolTips()
        {
            ToolTipFactory.HideToolTips();

            if (notification != null)
            {
                AbstractControl.RemoveGlobalNotification(notification);
                notification = null;
            }
        }

        /// <summary>
        /// Displays the specified tooltip in an overlay.
        /// </summary>
        /// <param name="control">The control for which tooltip is displayed.</param>
        /// <param name="overlayParent">The control to use as overlay parent.
        /// Must be direct or indirect parent of <paramref name="control"/>.</param>
        /// <param name="tooltip">The text to display as a tooltip for the control.
        /// Can be <see langword="null"/> or empty if no tooltip is needed.</param>
        /// <param name="position">The position at which to display the tooltip.
        /// Position is specified in the coordinate space of the <paramref name="overlayParent"/>.
        /// If <see langword="null"/>, the tooltip will be displayed at the default location.</param>  
        /// <param name="dismissInterval">The duration for which the tooltip should be displayed, in milliseconds.
        /// If <see langword="null"/>, the tooltip will be displayed for the default duration.</param>
        /// <param name="dismissAfterInterval">Whether the tooltip should
        /// be dismissed after the specified duration.</param>
        public static bool ShowInOverlay(
            AbstractControl? control,
            AbstractControl overlayParent,
            object? tooltip,
            PointD? position = null,
            int? dismissInterval = null,
            bool? dismissAfterInterval = null)
        {
            ToolTipFactory.HideToolTips();
            if (control is null || tooltip is null)
                return false;

            string? tooltipStr = null;

            if (tooltip is not RichToolTipParams)
            {
                tooltipStr = tooltip.ToString()?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(tooltipStr))
                    return false;
            }

            OverlayToolTipParams CreateData(RichToolTipParams? prm)
            {
                var font = OverlayToolTipFont ?? AbstractControl.DefaultFont;
                var pos = position ?? Mouse.GetPosition(overlayParent);

                OverlayToolTipFlags defaultOptions = OverlayToolTipFlags.DismissAfterInterval
                    | OverlayToolTipFlags.UseSystemColors | OverlayToolTipFlags.FitIntoContainer;

                var ofs = Math.Abs(OverlayToolTipOffset);

                OverlayToolTipParams data = new(prm)
                {
                    LocationOffset = new PointD(ofs, ofs),
                    LocationWithoutOffset = pos,
                    Options = defaultOptions,
                    AssociatedControl = control,
                    InitialToolTip = tooltip,
                };

                if (dismissInterval is not null)
                    data.DismissInterval = dismissInterval;
                if (dismissAfterInterval is not null)
                    data.DismissAfterInterval = dismissAfterInterval.Value;

                if (prm is null)
                {
                    data.Text = tooltipStr ?? string.Empty;
                }
                else
                {
                }

                data.Font ??= font;

                return data;
            }

            var data = CreateData(tooltip as RichToolTipParams);

            if (OverlayToolTipShowing is not null)
            {
                ShowInOverlayParams initialParams = new(
                    control,
                    overlayParent,
                    tooltip,
                    data);
                var args = new HandledEventArgs<ShowInOverlayParams>(initialParams);
                OverlayToolTipShowing(null, args);
                if (args.Handled)
                    return true;
            }

            if (control == overlayParent || control.HasIndirectParent(overlayParent))
            {
                LastToolTipId = overlayParent.ShowOverlayToolTip(data);
                LastContainerWithToolTip = overlayParent;
                LastControlWithToolTip = control;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the last shown overlay tooltip of the specified type.
        /// </summary>
        /// <typeparam name="TOverlay">The type of the overlay tooltip.</typeparam>
        /// <returns>The last shown overlay tooltip of the specified type, or <c>null</c> if not found.</returns>
        public static TOverlay? GetLastShowToolTipOverlay<TOverlay>()
        {
            var lastContainer = LastContainerWithToolTip;
            if (lastContainer is null || LastToolTipId is null)
                return default;
            var overlay = lastContainer.GetOverlay(LastToolTipId);
            if (overlay is TOverlay typedOverlay)
                return typedOverlay;
            return default;
        }

        /// <summary>
        /// Sets the delay between subsequent tooltips to appear.
        /// </summary>
        /// <param name="msecs">Delay in milliseconds.</param>
        /// <returns><c>true</c> if operation is successful; <c>false</c> otherwise.</returns>
        public static bool SetReshow(long msecs)
        {
            return Handler.SetReshow(msecs);
        }

        /// <summary>
        /// Enables or disables tooltips globally.
        /// </summary>
        /// <remarks>
        /// May not be supported on all platforms.
        /// </remarks>
        /// <param name="flag">Enables or disables tooltips.</param>
        /// <returns><c>true</c> if operation is successful; <c>false</c> otherwise.</returns>
        public static bool SetEnabled(bool flag)
        {
            return Handler.SetEnabled(flag);
        }

        /// <summary>
        /// Sets the delay after which the tooltip disappears or how long a tooltip remains visible.
        /// </summary>
        /// <remarks>
        /// May not be supported on all platforms (eg. wxCocoa, GTK).
        /// </remarks>
        /// <param name="msecs">Delay in milliseconds.</param>
        /// <returns><c>true</c> if operation is successful; <c>false</c> otherwise.</returns>
        public static bool SetAutoPop(long msecs)
        {
            return Handler.SetAutoPop(msecs);
        }

        /// <summary>
        /// Sets the delay after which the tooltip appears.
        /// </summary>
        /// <param name="msecs">Delay in milliseconds.</param>
        /// <remarks>
        /// May not be supported on all platforms.
        /// </remarks>
        /// <returns><c>true</c> if operation is successful; <c>false</c> otherwise.</returns>
        public static bool SetDelay(long msecs)
        {
            return Handler.SetDelay(msecs);
        }

        /// <summary>
        /// Sets tooltip maximal width in pixels.
        /// </summary>
        /// <remarks>
        /// By default, tooltips are wrapped at a suitably
        /// chosen width. You can pass -1 as width to disable wrapping them completely,
        /// 0 to restore the default behavior or an arbitrary positive value to wrap
        /// them at the given width. Notice that this function does not change the width of
        /// the tooltips created before calling it. Currently this function is Windows-only.
        /// </remarks>
        /// <param name="width">ToolTip width in pixels.</param>
        /// <returns><c>true</c> if operation is successful; <c>false</c> otherwise.</returns>
        public static bool SetMaxWidth(int width)
        {
            return Handler.SetMaxWidth(width);
        }

        /// <summary>
        /// Gets tooltip using <see cref="IToolTipProvider"/>
        /// specified in the control or in one of its parents.
        /// </summary>
        public static IRichToolTip? GetToolTip(AbstractControl? control)
        {
            return control?.GetToolTipProvider()?.Get(control);
        }

        /// <summary>
        /// Retrieves the tooltip content associated with the specified control.
        /// </summary>
        /// <param name="control">The control for which to obtain the tooltip. Can be null.</param>
        /// <returns>An object representing the tooltip content for the specified control,
        /// or null if no tooltip is set or if the
        /// control is null.</returns>
        public static object? GetControlToolTip(AbstractControl? control)
        {
            if (control == null)
                return null;

            var result = control.GetRealToolTip();

            if (GetControlToolTipOverride != null)
            {
                return GetControlToolTipOverride(control, result);
            }

            if (result is IGetAsToolTip asToolTip)
            {
                return asToolTip.GetAsToolTip();
            }

            return result;
        }

        /// <summary>
        /// Shows tooltip with the specified parameters using <see cref="IToolTipProvider"/>
        /// specified in the control or in one of its parents.
        /// </summary>
        public static IRichToolTip? ShowToolTip(
            AbstractControl? control,
            object? title,
            string? message,
            MessageBoxIcon? icon = null,
            uint? timeoutMilliseconds = null,
            PointD? location = null)
        {
            return GetToolTip(control)?.ShowToolTip(title, message, icon, timeoutMilliseconds, location);
        }

        /// <summary>
        /// Represents parameters for showing a tooltip in an overlay.
        /// </summary>
        public class ShowInOverlayParams
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="ShowInOverlayParams"/>
            /// class with the specified control, overlay parent, and tooltip.
            /// </summary>
            /// <param name="control">The control for which the tooltip is displayed.
            /// This parameter can be <see langword="null"/> if no control
            /// is specified.</param>
            /// <param name="overlayParent">The parent <see cref="UserControl"/> that hosts
            /// the overlay. This parameter cannot be <see langword="null"/>.</param>
            /// <param name="toolTip">The tooltip text to display for the overlay.
            /// This parameter can be <see langword="null"/> if no tooltip is required.</param>
            /// <param name="data">The parameters used to configure the overlay tooltip.</param>
            public ShowInOverlayParams(
                AbstractControl? control,
                AbstractControl overlayParent,
                object? toolTip,
                OverlayToolTipParams data)
            {
                Control = control;
                OverlayParent = overlayParent;
                Text = toolTip;
                ToolTip = data;
            }

            /// <summary>
            /// Gets or sets the control for which the tooltip is displayed.
            /// </summary>
            public AbstractControl? Control { get; }

            /// <summary>
            /// Gets or sets the parent control to use as the overlay parent.
            /// Must be a direct or indirect parent of <see cref="Control"/>.
            /// </summary>
            public AbstractControl OverlayParent { get; }

            /// <summary>
            /// Gets or sets the text or object to display as a tooltip for the control.
            /// Can be <see langword="null"/> or empty if no tooltip is needed.
            /// </summary>
            public object? Text { get; }

            /// <summary>
            /// Gets or sets the parameters used to configure the overlay tooltip.
            /// </summary>
            public OverlayToolTipParams ToolTip { get; set; }
        }
    }
}