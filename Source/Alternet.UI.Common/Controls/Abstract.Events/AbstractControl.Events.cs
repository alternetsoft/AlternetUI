using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

namespace Alternet.UI
{
    public partial class AbstractControl
    {
        private EventHandler? click;

        /// <summary>
        /// Occurs when the control gets focus. This is the same as the <see cref="GotFocus"/> event
        /// and is added for compatibility with legacy code.
        /// </summary>
        [Category(KnownMemberCategory.Focus)]
        [Browsable(false)]
        public event EventHandler? Enter
        {
            add
            {
                GotFocus += value;
            }

            remove
            {
                GotFocus -= value;
            }
        }

        /// <summary>
        /// Occurs when the control loses focus. This is the same as the <see cref="LostFocus"/> event
        /// and is added for compatibility with legacy code.
        /// </summary>
        [Category(KnownMemberCategory.Focus)]
        [Browsable(false)]
        public event EventHandler? Leave
        {
            add
            {
                LostFocus += value;
            }
            remove
            {
                LostFocus -= value;
            }
        }

        /// <summary>
        /// Occurs during a drag operation. It is raised when
        /// a drag-and-drop operation is started. With this event,
        /// the source of a drag event can modify the appearance
        /// of the mouse pointer in order to give the user visual
        /// feedback during a drag-and-drop operation.
        /// </summary>
        /// <remarks>
        /// Currently is not used.
        /// </remarks>
        [Category(KnownMemberCategory.DragDrop)]
        public event GiveFeedbackEventHandler? GiveFeedback;

        /// <summary>
        /// Occurs when preferred size of the control is requested by the layout system.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler<DefaultPreferredSizeEventArgs>? RequestPreferredSize;

        /// <summary>
        /// Occurs when the <see cref="LayoutMaxSize"/> property has changed.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? LayoutMaxSizeChanged;

        /// <summary>
        /// Occurs when a drop-down menu is about to be displayed,
        /// allowing the event handler to cancel the operation.
        /// </summary>
        /// <remarks>This event is raised before the drop-down menu is shown.
        /// Handlers can inspect the event arguments to determine the context of the menu
        /// and set the <see cref="CancelEventArgs.Cancel"/>
        /// property to <see langword="true"/> to prevent the menu from being displayed.</remarks>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler<BaseCancelEventArgs>? DropDownMenuShowing;

        /// <summary>
        /// Occurs when the layout of the various visual elements changes.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? LayoutUpdated;

        /// <summary>
        /// Occurs when the context menu for the control is changed.
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler? ContextMenuChanged;

        /// <summary>
        /// Occurs when the context menu for the control is created.
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler? ContextMenuCreated;

        /// <summary>
        /// Occurs when the mouse pointer rests on the control.
        /// </summary>
        /// <remarks>
        /// The system starts tracking when the mouse moves over a control.
        /// If the pointer remains stationary within a small rectangle(default: 4×4 dips)
        /// for a set time(default: 400 ms), the MouseHover event fires.
        /// </remarks>
        [Category(KnownMemberCategory.Mouse)]
        public event EventHandler? MouseHover;

        /// <summary>
        /// Occurs when cell settings are changed.
        /// </summary>
        /// <remarks>
        /// Cell settings include <see cref="RowIndex"/>, <see cref="ColumnIndex"/>,
        /// <see cref="RowSpan"/>, <see cref="ColumnSpan"/> and other properties.
        /// </remarks>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? CellChanged;

        /// <summary>
        /// Occurs when a context menu is about to be displayed,
        /// allowing the event handler to cancel the operation,
        /// substitute context menu, or implement custom logic.
        /// </summary>
        /// <remarks>This event is raised before the context menu is shown.
        /// Handlers can inspect the event arguments, change the context menu
        /// stored in the <see cref="HandledEventArgs{T}.Value"/> property,
        /// and set the <see cref="HandledEventArgs.Handled"/>
        /// property to <see langword="true"/> to prevent the menu from being displayed.</remarks>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler<HandledEventArgs<ContextMenu?>>? ContextMenuShowing;

