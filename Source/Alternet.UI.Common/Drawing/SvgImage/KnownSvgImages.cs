using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Allows to get known svg images as <see cref="ImageSet"/> instances.
    /// Images are loaded from the svg defined in <see cref="KnownSvgContent"/>.
    /// All images are cached and reused, so the same instance is returned for the same image.
    /// Images are loaded only on demand, when they are requested for the first time.
    /// They use so called lazy loading, so the image is not loaded until it is actually used.
    /// If you change the system colors, all cached images will be reset and reloaded with the new colors.
    /// </summary>
    public static class KnownSvgImages
    {
        /// <summary>
        /// Gets or sets a delegate that can be used to override
        /// the creation of <see cref="MonoSvgImage"/> instances
        /// for the known svg images. If set, this delegate will be called instead of the default creation logic,
        /// allowing for custom behavior.
        /// </summary>
        [Obsolete("This property is no longer used.")]
        public static readonly Func<string, MonoSvgImage>? CreateMonoSvgImageOverride;

        private static SvgImage? imgPaintBrush;
        private static SvgImage? imgDebugRun;
        private static SvgImage? imgTrashCan;
        private static SvgImage? imgCopy;
        private static SvgImage? imgCut;
        private static SvgImage? imgPaste;
        private static SvgImage? imgOk;
        private static SvgImage? imgBrowserBack;
        private static SvgImage? imgBrowserForward;
        private static SvgImage? imgZoomIn;
        private static SvgImage? imgZoomOut;
        private static SvgImage? imgBrowserGo;
        private static SvgImage? imgAdd;
        private static SvgImage? imgMoreActions;
        private static SvgImage? imgMoreActionsHorz;
        private static SvgImage? imgRemove;
        private static SvgImage? imgCancel;
        private static SvgImage? imgClose;
        private static SvgImage? imgAddChild;
        private static SvgImage? imgEraser;
        private static SvgImage? imgMessageBoxError;
        private static SvgImage? imgMessageBoxInformation;
        private static SvgImage? imgMessageBoxWarning;
        private static SvgImage? imgFileNew;
        private static SvgImage? imgFileOpen;
        private static SvgImage? imgFileSave;
        private static SvgImage? imgBold;
        private static SvgImage? imgItalic;
        private static SvgImage? imgUnderline;
        private static SvgImage? imgUndo;
        private static SvgImage? imgRedo;
        private static SvgImage? imgSquarePlus;
        private static SvgImage? imgSquareMinus;
        private static SvgImage? imgPlus;
        private static SvgImage? imgMinus;
        private static SvgImage? imgYes;
        private static SvgImage? imgNo;
        private static SvgImage? imgAbort;
        private static SvgImage? imgRetry;
        private static SvgImage? imgIgnore;
        private static SvgImage? imgHelp;

        private static SvgImage? imgAngleDown;
        private static SvgImage? imgAngleUp;
        private static SvgImage? imgAngleLeft;
        private static SvgImage? imgAngleRight;

        private static SvgImage? imgAnglesDown;
        private static SvgImage? imgAnglesUp;
        private static SvgImage? imgAnglesLeft;
        private static SvgImage? imgAnglesRight;

        private static SvgImage? imgArrowDown;
        private static SvgImage? imgArrowUp;
        private static SvgImage? imgArrowRight;
        private static SvgImage? imgArrowLeft;

        private static SvgImage? imgGear;
        private static SvgImage? imgCircle;
        private static SvgImage? imgRegularExpr;
        private static SvgImage? imgFindMatchCase;
        private static SvgImage? imgFindMatchFullWord;
        private static SvgImage? imgEmpty;
        private static SvgImage? imgReplace;
        private static SvgImage? imgReplaceAll;
        private static SvgImage? imgTriangleArrowDown;
        private static SvgImage? imgTriangleArrowUp;
        private static SvgImage? imgTriangleArrowLeft;
        private static SvgImage? imgTriangleArrowRight;
        private static SvgImage? imgKeyboard;
        private static SvgImage? imgCircleFilled;
        private static SvgImage? imgDiamondFilled;
        private static SvgImage? imgEyeOn;
        private static SvgImage? imgEyeOff;
        private static SvgImage? imgSearch;

        private static SvgImage? imgIconFile;
        private static SvgImage? imgIconFileSolid;
        private static SvgImage? imgIconFolder;
        private static SvgImage? imgIconFolderSolid;

        private static SvgImage? imgSquareCheckFilled;
        private static SvgImage? imgSquareMinusFilled;
        private static SvgImage? imgSquarePlusFilled;
        private static SvgImage? imgSquare;
        private static SvgImage? imgCircleDotFilled;
        private static SvgImage? imgCircleDot;

        private static SvgImage? imgSizingGripLeft;
        private static SvgImage? imgSizingGripRight;
        private static SvgImage? imgBars;
        private static SvgImage? imgFilter;
        private static SvgImage? imgCheck;
        private static SvgImage? imgRightFromBracket;
        private static SvgImage? imgRightToBracket;
        private static SvgImage? imgWindowMaximize;
        private static SvgImage? imgWindowMinimize;
        private static SvgImage? imgWindowRestore;
        private static SvgImage? imgCircleCheckmark;
        private static SvgImage? imgClock;
        private static SvgImage? imgCalendar;
        private static SvgImage? imgCalendarCheck;
        private static SvgImage? imgRotate;
        private static SvgImage? imgArrowsSpin;
        private static SvgImage? imgBell;
        private static SvgImage? imgBackspace;
        private static SvgImage? imgAddressCard;
        private static SvgImage? imgFolderEllipsis;
        private static SvgImage? imgHourglassHalf;
        private static SvgImage? imgHourglassStart;
        private static SvgImage? imgHourglassEnd;
        private static SvgImage? imgHourglass;
        private static SvgImage? imgSlash;
        private static SvgImage? imgSmallPen;
        private static SvgImage? imgArrowsSpinPencil;
        private static SvgImage? imgFormatAlignLeft;
        private static SvgImage? imgLocation;
        private static SvgImage? imgUser;
        private static SvgImage? imgWorkOutline;
        private static SvgImage? imgTag;
        private static SvgImage? imgPenToSquare;
        private static SvgImage? imgRangeDistance;
        private static SvgImage? imgRangeEnd;
        private static SvgImage? imgRangeStart;
        private static SvgImage? imgToggleOn;
        private static SvgImage? imgToggleIntermediate;
        private static SvgImage? imgToggleOff;
        private static SvgImage? imgHeadphones;
        private static SvgImage? imgPaperclip;
        private static SvgImage? imgRepeat;
        private static SvgImage? imgDebugOutput;
        private static SvgImage? imgGlobeLocation;
        private static SvgImage? imgGlobe;
        private static SvgImage? imgOutput;
        private static SvgImage? imgDismissCircleFilled;
        private static SvgImage? imgDismiss;
        private static SvgImage? imgPanelBottomFilled;
        private static SvgImage? imgPanelLeftFilled;
        private static SvgImage? imgGridDots;
        private static SvgImage? imgApps;
        private static SvgImage? imgExit;
        private static SvgImage? imgCalendarPlus;
        private static SvgImage? imgBolt;
        private static SvgImage? imgLastPage;
        private static SvgImage? imgKeyboardArrowRight;
        private static SvgImage? imgKeyboardArrowLeft;
        private static SvgImage? imgFirstPage;

        static KnownSvgImages()
        {
            SystemSettings.SystemColorsChanged += () =>
            {
                foreach (var image in GetAllAllocatedImages())
                {
                    image.ResetCachedImages();
                }
            };
        }

        /// <summary>
        /// Gets or sets "Debug Output" svg image which includes a debug output icon.
        /// </summary>
        public static SvgImage ImgDebugOutput
        {
            get
            {
                return imgDebugOutput ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgDebugOutput);
            }
            set
            {
                imgDebugOutput = value;
            }
        }

        /// <summary>
        /// Gets or sets "Toggle On" svg image which includes a toggle switch icon in the "on" position.
        /// </summary>
        public static SvgImage ImgToggleOn
        {
            get
            {
                return imgToggleOn ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgToggleOn);
            }
            set
            {
                imgToggleOn = value;
            }
        }

        /// <summary>
        /// Gets or sets "First Page" svg image which includes a first page icon.
        /// </summary>
        public static SvgImage ImgFirstPage
        {
            get
            {
                return imgFirstPage ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFirstPage);
            }

            set
            {
                imgFirstPage = value;
            }
        }

        /// <summary>
        /// Gets or sets "Keyboard Arrow Left" svg image which includes a left arrow icon.
        /// </summary>
        public static SvgImage ImgKeyboardArrowLeft
        {
            get
            {
                return imgKeyboardArrowLeft ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgKeyboardArrowLeft);
            }
            set
            {
                imgKeyboardArrowLeft = value;
            }
        }

        /// <summary>
        /// Gets or sets "Keyboard Arrow Right" svg image which includes a right arrow icon.
        /// </summary>
        public static SvgImage ImgKeyboardArrowRight
        {
            get
            {
                return imgKeyboardArrowRight ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgKeyboardArrowRight);
            }
            set
            {
                imgKeyboardArrowRight = value;
            }
        }

        /// <summary>
        /// Gets or sets "Last Page" svg image which includes a last page icon.
        /// </summary>
        public static SvgImage ImgLastPage
        {
            get
            {
                return imgLastPage ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgLastPage);
            }
            set
            {
                imgLastPage = value;
            }
        }

        /// <summary>
        /// Gets or sets "Toggle Intermediate" svg image which includes
        /// a toggle switch icon in the "intermediate" position.
        /// </summary>
        public static SvgImage ImgToggleIntermediate
        {
            get
            {
                return imgToggleIntermediate ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgToggleNull);
            }
            set
            {
                imgToggleIntermediate = value;
            }
        }

        /// <summary>
        /// Gets or sets "Apps" svg image which includes an apps icon.
        /// </summary>
        public static SvgImage ImgApps        
        {
            get
            {
                return imgApps ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgApps);
            }

            set
            {
                imgApps = value;
            }
        }

        /// <summary>
        /// Gets or sets "Grid Dots" svg image which includes a grid dots icon.
        /// </summary>
        public static SvgImage ImgGridDots
        {
            get
            {
                return imgGridDots ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgGridDots);
            }

            set
            {
                imgGridDots = value;
            }
        }

        /// <summary>
        /// Gets or sets "Toggle Off" svg image which includes a toggle switch icon in the "off" position.
        /// </summary>
        public static SvgImage ImgToggleOff
        {
            get
            {
                return imgToggleOff ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgToggleOff);
            }
            set
            {
                imgToggleOff = value;
            }
        }

        /// <summary>
        /// Gets or sets "Headphones" svg image which includes a headphones icon.
        /// </summary>
        public static SvgImage ImgHeadphones
        {
            get
            {
                return imgHeadphones ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgHeadphones);
            }

            set
            {
                imgHeadphones = value;
            }
        }

        /// <summary>
        /// Gets or sets "Calendar Plus" svg image which includes a calendar with a plus icon.
        /// </summary>
        public static SvgImage ImgCalendarPlus
        {
            get
            {
                return imgCalendarPlus ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCalendarPlus);
            }
            set
            {
                imgCalendarPlus = value;
            }
        }

        /// <summary>
        /// Gets or sets "Bolt" svg image which includes a bolt icon.
        /// </summary>
        public static SvgImage ImgBolt
        {
            get
            {
                return imgBolt ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgBolt);
            }
            set
            {
                imgBolt = value;
            }
        }

        /// <summary>
        /// Gets or sets "Exit" svg image which includes an exit icon.
        /// </summary>
        public static SvgImage ImgExit
        {
            get
            {
                return imgExit ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgExit);
            }
            set
            {
                imgExit = value;
            }
        }

        /// <summary>
        /// Gets or sets "Paperclip" svg image which includes a paperclip icon.
        /// </summary>
        public static SvgImage ImgPaperclip
        {
            get
            {
                return imgPaperclip ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgPaperclip);
            }

            set
            {
                imgPaperclip = value;
            }
        }

        /// <summary>
        /// Gets or sets "Repeat" svg image which includes a repeat icon.
        /// </summary>
        public static SvgImage ImgRepeat
        {
            get
            {
                return imgRepeat ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgRepeat);
            }

            set
            {
                imgRepeat = value;
            }
        }

        /// <summary>
        /// Gets or sets "Arrows Spin Pencil" svg image which includes a pencil icon
        /// in the center of a spinning arrows icon.
        /// </summary>
        public static SvgImage ImgArrowsSpinPencil
        {
            get
            {
                return imgArrowsSpinPencil ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgArrowsSpinPencil);
            }

            set
            {
                imgArrowsSpinPencil = value;
            }
        }

        /// <summary>
        /// Gets or sets "Format Align Left" svg image which includes a left-aligned text icon.
        /// </summary>
        public static SvgImage ImgFormatAlignLeft
        {
            get
            {
                return imgFormatAlignLeft ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFormatAlignLeft);
            }

            set
            {
                imgFormatAlignLeft = value;
            }
        }

        /// <summary>
        /// Gets or sets "Pen To Square" svg image which includes a pen icon pointing to a square icon.
        /// </summary>
        public static SvgImage ImgPenToSquare
        {
            get
            {
                return imgPenToSquare ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgPenToSquare);
            }

            set
            {
                imgPenToSquare = value;
            }
        }

        /// <summary>
        /// Gets or sets "Range Distance" svg image which includes a distance icon.
        /// </summary>
        public static SvgImage ImgRangeDistance
        {
            get
            {
                return imgRangeDistance ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgRangeDist);
            }

            set
            {
                imgRangeDistance = value;
            }
        }

        /// <summary>
        /// Gets or sets "Range End" svg image which includes an end range icon.
        /// </summary>
        public static SvgImage ImgRangeEnd
        {
            get
            {
                return imgRangeEnd ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgRangeEnd);
            }

            set
            {
                imgRangeEnd = value;
            }
        }

        /// <summary>
        /// Gets or sets "Dismiss Circle Filled" svg image which includes a dismiss circle icon.
        /// </summary>
        public static SvgImage ImgDismissCircleFilled
        {
            get
            {
                return imgDismissCircleFilled ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgDismissCircleFilled);
            }

            set
            {
                imgDismissCircleFilled = value;
            }
        }

        /// <summary>
        /// Gets or sets "Dismiss" svg image which includes a dismiss icon.
        /// </summary>
        public static SvgImage ImgDismiss
        {
            get
            {
                return imgDismiss ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgDismiss);
            }

            set
            {
                imgDismiss = value;
            }
        }

        /// <summary>
        /// Gets or sets "Panel Bottom Filled" svg image which includes a panel bottom icon.
        /// </summary>
        public static SvgImage ImgPanelBottomFilled
        {
            get
            {
                return imgPanelBottomFilled ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgPanelBottomFilled);
            }

            set
            {
                imgPanelBottomFilled = value;
            }
        }

        /// <summary>
        /// Gets or sets "Panel Left Filled" svg image which includes a panel left icon.
        /// </summary>
        public static SvgImage ImgPanelLeftFilled
        {
            get
            {
                return imgPanelLeftFilled ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgPanelLeftFilled);
            }

            set
            {
                imgPanelLeftFilled = value;
            }
        }

        /// <summary>
        /// Gets or sets "Output" svg image which includes an output icon.
        /// </summary>
        public static SvgImage ImgOutput
        {
            get
            {
                return imgOutput ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgOutput);
            }

            set
            {
                imgOutput = value;
            }
        }

        /// <summary>
        /// Gets or sets "Range Start" svg image which includes a start range icon.
        /// </summary>
        public static SvgImage ImgRangeStart
        {
            get
            {
                return imgRangeStart ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgRangeStart);
            }

            set
            {
                imgRangeStart = value;
            }
        }

        /// <summary>
        /// Gets or sets "Tag" svg image which includes a tag icon.
        /// </summary>
        public static SvgImage ImgTag
        {
            get
            {
                return imgTag ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgTag);
            }

            set
            {
                imgTag = value;
            }
        }

        /// <summary>
        /// Gets or sets "Location" svg image which includes a location pin icon.
        /// </summary>
        public static SvgImage ImgLocation
        {
            get
            {
                return imgLocation ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgLocation);
            }

            set
            {
                imgLocation = value;
            }
        }

        /// <summary>
        /// Gets or sets "User" svg image which includes a user icon.
        /// </summary>
        public static SvgImage ImgUser
        {
            get
            {
                return imgUser ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgUser);
            }

            set
            {
                imgUser = value;
            }
        }

        /// <summary>
        /// Gets or sets "Work Outline" svg image which includes a briefcase icon.
        /// </summary>
        public static SvgImage ImgWorkOutline
        {
            get
            {
                return imgWorkOutline ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgWorkOutline);
            }

            set
            {
                imgWorkOutline = value;
            }
        }

        /// <summary>
        /// Gets or sets "Slash" svg image.
        /// </summary>
        public static SvgImage ImgSlash
        {
            get
            {
                return imgSlash ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSlash);
            }

            set
            {
                imgSlash = value;
            }
        }

        /// <summary>
        /// Gets or sets "Small Pen" svg image.
        /// </summary>
        public static SvgImage ImgSmallPen
        {
            get
            {
                return imgSmallPen ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSmallPen);
            }

            set
            {
                imgSmallPen = value;
            }
        }

        /// <summary>
        /// Gets or sets svg image which can be used
        /// for indicating a checked state of the menu item.
        /// </summary>
        public static SvgImage ImgCircleCheckmark
        {
            get => imgCircleCheckmark ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCircleCheckmark);
            set => imgCircleCheckmark = value;
        }

        /// <summary>
        /// Gets or sets svg image which can be used for indicating a folder selection action.
        /// </summary>
        public static SvgImage ImgFolderEllipsis
        {
            get => imgFolderEllipsis ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFolderEllipsis);
            set => imgFolderEllipsis = value;
        }

        /// <summary>
        /// Gets or sets svg image which can be used for displaying a half-filled hourglass.
        /// </summary>
        public static SvgImage ImgHourglassHalf
        {
            get => imgHourglassHalf ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgHourglassHalf);
            set => imgHourglassHalf = value;
        }

        /// <summary>
        /// Gets or sets svg image which can be used for displaying "Hourglass Start" icon.
        /// </summary>
        public static SvgImage ImgHourglassStart
        {
            get => imgHourglassStart ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgHourglassStart);
            set => imgHourglassStart = value;
        }


        /// <summary>
        /// Gets or sets svg image which can be used for displaying "Hourglass End" icon.
        /// </summary>
        public static SvgImage ImgHourglassEnd
        {
            get => imgHourglassEnd ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgHourglassEnd);
            set => imgHourglassEnd = value;
        }

        /// <summary>
        /// Gets or sets svg image which can be used for displaying a hourglass.
        /// </summary>
        public static SvgImage ImgHourglass
        {
            get => imgHourglass ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgHourglass);
            set => imgHourglass = value;
        }

        /// <summary>
        /// Gets or sets svg image which can be used for indicating a backspace action.
        /// </summary>
        public static SvgImage ImgBackspace
        {
            get => imgBackspace ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgBackspace);
            set => imgBackspace = value;
        }

        /// <summary>
        /// Gets or sets svg image which can be used for indicating a bell icon, typically used for notifications or alerts.
        /// </summary>
        public static SvgImage ImgBell
        {
            get => imgBell ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgBell);
            set => imgBell = value;
        }

        /// <summary>
        /// Gets or sets "Window Maximize" svg image.
        /// </summary>
        public static SvgImage ImgWindowMaximize
        {
            get
            {
                return imgWindowMaximize ?? ImgSquare;
            }

            set
            {
                imgWindowMaximize = value;
            }
        }

        /// <summary>
        /// Gets or sets "Window Minimize" svg image.
        /// </summary>
        public static SvgImage ImgWindowMinimize
        {
            get
            {
                return imgWindowMinimize ?? ImgMinus;
            }
            set
            {
                imgWindowMinimize = value;
            }
        }

        /// <summary>
        /// Gets or sets "Window Restore" svg image.
        /// </summary>
        public static SvgImage ImgWindowRestore
        {
            get
            {
                return imgWindowRestore ?? ImgSquare;
            }
            set
            {
                imgWindowRestore = value;
            }
        }

        /// <summary>
        /// Gets or sets the SVG image with an arrows pointing in a circular direction,
        /// typically used to represent a "rotate" action.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgRotate
        {
            get => imgRotate ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgRotate);
            set => imgRotate = value;
        }

        /// <summary>
        /// Gets or sets the SVG image with a clock, typically used to represent time-related actions or information.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgClock
        {
            get => imgClock ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgClock);
            set => imgClock = value;
        }

        /// <summary>
        /// Gets or sets the SVG image with an address card, typically used to represent contact information or business cards.
        /// </summary>
        public static SvgImage ImgAddressCard
        {
            get => imgAddressCard ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAddressCard);
            set => imgAddressCard = value;
        }

        /// <summary>
        /// Gets or sets the SVG image with a calendar, typically used to represent date-related actions or information.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgCalendar
        {
            get => imgCalendar ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCalendar);
            set => imgCalendar = value;
        }

        /// <summary>
        /// Gets or sets the SVG image with a checked calendar.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgCalendarCheck
        {
            get => imgCalendarCheck ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCalendarCheck);
            set => imgCalendarCheck = value;
        }

        /// <summary>
        /// Gets or sets the SVG image with an arrow pointing from a bracket.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgRightFromBracket
        {
            get => imgRightFromBracket ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgRightFromBracket);
            set => imgRightFromBracket = value;
        }

        /// <summary>
        /// Gets or sets the SVG image with an arrow pointing to a bracket.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgRightToBracket
        {
            get => imgRightToBracket ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgRightToBracket);
            set => imgRightToBracket = value;
        }

        /// <summary>
        /// Gets or sets the SVG image with the bars.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgBars
        {
            get => imgBars ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgBars);
            set => imgBars = value;
        }

        /// <summary>
        /// Gets or sets the SVG image used for the 'filter' icon.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgFilter
        {
            get => imgFilter ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFilter);
            set => imgFilter = value;
        }

        /// <summary>
        /// Gets or sets the SVG image used to represent a check mark icon.
        /// </summary>
        public static SvgImage ImgCheck
        {
            get => imgCheck ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCheck);
            set => imgCheck = value;
        }

        /// <summary>
        /// Gets or sets the SVG image used for the left sizing grip.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgSizingGripLeft
        {
            get => imgSizingGripLeft ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSizinggripLeft);
            set => imgSizingGripLeft = value;
        }

        /// <summary>
        /// Gets or sets the SVG image used for the right sizing grip.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgSizingGripRight
        {
            get => imgSizingGripRight ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSizinggripRight);
            set => imgSizingGripRight = value;
        }

        /// <summary>
        /// Gets or sets image for the regular file icon.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgIconFile
        {
            get => imgIconFile ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFile);
            set => imgIconFile = value;
        }

        /// <summary>
        /// Gets or sets image for the solid file icon.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgIconFileSolid
        {
            get => imgIconFileSolid ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFileSolid);
            set => imgIconFileSolid = value;
        }

        /// <summary>
        /// Gets or sets image for the solid folder icon.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgIconFolderSolid
        {
            get => imgIconFolderSolid ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFolderSolid);
            set => imgIconFolderSolid = value;
        }

        /// <summary>
        /// Gets or sets image for the regular folder icon.
        /// </summary>
        /// <remarks>The default value is an SVG image loaded from a predefined URL. Assign a custom value
        /// to override the default icon.</remarks>
        public static SvgImage ImgIconFolder
        {
            get => imgIconFolder ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFolder);
            set => imgIconFolder = value;
        }

        /// <summary>
        /// Gets or sets 'Eye On' image.
        /// </summary>
        public static SvgImage ImgEyeOn
        {
            get => imgEyeOn ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgEyeOn);
            set => imgEyeOn = value;
        }

        /// <summary>
        /// Gets or sets 'Search' image.
        /// </summary>
        public static SvgImage ImgSearch
        {
            get => imgSearch ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSearch);
            set => imgSearch = value;
        }

        /// <summary>
        /// Gets or sets 'Eye Off' image.
        /// </summary>
        public static SvgImage ImgEyeOff
        {
            get => imgEyeOff ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgEyeOff);
            set => imgEyeOff = value;
        }

        /// <summary>
        /// Gets or sets 'Circle Filled' image.
        /// </summary>
        public static SvgImage ImgCircleFilled
        {
            get => imgCircleFilled ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCircleFilled);
            set => imgCircleFilled = value;
        }

        /// <summary>
        /// Gets or sets 'Debug Run' image.
        /// </summary>
        public static SvgImage ImgDebugRun
        {
            get => imgDebugRun ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgDebugRun);
            set => imgDebugRun = value;
        }

        /// <summary>
        /// Gets or sets 'Copy' image.
        /// </summary>
        public static SvgImage ImgCopy
        {
            get => imgCopy ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCopy);
            set => imgCopy = value;
        }

        /// <summary>
        /// Gets or sets 'Cut' image.
        /// </summary>
        public static SvgImage ImgCut
        {
            get => imgCut ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgScissors);
            set => imgCut = value;
        }

        /// <summary>
        /// Gets or sets 'Trash Can' image.
        /// </summary>
        public static SvgImage ImgTrashCan
        {
            get => imgTrashCan ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgTrashCan);
            set => imgTrashCan = value;
        }

        /// <summary>
        /// Gets or sets 'Paste' image.
        /// </summary>
        public static SvgImage ImgPaste
        {
            get => imgPaste ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgPaste);
            set => imgPaste = value;
        }

        /// <summary>
        /// Gets or sets 'Diamond Filled' image.
        /// </summary>
        public static SvgImage ImgDiamondFilled
        {
            get => imgDiamondFilled ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgDiamondFilled);
            set => imgDiamondFilled = value;
        }

        /// <summary>
        /// Gets or sets 'Keyboard' image.
        /// </summary>
        public static SvgImage ImgKeyboard
        {
            get => imgKeyboard ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgKeyboard);
            set => imgKeyboard = value;
        }

        /// <summary>
        /// Gets or sets 'Triangle Arrow Down' image.
        /// </summary>
        public static SvgImage ImgTriangleArrowDown
        {
            get => imgTriangleArrowDown ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgTriangleArrowDown);
            set => imgTriangleArrowDown = value;
        }

        /// <summary>
        /// Gets or sets 'Triangle Arrow Up' image.
        /// </summary>
        public static SvgImage ImgTriangleArrowUp
        {
            get => imgTriangleArrowUp ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgTriangleArrowUp);
            set => imgTriangleArrowUp = value;
        }

        /// <summary>
        /// Gets or sets 'Triangle Arrow Left' image.
        /// </summary>
        public static SvgImage ImgTriangleArrowLeft
        {
            get => imgTriangleArrowLeft ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgTriangleArrowLeft);
            set => imgTriangleArrowLeft = value;
        }

        /// <summary>
        /// Gets or sets 'Triangle Arrow Right' image.
        /// </summary>
        public static SvgImage ImgTriangleArrowRight
        {
            get => imgTriangleArrowRight ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgTriangleArrowRight);
            set => imgTriangleArrowRight = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Ok" buttons.
        /// </summary>
        public static SvgImage ImgOk
        {
            get => imgOk ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCheck);
            set => imgOk = value;
        }

        /// <summary>
        /// Gets or sets 'Arrow Down' image.
        /// </summary>
        public static SvgImage ImgArrowDown
        {
            get => imgArrowDown ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgArrowDown);
            set => imgArrowDown = value;
        }

        /// <summary>
        /// Gets or sets 'Arrow Right' image.
        /// </summary>
        public static SvgImage ImgArrowRight
        {
            get => imgArrowRight ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgArrowRight);
            set => imgArrowRight = value;
        }

        /// <summary>
        /// Gets or sets 'Arrow Left' image.
        /// </summary>
        public static SvgImage ImgArrowLeft
        {
            get => imgArrowLeft ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgArrowLeft);
            set => imgArrowLeft = value;
        }

        /// <summary>
        /// Gets or sets 'Arrow Up' image.
        /// </summary>
        public static SvgImage ImgArrowUp
        {
            get => imgArrowUp ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgArrowUp);
            set => imgArrowUp = value;
        }

        /// <summary>
        /// Gets or sets 'Replace' image.
        /// </summary>
        public static SvgImage ImgReplace
        {
            get => imgReplace ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgReplace);
            set => imgReplace = value;
        }

        /// <summary>
        /// Gets or sets 'Replace All' image.
        /// </summary>
        public static SvgImage ImgReplaceAll
        {
            get => imgReplaceAll ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgReplaceAll);
            set => imgReplaceAll = value;
        }

        /// <summary>
        /// Gets or sets 'Use Regular Expressions' image.
        /// </summary>
        public static SvgImage ImgRegularExpr
        {
            get => imgRegularExpr ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgRegularExpr);
            set => imgRegularExpr = value;
        }

        /// <summary>
        /// Gets or sets 'Find Match Case' image.
        /// </summary>
        public static SvgImage ImgFindMatchCase
        {
            get => imgFindMatchCase ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgMatchCase);
            set => imgFindMatchCase = value;
        }

        /// <summary>
        /// Gets or sets 'Find Match Full Word' image.
        /// </summary>
        public static SvgImage ImgFindMatchFullWord
        {
            get => imgFindMatchFullWord ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgMatchFullWord);
            set => imgFindMatchFullWord = value;
        }

        /// <summary>
        /// Gets or sets empty image.
        /// </summary>
        public static SvgImage ImgEmpty
        {
            get => imgEmpty ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgEmpty);
            set => imgEmpty = value;
        }

        /// <summary>
        /// Gets or sets 'Angle Up' image.
        /// </summary>
        public static SvgImage ImgAngleDown
        {
            get => imgAngleDown ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAngleDown);
            set => imgAngleDown = value;
        }

        /// <summary>
        /// Gets or sets 'Angle Up' image.
        /// </summary>
        public static SvgImage ImgAngleUp
        {
            get => imgAngleUp ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAngleUp);
            set => imgAngleUp = value;
        }

        /// <summary>
        /// Gets or sets 'Angle Right' image.
        /// </summary>
        public static SvgImage ImgAngleRight
        {
            get => imgAngleRight ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAngleRight);
            set => imgAngleRight = value;
        }

        /// <summary>
        /// Gets or sets 'Angle Left' image.
        /// </summary>
        public static SvgImage ImgAngleLeft
        {
            get => imgAngleLeft ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAngleLeft);
            set => imgAngleLeft = value;
        }

        /// <summary>
        /// Gets or sets 'Gear' image.
        /// </summary>
        public static SvgImage ImgGear
        {
            get => imgGear ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgGear);
            set => imgGear = value;
        }

        /// <summary>
        /// Gets or sets 'Circle' image.
        /// </summary>
        public static SvgImage ImgCircle
        {
            get => imgCircle ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCircle);
            set => imgCircle = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Back" toolbar buttons
        /// for the web browser control.
        /// </summary>
        public static SvgImage ImgBrowserBack
        {
            get => imgBrowserBack ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgArrowLeft);
            set => imgBrowserBack = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Forward" toolbar buttons
        /// for the web browser control.
        /// </summary>
        public static SvgImage ImgBrowserForward
        {
            get => imgBrowserForward ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgArrowRight);
            set => imgBrowserForward = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in MessageBox like dialogs as "Error" sign.
        /// </summary>
        public static SvgImage ImgMessageBoxError
        {
            get => imgMessageBoxError ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCircleXmark);
            set => imgMessageBoxError = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in MessageBox like dialogs as "Information" sign.
        /// </summary>
        public static SvgImage ImgMessageBoxInformation
        {
            get => imgMessageBoxInformation ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCircleInfo);
            set => imgMessageBoxInformation = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "File|New" toolbar items.
        /// </summary>
        public static SvgImage ImgFileNew
        {
            get => imgFileNew ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFile);
            set => imgFileNew = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "File|Save" toolbar items.
        /// </summary>
        public static SvgImage ImgFileSave
        {
            get => imgFileSave ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFloppyDisk);
            set => imgFileSave = value;
        }

        /// <summary>
        /// Gets or sets image that can be used as plus image.
        /// </summary>
        public static SvgImage ImgPlus
        {
            get => imgPlus ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgPlus);
            set => imgPlus = value;
        }

        /// <summary>
        /// Gets or sets image that can be used as 'Minus' image.
        /// </summary>
        public static SvgImage ImgMinus
        {
            get => imgMinus ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgMinus);
            set => imgMinus = value;
        }

        /// <summary>
        /// Gets or sets image that can be used as 'Plus Inside Square' image.
        /// </summary>
        public static SvgImage ImgSquarePlus
        {
            get => imgSquarePlus ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSquarePlus);
            set => imgSquarePlus = value;
        }

        /// <summary>
        /// Gets or sets image that can be used as 'Minus Inside Square' image.
        /// </summary>
        public static SvgImage ImgSquareMinus
        {
            get => imgSquareMinus ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSquareMinus);
            set => imgSquareMinus = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "File|Open" toolbar items.
        /// </summary>
        public static SvgImage ImgFileOpen
        {
            get => imgFileOpen ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgFileOpen);
            set => imgFileOpen = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in MessageBox like dialogs as "Warning" sign.
        /// </summary>
        public static SvgImage ImgMessageBoxWarning
        {
            get => imgMessageBoxWarning ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCircleExclamation);
            set => imgMessageBoxWarning = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Zoom in" toolbar buttons.
        /// </summary>
        public static SvgImage ImgZoomIn
        {
            get => imgZoomIn ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgZoomin);
            set => imgZoomIn = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Zoom out" toolbar buttons.
        /// </summary>
        public static SvgImage ImgZoomOut
        {
            get => imgZoomOut ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgZoomout);
            set => imgZoomOut = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Go" toolbar buttons
        /// for the web browser control.
        /// </summary>
        public static SvgImage ImgBrowserGo
        {
            get => imgBrowserGo ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCaretRight);
            set => imgBrowserGo = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Add" toolbar buttons.
        /// </summary>
        public static SvgImage ImgAdd
        {
            get => imgAdd ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgPlus);
            set => imgAdd = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Yes" buttons.
        /// </summary>
        public static SvgImage ImgYes
        {
            get => imgYes ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCheck);
            set => imgYes = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "No" buttons.
        /// </summary>
        public static SvgImage ImgNo
        {
            get => imgNo ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgXmark);
            set => imgNo = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Abort" buttons.
        /// </summary>
        public static SvgImage ImgAbort
        {
            get => imgAbort ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgBan);
            set => imgAbort = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Retry" buttons.
        /// </summary>
        public static SvgImage ImgRetry
        {
            get => imgRetry ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgArrowsRotate);
            set => imgRetry = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Retry" buttons.
        /// </summary>
        public static SvgImage ImgArrowsSpin
        {
            get => imgArrowsSpin ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgArrowsSpin);
            set => imgArrowsSpin = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Ignore" buttons.
        /// </summary>
        public static SvgImage ImgIgnore
        {
            get => imgIgnore ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgEmpty);
            set => imgIgnore = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Help" buttons.
        /// </summary>
        public static SvgImage ImgHelp
        {
            get => imgHelp ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgQuestion);
            set => imgHelp = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "More Actions" toolbar buttons.
        /// </summary>
        public static SvgImage ImgMoreActions
        {
            get => imgMoreActions ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgEllipsisVertical);
            set => imgMoreActions = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in horizontal "More Actions" toolbar buttons.
        /// </summary>
        public static SvgImage ImgMoreActionsHorz
        {
            get => imgMoreActionsHorz ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgEllipsis);
            set => imgMoreActionsHorz = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Remove" toolbar buttons.
        /// </summary>
        public static SvgImage ImgPaintBrush
        {
            get => imgPaintBrush ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgPaintbrush);
            set => imgPaintBrush = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Remove" toolbar buttons.
        /// </summary>
        public static SvgImage ImgRemove
        {
            get => imgRemove ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgMinus);
            set => imgRemove = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Cancel" buttons.
        /// </summary>
        public static SvgImage ImgCancel
        {
            get => imgCancel ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgXmark);
            set => imgCancel = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Close" buttons.
        /// </summary>
        public static SvgImage ImgClose
        {
            get => imgClose ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgXmark);
            set => imgClose = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Add child" toolbar buttons.
        /// </summary>
        public static SvgImage ImgAddChild
        {
            get => imgAddChild ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAddChild);
            set => imgAddChild = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Globe Location" toolbar buttons.
        /// </summary>
        public static SvgImage ImgGlobeLocation
        {
            get => imgGlobeLocation ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgGlobeLocation);
            set => imgGlobeLocation = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Globe" toolbar buttons.
        /// </summary>
        public static SvgImage ImgGlobe
        {
            get => imgGlobe ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgGlobe);
            set => imgGlobe = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Remove All" toolbar buttons.
        /// </summary>
        public static SvgImage ImgEraser
        {
            get => imgEraser ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgEraser);
            set => imgEraser = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Undo" toolbar buttons.
        /// </summary>
        public static SvgImage ImgUndo
        {
            get => imgUndo ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgUndo);
            set => imgUndo = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Redo" toolbar buttons.
        /// </summary>
        public static SvgImage ImgRedo
        {
            get => imgRedo ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgRedo);
            set => imgRedo = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Bold" toolbar buttons.
        /// </summary>
        public static SvgImage ImgBold
        {
            get => imgBold ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgBold);
            set => imgBold = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Italic" toolbar buttons.
        /// </summary>
        public static SvgImage ImgItalic
        {
            get => imgItalic ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgItalic);
            set => imgItalic = value;
        }

        /// <summary>
        /// Gets or sets image that can be used in "Underline" toolbar buttons.
        /// </summary>
        public static SvgImage ImgUnderline
        {
            get => imgUnderline ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgUnderline);
            set => imgUnderline = value;
        }

        /// <summary>
        /// Gets or sets 'Square Check Filled' image.
        /// </summary>
        public static SvgImage ImgSquareCheckFilled
        {
            get => imgSquareCheckFilled ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSquareCheckFilled);
            set => imgSquareCheckFilled = value;
        }

        /// <summary>
        /// Gets or sets 'Square Minus Filled' image.
        /// </summary>
        public static SvgImage ImgSquareMinusFilled
        {
            get => imgSquareMinusFilled ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSquareMinusFilled);
            set => imgSquareMinusFilled = value;
        }

        /// <summary>
        /// Gets or sets 'Square Plus Filled' image.
        /// </summary>
        public static SvgImage ImgSquarePlusFilled
        {
            get => imgSquarePlusFilled ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSquarePlusFilled);
            set => imgSquarePlusFilled = value;
        }

        /// <summary>
        /// Gets or sets 'Square' image.
        /// </summary>
        public static SvgImage ImgSquare
        {
            get => imgSquare ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgSquare);
            set => imgSquare = value;
        }

        /// <summary>
        /// Gets or sets 'Circle Dot Filled' image.
        /// </summary>
        public static SvgImage ImgCircleDotFilled
        {
            get => imgCircleDotFilled ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCircleDotFilled);
            set => imgCircleDotFilled = value;
        }

        /// <summary>
        /// Gets or sets 'Circle Dot' image.
        /// </summary>
        public static SvgImage ImgCircleDot
        {
            get => imgCircleDot ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgCircleDot);
            set => imgCircleDot = value;
        }

        /// <summary>
        /// Gets or sets 'Angle Down' image.
        /// </summary>
        public static SvgImage ImgAnglesDown
        {
            get => imgAnglesDown ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAnglesDown);
            set => imgAnglesDown = value;
        }

        /// <summary>
        /// Gets or sets 'Angles Up' image.
        /// </summary>
        public static SvgImage ImgAnglesUp
        {
            get => imgAnglesUp ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAnglesUp);
            set => imgAnglesUp = value;
        }

        /// <summary>
        /// Gets or sets 'Angles Right' image.
        /// </summary>
        public static SvgImage ImgAnglesRight
        {
            get => imgAnglesRight ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAnglesRight);
            set => imgAnglesRight = value;
        }

        /// <summary>
        /// Gets or sets 'Angles Left' image.
        /// </summary>
        public static SvgImage ImgAnglesLeft
        {
            get => imgAnglesLeft ??= CreateMonoSvgImageFromStr(KnownSvgContent.SvgAnglesLeft);
            set => imgAnglesLeft = value;
        }

        /// <summary>
        /// Retrieves all allocated <see cref="SvgImage"/> instances defined
        /// in the <see cref="KnownSvgImages"/> class.
        /// </summary>
        /// <remarks>This method uses reflection to retrieve static fields of type <see cref="SvgImage"/>
        /// from the <see cref="KnownSvgImages"/> class.
        /// It is intended for scenarios where all allocated SVG images
        /// need to be enumerated.</remarks>
        /// <returns>An <see cref="IEnumerable{T}"/> containing
        /// all <see cref="SvgImage"/> objects which are allocated in static fields in
        /// the <see cref="KnownSvgImages"/> class. The collection
        /// will be empty if no such fields are allocated.</returns>
        public static IEnumerable<SvgImage> GetAllAllocatedImages()
        {
            return AssemblyUtils.GetStaticFields<SvgImage>(typeof(KnownSvgImages), true);
        }

        /// <summary>
        /// Gets all images in <see cref="KnownSvgImages"/>.
        /// </summary>
        public static IEnumerable<SvgImage> GetAllImages()
        {
            return AssemblyUtils.GetStaticProperties<SvgImage>(typeof(KnownSvgImages));
        }

        /// <summary>
        /// Gets <see cref="ImgAngleUp"/> or <see cref="ImgAngleDown"/> image.
        /// </summary>
        /// <param name="up">Up or Down image.</param>
        /// <returns></returns>
        public static SvgImage GetImgAngleUpDown(bool up) => up ? ImgAngleUp : ImgAngleDown;

        /// <summary>
        /// Gets triangle arrow image with the specified direction.
        /// </summary>
        /// <param name="direction">Arrow direction.</param>
        /// <returns></returns>
        public static SvgImage GetImgTriangleArrow(ArrowDirection direction)
        {
            switch (direction)
            {
                case ArrowDirection.Up:
                    return ImgTriangleArrowUp;
                case ArrowDirection.Down:
                    return ImgTriangleArrowDown;
                case ArrowDirection.Left:
                    return ImgTriangleArrowLeft;
                case ArrowDirection.Right:
                    return ImgTriangleArrowRight;
                default:
                    return ImgEmpty;
            }
        }

        /// <summary>
        /// Creates a <see cref="MonoSvgImage"/> instance from the specified URL.
        /// An exception will not be thrown if the image cannot be loaded. Instead, a placeholder image will be used.
        /// </summary>
        /// <param name="url">The URL of the SVG image.</param>
        /// <returns>A <see cref="MonoSvgImage"/> instance.</returns>
        [Obsolete("This method is no longer used.")]
        public static MonoSvgImage CreateMonoSvgImage(string url)
        {
            if (CreateMonoSvgImageOverride != null)
                return CreateMonoSvgImageOverride(url);
            return new MonoSvgImage(url, SvgImageDataKind.Url, throwException: false);
        }

        /// <summary>
        /// Creates a <see cref="MonoSvgImage"/> instance from the specified SVG content string.
        /// </summary>
        /// <param name="url">The SVG content string.</param>
        /// <returns>A <see cref="MonoSvgImage"/> instance.</returns>
        public static MonoSvgImage CreateMonoSvgImageFromStr(string url)
        {
            return new MonoSvgImage(url, SvgImageDataKind.Data, throwException: false);
        }

        /// <summary>
        /// Gets tree view button images based on the specified kind.
        /// </summary>
        /// <param name="kind">The kind of tree view buttons.</param>
        /// <returns>A tuple containing the closed and opened images for the tree view buttons.</returns>
        public static (SvgImage? Closed, SvgImage? Opened) GetTreeViewButtonImages(
            TreeViewButtonsKind kind)
        {
            switch (kind)
            {
                default:
                case TreeViewButtonsKind.Null:
                    return (null, null);
                case TreeViewButtonsKind.Empty:
                    return (KnownSvgImages.ImgEmpty, KnownSvgImages.ImgEmpty);
                case TreeViewButtonsKind.Arrow:
                    return (ImgArrowRight, ImgArrowDown);
                case TreeViewButtonsKind.Angle:
                    return (ImgAngleRight, ImgAngleDown);
                case TreeViewButtonsKind.TriangleArrow:
                    return (ImgTriangleArrowRight, ImgTriangleArrowDown);
                case TreeViewButtonsKind.PlusMinus:
                    return (KnownSvgImages.ImgPlus, KnownSvgImages.ImgMinus);
                case TreeViewButtonsKind.PlusMinusSquare:
                    return (KnownSvgImages.ImgSquarePlus, KnownSvgImages.ImgSquareMinus);
            }
        }
    }
}