using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Contains URLs for svg images that are included in the library resources.
    /// </summary>
    [Obsolete("This class is no longer used by KnownSvgImages.")]
    public static class KnownSvgUrls
    {
        /// <summary>
        /// Gets or sets a delegate that provides a custom image URL for a given input string.
        /// </summary>
        /// <remarks>If set, this delegate is invoked to determine the image URL based on the input. If
        /// null, the default image URL resolution is used. This can be used to override
        /// or customize image sourcing logic at runtime.</remarks>
        public static Func<string, string>? ImageUrlOverride;

        /// <summary>
        /// Gets template for the svg resource URLs used by <see cref="GetImageUrl(string)"/>.
        /// </summary>
        public static string ResTemplate { get; } =
            "embres:Alternet.UI.Common.Resources.Svg.{0}.svg?assembly=Alternet.UI.Common";

        /// <summary>
        /// Gets or sets url used to load "Headphones" svg image.
        /// </summary>
        public static string UrlImageHeadphones { get; set; } = GetImageUrl("alternet-headphones");

        /// <summary>
        /// Gets or sets url used to load "Paperclip" svg image.
        /// </summary>
        public static string UrlImagePaperclip { get; set; } = GetImageUrl("alternet-paperclip");

        /// <summary>
        /// Gets or sets url used to load "Repeat" svg image.
        /// </summary>
        public static string UrlImageRepeat { get; set; } = GetImageUrl("alternet-repeat");

        /// <summary>
        /// Gets or sets url used to load "Toggle Off" svg image.
        /// </summary>
        public static string UrlImageToggleOff { get; set; } = GetImageUrl("alternet-toggle-off");

        /// <summary>
        /// Gets or sets url used to load "Calendar Plus" svg image.
        /// </summary>
        public static string UrlImageCalendarPlus { get; set; } = GetImageUrl("alternet-calendar-plus");

        /// <summary>
        /// Gets or sets url used to load "Exit" svg image.
        /// </summary>
        public static string UrlImageExit { get; set; } = GetImageUrl("alternet-exit");

        /// <summary>
        /// Gets or sets url used to load "Globe Location" svg image.
        /// </summary>
        public static string UrlImageGlobeLocation { get; set; } = GetImageUrl("alternet-globe-location");

        /// <summary>
        /// Gets or sets url used to load "Globe" svg image.
        /// </summary>
        public static string UrlImageGlobe { get; set; } = GetImageUrl("alternet-globe");

        /// <summary>
        /// Gets or sets url used to load "Dismiss Circle Filled" svg image.
        /// </summary>
        public static string UrlImageDismissCircleFilled { get; set; } = GetImageUrl("alternet-dismiss-circle-filled");

        /// <summary>
        /// Gets or sets url used to load "Dismiss" svg image.
        /// </summary>
        public static string UrlImageDismiss { get; set; } = GetImageUrl("alternet-dismiss");

        /// <summary>
        /// Gets or sets url used to load "Panel Bottom Filled" svg image.
        /// </summary>
        public static string UrlImagePanelBottomFilled { get; set; } = GetImageUrl("alternet-panel-bottom-filled");

        /// <summary>
        /// Gets or sets url used to load "Panel Left Filled" svg image.
        /// </summary>
        public static string UrlImagePanelLeftFilled { get; set; } = GetImageUrl("alternet-panel-left-filled");

        /// <summary>
        /// Gets or sets url used to load "Toggle On" svg image.
        /// </summary>
        public static string UrlImageToggleOn { get; set; } = GetImageUrl("alternet-toggle-on");

        /// <summary>
        /// Gets or sets url used to load "Debug Output" svg image.
        /// </summary>
        public static string UrlImageDebugOutput { get; set; } = GetImageUrl("alternet-debug-output");

        /// <summary>
        /// Gets or sets url used to load "Toggle Intermediate" svg image.
        /// </summary>
        public static string UrlImageToggleIntermediate { get; set; } = GetImageUrl("alternet-toggle-null");

        /// <summary>
        /// Gets or sets url used to load "Range Distance" svg image.
        /// </summary>
        public static string UrlImageRangeDistance { get; set; } = GetImageUrl("alternet-range-dist");
        
        /// <summary>
        /// Gets or sets url used to load "Range End" svg image.
        /// </summary>
        public static string UrlImageRangeEnd { get; set; } = GetImageUrl("alternet-range-end");
        
        /// <summary>
        /// Gets or sets url used to load "Range Start" svg image.
        /// </summary>
        public static string UrlImageRangeStart { get; set; } = GetImageUrl("alternet-range-start");

        /// <summary>
        /// Gets or sets url used to load "Output" svg image.
        /// </summary>
        public static string UrlImageOutput { get; set; } = GetImageUrl("alternet-output");

        /// <summary>
        /// Gets or sets url used to load "Format Align Left" svg image.
        /// </summary>
        public static string UrlImageFormatAlignLeft { get; set; } = GetImageUrl("alternet-format-align-left");

        /// <summary>
        /// Gets or sets url used to load "Pen to Square" svg image.
        /// </summary>
        public static string UrlImagePenToSquare { get; set; } = GetImageUrl("alternet-pen-to-square");

        /// <summary>
        /// Gets or sets url used to load "Tag" svg image.
        /// </summary>
        public static string UrlImageTag { get; set; } = GetImageUrl("alternet-tag");

        /// <summary>
        /// Gets or sets url used to load "Location" svg image.
        /// </summary>
        public static string UrlImageLocation { get; set; } = GetImageUrl("alternet-location");

        /// <summary>
        /// Gets or sets url used to load "User" svg image.
        /// </summary>
        public static string UrlImageUser { get; set; } = GetImageUrl("alternet-user");

        /// <summary>
        /// Gets or sets url used to load "Bolt" svg image.
        /// </summary>
        public static string UrlImageBolt { get; set; } = GetImageUrl("alternet-bolt");

        /// <summary>
        /// Gets or sets url used to load "Work Outline" svg image.
        /// </summary>
        public static string UrlImageWorkOutline { get; set; } = GetImageUrl("alternet-work-outline");

        /// <summary>
        /// Gets or sets url used to load "Square Check Filled" svg image.
        /// </summary>
        public static string UrlImageSquareCheckFilled { get; set; }
            = GetImageUrl("alternet-square-check-filled");

        /// <summary>
        /// Gets or sets url used to load "Arrows Spin Pencil" svg image.
        /// </summary>
        public static string UrlImageArrowsSpinPencil { get; set; } = GetImageUrl("alternet-arrows-spin-pencil");

        /// <summary>
        /// Gets or sets url used to load "Slash" svg image.
        /// </summary>
        public static string UrlImageSlash { get; set; } = GetImageUrl("alternet-slash");

        /// <summary>
        /// Gets or sets url used to load "Small Pen" svg image.
        /// </summary>
        public static string UrlImageSmallPen { get; set; } = GetImageUrl("alternet-small-pen");

        /// <summary>
        /// Gets or sets url used to load "Backspace" svg image.
        /// </summary>
        public static string UrlImageBackspace { get; set; } = GetImageUrl("alternet-backspace");

        /// <summary>
        /// Gets or sets url used to load "Square Minus Filled" svg image.
        /// </summary>
        public static string UrlImageSquareMinusFilled { get; set; }
            = GetImageUrl("alternet-square-minus-filled");

        /// <summary>
        /// Gets or sets url used to load "Calendar" svg image.
        /// </summary>
        public static string UrlImageCalendar { get; set; } = GetImageUrl("alternet-calendar");

        /// <summary>
        /// Gets or sets url used to load "Hourglass Start" svg image.
        /// </summary>
        public static string UrlImageHourglassStart { get; set; } = GetImageUrl("alternet-hourglass-start");

        /// <summary>
        /// Gets or sets url used to load "Hourglass End" svg image.
        /// </summary>
        public static string UrlImageHourglassEnd { get; set; } = GetImageUrl("alternet-hourglass-end");

        /// <summary>
        /// Gets or sets url used to load "Hourglass Half" svg image.
        /// </summary>
        public static string UrlImageHourglassHalf { get; set; } = GetImageUrl("alternet-hourglass-half");

        /// <summary>
        /// Gets or sets url used to load "Hourglass" svg image.
        /// </summary>
        public static string UrlImageHourglass { get; set; } = GetImageUrl("alternet-hourglass");

        /// <summary>
        /// Gets or sets url used to load "Calendar Check" svg image.
        /// </summary>
        public static string UrlImageCalendarCheck { get; set; } = GetImageUrl("alternet-calendar-check");

        /// <summary>
        /// Gets or sets url used to load "Clock" svg image.
        /// </summary>
        public static string UrlImageClock { get; set; } = GetImageUrl("alternet-clock");

        /// <summary>
        /// Gets or sets url used to load "Rotate" svg image.
        /// </summary>
        public static string UrlImageRotate { get; set; } = GetImageUrl("alternet-rotate");

        /// <summary>
        /// Gets or sets url used to load "Apps" svg image.
        /// </summary>
        public static string UrlImageApps { get; set; } = GetImageUrl("alternet-apps");

        /// <summary>
        /// Gets or sets url used to load "Grid Dots" svg image.
        /// </summary>
        public static string UrlImageGridDots { get; set; } = GetImageUrl("alternet-grid-dots");

        /// <summary>
        /// Gets or sets url used to load "Folder Ellipsis" svg image.
        /// </summary>
        public static string UrlImageFolderEllipsis { get; set; } = GetImageUrl("alternet-folder-ellipsis");

        /// <summary>
        /// Gets or sets url used to load "Square Plus Filled" svg image.
        /// </summary>
        public static string UrlImageSquarePlusFilled { get; set; }
            = GetImageUrl("alternet-square-plus-filled");

        /// <summary>
        /// Gets or sets url used to load "Bell" svg image.
        /// </summary>
        public static string UrlImageBell { get; set; } = GetImageUrl("alternet-bell");

        /// <summary>
        /// Gets or sets url used to load "Circle Checkmark" svg image which can be used
        /// for indicating a checked state of the menu item.
        /// </summary>
        public static string UrlImageCircleCheckmark { get; set; } = GetImageUrl("alternet-circle-checkmark");

        /// <summary>
        /// Gets or sets url used to load "Square" svg image.
        /// </summary>
        public static string UrlImageSquare { get; set; } = GetImageUrl("alternet-square");

        /// <summary>
        /// Gets or sets url used to load "Window Maximize" svg image.
        /// </summary>
        public static string UrlImageWindowMaximize { get; set; } = GetImageUrl("alternet-window-maximize");

        /// <summary>
        /// Gets or sets url used to load "Window Minimize" svg image.
        /// </summary>
        public static string UrlImageWindowMinimize { get; set; } = GetImageUrl("alternet-window-minimize");

        /// <summary>
        /// Gets or sets url used to load "Window Restore" svg image.
        /// </summary>
        public static string UrlImageWindowRestore { get; set; } = GetImageUrl("alternet-window-restore");

        /// <summary>
        /// Gets or sets url used to load "Circle Dot Filled" svg image.
        /// </summary>
        public static string UrlImageCircleDotFilled { get; set; }
            = GetImageUrl("alternet-circle-dot-filled");

        /// <summary>
        /// Gets or sets url used to load "Circle Dot" svg image.
        /// </summary>
        public static string UrlImageCircleDot { get; set; } = GetImageUrl("alternet-circle-dot");

        /// <summary>
        /// Gets or sets url used to load "Triangle Arrow Down" svg image.
        /// </summary>
        public static string UrlImageTriangleArrowDown { get; set; }
            = GetImageUrl("alternet-triangle-arrow-down");

        /// <summary>
        /// Gets or sets url used to load "Triangle Arrow Left" svg image.
        /// </summary>
        public static string UrlImageTriangleArrowLeft { get; set; }
            = GetImageUrl("alternet-triangle-arrow-left");

        /// <summary>
        /// Gets or sets url used to load "Triangle Arrow Right" svg image.
        /// </summary>
        public static string UrlImageTriangleArrowRight { get; set; }
            = GetImageUrl("alternet-triangle-arrow-right");

        /// <summary>
        /// Gets or sets url used to load "Triangle Arrow Up" svg image.
        /// </summary>
        public static string UrlImageTriangleArrowUp { get; set; }
            = GetImageUrl("alternet-triangle-arrow-up");

        /// <summary>
        /// Gets or sets url used to load an empty svg image.
        /// </summary>
        public static string UrlImageEmpty { get; set; } = GetImageUrl("alternet-empty");

        /// <summary>
        /// Gets or sets url used to load "Error" svg image used in MessageBox like dialogs.
        /// </summary>
        public static string UrlImageMessageBoxError { get; set; } =
            GetImageUrl("alternet-circle-xmark");

        /// <summary>
        /// Gets or sets url used to load "Search" svg image used in toolbars.
        /// </summary>
        public static string UrlImageSearch { get; set; } =
            GetImageUrl("alternet-search");

        /// <summary>
        /// Gets or sets url used to load "File|New" svg image used in toolbars.
        /// </summary>
        public static string UrlImageFileNew { get; set; } =
            GetImageUrl("alternet-file");

        /// <summary>
        /// Gets or sets url used to load "Eye on" svg image.
        /// </summary>
        public static string UrlImageEyeOn { get; set; } = GetImageUrl("alternet-eye-on");

        /// <summary>
        /// Gets or sets url used to load "Eye off" svg image.
        /// </summary>
        public static string UrlImageEyeOff { get; set; } = GetImageUrl("alternet-eye-off");

        /// <summary>
        /// Gets or sets url used to load "Plus Inside Square" svg image.
        /// </summary>
        public static string UrlImageSquarePlus { get; set; } = GetImageUrl("alternet-square-plus");

        /// <summary>
        /// Gets or sets url used to load "Keyboard" svg image.
        /// </summary>
        public static string UrlImageKeyboard { get; set; } = GetImageUrl("alternet-keyboard");

        /// <summary>
        /// Gets or sets url used to load "Minus Inside Square" svg image.
        /// </summary>
        public static string UrlImageSquareMinus { get; set; } = GetImageUrl("alternet-square-minus");

        /// <summary>
        /// Gets or sets url used to load "Replace" svg image.
        /// </summary>
        public static string UrlImageReplace { get; set; } = GetImageUrl("alternet-replace");

        /// <summary>
        /// Gets or sets url used to load "Replace All" svg image.
        /// </summary>
        public static string UrlImageReplaceAll { get; set; } = GetImageUrl("alternet-replace-all");

        /// <summary>
        /// Gets or sets url used to load "File|Save" svg image used in toolbars.
        /// </summary>
        public static string UrlImageFileSave { get; set; } =
            GetImageUrl("alternet-floppy-disk");

        /// <summary>
        /// Gets or sets url used to load "Undo" svg image used in toolbars.
        /// </summary>
        public static string UrlImageUndo { get; set; } =
            GetImageUrl("alternet-undo");

        /// <summary>
        /// Gets or sets url used to load "Redo" svg image used in toolbars.
        /// </summary>
        public static string UrlImageRedo { get; set; } =
            GetImageUrl("alternet-redo");

        /// <summary>
        /// Gets or sets url used to load "Bold" svg image used in toolbars.
        /// </summary>
        public static string UrlImageBold { get; set; } =
            GetImageUrl("alternet-bold");

        /// <summary>
        /// Gets or sets url used to load "Italic" svg image used in toolbars.
        /// </summary>
        public static string UrlImageItalic { get; set; } =
            GetImageUrl("alternet-italic");

        /// <summary>
        /// Gets or sets url used to load "Underline" svg image used in toolbars.
        /// </summary>
        public static string UrlImageUnderline { get; set; } =
            GetImageUrl("alternet-underline");

        /// <summary>
        /// Gets or sets url used to load "File|Open" svg image used in toolbars.
        /// </summary>
        public static string UrlImageFileOpen { get; set; } =
            GetImageUrl("alternet-file-open");

        /// <summary>
        /// Gets or sets url used to load "Information" svg image used in MessageBox like dialogs.
        /// </summary>
        public static string UrlImageMessageBoxInformation { get; set; } =
            GetImageUrl("alternet-circle-info");

        /// <summary>
        /// Gets or sets url used to load "Warning" svg image used in MessageBox like dialogs.
        /// </summary>
        public static string UrlImageMessageBoxWarning { get; set; } =
            GetImageUrl("alternet-circle-exclamation");

        /// <summary>
        /// Gets or sets url used to load "Circle Filled" svg image.
        /// </summary>
        public static string UrlImageCircleFilled { get; set; }
            = GetImageUrl("alternet-circle-filled");

        /// <summary>
        /// Gets or sets url used to load "Debug Run" svg image.
        /// </summary>
        public static string UrlImageDebugRun { get; set; } = GetImageUrl("alternet-debug-run");

        /// <summary>
        /// Gets or sets url used to load "Trash Can" svg image.
        /// </summary>
        public static string UrlImageTrashCan { get; set; } = GetImageUrl("alternet-trash-can");

        /// <summary>
        /// Gets or sets url used to load "Paste" svg image.
        /// </summary>
        public static string UrlImagePaste { get; set; } = GetImageUrl("alternet-paste");

        /// <summary>
        /// Gets or sets url used to load "Copy" svg image.
        /// </summary>
        public static string UrlImageCopy { get; set; } = GetImageUrl("alternet-copy");

        /// <summary>
        /// Gets or sets url used to load "Cut" svg image.
        /// </summary>
        public static string UrlImageCut { get; set; } = GetImageUrl("alternet-scissors");

        /// <summary>
        /// Gets or sets url used to load "Diamond Filled" svg image.
        /// </summary>
        public static string UrlImageDiamondFilled { get; set; }
            = GetImageUrl("alternet-diamond-filled");

        /// <summary>
        /// Gets or sets url used to load "plus" svg image used in "Add" toolbar buttons.
        /// </summary>
        public static string UrlImagePlus { get; set; } = GetImageUrl("alternet-plus");

        /// <summary>
        /// Gets or sets url used to load "minus" svg image used in "Remove" toolbar buttons.
        /// </summary>
        public static string UrlImageMinus { get; set; } = GetImageUrl("alternet-minus");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Ok" toolbar buttons.
        /// </summary>
        public static string UrlImageOk { get; set; } = GetImageUrl("alternet-check");

        /// <summary>
        /// Gets or sets url used to load paint brush svg image.
        /// </summary>
        public static string UrlImagePaintBrush { get; set; } = GetImageUrl("alternet-paintbrush");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Close" toolbar buttons.
        /// </summary>
        public static string UrlImageClose { get; set; } = GetImageUrl("alternet-xmark");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Cancel" toolbar buttons.
        /// </summary>
        public static string UrlImageCancel { get; set; } = GetImageUrl("alternet-xmark");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Yes" buttons.
        /// </summary>
        public static string UrlImageYes { get; set; } = GetImageUrl("alternet-check");

        /// <summary>
        /// Gets or sets url used to load svg image used in "No" buttons.
        /// </summary>
        public static string UrlImageNo { get; set; } = GetImageUrl("alternet-xmark");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Abort" buttons.
        /// </summary>
        public static string UrlImageAbort { get; set; } = GetImageUrl("alternet-ban");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Retry" buttons.
        /// </summary>
        public static string UrlImageRetry { get; set; } = GetImageUrl("alternet-arrows-rotate");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Arrows Spin" buttons.
        /// </summary>
        public static string UrlImageArrowsSpin { get; set; } = GetImageUrl("alternet-arrows-spin");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Ignore" buttons.
        /// </summary>
        public static string UrlImageIgnore { get; set; } = GetImageUrl("alternet-empty");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Help" buttons.
        /// </summary>
        public static string UrlImageHelp { get; set; } = GetImageUrl("alternet-question");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Add child" toolbar buttons.
        /// </summary>
        public static string UrlImageAddChild { get; set; } = GetImageUrl("alternet-add-child");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Remove All" toolbar buttons.
        /// </summary>
        public static string UrlImageEraser { get; set; } = GetImageUrl("alternet-eraser");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Apply" toolbar buttons.
        /// </summary>
        public static string UrlImageApply { get; set; } = GetImageUrl("alternet-square-check");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Back" toolbar buttons
        /// for the web browser control.
        /// </summary>
        public static string UrlImageWebBrowserBack { get; set; }
            = GetImageUrl("alternet-arrow-left");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Home" toolbar buttons
        /// for the web browser control.
        /// </summary>
        public static string UrlImageWebBrowserHome { get; set; } = GetImageUrl("alternet-house");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Forward" toolbar buttons
        /// for the web browser control.
        /// </summary>
        public static string UrlImageWebBrowserForward { get; set; }
            = GetImageUrl("alternet-arrow-right");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Zoom In" toolbar buttons.
        /// </summary>
        public static string UrlImageZoomIn { get; set; } = GetImageUrl("alternet-zoomin");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Zoom Out" toolbar buttons.
        /// </summary>
        public static string UrlImageZoomOut { get; set; } = GetImageUrl("alternet-zoomout");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Go" toolbar buttons
        /// for the web browser control.
        /// </summary>
        public static string UrlImageWebBrowserGo { get; set; } = GetImageUrl("alternet-caret-right");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Refresh" toolbar buttons
        /// for the web browser control.
        /// </summary>
        public static string UrlImageWebBrowserRefresh { get; set; }
            = GetImageUrl("alternet-rotate-right");

        /// <summary>
        /// Gets or sets url used to load svg image used in "Stop" toolbar buttons
        /// for the web browser control.
        /// </summary>
        public static string UrlImageWebBrowserStop { get; set; } = GetImageUrl("alternet-xmark");

        /// <summary>
        /// Gets or sets url used to load svg image used in "More Actions" toolbar buttons.
        /// </summary>
        public static string UrlImageMoreActions { get; set; } =
            GetImageUrl("alternet-ellipsis-vertical");

        /// <summary>
        /// Gets or sets url used to load "Angle Right" svg image.
        /// </summary>
        public static string UrlImageAngleRight { get; set; } = GetImageUrl("alternet-angle-right");

        /// <summary>
        /// Gets or sets url used to load "Angle Left" svg image.
        /// </summary>
        public static string UrlImageAngleLeft { get; set; } = GetImageUrl("alternet-angle-left");

        /// <summary>
        /// Gets or sets url used to load "Angle Down" svg image.
        /// </summary>
        public static string UrlImageAngleDown { get; set; } = GetImageUrl("alternet-angle-down");

        /// <summary>
        /// Gets or sets url used to load "Angle Up" svg image.
        /// </summary>
        public static string UrlImageAngleUp { get; set; } = GetImageUrl("alternet-angle-up");

        /// <summary>
        /// Gets or sets url used to load "Angles Right" svg image.
        /// </summary>
        public static string UrlImageAnglesRight { get; set; } = GetImageUrl("alternet-angles-right");

        /// <summary>
        /// Gets or sets url used to load "Angles Left" svg image.
        /// </summary>
        public static string UrlImageAnglesLeft { get; set; } = GetImageUrl("alternet-angles-left");

        /// <summary>
        /// Gets or sets url used to load "Angles Down" svg image.
        /// </summary>
        public static string UrlImageAnglesDown { get; set; } = GetImageUrl("alternet-angles-down");

        /// <summary>
        /// Gets or sets url used to load "Angles Up" svg image.
        /// </summary>
        public static string UrlImageAnglesUp { get; set; } = GetImageUrl("alternet-angles-up");

        /// <summary>
        /// Gets or sets url used to load "Arrow Up" svg image.
        /// </summary>
        public static string UrlImageArrowUp { get; set; } = GetImageUrl("alternet-arrow-up");

        /// <summary>
        /// Gets or sets url used to load "Address Card" svg image.
        /// </summary>
        public static string UrlImageAddressCard { get; set; } = GetImageUrl("alternet-address-card");

        /// <summary>
        /// Gets or sets url used to load "Gear" svg image.
        /// </summary>
        public static string UrlImageGear { get; set; } = GetImageUrl("alternet-gear");

        /// <summary>
        /// Gets or sets url used to load "Use regular expressions" svg image.
        /// </summary>
        public static string UrlImageRegularExpr { get; set; } = GetImageUrl("alternet-regular-expr");

        /// <summary>
        /// Gets or sets url used to load "Find Match Case" svg image.
        /// </summary>
        public static string UrlImageFindMatchCase { get; set; } = GetImageUrl("alternet-match-case");

        /// <summary>
        /// Gets or sets url used to load "Find Match Full Word" svg image.
        /// </summary>
        public static string UrlImageFindMatchFullWord { get; set; }
            = GetImageUrl("alternet-match-full-word");

        /// <summary>
        /// Gets or sets url used to load "Arrow Down" svg image.
        /// </summary>
        public static string UrlImageArrowDown { get; set; } = GetImageUrl("alternet-arrow-down");

        /// <summary>
        /// Gets or sets url used to load "Arrow Left" svg image.
        /// </summary>
        public static string UrlImageArrowLeft { get; set; } = GetImageUrl("alternet-arrow-left");

        /// <summary>
        /// Gets or sets url used to load "Arrow Right" svg image.
        /// </summary>
        public static string UrlImageArrowRight { get; set; } = GetImageUrl("alternet-arrow-right");

        /// <summary>
        /// Gets or sets url used to load "Circle" svg image.
        /// </summary>
        public static string UrlImageCircle { get; set; } = GetImageUrl("alternet-circle");

        /// <summary>
        /// Gets or sets url used to load svg image used in horizontal "More Actions" toolbar buttons.
        /// </summary>
        public static string UrlImageMoreActionsHorz { get; set; } =
            GetImageUrl("alternet-ellipsis");

        /// <summary>
        /// Gets or sets url used to load regular file icon.
        /// </summary>
        public static string UrlIconFile { get; set; } = GetImageUrl("alternet-file");

        /// <summary>
        /// Gets or sets url used to load solid file icon.
        /// </summary>
        public static string UrlIconFileSolid { get; set; } = GetImageUrl("alternet-file-solid");

        /// <summary>
        /// Gets or sets url used to load regular folder icon.
        /// </summary>
        public static string UrlIconFolder { get; set; } = GetImageUrl("alternet-folder");

        /// <summary>
        /// Gets or sets url used to load solid folder icon.
        /// </summary>
        public static string UrlIconFolderSolid { get; set; } = GetImageUrl("alternet-folder-solid");

        /// <summary>
        /// Gets or sets the URL of the image used for the left sizing grip.
        /// </summary>
        public static string UrlImageSizingGripLeft { get; set; }
            = GetImageUrl("alternet-sizinggrip-left");

        /// <summary>
        /// Gets or sets the URL of the image used for the right sizing grip.
        /// </summary>
        public static string UrlImageSizingGripRight { get; set; }
            = GetImageUrl("alternet-sizinggrip-right");

        /// <summary>
        /// Gets or sets the URL of the image with the bars.
        /// </summary>
        public static string UrlImageBars { get; set; }
            = GetImageUrl("alternet-bars");

        /// <summary>
        /// Gets or sets url used to load svg image with an arrow pointing from a bracket.
        /// </summary>
        public static string UrlImageRightFromBracket { get; set; }
            = GetImageUrl("alternet-right-from-bracket");

        /// <summary>
        /// Gets or sets url used to load svg image with an arrow pointing to a bracket.
        /// </summary>
        public static string UrlImageRightToBracket { get; set; }
            = GetImageUrl("alternet-right-to-bracket");

        /// <summary>
        /// Gets or sets url used to load "Filter" svg image.
        /// </summary>
        public static string UrlImageFilter { get; set; } = GetImageUrl("alternet-filter");

        /// <summary>
        /// Gets or sets url used to load "First Page" svg image.
        /// </summary>
        public static string UrlImageFirstPage { get; set; } = GetImageUrl("alternet-first-page");

        /// <summary>
        /// Gets or sets url used to load "Keyboard Arrow Left" svg image.
        /// </summary>
        public static string UrlImageKeyboardArrowLeft { get; set; } = GetImageUrl("alternet-keyboard-arrow-left");

        /// <summary>
        /// Gets or sets url used to load "Keyboard Arrow Right" svg image.
        /// </summary>
        public static string UrlImageKeyboardArrowRight { get; set; } = GetImageUrl("alternet-keyboard-arrow-right");

        /// <summary>
        /// Gets or sets url used to load "Last Page" svg image.
        /// </summary>
        public static string UrlImageLastPage { get; set; } = GetImageUrl("alternet-last-page");

        /// <summary>
        /// Gets or sets the URL of the image used to represent a check mark icon.
        /// </summary>
        public static string UrlImageCheck { get; set; } = GetImageUrl("alternet-check");

        /// <summary>
        /// Returns the URL of the image resource associated with the specified name.
        /// </summary>
        /// <remarks>If an image URL override is configured, this method uses the override to generate the
        /// URL; otherwise, it constructs the URL using a predefined template.
        /// This method does not validate whether the
        /// resulting URL points to an existing resource.</remarks>
        /// <param name="name">The name of the image resource
        /// for which to retrieve the URL. Cannot be null.</param>
        /// <returns>A string containing the URL of the image resource.
        /// If no override is set, the URL is generated using a
        /// default template.</returns>
        public static string GetImageUrl(string name)
        {
            if (ImageUrlOverride != null)
                return ImageUrlOverride(name);
            return string.Format(ResTemplate, name);
        }
    }
}