        /// <summary>
        /// Occurs when the window is activated in code or by the user.
        /// </summary>
        /// <remarks>
        /// To activate a window at run time using code, call
        /// the <see cref="Window.Activate"/> method.
        /// You can use this event for
        /// tasks such as updating the contents of the window based on changes made to the
        /// window's data when the window was not activated.
        /// </remarks>
        [Category(KnownMemberCategory.Focus)]
        public event EventHandler? Activated;

        /// <summary>
        /// Occurs when the value of the <see cref="Title"/> property changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? TitleChanged;

        /// <summary>
        /// Occurs when the value of the <see cref="ParentBackColor"/> property changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? ParentBackColorChanged;

        /// <summary>
        /// Occurs when the mouse pointer is moved over the control.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? MouseMove;

        /// <summary>
        /// Occurs when screen is touched by the user's finger.
        /// </summary>
        /// <remarks>
        /// This event is not fired on all platforms.
        /// </remarks>
        [Category(KnownMemberCategory.Mouse)]
        public event EventHandler<TouchEventArgs>? Touch;

        /// <summary>
        /// Occurs when the mouse pointer is over the control and a
        /// mouse button is pressed.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? MouseDown;

        /// <summary>
        /// Occurs when the mouse pointer is over the child control and a
        /// mouse button is pressed.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? ChildMouseDown;

        /// <summary>
        /// Occurs when the mouse pointer is over the child control and a
        /// mouse button is released.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? ChildMouseUp;

        /// <summary>
        /// Occurs when the mouse pointer is over the control and a mouse button
        /// is released.</summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? MouseUp;

        /// <summary>
        /// Occurs when the mouse wheel moves while the control has focus.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? MouseWheel;

        /// <summary>
        /// Occurs when the mouse pointer is over the control and left
        /// mouse button is pressed.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? MouseLeftButtonDown;

        /// <summary>
        /// Occurs when the mouse pointer is over the control and right
        /// mouse button is pressed.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? MouseRightButtonDown;

        /// <summary>
        /// Occurs when the mouse pointer is over the control and right mouse button
        /// is released.</summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? MouseRightButtonUp;

        /// <summary>
        /// Occurs when the control needs to layout its children.</summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler<HandledEventArgs>? CustomLayout;

        /// <summary>
        /// Occurs when the control is double clicked by the mouse.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? MouseDoubleClick;

        /// <summary>
        /// Occurs when the control is double clicked by the mouse.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        [Browsable(false)]
        public event MouseEventHandler? DoubleClick;

        /// <summary>
        /// Occurs when the mouse pointer is over the control and left mouse button
        /// is released.</summary>
        [Category(KnownMemberCategory.Mouse)]
        public event MouseEventHandler? MouseLeftButtonUp;

        /// <summary>
        /// Occurs when the control's handle is created.
        /// </summary>
        [Category(KnownMemberCategory.Private)]
        [Browsable(false)]
        public event EventHandler? HandleCreated;

        /// <summary>
        /// Occurs after the control's handle is destroyed.
        /// </summary>
        [Category(KnownMemberCategory.Private)]
        [Browsable(false)]
        public event EventHandler? HandleDestroyed;

        /// <summary>
        /// Occurs when the window loses focus and is no longer the active window.
        /// </summary>
        /// <remarks>
        /// You can use this event to perform tasks such as updating another window in
        /// your application with data from the deactivated window.
        /// </remarks>
        [Category(KnownMemberCategory.Focus)]
        public event EventHandler? Deactivated;

        /// <summary>
        /// Occurs before the handle of the associated native control is destroyed.
        /// </summary>
        /// <remarks>This event allows subscribers to perform any necessary cleanup or actions before the
        /// handle of the native control is destroyed.
        /// Ensure that any resources tied to the handle are released or finalized in the event
        /// handler.</remarks>
        [Category(KnownMemberCategory.Private)]
        [Browsable(false)]
        public event EventHandler? BeforeHandleDestroyed;

