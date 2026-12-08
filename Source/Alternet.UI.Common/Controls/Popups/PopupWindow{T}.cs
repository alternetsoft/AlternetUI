using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// This class displays content in a separate window that floats
    /// over the current application window. <see cref="PopupWindow"/> can have a title bar,
    /// a bottom toolbar with 'Ok' and 'Cancel' buttons, and other controls.
    /// </summary>
    /// <typeparam name="TContent">The type of the main control to be used in the popup window.</typeparam>
    public partial class PopupWindow<TContent> : BasePopupWindow
        where TContent : AbstractControl, new()
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PopupWindow{T}"/> class with specified parameters.
        /// </summary>
        /// <param name="initialSettings">The initial settings for the popup window.</param>
        /// <param name="contentType">The type of the main control to be used in the popup window.
        /// If not specified, the default content type will be used.</param>
        public PopupWindow(object? initialSettings, Type? contentType = null)
            : base(initialSettings, contentType)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PopupWindow{T}"/> class.
        /// </summary>
        public PopupWindow()
            : base(null, typeof(TContent))
        {
        }

        /// <summary>
        /// Gets collection of the visible popup windows of the specified type.
        /// Result is sorted by last activation time.
        /// </summary>
        public static IEnumerable<T1> GetVisiblePopups<T1>()
            where T1 : PopupWindow<TContent>
        {
            if (!App.HasApplication)
                yield break;

            var windows = App.Current.VisibleWindows
                .Where(x => x is T1)
                .OrderBy(x => x.LastShownTime).ToArray();

            foreach (var window in windows)
            {
                if (window is T1 popupWindow)
                {
                    yield return popupWindow;
                }
            }
        }

        /// <summary>
        /// Gets or sets main control used in the popup window.
        /// </summary>
        public new virtual TContent MainControl
        {
            get
            {
                return (TContent)base.MainControl;
            }

            set
            {
                base.MainControl = value;
            }
        }

        /// <inheritdoc/>
        protected override Type GetContentType()
        {
            return typeof(TContent);
        }
    }

    /// <summary>
    /// Represents a base class for popup windows that can display content in a separate window that floats
    /// over the current application window.
    /// </summary>
    public partial class BasePopupWindow : Window
    {
        /// <summary>
        /// Gets or sets a value indicating whether a special window kind should be used for the tooltip window.
        /// </summary>
        public static bool UseSpecialWindowKind;

        /// <summary>
        /// Gets or sets the special window kind to be used for the tooltip window
        /// when <see cref="UseSpecialWindowKind"/> is true.
        /// </summary>
        public static WindowKind SpecialWindowKind = WindowKind.FocusablePopup;

        /// <summary>
        /// Gets or sets the default distance between OK and Cancel buttons in the bottom toolbar.
        /// If not specified, a default value will be used.
        /// </summary>
        public static float? DefaultOkCancelDistance = 10;

        /// <summary>
        /// Gets or sets the default title margin.
        /// </summary>
        public static Thickness DefaultTitleMargin = (5, 0, 5, 0);

        /// <summary>
        /// Gets or sets default theme for OK and Cancel buttons.
        /// </summary>
        public static SpeedButton.KnownTheme DefaultOkCancelTheme = SpeedButton.KnownTheme.RoundBorder;

        private readonly object? initialSettings;
        private readonly VerticalStackPanel mainPanel = new();
        private readonly ControlSubscriber notification = new();

        private readonly ToolBar bottomToolBar = new()
        {
            IsGraphicControl = true,
        };

        private readonly ToolBarPanel topToolBarPanel = new()
        {
            IsGraphicControl = true,
        };

        private readonly ToolBarPanel bottomToolBarPanel = new()
        {
            IsGraphicControl = true,
        };

        private readonly SpeedButton buttonOk;
        private readonly SpeedButton buttonCancel;
        private readonly AbstractControl buttonSpacer;
        private readonly Label titleLabel;
        private readonly GripComponent topGripComponent;
        private readonly GripComponent bottomGripComponent = new();
        private bool fitIntoParent = true;
        private bool fitParentScrollbars = true;

        private ModalResult popupResult;
        private AbstractControl? mainControl;
        private ToolBar? leftBottomToolBar;
        private readonly Type? contentType;

        static BasePopupWindow()
        {
            if (App.PlatformKind == UIPlatformKind.WxWidgets)
            {
                UseSpecialWindowKind = App.IsLinuxOS;
            }

            if (App.PlatformKind == UIPlatformKind.Maui)
            {
                UseSpecialWindowKind = true;
                SpecialWindowKind = WindowKind.Control;
            }
            ;
        }

        /// <summary>
        /// Gets the type of the main control to be used in the popup window.
        /// </summary>
        /// <returns></returns>
        protected virtual Type GetContentType()
        {
            return contentType ?? typeof(Panel);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PopupWindow{T}"/> class with specified parameters.
        /// </summary>
        /// <param name="initialSettings">The initial settings for the popup window.</param>
        /// <param name="contentType">The type of the main control to be used in the popup window.
        /// If not specified, the default content type will be used.</param>
        public BasePopupWindow(object? initialSettings, Type? contentType = null)
        {
            this.contentType = contentType ?? typeof(Panel);
            this.initialSettings = initialSettings;
            Layout = LayoutStyle.Vertical;
            mainPanel.VerticalAlignment = VerticalAlignment.Fill;

            topToolBarPanel.MinHeight = GetDefaultMinHeight();

            topGripComponent = CreateGripComponent();
            topGripComponent.ConfigureAsMovingGrip();
            topGripComponent.Target = this;
            topGripComponent.InteractionControl = topToolBarPanel;

            titleLabel = CreateTitleLabel();
            titleLabel.Parent = topToolBarPanel;

            topToolBarPanel.Parent = this;

            topToolBarPanel.Visible = DefaultHasTitleBar;

            mainPanel.Padding = DefaultMainPanelMargin;

            MakeWithoutTitleBar();
            ShowInTaskbar = false;
            StartLocation = WindowStartLocation.Manual;
            TopMost = DefaultTopMost;

            mainPanel.Parent = this;
            Padding = DefaultPadding;

            ButtonIdOk = bottomToolBar.AddSpeedBtn(KnownButton.OK);
            buttonSpacer = bottomToolBar.AddSpacerCore(DefaultOkCancelDistance);
            buttonSpacer.HorizontalAlignment = HorizontalAlignment.Right;
            ButtonIdCancel = bottomToolBar.AddSpeedBtn(KnownButton.Cancel);

            buttonOk = bottomToolBar.FindTool(ButtonIdOk)!;
            buttonCancel = bottomToolBar.FindTool(ButtonIdCancel)!;

            buttonOk.UseTheme = DefaultOkCancelTheme;
            buttonCancel.UseTheme = DefaultOkCancelTheme;

            bottomToolBarPanel.Layout = LayoutStyle.Horizontal;

            bottomToolBar.ItemSize = Math.Max(bottomToolBar.ItemSize, MinElementSize);
            bottomToolBar.SuspendLayout();
            bottomToolBar.Padding = DefaultBottomToolBarPadding;
            bottomToolBar.MinHeight = bottomToolBar.ItemSize + bottomToolBar.Padding.Vertical;
            bottomToolBar.SetToolAlignRight(ButtonIdOk, true);
            bottomToolBar.SetToolAlignRight(ButtonIdCancel, true);
            bottomToolBar.SetToolAction(ButtonIdOk, OnOkButtonClick);
            bottomToolBar.SetToolAction(ButtonIdCancel, OnCancelButtonClick);
            bottomToolBar.HorizontalAlignment = HorizontalAlignment.Right;
            bottomToolBar.ResumeLayout();
            bottomToolBar.Parent = bottomToolBarPanel;

            bottomToolBarPanel.Parent = mainPanel;
            bottomToolBarPanel.VerticalAlignment = UI.VerticalAlignment.Bottom;

            bottomGripComponent.ConfigureAsMovingGrip();
            bottomGripComponent.InteractionControl = bottomToolBarPanel;
            bottomGripComponent.Target = this;

            MainControl.Required();
            HideOnDeactivate = true;
            AllowFormKeyPreview = false;

            if (UseSpecialWindowKind)
            {
                mainPanel.HasBorder = true;
                topToolBarPanel.SetVisibleBorders(true, true, true, false);
                topToolBarPanel.HasBorder = true;

                void DeactivatePopupIfNotMe(object? s)
                {
                    if (s is not AbstractControl control)
                        return;
                    if (IgnoreSubscriberEvent(control))
                        return;
                    if (control.ParentWindow == this || control == this)
                        return;
                    DeactivateIfRequired();
                }

                void DeactivatePopupIfWindow(object? s)
                {
                    if (s is not Window control)
                        return;
                    if (IgnoreSubscriberEvent(control))
                        return;
                    DeactivateIfRequired();
                }

                bool logEvent = false;

                if (!App.IsMaui)
                {
                    Subscriber.AfterControlActivated += (s, e) =>
                    {
                        App.DebugLogIf("AfterControlActivated", logEvent && s is Window);
                        DeactivatePopupIfNotMe(s);
                    };

                    Subscriber.AfterControlDeactivated += (s, e) =>
                    {
                        App.DebugLogIf("AfterControlDeactivated", logEvent && s is Window);
                        DeactivatePopupIfWindow(s);
                    };

                    Subscriber.BeforeControlMouseDown += (s, e) =>
                    {
                        App.DebugLogIf("BeforeControlMouseDown", logEvent);
                        DeactivatePopupIfNotMe(s);
                    };

                    Subscriber.AfterControlGotFocus += (s, e) =>
                    {
                        App.DebugLogIf("AfterControlGotFocus", logEvent);
                        DeactivatePopupIfNotMe(s);
                    };
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PopupWindow{T}"/> class.
        /// </summary>
        public BasePopupWindow()
            : this(initialSettings: null)
        {
        }

        /// <summary>
        /// Flags that specify which components (such as padding and margin) should be included
        /// when calculating the interior size of the popup window and its main control.
        /// </summary>
        [Flags]
        public enum InteriorSizeFlags
        {
            /// <summary>
            /// Include the padding of the main control.
            /// </summary>
            ControlPadding = 1,

            /// <summary>
            /// Include the margin of the main control.
            /// </summary>
            ControlMargin = 2,

            /// <summary>
            /// Include the padding of the main panel.
            /// </summary>
            PanelPadding = 4,

            /// <summary>
            /// Include the margin of the main panel.
            /// </summary>
            PanelMargin = 8,

            /// <summary>
            /// Include the padding of the popup window itself.
            /// </summary>
            Padding = 16,

            /// <summary>
            /// Include difference between window size and client size (window border).
            /// </summary>
            WindowBorder = 32,

            /// <summary>
            /// Include all available components (control and panel padding/margin, and window padding).
            /// </summary>
            All = ControlPadding | ControlMargin | PanelPadding | PanelMargin | Padding | WindowBorder,
        }

        /// <summary>
        /// Gets or sets default bottom toolbar padding.
        /// </summary>
        public static Thickness DefaultBottomToolBarPadding { get; set; } = (5, 5, 0, 0);

        /// <summary>
        /// Gets or sets default popup window padding.
        /// </summary>
        public static Thickness DefaultPadding { get; set; } = (0, 0, 0, 0);

        /// <summary>
        /// Gets or sets default main panel margin.
        /// </summary>
        public static Thickness DefaultMainPanelMargin { get; set; } = (5, 5, 5, 5);

        /// <summary>
        /// Gets or sets default top toolbar margin.
        /// </summary>
        public static Thickness DefaultTopToolBarMargin { get; set; } = (0, 0, 0, 0);

        /// <summary>
        /// Gets the <see cref="ControlSubscriber"/> associated with the notification system.
        /// This subscriber is used to manage notifications related to the popup window.
        /// It is automatically added to the global notification system when the popup
        /// window is shown and removed when it is hidden.
        /// </summary>
        public virtual ControlSubscriber Subscriber => notification;

        /// <summary>
        /// Gets or sets an override value for the container size. When assigned, it is used
        /// for the align purposes instead of the container's client size.
        /// </summary>
        public virtual SizeD? ContainerSizeOverride { get; set; }

        /// <summary>
        /// Gets or sets the last used alignment when showing the popup in a container.
        /// </summary>
        public virtual HVDropDownAlignment? LastUsedAlignment { get; set; }

        /// <summary>
        /// Gets spacer which is added between OK and Cancel buttons in the bottom toolbar.
        /// </summary>
        public AbstractControl ButtonSpacer => buttonSpacer;

        /// <summary>
        /// Gets or sets whether 'Ok' and 'Cancel' buttons are visible.
        /// </summary>
        [Browsable(false)]
        public bool ShowOkAndCancel
        {
            get => ShowOkButton && ShowCancelButton;
            set
            {
                ShowOkButton = value;
                ShowCancelButton = value;
            }
        }

        /// <summary>
        /// Gets bottom toolbar panel which contains toolbar with 'Ok', 'Cancel' and other buttons.
        /// </summary>
        public AbstractControl BottomToolBarPanel => bottomToolBarPanel;

        /// <summary>
        /// Gets top toolbar panel which contains title bar and other controls.
        /// </summary>
        public AbstractControl TopToolBarPanel => topToolBarPanel;

        /// <inheritdoc/>
        public override bool Resizable
        {
            get => base.Resizable;
            set
            {
                if (Resizable == value)
                    return;
                base.Resizable = value;
            }
        }

        /// <summary>
        /// Gets or sets a boolean value indicating whether title bar is visible.
        /// </summary>
        public new virtual bool HasTitleBar
        {
            get => topToolBarPanel.Visible;
            set => topToolBarPanel.Visible = value;
        }

        /// <summary>
        /// Gets grip component used for moving the target control when user interacts with the title bar.
        /// </summary>
        [Browsable(false)]
        public GripComponent TitleGripComponent => topGripComponent;

        /// <summary>
        /// Gets grip component used for moving the target control when user interacts with the bottom toolbar.
        /// </summary>
        [Browsable(false)]
        public GripComponent BottomGripComponent => bottomGripComponent;

        /// <summary>
        /// Gets the label used for displaying the title.
        /// </summary>
        [Browsable(false)]
        public Label TitleLabel => titleLabel;

        /// <summary>
        /// Gets or sets whether 'Ok' button is visible.
        /// </summary>
        public virtual bool ShowOkButton
        {
            get
            {
                return GetButtonVisible(ButtonIdOk);
            }

            set
            {
                if (ShowOkButton == value)
                    return;
                SetButtonVisible(ButtonIdOk, value);
            }
        }

        /// <summary>
        /// Gets a value indicating whether left bottom toolbar is available.
        /// </summary>
        [Browsable(false)]
        public bool HasLeftBottomToolBar
        {
            get
            {
                return leftBottomToolBar != null;
            }
        }

        /// <summary>
        /// Gets left bottom toolbar which is located at the bottom of the popup window and is aligned to the left.
        /// ToolBar is created on demand when this property is accessed for the first time.
        /// </summary>
        [Browsable(false)]
        public virtual ToolBar LeftBottomToolBar
        {
            get
            {
                if (leftBottomToolBar == null)
                {
                    leftBottomToolBar = new ToolBar();
                    leftBottomToolBar.VerticalAlignment = VerticalAlignment.Stretch;
                    leftBottomToolBar.HorizontalAlignment = HorizontalAlignment.Left;
                    leftBottomToolBar.ItemSize = BottomToolBar.ItemSize;

                    var padding = BottomToolBar.Padding;
                    padding.Left = 0;

                    leftBottomToolBar.Padding = padding;
                    leftBottomToolBar.MinHeight = BottomToolBar.ItemSize + BottomToolBar.Padding.Vertical;
                    leftBottomToolBar.Parent = BottomToolBarPanel;
                }

                return leftBottomToolBar;
            }
        }

        /// <summary>
        /// Gets or sets the increment of the popup window location.
        /// This is used to ensure that the popup window does not overlap owner control.
        /// </summary>
        public virtual SizeD PopupLocationIncrement { get; set; }

        /// <summary>
        /// Gets or sets whether 'Cancel' button is visible.
        /// </summary>
        public virtual bool ShowCancelButton
        {
            get
            {
                return GetButtonVisible(ButtonIdCancel);
            }

            set
            {
                if (ShowCancelButton == value)
                    return;
                SetButtonVisible(ButtonIdCancel, value);
            }
        }

        /// <summary>
        /// Gets OK button.
        /// </summary>
        public SpeedButton ButtonOk => buttonOk;

        /// <summary>
        /// Gets Cancel button.
        /// </summary>
        public SpeedButton ButtonCancel => buttonCancel;

        /// <summary>
        /// Gets 'Ok' button id.
        /// </summary>
        [Browsable(false)]
        public ObjectUniqueId ButtonIdOk { get; }

        /// <summary>
        /// Gets 'Cancel' button id.
        /// </summary>
        [Browsable(false)]
        public ObjectUniqueId ButtonIdCancel { get; }

        /// <summary>
        /// Gets main panel (parent of the main control).
        /// </summary>
        [Browsable(false)]
        public ContainerControl MainPanel => mainPanel;

        /// <summary>
        /// Gets a value indicating whether a popup can be displayed.
        /// </summary>
        public virtual bool CanShowPopup
        {
            get
            {
                return true;
            }
        }

        /// <summary>
        /// Gets bottom toolbar with 'Ok', 'Cancel' and other buttons.
        /// </summary>
        [Browsable(false)]
        public ToolBar BottomToolBar => bottomToolBar;

        /// <summary>
        /// Gets default value of the <see cref="Window.MinimizeEnabled"/> property.
        /// </summary>
        [Browsable(false)]
        public virtual bool DefaultMinimizeEnabled => false;

        /// <summary>
        /// Gets default value of the <see cref="Window.MaximizeEnabled"/> property.
        /// </summary>
        [Browsable(false)]
        public virtual bool DefaultMaximizeEnabled => false;

        /// <summary>
        /// Gets default value of the <see cref="Window.HasTitleBar"/> property.
        /// </summary>
        [Browsable(false)]
        public virtual bool DefaultHasTitleBar => true;

        /// <summary>
        /// Gets default value of the <see cref="Window.TopMost"/> property.
        /// </summary>
        [Browsable(false)]
        public virtual bool DefaultTopMost => true;

        /// <summary>
        /// Gets default value of the <see cref="Window.CloseEnabled"/> property.
        /// </summary>
        [Browsable(false)]
        public virtual bool DefaultCloseEnabled => false;

        /// <summary>
        /// Gets whether popup window was already shown at least one time.
        /// </summary>
        [Browsable(false)]
        public virtual bool WasShown { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether a popup window disappears automatically
        /// when the user presses "Escape" key.
        /// </summary>
        public virtual bool HideOnEscape { get; set; } = true;

        /// <summary>
        /// Gets or sets owner of the popup window.
        /// </summary>
        /// <remarks>
        /// Usually owner of the popup window is a control under which popup is shown.
        /// </remarks>
        [Browsable(false)]
        public AbstractControl? PopupOwner
        {
            get;
            set
            {
                if (field == value)
                    return;
                field = value;
            }
        }

        /// <summary>
        /// Gets or sets whether to focus <see cref="PopupOwner"/> control when popup is closed.
        /// </summary>
        public virtual bool FocusPopupOwnerOnHide { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether a popup window disappears automatically
        /// when the user presses "Enter" key.
        /// </summary>
        public virtual bool HideOnEnter { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether a popup window disappears automatically
        /// when the user double clicks left mouse button.
        /// </summary>
        public virtual bool HideOnDoubleClick { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether a popup window disappears automatically
        /// when the user clicks left mouse button.
        /// </summary>
        public virtual bool HideOnClick { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether a popup window disappears automatically
        /// when the user clicks mouse outside it or if it loses focus in any other way.
        /// </summary>
        public virtual bool HideOnDeactivate { get; set; }

        /// <summary>
        /// Gets or sets the popup result value, which is updated when popup is closed.
        /// This property is set to <see cref="ModalResult.None"/> at the moment
        /// when popup is shown.
        /// </summary>
        [Browsable(false)]
        public virtual ModalResult PopupResult
        {
            get
            {
                return popupResult;
            }

            set
            {
                popupResult = value;
            }
        }

        /// <summary>
        /// Gets whether popup was accepted.
        /// </summary>
        [Browsable(false)]
        public bool IsPopupAccepted => PopupResult == ModalResult.Accepted;

        /// <summary>
        /// Gets or sets a value indicating whether the control should adjust its size
        /// to fit within the scrollable area of its parent. Default is True.
        /// </summary>
        /// <remarks>When set to <see langword="true"/>, the control will automatically resize to ensure
        /// it does not exceed the scrollable bounds of its parent container.
        /// Changing this property triggers an update to the maximum allowable
        /// size of the popup.</remarks>
        public virtual bool FitParentScrollbars
        {
            get => fitParentScrollbars;
            set
            {
                if (fitParentScrollbars == value)
                    return;
                fitParentScrollbars = value;
                UpdateMaxPopupSizeInParent();
            }
        }

        /// <summary>
        /// Gets or sets whether to adjust size of the popup to fit into
        /// the parent's client area. Default is True.
        /// </summary>
        public virtual bool FitIntoParent
        {
            get
            {
                return fitIntoParent;
            }

            set
            {
                if (fitIntoParent == value)
                    return;
                fitIntoParent = value;
                UpdateMaxPopupSizeInParent();
            }
        }

        /// <summary>
        /// Gets or sets main control used in the popup window.
        /// </summary>
        [Browsable(false)]
        public virtual AbstractControl MainControl
        {
            get
            {
                if (mainControl == null)
                {
                    mainControl = CreateMainControl();
                    mainControl.VerticalAlignment = UI.VerticalAlignment.Fill;
                    mainControl.Parent = mainPanel;
                    BindEvents(mainControl);
                }

                return mainControl;
            }

            set
            {
                if (mainControl == value || value is null)
                    return;
                if (mainControl is not null)
                {
                    UnbindEvents(mainControl);
                    mainControl.Parent = null;
                }

                mainControl = value;
                mainControl.VerticalAlignment = UI.VerticalAlignment.Fill;
                BindEvents(mainControl);
                mainControl.Parent = mainPanel;
            }
        }

        /// <summary>
        /// Gets create parameters passed to the constructor of the popup window.
        /// </summary>
        protected object? InitialSettings
        {
            get { return initialSettings; }
        }

        /// <summary>
        /// Updates maximal popup size.
        /// </summary>
        public virtual void UpdateMaxPopupSizeInParent()
        {
            if (!fitIntoParent || Parent is null)
                return;
            var sz = GetMaxPopupSizeInParent();
            if (sz is not null)
                Size = SizeD.Min(sz.Value, Size);
        }

        /// <summary>
        /// Displays the popup window inside the specified container,
        /// aligned according to the specified alignment.
        /// </summary>
        /// <param name="container">The container control in which the popup window
        /// will be displayed.</param>
        /// <param name="align">The alignment of the popup window within the container.
        /// If <see langword="null"/>, the default alignment
        /// <see cref="HVDropDownAlignment.Center"/> is used.</param>
        public virtual void ShowInsideControlAligned(
            AbstractControl? container,
            HVDropDownAlignment? align = null)
        {
            if (container is null)
                return;

            align ??= Alternet.UI.HVDropDownAlignment.Center;

            var position = new PointD(0, 0);

            if (align is not null && align.Value.IsPositionUsed)
            {
                position = align.Value.Position;
                align = null;
            }

            ShowInContainer(container, position, align);
        }

        /// <summary>
        /// Displays the control as a popup within the specified
        /// container at the given position and alignment.
        /// </summary>
        /// <remarks>If the popup is already displayed in another container, it will be removed from that
        /// container before being shown in the new one.
        /// The popup's position and size are adjusted to ensure it remains
        /// within the bounds of the specified container.</remarks>
        /// <param name="container">The container control
        /// in which to display the popup. Cannot be null.</param>
        /// <param name="position">The position, in container coordinates, where the popup should appear.
        /// If null, the current mouse position is used.</param>
        /// <param name="align">The alignment of the popup relative to the container.
        /// If null, the default alignment is used.</param>
        /// <param name="showMethod">The method to use for showing the popup.</param>
        public virtual void ShowInContainer(
            AbstractControl container,
            PointD? position = null,
            HVDropDownAlignment? align = null,
            ShowMethod showMethod = ShowMethod.Default)
        {
            LastUsedAlignment = align;

            Parent = container;

            container.DoInsideUpdateAndLayout(() =>
            {
                SetLocationInContainer(container, position, align);

                AfterHide -= OnAfterHide;
                AfterHide += OnAfterHide;

                void OnAfterHide(object? s, EventArgs e)
                {
                    AfterHide -= OnAfterHide;
                    Parent = null;
                }

                MainControl.UpdateCommandState();
                ControlUtils.ResetIsMouseLeftButtonDown(this);
                Show(showMethod);
            });
        }

        /// <summary>
        /// Gets maximal size of the popup.
        /// Returns Null if size is not limited.
        /// </summary>
        /// <returns>The maximal size of the popup as a <see cref="SizeD"/> value,
        /// or <see langword="null"/> if the size is not limited.</returns>
        public virtual SizeD? GetMaxPopupSizeInParent()
        {
            if (ContainerSizeOverride is not null)
                return ContainerSizeOverride;

            if (!FitIntoParent)
                return null;

            var p = Parent;
            if (p is null || p.Size == SizeD.Empty)
                return null;

            var cornerSize = FitParentScrollbars ? GetParentScrollbarSize() : 0;
            var result = p.GetOverlayRectangle().Size - cornerSize;
            result.Width -= cornerSize.Width;

            return result;
        }

        /// <summary>
        /// Calculates the size of the scrollbar corner for the container.
        /// </summary>
        /// <remarks>This method determines the size of the scrollbar corner for the container by
        /// retrieving the associated container or defaulting to the current instance.
        /// The size is calculated using the
        /// container's scrollbar settings.</remarks>
        /// <returns>A <see cref="SizeD"/> representing the dimensions of the scrollbar corner.</returns>
        public virtual SizeD GetParentScrollbarSize()
        {
            var p = Parent ?? this;
            var cornerSize = ScrollBarUtils.GetCornerSize(p);
            return cornerSize;
        }

        /// <summary>
        /// Calculates the bounding rectangle of the container in which popup can be displayed.
        /// </summary>
        /// <returns>A <see cref="RectD"/> representing the container's location and size,
        /// or <see langword="null"/> if the
        /// container or size is not available.</returns>
        public virtual RectD? GetRectInParent()
        {
            var size = GetMaxPopupSizeInParent();
            var container = Parent;

            if (size is null || container is null)
                return null;

            return (container.Location, size.Value);
        }

        /// <summary>
        /// Sets the location of the control within the specified container,
        /// optionally using a given position and alignment.
        /// </summary>
        /// <param name="container">The container in which to position the control. Cannot be null.</param>
        /// <param name="position">The position, relative to the container, where the control should be placed.
        /// If null, a default position is used.</param>
        /// <param name="align">The alignment to use when positioning the control within the container.
        /// If null, the default alignment is applied.</param>
        public virtual void SetLocationInContainer(
            AbstractControl container,
            PointD? position = null,
            HVDropDownAlignment? align = null)
        {
            try
            {
                var pos = Mouse.CoercePosition(position, container);

                var containerRect = GetRectInParent();

                if (containerRect is null)
                    return;

                bool isValid = RectD.IsValid(containerRect);

                if (isValid)
                {
                    var popupRect = new RectD(pos, Size);

                    popupRect.Right = Math.Min(popupRect.Right, containerRect.Value.Width);
                    popupRect.Bottom = Math.Min(popupRect.Bottom, containerRect.Value.Height);

                    pos = popupRect.Location;
                }

                if (align is not null && isValid)
                {
                    pos = AlignUtils.GetDropDownPosition(
                            containerRect.Value.Size,
                            Size,
                            align);
                }

                Location = pos.ClampToZero();
            }
            finally
            {
            }
        }

        /// <summary>
        /// Calculates the interior size of the control based on the specified flags.
        /// </summary>
        /// <remarks>The method calculates the interior size by summing the sizes of the specified
        /// components, such as padding and margin, for both the main control and its panel.
        /// Use the  <paramref name="flags"/> parameter to customize which components are included
        /// in the  calculation.</remarks>
        /// <param name="flags">A combination of <see cref="InteriorSizeFlags"/> values
        /// that specify which components  (e.g., padding,
        /// margin) should be included in the calculation.
        /// The default value is  <see cref="InteriorSizeFlags.All"/>,
        /// which includes all components.</param>
        /// <returns>A <see cref="SizeD"/> structure representing the total
        /// interior size based on the  specified flags. Returns
        /// <see cref="SizeD.Empty"/> if <paramref name="flags"/> is set to 0.</returns>
        public virtual SizeD GetInteriorSize(InteriorSizeFlags flags = InteriorSizeFlags.All)
        {
            if (flags == 0)
                return SizeD.Empty;
            var result = SizeD.Empty;

            if (flags.HasFlag(InteriorSizeFlags.ControlPadding))
                result += MainControl.Padding.Size;

            if (flags.HasFlag(InteriorSizeFlags.ControlMargin))
                result += MainControl.Margin.Size;

            if (flags.HasFlag(InteriorSizeFlags.PanelPadding))
                result += MainPanel.Padding.Size;

            if (flags.HasFlag(InteriorSizeFlags.PanelMargin))
                result += MainPanel.Margin.Size;

            if (flags.HasFlag(InteriorSizeFlags.Padding))
                result += Padding.Size;

            if (flags.HasFlag(InteriorSizeFlags.WindowBorder))
                result += InteriorSize;

            return result;
        }

        /// <summary>
        /// Gets whether specified toolbar button is visible.
        /// </summary>
        /// <param name="buttonId">Button id.</param>
        /// <returns></returns>
        public virtual bool GetButtonVisible(ObjectUniqueId buttonId)
        {
            return BottomToolBar.GetToolVisible(buttonId) && BottomToolBar.Visible;
        }

        /// <summary>
        /// Sets whether specified toolbar button is visible.
        /// </summary>
        /// <param name="buttonId">Button id.</param>
        /// <param name="visible">Button visible state.</param>
        public virtual void SetButtonVisible(ObjectUniqueId buttonId, bool visible)
        {
            BottomToolBar.SetToolVisible(buttonId, visible);
        }

        /// <summary>
        /// Focuses <see cref="MainControl"/>.
        /// </summary>
        public virtual void FocusMainControl()
        {
            if (mainControl is not null)
            {
                mainControl.SetFocusIdle();
            }
            else
            {
                SetFocusIdle();
            }
        }

        /// <summary>
        /// Sets client size to the specified value.
        /// </summary>
        /// <param name="size">New client size.</param>
        public virtual void SetClientSizeTo(SizeD? size = null)
        {
            var toolHeight = BottomToolBar.Visible ? (BottomToolBar.MinHeight ?? 0) : 0;

            var ms = size ?? MainControl.Size;

            var clientHeight =
                ms.Height + toolHeight + Padding.Vertical;
            var clientWidth = ms.Width + Padding.Horizontal;
            SizeD newSize = (clientWidth, clientHeight);

            newSize += InteriorSize;

            Size = newSize + new SizeD(1, 0);
            Size = newSize;
            Refresh();
            PerformLayout();
        }

        /// <summary>
        /// Adds a "Clear" button to the left bottom toolbar of the popup window.
        /// </summary>
        /// <param name="onClick">The event handler to be invoked when the button is clicked.</param>
        /// <returns>The created <see cref="SpeedButton"/> instance.</returns>
        public virtual SpeedButton AddClearButton(EventHandler? onClick)
        {
            var clearButton = AddCustomButton(
                Localized.ButtonClear,
                KnownSvgImages.ImgEraser,
                Localized.ButtonClear,
                onClick);
            return clearButton;
        }

        /// <summary>
        /// Adds a custom button to the left bottom toolbar of the popup window.
        /// </summary>
        /// <param name="text">The text to display on the button.</param>
        /// <param name="image">The image to display on the button.</param>
        /// <param name="tooltip">The tooltip text for the button.</param>
        /// <param name="onClick">The event handler to be invoked when the button is clicked.</param>
        /// <returns>The created <see cref="SpeedButton"/> instance.</returns>
        public virtual SpeedButton AddCustomButton(
            string? text,
            SvgImage? image,
            string? tooltip,
            EventHandler? onClick)
        {
            var button = LeftBottomToolBar.AddSpeedBtnCore(text, image, tooltip, onClick);
            button.UseTheme = ButtonOk.UseTheme;
            return button;
        }

        /// <summary>
        /// Displays a popup window near the specified control.
        /// If position is not specified, the popup is shown below and to the left of the control.
        /// </summary>
        /// <param name="control">The control which is used to calculate the popup position.
        /// This parameter cannot be <see langword="null"/>.</param>
        /// <param name="position">The optional horizontal and vertical alignment of the popup
        /// relative to the control. If <see langword="null"/>, the default alignment is used.</param>
        public virtual void ShowPopup(AbstractControl? control, HVDropDownAlignment? position = null)
        {
            control ??= App.MainWindow;

            ControlFactory.PopupEntryHandler?.CloseAllPopupEntries();

            PopupOwner = control;

            if (control is null)
            {
                RunWhenIdle(() =>
                {
                    if (!DisposingOrDisposed)
                        ShowPopup(null, null, position, null);
                });
            }
            else
            {
                var posDip = control.ClientToScreen(PointD.Empty);
                posDip += PopupLocationIncrement;
                var szDip = control.Size;

                RunWhenIdle(() =>
                {
                    if (!DisposingOrDisposed)
                        ShowPopup(posDip, szDip, position, control);
                });
            }
        }

        /// <summary>
        /// Displays a popup window using the specified arguments.
        /// </summary>
        /// <param name="args">The arguments for showing the popup window.</param>
        public virtual void ShowPopup(ShowPopupArgs args)
        {
            if (!CanShowPopup)
                return;

            if (!WasShown)
            {
                SetClientSizeTo(MainControl.Size);
            }

            BeforeShowPopup();

            if (args.Origin is not null)
            {
                SetPositionInDips(args.Origin.Value, args.Size ?? Size, args.Position);
            }

            PopupResult = ModalResult.None;
            ActiveControl = MainControl;

            if (App.Handler.ShowPopup(this, args))
                return;
            else
                ShowAndFocus();

            WasShown = true;

            AfterShowPopup();
        }

        /// <summary>
        /// Shows popup relative to the specified location using the specified alignment.
        /// </summary>
        /// <param name="ptOrigin">Popup window location.</param>
        /// <param name="ptSize">The size of the area used to calculate the relative popup position.</param>
        /// <param name="control">The control which called the popup.</param>
        /// <param name="position">The optional horizontal and vertical alignment of the popup
        /// relative to the area specified in <paramref name="ptSize"/>.
        /// If <see langword="null"/>, the default alignment is used.</param>
        /// <remarks>
        /// The popup is positioned at (ptOrigin + ptSize) if it opens below and to the right
        /// (default), at (ptOrigin - ptSize) if it opens above and to the left.
        /// </remarks>
        /// <remarks>
        /// <paramref name="ptOrigin"/> and <paramref name="ptSize"/> are specified in
        /// device-independent units.
        /// </remarks>
        public virtual void ShowPopup(
            PointD? ptOrigin,
            SizeD? ptSize,
            HVDropDownAlignment? position = null,
            AbstractControl? control = null)
        {
            var args = new ShowPopupArgs(control, position, ptOrigin, ptSize);
            ShowPopup(args);
        }

        /// <summary>
        /// Shows popup window using the specified options.
        /// This method aligns popup window location inside the specified display's
        /// client area using given horizontal and vertical alignment.
        /// </summary>
        /// <param name="horz">Horizontal alignment of the window
        /// inside display's client area.</param>
        /// <param name="vert">Vertical alignment of the window
        /// inside display's client area.</param>
        /// <param name="display">Display which client area is used
        /// as a container for the window.</param>
        /// <param name="shrinkSize">Whether to shrink size of the window
        /// to fit in the display client area. Optional. Default is <c>true</c>.</param>
        public virtual void ShowPopup(
            HorizontalAlignment? horz,
            VerticalAlignment? vert,
            Display? display = null,
            bool shrinkSize = true)
        {
            SetLocationOnDisplay(horz, vert, display, shrinkSize);
            ShowPopup(null, SizeD.Empty);
        }

        /// <summary>
        /// Hides popup window.
        /// </summary>
        /// <param name="result">New <see cref="PopupResult"/> value.</param>
        /// <param name="focusOwner">Whether to focus the owner of the popup after hiding it.</param>
        public virtual void HidePopup(ModalResult result, bool focusOwner = true)
        {
            if (!Visible)
                return;
            PopupResult = result;

            Post(Hide);

            var a = PopupOwner;

            PopupOwner = null;

            if (focusOwner)
            {
                Post(() =>
                {
                    if (a is not null)
                    {
                        if (FocusPopupOwnerOnHide)
                        {
                            a.ParentWindow?.ShowAndFocus();
                            a.SetFocusIfPossible();
                        }
                    }
                });
            }
        }

        /// <inheritdoc />
        public override WindowKind GetWindowKind()
        {
            if (App.IsMaui)
            {
                return WindowKind.Control;
            }
            else
            {
                if (UseSpecialWindowKind)
                {
                    var result = GetWindowKindOverride() ?? SpecialWindowKind;
                    return result;
                }

                return base.GetWindowKind();
            }
        }

        /// <summary>
        /// Moves the popup window to the valid position, i.e. such that it is entirely visible.
        /// </summary>
        /// <param name="ptOrigin">Popup window location. Must be given in screen coordinates.</param>
        /// <param name="ptSize">The size of the area used to calculate the relative popup position.</param>
        /// <param name="position">The optional horizontal and vertical alignment of the popup
        /// relative to the area specified in <paramref name="ptOrigin"/> and <paramref name="ptSize"/>.
        /// If <see langword="null"/>, the default alignment is used.</param>
        /// <remarks>
        /// Default popup position is (ptOrigin + ptSize) if it opens below and to the right
        /// (default), at (ptOrigin - ptSize) if it opens above and to the left.
        /// </remarks>
        /// <remarks>
        /// <paramref name="ptOrigin"/> and <paramref name="ptSize"/> are specified in
        /// device-independent units.
        /// </remarks>
        public virtual void SetPositionInDips(
            PointD ptOrigin,
            SizeD ptSize,
            HVDropDownAlignment? position = null)
        {
            SizeD sizeSelf = Size;

            ptOrigin += AlignUtils.GetDropDownPosition(ptSize, sizeSelf, position) - ptSize;

            PointD posScreen;
            SizeD sizeScreen;
            Display display;

            int displayNum = Display.GetFromPoint(PixelFromDip(ptOrigin));
            if (displayNum != -1)
            {
                display = new Display(displayNum);
                RectD rectScreen = display.ClientAreaDip;
                posScreen = rectScreen.Location;
                sizeScreen = rectScreen.Size;
            }
            else
            {
                display = Display.Primary;
                posScreen = PointD.Empty;
                sizeScreen = display.ClientAreaDip.Size;
            }

            // is there enough space to put the popup below the window
            // (where we put it by default)?
            Coord y = ptOrigin.Y + ptSize.Height;
            if (y + sizeSelf.Height > posScreen.Y + sizeScreen.Height)
            {
                // check if there is enough space above
                if (ptOrigin.Y > sizeSelf.Height)
                {
                    // do position the control above the window
                    y -= ptSize.Height + sizeSelf.Height;
                }

                // else: not enough space below nor above, leave below
            }

            // now check left/right too
            Coord x = ptOrigin.X;

            if (App.Current.LangDirection == LangDirection.RightToLeft)
            {
                // shift the window to the left instead of the right.
                x -= ptSize.Width;
                // also shift it by window width.
                x -= sizeSelf.Width;
            }
            else
            {
                x += ptSize.Width;
            }

            if (x + sizeSelf.Width > posScreen.X + sizeScreen.Width)
            {
                x = x + ptSize.Width - sizeSelf.Width;

                if (x + sizeSelf.Width > posScreen.X + sizeScreen.Width)
                {
                    x = posScreen.X + sizeScreen.Width - sizeSelf.Width;
                }
            }

            x = Math.Max(x, posScreen.X);

            Location = (x, y);
        }

        /// <summary>
        /// Default implementation of the left mouse button double click event
        /// for the main control of the popup window.
        /// </summary>
        /// <param name="sender">Event object.</param>
        /// <param name="e">Event arguments.</param>
        protected virtual void OnMainControlMouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if (HideOnDoubleClick && e.ChangedButton == MouseButton.Left)
            {
                HidePopup(ModalResult.Accepted);
            }
        }

        /// <inheritdoc/>
        protected override void OnClosing(WindowClosingEventArgs e)
        {
            e.Cancel = true;
            HidePopup(ModalResult.Canceled);
        }

        /// <inheritdoc/>
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                AddGlobalNotification(notification);
            }
            else
            {
                RemoveGlobalNotification(notification);
            }
        }

        /// <inheritdoc/>
        protected override void DisposeManaged()
        {
            RemoveGlobalNotification(notification);
            base.DisposeManaged();
        }

        /// <summary>
        /// Creates main control of the popup window.
        /// </summary>
        protected virtual AbstractControl CreateMainControl()
        {
            var result = contentType is not null ? (AbstractControl?)Activator.CreateInstance(contentType) : null;
            result ??= new();
            return result;
        }

        /// <summary>
        /// Override to bind events to the main control of the popup window.
        /// </summary>
        /// <param name="control">Control which events to bind.</param>
        protected virtual void BindEvents(AbstractControl? control)
        {
            if (control is null)
                return;
            control.MouseDoubleClick += OnMainControlMouseDoubleClick;
            control.MouseLeftButtonUp += OnMainControlMouseLeftButtonUp;
        }

        /// <inheritdoc/>
        protected override void OnTitleChanged(EventArgs e)
        {
            base.OnTitleChanged(e);
            titleLabel.Text = Title;
        }

        /// <summary>
        /// Override to unbind events to the main control of the popup window.
        /// </summary>
        /// <param name="control">Control which events to unbind.</param>
        protected virtual void UnbindEvents(AbstractControl? control)
        {
            if (control is null)
                return;
            control.MouseDoubleClick -= OnMainControlMouseDoubleClick;
            control.MouseLeftButtonUp -= OnMainControlMouseLeftButtonUp;
        }

        /// <summary>
        /// Called before popup is shown.
        /// </summary>
        protected virtual void BeforeShowPopup()
        {
        }

        /// <summary>
        /// Called after popup is shown.
        /// </summary>
        protected virtual void AfterShowPopup()
        {
        }

        /// <summary>
        /// Default implementation of the left mouse button up event
        /// for the popup control.
        /// </summary>
        /// <param name="sender">Event object.</param>
        /// <param name="e">Event arguments.</param>
        protected virtual void OnMainControlMouseLeftButtonUp(object? sender, MouseEventArgs e)
        {
            if (HideOnClick && HideOnClickPoint(e.Location))
            {
                HidePopup(ModalResult.Accepted);
            }
        }

        /// <summary>
        /// Gets whether mouse click on the specified point in the control closes popup window.
        /// </summary>
        /// <param name="point">Point to check.</param>
        /// <returns></returns>
        protected virtual bool HideOnClickPoint(PointD point) => true;

        /// <inheritdoc/>
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (HideOnEscape && e.Key == Key.Escape && e.ModifierKeys == UI.ModifierKeys.None)
            {
                e.Suppressed();
                HidePopup(ModalResult.Canceled);
            }
            else
                if (HideOnEnter && e.Key == Key.Enter && e.ModifierKeys == UI.ModifierKeys.None)
                {
                    e.Suppressed();
                    HidePopup(ModalResult.Accepted);
                }

            base.OnKeyDown(e);
        }

        /// <summary>
        /// Called when the OK button is clicked.
        /// </summary>
        protected virtual void OnOkButtonClick()
        {
            HidePopup(ModalResult.Accepted);
        }

        /// <summary>
        /// Called when the Cancel button is clicked.
        /// </summary>
        protected virtual void OnCancelButtonClick()
        {
            HidePopup(ModalResult.Canceled);
        }

        /// <summary>
        /// Gets the default minimum height of the popup window.
        /// </summary>
        /// <returns>The default minimum height.</returns>
        protected virtual float GetDefaultMinHeight()
        {
            return Coord.Max(
                Window.FrameMetrics.GetCaptionAreaHeight(App.SafeWindow),
                ToolBar.DefaultMinItemSize);
        }

        /// <summary>
        /// Creates the grip component used for moving the target control
        /// when user interacts with the title bar.
        /// This method is called from the constructor and can be overridden
        /// in derived classes to customize the grip component's appearance and behavior.
        /// </summary>
        /// <returns> The created grip component. </returns>
        protected virtual GripComponent CreateGripComponent()
        {
            return new GripComponent();
        }

        /// <summary>
        /// Creates the title label for the popup window.
        /// This method is called from the constructor and can be overridden
        /// in derived classes to customize the title label's appearance and behavior.
        /// </summary>
        /// <returns> The created title label. </returns>
        protected virtual Label CreateTitleLabel()
        {
            var label = new Label();
            label.VerticalAlignment = VerticalAlignment.Center;
            label.HorizontalAlignment = HorizontalAlignment.Left;
            label.Margin = DefaultTitleMargin;
            label.InputTransparent = true;
            return label;
        }

        /// <summary>
        /// Deactivates the popup window if required.
        /// </summary>
        protected virtual void DeactivateIfRequired()
        {
            if (HideOnDeactivate && Visible)
            {
                Post(() => HidePopup(ModalResult.Canceled, focusOwner: false));
            }
        }

        /// <inheritdoc/>
        protected override void OnDeactivated(EventArgs e)
        {
            base.OnDeactivated(e);

            DeactivateIfRequired();
        }

        private bool IgnoreSubscriberEvent(AbstractControl? control)
        {
            return !Visible;
        }

        private void DeactivatePopupIfMe(object? s)
        {
            if (s is not AbstractControl control)
                return;
            if (IgnoreSubscriberEvent(control))
                return;
            if (control.ParentWindow != this && control != this)
                return;
            DeactivateIfRequired();
        }

        /// <summary>
        /// Represents the arguments used to show a popup window.
        /// </summary>
        /// <param name="Control">The control which called the popup.</param>
        /// <param name="Position">The optional horizontal and vertical alignment of the popup.</param>
        /// <param name="Origin">The optional origin point of the popup.</param>
        /// <param name="Size">The optional size of the popup.</param>
        public record ShowPopupArgs
        (
            AbstractControl? Control,
            HVDropDownAlignment? Position,
            PointD? Origin,
            SizeD? Size
        );

        private class ToolBarPanel : Panel
        {
            protected override void OnGotFocus(EventArgs e)
            {
                base.OnGotFocus(e);
            }
        }
    }
}