        /// <summary>
        /// Occurs when the control gets focus.
        /// </summary>
        [Category(KnownMemberCategory.Focus)]
        public event EventHandler? GotFocus;

        /// <summary>
        /// Occurs during a drag-and-drop operation and enables the drag source
        /// to determine whether the drag-and-drop operation should be canceled.
        /// </summary>
        /// <remarks>
        /// Currently this event is not called.
        /// </remarks>
        [Category(KnownMemberCategory.DragDrop)]
        public event QueryContinueDragEventHandler? QueryContinueDrag;

        /// <summary>
        /// Occurs when a key is pressed while the control has focus.
        /// </summary>
        [Category(KnownMemberCategory.Key)]
        public event KeyEventHandler? KeyDown;

        /// <summary>
        /// Occurs when a key is released while the control has focus.
        /// </summary>
        [Category(KnownMemberCategory.Key)]
        public event KeyEventHandler? KeyUp;

        /// <summary>
        /// Occurs when the control lost focus.
        /// </summary>
        [Category(KnownMemberCategory.Focus)]
        public event EventHandler? LostFocus;

        /// <summary>
        /// Occurs when the <see cref="AbstractControl.Text" /> property value changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? TextChanged;

        /// <summary>
        /// Occurs when the <see cref="AbstractControl.Text" /> property value changes.
        /// </summary>
        /// <remarks>
        /// This is a delayed event. If multiple events are occurred during the delay,
        /// they are ignored.
        /// </remarks>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler<EventArgs>? DelayedTextChanged
        {
            add => delayedTextChanged.Delayed += value;
            remove => delayedTextChanged.Delayed -= value;
        }

        /// <summary>
        /// Occurs when a character, space or backspace key is pressed while the control has focus.
        /// </summary>
        [Category(KnownMemberCategory.Key)]
        public event KeyPressEventHandler? KeyPress;

        /// <summary>
        /// Occurs before the <see cref="AbstractControl.KeyDown" /> event when a key is pressed
        /// while focus is on this control.
        /// </summary>
        [Category(KnownMemberCategory.Key)]
        public event PreviewKeyDownEventHandler? PreviewKeyDown;

        /// <summary>
        /// Occurs when the <see cref="VisualState"/> property value changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? VisualStateChanged;

        /// <summary>
        /// Occurs when the <see cref="ToolTip"/> property value changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? ToolTipChanged;

        /// <summary>
        /// Occurs when the <see cref="IsMouseOver"/> property value changes.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event EventHandler? IsMouseOverChanged;

        /// <summary>
        /// Occurs when the <see cref="BackColor"/> property value changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? BackColorChanged;

        /// <summary>
        /// Occurs when the <see cref="ForeColor"/> property value changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? ForeColorChanged;

        /// <summary>
        /// Occurs when the <see cref="InUpdates"/> property value changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? InUpdatesChanged;

        /// <summary>
        /// Occurs when long tap gesture is recognized.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event EventHandler<LongTapEventArgs>? LongTap;

        /// <summary>
        /// Occurs when the control is clicked.
        /// </summary>
        [Category(KnownMemberCategory.Action)]
        public virtual event EventHandler? Click
        {
            add
            {
                click += value;
            }

            remove => click -= value;
        }

        /// <summary>
        /// Occurs when <see cref="Parent"/> is changed.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? ParentChanged;

        /// <summary>
        /// Occurs when the control is redrawn.
        /// </summary>
        /// <remarks>
        /// The <see cref="Paint"/> event is raised when the control is redrawn.
        /// It passes an instance of <see cref="PaintEventArgs"/> to the method(s)
        /// that handles the <see cref="Paint"/> event.
        /// </remarks>
        [Category(KnownMemberCategory.Appearance)]
        public event PaintEventHandler? Paint;

        /// <summary>
        /// Occurs when the value of the <see cref="Margin"/> property changes.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? MarginChanged;

        /// <summary>
        /// Occurs when the value of the <see cref="Padding"/> property changes.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? PaddingChanged;

        /// <summary>
        /// Occurs when the value of the <see cref="Visible"/> property changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? VisibleChanged;

        /// <summary>
        /// Occurs when the value of the <see cref="Visible"/> property is about to change.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? VisibleChanging;

        /// <summary>
        /// Occurs after control was shown.
        /// </summary>
        [Category(KnownMemberCategory.Appearance)]
        public event EventHandler? AfterShow;

        /// <summary>
        /// Occurs when the control is first displayed.
        /// </summary>
        /// <remarks>This event is raised after the control becomes
        /// visible to the user. Handlers can use
        /// this event to perform initialization or actions that
        /// should occur when the control is shown. This event is
        /// only triggered once per control instance.</remarks>
        [Category(KnownMemberCategory.Appearance)]
        public event EventHandler? Shown;

        /// <summary>
        /// Occurs after control was hidden.
        /// </summary>
        [Category(KnownMemberCategory.Appearance)]
        public event EventHandler? AfterHide;

        /// <summary>
        /// Occurs when the control loses mouse capture.
        /// </summary>
        /// <remarks>
        /// In rare scenarios, you might need to detect unexpected input.
        /// For example, consider the following scenarios.
        /// <list type="bullet">
        /// <item>During a mouse operation, the user opens the Start menu by
        /// pressing the Windows key or CTRL+ESC.</item>
        /// <item>During a mouse operation, the user switches to another program
        /// by pressing ALT+TAB.</item>
        /// <item>During a mouse operation, another program displays a window or
        /// a message box that takes focus away from the current application.</item>
        /// </list>
        /// Mouse operations can include clicking and holding the mouse on a form
        /// or a control, or performing a mouse drag operation.
        /// If you have to detect when a form or a control loses mouse capture
        /// for these and related unexpected scenarios, you can use the
        /// <see cref="MouseCaptureLost"/> event.
        /// </remarks>
        [Category(KnownMemberCategory.Mouse)]
        public event EventHandler? MouseCaptureLost;

        /// <summary>
        /// Same as <see cref="MouseCaptureLost"/>. This event is added for the compatibility with
        /// legacy code.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        [Browsable(false)]
        public event EventHandler? MouseCaptureChanged;

        /// <summary>
        /// When implemented by a class, occurs when user requests help for a control
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public event HelpEventHandler? HelpRequested;

        /// <summary>
        /// Occurs when exception is raised inside <see cref="AvoidException"/>.
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler<ThrowExceptionEventArgs>? ProcessException;

        /// <summary>
        /// Occurs when the mouse pointer enters the control.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event EventHandler? MouseEnter;

        /// <summary>
        /// Occurs when the mouse pointer leaves the control.
        /// </summary>
        [Category(KnownMemberCategory.Mouse)]
        public event EventHandler? MouseLeave;

        /// <summary>
        /// Occurs when call to <see cref="PerformLayout"/> is ignored because the layout is already being performed.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? PerformLayoutIgnored;

        /// <summary>
        /// Occurs when the child control is removed from this control.
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler<BaseEventArgs<AbstractControl>>? ChildRemoved;

        /// <summary>
        /// Occurs when the size of a child control is changed.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler<BaseEventArgs<AbstractControl>>? ChildSizeChanged;

        /// <summary>
        /// Occurs when the bounds of a child control are changed.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler<BaseEventArgs<AbstractControl>>? ChildBoundsChanged;

        /// <summary>
        /// Occurs when the layout of a child element has been updated.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler<BaseEventArgs<AbstractControl>>? ChildLayoutUpdated;

        /// <summary>
        /// Occurs when the child control's <see cref="Visible"/> property is changed.
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler<BaseEventArgs<AbstractControl>>? ChildVisibleChanged;

        /// <summary>
        /// Occurs when the child control is added to this control.
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler<BaseEventArgs<AbstractControl>>? ChildInserted;

        /// <summary>
        /// Occurs when the value of the <see cref="Enabled"/> property changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? EnabledChanged;

        /// <summary>
        /// Occurs when the value of the <see cref="Background"/> property changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? BackgroundChanged;

        /// <summary>
        /// Occurs when the value of the <see cref="Foreground"/> property changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? ForegroundChanged;

        /// <summary>
        /// Occurs when the value of the <see cref="Font"/> property changes.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler? FontChanged;

        /// <summary>
        /// Occurs when the value of the <see cref="VerticalAlignment"/>
        /// property changes.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? VerticalAlignmentChanged;

        /// <summary>
        /// Occurs when the value of the <see cref="HorizontalAlignment"/>
        /// property changes.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? HorizontalAlignmentChanged;

        /// <summary>
        /// Occurs when the control's size is changed.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? SizeChanged;

        /// <summary>
        /// Occurs when the control's size is changed.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? Resize;

        /// <summary>
        /// Occurs when the control's location is changed.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? LocationChanged;

        /// <summary>
        /// Occurs when the control's bounds are changed.
        /// </summary>
        [Category(KnownMemberCategory.Layout)]
        public event EventHandler? BoundsChanged;

        /// <summary>
        /// Occurs when a drag-and-drop operation needs to be started.
        /// </summary>
        /// <example>
        /// The simplest event implementation is the following:
        /// <code>
        /// private IDataObject GetDataObject()
        /// {
        ///     var result = new DataObject();
        ///     result.SetData(DataFormats.Text, "Test data string.");
        ///     return result;
        /// }
        ///
        /// private void ControlPanel_DragStart(object sender, DragStartEventArgs e)
        /// {
        ///     if (e.DistanceIsLess)
        ///         return;
        ///     e.DragStarted = true;
        ///     var result = DoDragDrop(GetDataObject(), DragDropEffects.Copy | DragDropEffects.Move);
        /// }
        /// </code>
        /// </example>
        [Category(KnownMemberCategory.DragDrop)]
        public event EventHandler<DragStartEventArgs>? DragStart;

        /// <summary>
        /// Occurs when a drag-and-drop operation is completed.
        /// </summary>
        [Category(KnownMemberCategory.DragDrop)]
        public event EventHandler<DragEventArgs>? DragDrop;

        /// <summary>
        /// Occurs when an object is dragged over the control's bounds.
        /// </summary>
        [Category(KnownMemberCategory.DragDrop)]
        public event EventHandler<DragEventArgs>? DragOver;

        /// <summary>
        /// Occurs when an object is dragged into the control's bounds.
        /// </summary>
        [Category(KnownMemberCategory.DragDrop)]
        public event EventHandler<DragEventArgs>? DragEnter;

        /// <summary>
        /// Occurs when an object is dragged out of the control's bounds.
        /// </summary>
        [Category(KnownMemberCategory.DragDrop)]
        public event EventHandler? DragLeave;

        /// <summary>
        /// Occurs when the DPI setting changes on the display device
        /// where the form is currently displayed.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event DpiChangedEventHandler? DpiChanged;

        /// <summary>
        /// Occurs when the system colors change.
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler? SystemColorsChanged;

        /// <summary>
        /// Occurs when the validation errors have changed for this control or its child controls.
        /// </summary>
        [Category(KnownMemberCategory.PropertyChanged)]
        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        /// <summary>
        /// Occurs when a control's display requires redrawing.
        /// </summary>
        [Category(KnownMemberCategory.Appearance)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public event InvalidateEventHandler? Invalidated;

        /// <summary>
        /// Resets the <see cref="AfterHide"/> event handler.
        /// </summary>
        public void ResetAfterHideEvent()
        {
            AfterHide = null;
        }

        /// <summary>
        /// Resets the <see cref="MouseHover"/> event handler.
        /// </summary>
        public void ResetMouseHoverEvent()
        {
            MouseHover = null;
        }
    }
}
