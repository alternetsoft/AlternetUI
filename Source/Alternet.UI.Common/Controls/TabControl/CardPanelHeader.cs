using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Base.Collections;
using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Defines interface for the card panel controller.
    /// </summary>
    public interface ICardPanelController
    {
        /// <summary>
        /// Selects the card with the specified unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the card to select.</param>
        void SelectCard(ObjectUniqueId? id);

        /// <summary>
        /// Executes the specified action inside an update and layout operation.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        /// <param name="layoutParent">A value indicating whether to layout the
        /// parent control after executing the action. Default is true.</param>
        void DoInsideUpdateAndLayout(Action action,bool layoutParent = true);

        /// <summary>
        /// Hides the card panel.
        /// </summary>
        void Hide();

        /// <summary>
        /// Shows the card panel.
        /// </summary>
        void Show();
    }

    /// <summary>
    /// Represents a header for the <see cref="CardPanel"/> and <see cref="TabControl"/> controls.
    /// It contains a collection of tabs, each represented by a <see cref="CardPanelHeaderItem"/> object.
    /// This control can change visibility of other controls depending on the selected tab.
    /// </summary>
    /// <remarks>
    /// Allows to switch cards in the <see cref="CardPanel"/> control by clicking
    /// on the card title. Also this control is used in the <see cref="TabControl"/> as a part of its template.
    /// </remarks>
    [ControlCategory(KnownControlCategory.Other)]
    public partial class CardPanelHeader : TransparentPanel, ITextProperty, IReadOnlyProperty
    {
        /// <summary>
        /// Gets or sets default value for the side button size.
        /// </summary>
        public static float DefaultSideButtonSize = 28;

        /// <summary>
        /// Gets or sets default value for the minimum side button size.
        /// </summary>
        public static float DefaultMinSideButtonSize = 28;

        /// <summary>
        /// Gets or sets default value for the minimum size of the control.
        /// </summary>
        public static SizeD DefaultMinSize = new(38, 38);

        /// <summary>
        /// Gets or sets default value for the side panel padding.
        /// </summary>
        public static Thickness DefaultSidePanelPadding = 4;
        
        /// <summary>
        /// Gets or sets default value for the tab margin.
        /// </summary>
        /// <remarks>
        /// Do not change it from 1, as current tab interior border will be painted badly.
        /// </remarks>
        public static Thickness DefaultTabMargin = 1;

        /// <summary>
        /// Gets or sets default value for the <see cref="UseRoundedCorners"/> property.
        /// </summary>
        public static bool DefaultUseRoundedCorners = true;

        /// <summary>
        /// Gets or sets default value for the tab padding.
        /// </summary>
        public static Thickness DefaultTabPadding = (6, 5, 6, 5);

        /// <summary>
        /// Gets or sets default value of the <see cref="AdditionalSpace"/> property.
        /// </summary>
        public static SizeD DefaultAdditionalSpace = new(30, 30);

        private readonly BaseCollection<CardPanelHeaderItem> tabs;

        private readonly TransparentPanel fillPanel = new()
        {
            ParentBackColor = true,
            ParentForeColor = true,
            ParentFont = true,
            IsClipped = true,
        };

        private readonly TransparentPanel rightPanel = new()
        {
            ParentBackColor = true,
            ParentForeColor = true,
            ForceBorder = true,
            ParentFont = true,
            IsClipped = true,
            Padding = DefaultSidePanelPadding,
        };

        private readonly TransparentPanel leftPanel = new()
        {
            Visible = false,
            ParentBackColor = true,
            ParentForeColor = true,
            ForceBorder = true,
            ParentFont = true,
            IsClipped = true,
            Padding = DefaultSidePanelPadding,
        };

        private CardPanelHeaderItem? selectedTab;
        private ICardPanelController? cardPanel;
        private SpeedButton? closeButton;
        private SpeedButton? tabListButton;
        private Thickness? tabMargin;
        private Thickness? tabPadding;
        private bool useTabBold;
        private bool useTabForegroundColor;
        private bool useTabBackgroundColor;
        private SizeD additionalSpace;
        private bool tabHasBorder;
        private bool activeTabHasBorder;
        private IReadOnlyFontAndColor? activeTabColors;
        private IReadOnlyFontAndColor? inactiveTabColors;
        private HorizontalAlignment? tabHorizontalAlignment;
        private SpeedButton.KnownTheme tabTheme;
        private SpeedButton.KnownTheme activeTabTheme;
        private bool hasInteriorBorder;
        private TabAlignment tabAlignment;
        private bool isVerticalText;
        private ImageToText imageToText;
        private bool useRoundedCorners;
        private VerticalTextDirection? vertDirection;
        private bool drawTabSeparatorLines = true;
        private HorizontalAlignment imageHorizontalAlignment = HorizontalAlignment.Left;
        private VerticalAlignment imageVerticalAlignment = VerticalAlignment.Center;

        /// <summary>
        /// Initializes a new instance of the <see cref="CardPanelHeader"/> class.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public CardPanelHeader(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CardPanelHeader"/> class.
        /// </summary>
        public CardPanelHeader()
        {
            IsClipped = true;

            Layout = LayoutStyle.Horizontal;

            fillPanel.HorizontalAlignment = HorizontalAlignment.Fill;
            fillPanel.VerticalAlignment = VerticalAlignment.Fill;
            fillPanel.Layout = LayoutStyle.Horizontal;
            fillPanel.Parent = this;

            rightPanel.HorizontalAlignment = HorizontalAlignment.Right;
            rightPanel.VerticalAlignment = VerticalAlignment.Fill;
            rightPanel.Parent = this;

            leftPanel.HorizontalAlignment = HorizontalAlignment.Left;
            leftPanel.VerticalAlignment = VerticalAlignment.Fill;
            leftPanel.Parent = this;

            fillPanel.Paint += OnFillPanelPaint;
            rightPanel.Paint += OnSidePanelPaint;
            leftPanel.Paint += OnSidePanelPaint;

            ResetAppearance(invalidate: false);
            TabStop = false;
            CanSelect = false;
            tabs = new(CollectionSecurityFlags.NoNullOrReplace);
            tabs.ItemInserted += OnTabsItemInserted;
            tabs.ItemRemoved += OnTabsItemRemoved;

            MinimumSize = DefaultMinSize;
        }

        /// <summary>
        /// Occurs when size of any button is changed.
        /// </summary>
        public event EventHandler<BaseEventArgs<AbstractControl>>? ButtonSizeChanged;

        /// <summary>
        /// Occurs before the tab is clicked.
        /// </summary>
        public event EventHandler<BaseCancelEventArgs>? BeforeTabClick;

        /// <summary>
        /// Occurs when the tab is clicked.
        /// </summary>
        public event EventHandler? TabClick;

        /// <summary>
        /// Occurs when the close button is clicked.
        /// </summary>
        /// <remarks>
        /// This event allows subscribers to handle the close button click action.
        /// </remarks>
        public event EventHandler? CloseButtonClick;

        /// <summary>
        /// Occurs when the tab list button is clicked.
        /// </summary>
        public event EventHandler? TabListButtonClick;

        /// <summary>
        /// Enumerates known themes for the control.
        /// </summary>
        public enum KnownTheme
        {
            /// <summary>
            /// Default theme.
            /// Visual related properties are configured so that control looks like a tab control header.
            /// </summary>
            Default,

            /// <summary>
            /// SpeedButton theme.
            /// Visual related properties are configured so that the tabs look like a speed buttons.
            /// Active tab will have a static border and other tabs will have a border on mouse hover.
            /// </summary>
            SpeedButton,

            /// <summary>
            /// PushButton theme.
            /// Visual related properties are configured so that the tabs look like a push buttons.
            /// Active tab will have a static border with accent color and other tabs will have a standard border.
            /// </summary>
            PushButton,
        }

        /// <summary>
        /// Gets or sets default value of the <see cref="ActiveTabHasBorder"/>.
        /// </summary>
        public static bool DefaultActiveTabHasBorder { get; set; } = false;

        /// <summary>
        /// Gets or sets default value of the <see cref="TabHasBorder"/>.
        /// </summary>
        public static bool DefaultTabHasBorder { get; set; } = false;

        /// <summary>
        /// Gets or sets default value for the <see cref="UseTabBold"/> property.
        /// </summary>
        public static bool DefaultUseTabBold { get; internal set; } = false;

        /// <summary>
        /// Gets or sets default value for the <see cref="UseTabForegroundColor"/> property.
        /// </summary>
        public static bool DefaultUseTabForegroundColor { get; set; } = true;

        /// <summary>
        /// Gets or sets default value for the <see cref="UseTabBackgroundColor"/> property.
        /// </summary>
        public static bool DefaultUseTabBackgroundColor { get; set; } = false;

        /// <summary>
        /// Gets or sets default active tab colors.
        /// </summary>
        public static IReadOnlyFontAndColor? DefaultActiveTabColors { get; set; }

        /// <summary>
        /// Gets or sets default inactive tab colors.
        /// </summary>
        public static IReadOnlyFontAndColor? DefaultInactiveTabColors { get; set; }

        /// <summary>
        /// Gets or sets function which creates button for the <see cref="CardPanelHeader"/>.
        /// </summary>
        public Func<SpeedButton>? CreateButton { get; set; }

        /// <summary>
        /// Gets or sets the area of the control (for example, along the top) where
        /// the tabs are aligned.
        /// </summary>
        /// <value>One of the <see cref="TabsAlignment"/> values. The default is
        /// <see cref="TabAlignment.Top"/>.</value>
        public virtual TabAlignment TabsAlignment
        {
            get
            {
                return tabAlignment;
            }

            set
            {
                if (TabsAlignment == value)
                    return;

                fillPanel.DoInsideLayout(() =>
                {
                    tabAlignment = value;

                    switch (tabAlignment)
                    {
                        case TabAlignment.Top:
                        case TabAlignment.Bottom:
                            rightPanel.HorizontalAlignment = HorizontalAlignment.Right;
                            rightPanel.VerticalAlignment = VerticalAlignment.Fill;
                            leftPanel.HorizontalAlignment = HorizontalAlignment.Left;
                            leftPanel.VerticalAlignment = VerticalAlignment.Fill;
                            UpdateSidePanelButtons();
                            break;
                        case TabAlignment.Left:
                            rightPanel.HorizontalAlignment = HorizontalAlignment.Right;
                            rightPanel.VerticalAlignment = VerticalAlignment.Bottom;
                            UpdateSidePanelButtons();
                            break;
                        case TabAlignment.Right:
                            rightPanel.HorizontalAlignment = HorizontalAlignment.Left;
                            rightPanel.VerticalAlignment = VerticalAlignment.Bottom;
                            UpdateSidePanelButtons();
                            break;
                    }

                    foreach (var tab in Tabs)
                    {
                        tab.HeaderButton.HorizontalAlignment = GetRealTabHorizontalAlignment();
                    }
                });
            }
        }

        /// <summary>
        /// Gets the "Close" button.
        /// </summary>
        /// <remarks>The <see cref="CloseButton"/> is automatically created and configured with default
        /// alignment settings. It raises the <see cref="CloseButtonClick"/> event when clicked.</remarks>
        [Browsable(false)]
        public virtual SpeedButton CloseButton
        {
            get
            {
                if (closeButton is null)
                {
                    closeButton = CreateCloseButton();
                    closeButton.Alignment = HVAlignment.Center;
                    UpdateSidePanelButtons();
                    closeButton.Click += OnCloseButtonClick;
                    closeButton.Parent = rightPanel;
                }

                return closeButton;
            }
        }

        /// <summary>
        /// Gets the "Tab List" button.
        /// <remarks>The <see cref="TabListButton"/> is automatically created and configured with default
        /// alignment settings. It raises the <see cref="TabListButtonClick"/> event when clicked.</remarks>
        /// </summary>
        [Browsable(false)]
        public virtual SpeedButton TabListButton
        {
            get
            {
                if (tabListButton is null)
                {
                    tabListButton = CreateTabListButton();
                    tabListButton.Alignment = HVAlignment.Center;
                    UpdateSidePanelButtons();
                    tabListButton.Click += OnTabListButtonClick;
                    rightPanel.Children.Prepend(tabListButton);
                }

                return tabListButton;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the control is read-only.
        /// When set to <c>true</c>, the user cannot change the selected card.
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public virtual bool ReadOnly { get; set; }

        /// <summary>
        /// Gets the panel where the tabs are located.
        /// </summary>
        public TransparentPanel FillPanel => fillPanel;

        /// <summary>
        /// Gets the right panel where the <see cref="CloseButton"/> is located.
        /// </summary>
        public TransparentPanel RightPanel => rightPanel;

        /// <summary>
        /// Gets the left panel where the <see cref="TabListButton"/> is located.
        /// </summary>
        public TransparentPanel LeftPanel => leftPanel;

        /// <summary>
        /// Gets or sets a value indicating whether the close button is visible.
        /// Default value is <c>false</c>.
        /// </summary>
        public virtual bool HasCloseButton
        {
            get
            {
                if (closeButton is null || !closeButton.Visible)
                    return false;
                return closeButton.Visible;
            }

            set
            {
                if (HasCloseButton == value)
                    return;
                if (value)
                {
                    CloseButton.Visible = true;
                }
                else
                {
                    if (closeButton is not null)
                    {
                        closeButton.Visible = false;
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the "Tab List" button is visible.
        /// Default value is <c>false</c>.
        /// </summary>
        public virtual bool HasTabListButton
        {
            get
            {
                if (tabListButton is null || !tabListButton.Visible)
                    return false;
                return tabListButton.Visible;
            }

            set
            {
                if (HasTabListButton == value)
                    return;
                if (value)
                {
                    TabListButton.Visible = true;
                }
                else
                {
                    if (tabListButton is not null)
                    {
                        tabListButton.Visible = false;
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the layout relationship between the image and text content
        /// within the tab (vertical or horizontal align).
        /// </summary>
        public virtual ImageToText ImageToText
        {
            get => imageToText;

            set
            {
                if (imageToText == value)
                    return;
                fillPanel.DoInsideLayout(() =>
                {
                    imageToText = value;

                    foreach (var tab in Tabs)
                    {
                        tab.HeaderButton.ImageToText = value;
                    }
                });
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the text should be rendered vertically.
        /// </summary>
        /// <remarks>
        /// When this property is set, the layout is refreshed to reflect the vertical text orientation.
        /// </remarks>
        public virtual bool IsVerticalText
        {
            get
            {
                return isVerticalText;
            }

            set
            {
                if (isVerticalText == value)
                    return;

                fillPanel.DoInsideLayout(() =>
                {
                    isVerticalText = value;
                    ImageToText = value ? ImageToText.Vertical : ImageToText.Horizontal;

                    foreach (var tab in Tabs)
                    {
                        tab.HeaderButton.IsVerticalText = value;
                    }
                });
            }
        }

        /// <summary>
        /// Gets or sets the direction in which vertical text should be drawn.
        /// If not specified, the default direction
        /// is used (specified in <see cref="Graphics.DefaultVertTextDirection"/>).
        /// This property is relevant only when <see cref="IsVerticalText"/>
        /// is set to <see langword="true"/>.
        /// </summary>
        public virtual VerticalTextDirection? VertDirection
        {
            get => vertDirection;

            set
            {
                if (vertDirection == value)
                    return;
                vertDirection = value;

                fillPanel.DoInsideLayout(() =>
                {
                    foreach (var tab in Tabs)
                    {
                        tab.HeaderButton.VertDirection = value;
                    }
                });
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether interior has a border with rounded corners.
        /// Currently not implemented.
        /// </summary>
        [Browsable(false)]
        public virtual bool UseRoundedCorners
        {
            get => useRoundedCorners;
            set
            {
                if (useRoundedCorners == value)
                    return;
                useRoundedCorners = value;
                InvalidateInterior();
            }
        }

        /// <summary>
        /// Gets or sets individual tab margin.
        /// </summary>
        public virtual Thickness? TabMargin
        {
            get => tabMargin;
            set
            {
                if (tabMargin == value)
                    return;
                tabMargin = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets colors and styles theme of the tabs.
        /// </summary>
        public virtual SpeedButton.KnownTheme TabTheme
        {
            get => tabTheme;
            set
            {
                if (tabTheme == value)
                    return;
                tabTheme = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets colors and styles theme of the active tab.
        /// </summary>
        public virtual SpeedButton.KnownTheme ActiveTabTheme
        {
            get => activeTabTheme;
            set
            {
                if (activeTabTheme == value)
                    return;
                activeTabTheme = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets individual tab padding.
        /// </summary>
        public virtual Thickness? TabPadding
        {
            get => tabPadding;
            set
            {
                if (tabPadding == value)
                    return;
                tabPadding = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets text of the first tab.
        /// </summary>
        [Browsable(false)]
        public override string Text
        {
            get
            {
                if (Tabs.Count == 0)
                    return string.Empty;
                return Tabs[0].HeaderButton.Text;
            }

            set
            {
                if (Tabs.Count == 0)
                    Add(value);
                else
                    Tabs[0].HeaderButton.Text = value;
                InvalidateInterior();
            }
        }

        /// <summary>
        /// Gets or sets <see cref="HorizontalAlignment"/> of the tabs.
        /// </summary>
        public virtual HorizontalAlignment? TabHorizontalAlignment
        {
            get
            {
                return tabHorizontalAlignment;
            }

            set
            {
                if (tabHorizontalAlignment == value)
                    return;
                tabHorizontalAlignment = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets whether to set bold style for the title of active tab.
        /// </summary>
        public virtual bool UseTabBold
        {
            get
            {
                return useTabBold;
            }

            set
            {
                if (useTabBold == value)
                    return;
                useTabBold = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets whether to set foreground color for the active tab.
        /// </summary>
        public virtual bool UseTabForegroundColor
        {
            get
            {
                return useTabForegroundColor;
            }

            set
            {
                if (useTabForegroundColor == value)
                    return;
                useTabForegroundColor = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets whether to set background color for the active tab.
        /// </summary>
        public virtual bool UseTabBackgroundColor
        {
            get
            {
                return useTabBackgroundColor;
            }

            set
            {
                if (useTabBackgroundColor == value)
                    return;
                useTabBackgroundColor = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets attached <see cref="CardPanel"/>
        /// </summary>
        [Browsable(false)]
        public virtual ICardPanelController? CardPanel
        {
            get => cardPanel;

            set
            {
                if (cardPanel == value)
                    return;
                cardPanel = value;
            }
        }

        /// <summary>
        /// Gets tabs collection.
        /// </summary>
        [Browsable(false)]
        public IReadOnlyList<CardPanelHeaderItem> Tabs => tabs;

        /// <summary>
        /// Gets or sets whether tab buttons have border.
        /// </summary>
        public virtual bool TabHasBorder
        {
            get
            {
                return tabHasBorder;
            }

            set
            {
                if (tabHasBorder == value)
                    return;
                tabHasBorder = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets whether active tab button has border.
        /// </summary>
        public virtual bool ActiveTabHasBorder
        {
            get
            {
                return activeTabHasBorder;
            }

            set
            {
                if (activeTabHasBorder == value)
                    return;
                activeTabHasBorder = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets active tab colors.
        /// </summary>
        [Browsable(false)]
        public virtual IReadOnlyFontAndColor? ActiveTabColors
        {
            get
            {
                return activeTabColors;
            }

            set
            {
                if (activeTabColors == value)
                    return;
                activeTabColors = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets inactive tab colors.
        /// </summary>
        [Browsable(false)]
        public virtual IReadOnlyFontAndColor? InactiveTabColors
        {
            get
            {
                return inactiveTabColors;
            }

            set
            {
                if (inactiveTabColors == value)
                    return;
                inactiveTabColors = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets horizontal alignment of the tab image.
        /// </summary>
        public virtual HorizontalAlignment ImageHorizontalAlignment
        {
            get
            {
                return imageHorizontalAlignment;
            }

            set
            {
                if (ImageHorizontalAlignment == value)
                    return;
                imageHorizontalAlignment = value;
                UpdateTabs();
            }
        }

        /// <summary>
        /// Gets or sets vertical alignment of the tab image.
        /// </summary>
        public virtual VerticalAlignment ImageVerticalAlignment
        {
            get
            {
                return imageVerticalAlignment;
            }

            set
            {
                if (ImageVerticalAlignment == value)
                    return;
                imageVerticalAlignment = value;
                UpdateTabs();
            }
        }

        /// <inheritdoc/>
        public override LayoutStyle? Layout
        {
            get => base.Layout;

            set
            {
                base.Layout = value;
                fillPanel.Layout = value;
            }
        }

        /// <summary>
        /// Gets or sets background color of the active tab.
        /// </summary>
        public virtual ThemedColor? BackgroundColorActiveTab
        {
            get
            {
                return ActiveTabColors?.BackgroundColor;
            }

            set
            {
                FontAndColor.ChangeColor(ref activeTabColors, value, true, UpdateTabs);
            }
        }

        /// <summary>
        /// Gets or sets whether tab interior border is visible.
        /// </summary>
        public virtual bool HasInteriorBorder
        {
            get => hasInteriorBorder;

            set
            {
                if (hasInteriorBorder == value)
                    return;
                hasInteriorBorder = value;
                InvalidateInterior();
            }
        }

        /// <summary>
        /// Gets or sets background color of the inactive tab.
        /// </summary>
        public virtual ThemedColor? BackgroundColorInactiveTab
        {
            get
            {
                return InactiveTabColors?.BackgroundColor;
            }

            set
            {
                FontAndColor.ChangeColor(ref inactiveTabColors, value, true, UpdateTabs);
            }
        }

        /// <summary>
        /// Gets or sets foreground color of the active tab.
        /// </summary>
        public virtual ThemedColor? ForegroundColorActiveTab
        {
            get
            {
                return ActiveTabColors?.ForegroundColor;
            }

            set
            {
                FontAndColor.ChangeColor(ref activeTabColors, value, false, UpdateTabs);
            }
        }

        /// <summary>
        /// Gets or sets foreground color of the inactive tab.
        /// </summary>
        public virtual ThemedColor? ForegroundColorInactiveTab
        {
            get
            {
                return InactiveTabColors?.ForegroundColor;
            }

            set
            {
                FontAndColor.ChangeColor(ref inactiveTabColors, value, false, UpdateTabs);
            }
        }

        /// <summary>
        /// Gets or sets size of the additional space which is added when
        /// <see cref="UpdateCardsMode"/> is not <see cref="WindowSizeToContentMode.None"/>.
        /// </summary>
        [Browsable(false)]
        public virtual SizeD AdditionalSpace
        {
            get
            {
                return additionalSpace;
            }

            set
            {
                additionalSpace = value;
            }
        }

        /// <summary>
        /// Gets or sets whether to update visibility of the cards when selected tab is changed.
        /// </summary>
        public bool UpdateCardsVisible { get; set; } = true;

        /// <summary>
        /// Gets or sets whether to update size of the cards when selected tab is changed.
        /// </summary>
        public WindowSizeToContentMode UpdateCardsMode { get; set; } =
            WindowSizeToContentMode.WidthAndHeight;

        /// <inheritdoc/>
        [Browsable(false)]
        public override bool IsBold
        {
            get => false;

            set
            {
            }
        }

        /// <summary>
        /// Gets selected tab.
        /// </summary>
        [Browsable(false)]
        public virtual CardPanelHeaderItem? SelectedTab
        {
            get => selectedTab;
            set
            {
                if (selectedTab == value)
                    return;
                selectedTab = value;
                foreach (var tab in tabs)
                {
                    UpdateTab(tab);
                }

                if (UpdateCardsVisible) SetCardsVisible();
                CardsWidthToMax(UpdateCardsMode);
                InvalidateInterior();
            }
        }

        /// <summary>
        /// Gets or sets selected tab index.
        /// </summary>
        /// <remarks>
        /// Returns <c>null</c> if no tab is selected.
        /// </remarks>
        [Browsable(false)]
        public virtual int? SelectedTabIndex
        {
            get
            {
                if (selectedTab == null)
                    return null;
                var result = tabs.IndexOfOrNull(selectedTab);
                return result;
            }

            set
            {
                if (Tabs.Count == 0)
                {
                    SelectedTab = null;
                    return;
                }

                var newValue = value ?? 0;
                newValue = MathUtils.ApplyMinMax(newValue, 0, Tabs.Count - 1);
                SelectedTab = Tabs[newValue];
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to draw tab separator lines.
        /// </summary>
        public virtual bool DrawTabSeparatorLines
        {
            get => drawTabSeparatorLines;
            set
            {
                if (drawTabSeparatorLines == value)
                    return;
                drawTabSeparatorLines = value;
                InvalidateInterior();
            }
        }

        /// <summary>
        /// Updates visibility of the cards.
        /// </summary>
        public virtual void SetCardsVisible()
        {
            if (tabs.Count == 0)
                return;

            DoInsideUpdateAndLayout(() =>
            {
                cardPanel?.DoInsideUpdateAndLayout(() =>
                {
                    foreach (var tab in tabs)
                    {
                        if (SelectedTab == tab)
                            continue;
                        tab.CardControl?.Hide();
                    }

                    var id = SelectedTab?.CardUniqueId;

                    if (id is null)
                        cardPanel?.Hide();

                    SelectedTab?.CardControl?.Show();

                    if (id is not null)
                    {
                        cardPanel?.Show();
                        cardPanel?.SelectCard(id);
                    }
                });
            });
        }

        /// <summary>
        /// Calculates maximal width of cards.
        /// </summary>
        public virtual SizeD GetMaxCardSize()
        {
            return SizeD.MaxWidthHeights(GetCardSizes());
        }

        /// <summary>
        /// Selects the first tab if it exists.
        /// </summary>
        public virtual void SelectFirstTab()
        {
            if (Tabs.Count > 0)
                SelectedTab = Tabs[0];
        }

        /// <summary>
        /// Gets item with the specified index.
        /// </summary>
        /// <param name="index">Index of the item.</param>
        /// <returns></returns>
        public virtual CardPanelHeaderItem? GetTab(int? index)
        {
            if (index is null || index < 0 || index >= tabs.Count)
                return null;
            var result = Tabs[index.Value];
            return result;
        }

        /// <summary>
        /// Removes item at the specified index.
        /// </summary>
        /// <param name="index">Index of the item</param>
        /// <returns></returns>
        public virtual bool RemoveAt(int? index)
        {
            var item = GetTab(index);
            if (item is null)
                return false;
            fillPanel.DoInsideLayout(() =>
            {
                item.HeaderButton.Parent = null;
                tabs.RemoveAt(index!.Value);
            });
            InvalidateInterior();
            return true;
        }

        /// <summary>
        /// Selects the last tab if it exists.
        /// </summary>
        public virtual void SelectLastTab()
        {
            if (Tabs.Count > 0)
                SelectedTab = Tabs[Tabs.Count - 1];
        }

        /// <summary>
        /// Adds a button to the left panel of the control.
        /// </summary>
        /// <param name="svg">The SVG image for the button.</param>
        /// <param name="clickAction">The action to perform when the button is clicked.</param>
        /// <returns>The created SpeedButton.</returns>
        public virtual SpeedButton AddLeftPanelButton(SvgImage? svg, Action? clickAction)
        {
            return AddPanelButton(true, svg, clickAction);
        }

        /// <summary>
        /// Adds a button to the right panel of the control.
        /// </summary>
        /// <param name="svg">The SVG image for the button.</param>
        /// <param name="clickAction">The action to perform when the button is clicked.</param>
        /// <returns>The created SpeedButton.</returns>
        public virtual SpeedButton AddRightPanelButton(SvgImage? svg, Action? clickAction)
        {
            return AddPanelButton(false, svg, clickAction);
        }

        /// <summary>
        /// Sets width of all cards to value obtained with <see cref="GetMaxCardSize"/>.
        /// </summary>
        public virtual void CardsWidthToMax(WindowSizeToContentMode mode)
        {
            if (mode == WindowSizeToContentMode.None || tabs.Count == 0)
                return;

            var parent = GetCardsParent();

            if (parent is null)
                return;

            var update = false;

            switch (mode)
            {
                case WindowSizeToContentMode.Width:
                    update = Coord.IsNaN(parent.SuggestedWidth);
                    break;
                case WindowSizeToContentMode.Height:
                    update = Coord.IsNaN(parent.SuggestedHeight);
                    break;
                case WindowSizeToContentMode.WidthAndHeight:
                    update = SizeD.AnyIsNaN(parent.SuggestedSize);
                    break;
            }

            if (update)
            {
                var maxSize = GetMaxCardSize();
                parent.SuspendLayout();

                var newWidth = Math.Max(
                    maxSize.Width + additionalSpace.Width,
                    parent.Bounds.Width);
                var newHeight = Math.Max(
                    maxSize.Height + Bounds.Height + Margin.Vertical + additionalSpace.Height,
                    parent.Bounds.Height);

                switch (mode)
                {
                    case WindowSizeToContentMode.Width:
                        parent.SuggestedWidth = newWidth;
                        parent.MinWidth = newWidth;
                        break;
                    case WindowSizeToContentMode.Height:
                        parent.SuggestedHeight = newHeight;
                        parent.MinHeight = newHeight;
                        break;
                    case WindowSizeToContentMode.WidthAndHeight:
                        parent.SuggestedSize = new SizeD(newWidth, newHeight);
                        parent.MinimumSize = parent.SuggestedSize;
                        break;
                }

                parent.ResumeLayout();
            }
        }

        /// <summary>
        /// Gets item with the specified control.
        /// </summary>
        /// <param name="control">Control attached to the item.</param>
        public int? IndexOfCardControl(AbstractControl? control)
        {
            if (control is null)
                return null;
            for (int i = 0; i < Tabs.Count; i++)
            {
                if (Tabs[i].CardControl == control)
                    return i;
            }

            return null;
        }

        /// <summary>
        /// Inserts new item to the control at the specified position.
        /// </summary>
        /// <typeparam name="TSpeedButton">Type of the speed button to use in the new item.</typeparam>
        /// <param name="index">Item position.</param>
        /// <param name="text">Item title.</param>
        /// <param name="cardControl">Associated card control.</param>
        /// <returns>
        /// Created item index.
        /// </returns>
        public virtual int Insert<TSpeedButton>(int? index, string? text, AbstractControl? cardControl = null)
            where TSpeedButton : SpeedButton, new()
        {
            var saved = CreateButton;

            try
            {
                CreateButton = () => new TSpeedButton();
                return Insert(index, text, cardControl);
            }
            finally
            {
                CreateButton = saved;
            }
        }

        /// <summary>
        /// Inserts new item to the control at the specified position.
        /// </summary>
        /// <param name="index">Item position.</param>
        /// <param name="text">Item title.</param>
        /// <param name="cardControl">Associated card control.</param>
        /// <returns>
        /// Created item index.
        /// </returns>
        public virtual int Insert(int? index, string? text, AbstractControl? cardControl = null)
        {
            var item = InsertHeaderItem(index, text, cardControl);
            item.CardControl = cardControl;

            if (index is null)
                tabs.Add(item);
            else
                tabs.Insert(index.Value, item);

            UpdateTab(item);

            if (index is null)
                return tabs.Count - 1;
            else
                return index.Value;
        }

        /// <summary>
        /// Changes the header button at the specified index with a new button.
        /// </summary>
        /// <param name="index"> The index of the header button to change.</param>
        /// <param name="newButton">The new header button.</param>
        /// <returns>True if the header button was successfully changed; otherwise, false.</returns>
        public virtual bool ChangeHeaderButton(int index, SpeedButton newButton)
        {
            if (index < 0 || index >= tabs.Count)
                return false;
            var item = tabs[index];
            var oldButton = item.HeaderButton;

            oldButton.SizeChanged -= OnButtonSizeChanged;
            oldButton.Click -= OnItemClick;

            fillPanel.Children.Remove(oldButton);
            InsertHeaderButton(newButton, index, oldButton.Text, item.CardControl);

            item.HeaderButton = newButton;

            return true;
        }

        /// <summary>
        /// Initializes and inserts the header button with the specified index, text and associated card control.
        /// </summary>
        /// <param name="button">The button to insert.</param>
        /// <param name="index">The index of the button.</param>
        /// <param name="text">The text of the button.</param>
        /// <param name="cardControl">The associated card control.</param>
        protected virtual void InsertHeaderButton(
            SpeedButton button,
            int? index,
            string? text,
            AbstractControl? cardControl = null)
        {
            if (button.MinimumSize.IsEmpty)
                button.MinimumSize = TabControl.DefaultMinTabSize;
            if (button.MaximumSize.IsEmpty)
                button.MaximumSize = TabControl.DefaultMaxTabSize;

            button.TextVisible = true;
            button.SizeChanged += OnButtonSizeChanged;
            button.Text = text ?? cardControl?.Title ?? string.Empty;
            button.Margin = TabMargin ?? DefaultTabMargin;
            button.Padding = TabPadding ?? DefaultTabPadding;
            button.HasBorder = TabHasBorder;
            button.VerticalAlignment = UI.VerticalAlignment.Center;
            button.ImageHorizontalAlignment = ImageHorizontalAlignment;
            button.ImageVerticalAlignment = ImageVerticalAlignment;
            button.VertDirection = VertDirection;
            button.IsVerticalText = IsVerticalText;
            button.SetContentHorizontalAlignment(HorizontalAlignment.Left);
            fillPanel.Children.Insert(index ?? fillPanel.Children.Count, button);
            button.Click += OnItemClick;
        }

        /// <summary>
        /// Creates and inserts header item with the specified index, text and associated card control.
        /// </summary>
        /// <param name="index">Item position.</param>
        /// <param name="text">Item title.</param>
        /// <param name="cardControl">Associated card control.</param>
        /// <returns>The created <see cref="CardPanelHeaderItem"/>.</returns>
        protected virtual CardPanelHeaderItem InsertHeaderItem(int? index, string? text, AbstractControl? cardControl = null)
        {
            var button = CreateHeaderButton();
            InsertHeaderButton(button, index, text, cardControl);
            return CreateHeaderItem(button);
        }

        /// <summary>
        /// Creates header item with the specified button, index and associated card control.
        /// </summary>
        /// <param name="button">The button associated with the header item.</param>
        /// <param name="index">Item position.</param>
        /// <param name="cardControl">Associated card control.</param>
        /// <returns>The created <see cref="CardPanelHeaderItem"/>.</returns>
        protected virtual CardPanelHeaderItem InsertHeaderItem(
            SpeedButton button,
            int? index,
            AbstractControl? cardControl = null)
        {
            InsertHeaderButton(button, index, button.Text, cardControl);
            return CreateHeaderItem(button);
        }

        /// <summary>
        /// Creates header item inherited from <see cref="CardPanelHeaderItem"/>.
        /// </summary>
        /// <param name="button">The button associated with the header item.</param>
        /// <returns>The created <see cref="CardPanelHeaderItem"/>.</returns>
        protected virtual CardPanelHeaderItem CreateHeaderItem(SpeedButton button)
        {
            return new CardPanelHeaderItem(button);
        }

        /// <summary>
        /// Adds new item to the control.
        /// </summary>
        /// <param name="text">Item title.</param>
        /// <param name="cardId">Associated card unique id.</param>
        /// <returns>
        /// Created item index.
        /// </returns>
        public virtual int Add(string? text, ObjectUniqueId cardId)
        {
            return Insert(null, text, cardId);
        }

        /// <summary>
        /// Adds new item to the control.
        /// </summary>
        /// <typeparam name="TSpeedButton">Type of the speed button to use in the new item.</typeparam>
        /// <param name="text">Item title.</param>
        /// <param name="cardId">Associated card unique id.</param>
        /// <returns>
        /// Created item index.
        /// </returns>
        public virtual int Add<TSpeedButton>(string? text, ObjectUniqueId cardId)
            where TSpeedButton : SpeedButton, new()
        {
            return Insert<TSpeedButton>(null, text, cardId);
        }

        /// <summary>
        /// Inserts new item to the control at the specified position.
        /// </summary>
        /// <param name="index">Item position.</param>
        /// <param name="text">Item title.</param>
        /// <param name="cardId">Associated card unique id.</param>
        /// <returns>
        /// Created item index.
        /// </returns>
        public virtual int Insert(int? index, string? text, ObjectUniqueId cardId)
        {
            var realIndex = Insert(index, text);
            var item = tabs[realIndex];
            item.CardUniqueId = cardId;
            return realIndex;
        }

        /// <summary>
        /// Inserts new item to the control at the specified position.
        /// </summary>
        /// <typeparam name="TSpeedButton">Type of the speed button to use in the new item.</typeparam>
        /// <param name="index">Item position.</param>
        /// <param name="text">Item title.</param>
        /// <param name="cardId">Associated card unique id.</param>
        /// <returns>
        /// Created item index.
        /// </returns>
        public virtual int Insert<TSpeedButton>(int? index, string? text, ObjectUniqueId cardId)
            where TSpeedButton : SpeedButton, new()
        {
            var realIndex = Insert<TSpeedButton>(index, text);
            var item = tabs[realIndex];
            item.CardUniqueId = cardId;
            return realIndex;
        }

        /// <summary>
        /// Assigns visual related properties so that the tabs look like a speed buttons.
        /// Active tab will have a static border and other tabs will have a border on mouse hover.
        /// </summary>
        public virtual void ApplySpeedButtonTheme()
        {
            ResetAppearance(invalidate: false);

            tabTheme = SpeedButton.KnownTheme.Default;
            activeTabTheme = SpeedButton.KnownTheme.StaticBorder;
            activeTabHasBorder = true;
            tabHasBorder = true;
            hasInteriorBorder = false;

            UpdateTabs();
        }

        /// <summary>
        /// Assigns visual related properties so that control looks like a tab control header.
        /// </summary>
        public virtual void ApplyDefaultTheme()
        {
            ResetAppearance(invalidate: true);
        }

        /// <summary>
        /// Assigns visual related properties so that the item looks like a standard buttons.
        /// Active tab will have a static border with accent color and other tabs will have a standard border.
        /// </summary>
        public virtual void ApplyPushButtonTheme()
        {
            ResetAppearance(invalidate: false);

            tabTheme = SpeedButton.KnownTheme.StaticBorder;
            activeTabTheme = SpeedButton.KnownTheme.CheckBorder;
            activeTabHasBorder = true;
            tabHasBorder = true;
            hasInteriorBorder = false;

            UpdateTabs();
        }

        /// <summary>
        /// Invalidates the control and all tabs.
        /// </summary>
        public virtual void InvalidateInterior()
        {
            Invalidate();
        }

        /// <summary>
        /// Applies known theme to the control.
        /// </summary>
        /// <param name="theme">The known theme to apply.</param>
        public virtual void ApplyKnownTheme(KnownTheme theme)
        {
            switch (theme)
            {
                case KnownTheme.Default:
                    ApplyDefaultTheme();
                    break;
                case KnownTheme.SpeedButton:
                    ApplySpeedButtonTheme();
                    break;
                case KnownTheme.PushButton:
                    ApplyPushButtonTheme();
                    break;
            }
        }

        /// <summary>
        /// Resets appearance of the control to the initial state.
        /// All appearance related properties are set to their
        /// default values as it was when the control was created.
        /// </summary>
        public virtual void ResetAppearance(bool invalidate = true)
        {
            tabMargin = null;
            tabPadding = null;
            useTabBold = DefaultUseTabBold;
            useTabForegroundColor = DefaultUseTabForegroundColor;
            useTabBackgroundColor = DefaultUseTabBackgroundColor;
            additionalSpace = DefaultAdditionalSpace;
            tabHasBorder = DefaultTabHasBorder;
            activeTabHasBorder = DefaultActiveTabHasBorder;
            activeTabColors = null;
            imageHorizontalAlignment = ImageHorizontalAlignment;
            imageVerticalAlignment = ImageVerticalAlignment;
            isVerticalText = false;
            vertDirection = null;
            inactiveTabColors = null;
            tabHorizontalAlignment = null;
            tabTheme = SpeedButton.KnownTheme.TabControl;
            activeTabTheme = SpeedButton.KnownTheme.TabControl;
            hasInteriorBorder = true;
            tabAlignment = TabAlignment.Top;
            isVerticalText = false;
            imageToText = ImageToText.Horizontal;
            useRoundedCorners = DefaultUseRoundedCorners;

            ParentBackColor = true;
            ParentForeColor = true;
            fillPanel.Layout = LayoutStyle.Horizontal;
            Layout = LayoutStyle.Horizontal;

            if (invalidate)
            {
                UpdateTabs();
            }
        }

        /// <summary>
        /// Adds new item to the control.
        /// </summary>
        /// <param name="text">Item title.</param>
        /// <param name="cardControl">Associated card control.</param>
        /// <returns>
        /// Created item index.
        /// </returns>
        public virtual int Add(string? text, AbstractControl? cardControl = null)
        {
            return Insert(null, text, cardControl);
        }

        /// <summary>
        /// Creates header button control inherited from <see cref="SpeedButton"/>.
        /// </summary>
        /// <remarks>
        /// By default creates <see cref="SpeedButton"/>
        /// </remarks>
        public virtual SpeedButton CreateHeaderButton()
        {
            var result = CreateButton?.Invoke() ?? Fn();
            return result;

            static SpeedButton Fn()
            {
                var result = new SpeedButton();
                return result;
            }
        }

        /// <summary>
        /// Gets the border width of the right panel.
        /// </summary>
        /// <param name="tabAlignment">The alignment of the tabs.</param>
        /// <returns>The thickness of the right panel border.</returns>
        public virtual Thickness GetSidePanelBorder(TabAlignment tabAlignment)
        {
            switch (tabAlignment)
            {
                case TabAlignment.Top:
                    return new Thickness(0, 0, 0, 1);
                case TabAlignment.Bottom:
                    return new Thickness(0, 1, 0, 0);
                case TabAlignment.Left:
                    return new Thickness(0, 0, 1, 0);
                case TabAlignment.Right:
                    return new Thickness(1, 0, 0, 0);
                default:
                    return Thickness.Empty;
            }
        }

        /// <summary>
        /// Gets parent control of the cards.
        /// </summary>
        public virtual AbstractControl? GetCardsParent()
        {
            foreach (var tab in tabs)
            {
                if (tab.CardControl is not null)
                {
                    return tab.CardControl.Parent;
                }
            }

            return null;
        }

        /// <summary>
        /// Gets cards width and height.
        /// </summary>
        public virtual SizeD[] GetCardSizes()
        {
            SizeD[] result = new SizeD[tabs.Count];
            for (int i = 0; i < tabs.Count; i++)
            {
                var control = tabs[i].CardControl;
                if (control is null)
                    continue;
                result[i] = control.Bounds.Size;
            }

            return result;
        }

        /// <inheritdoc/>
        public override void DefaultPaint(PaintEventArgs e)
        {
            base.DefaultPaint(e);
        }

        /// <summary>
        /// Gets real tab horizontal alignment which depends on <see cref="TabHorizontalAlignment"/>
        /// and <see cref="TabsAlignment"/>.
        /// </summary>
        /// <returns>The horizontal alignment of the tab.</returns>
        protected virtual HorizontalAlignment GetRealTabHorizontalAlignment()
        {
            if (TabHorizontalAlignment is not null)
                return TabHorizontalAlignment.Value;

            var isLeft = tabAlignment == TabAlignment.Top || tabAlignment == TabAlignment.Bottom;
            return isLeft ? HorizontalAlignment.Left : HorizontalAlignment.Stretch;
        }

        /// <summary>
        /// Gets interior border color.
        /// </summary>
        /// <returns></returns>
        protected virtual ThemedColor GetInteriorBorderColor()
        {
            var color = Borders?.GetObjectOrNull(VisualControlState.Normal)?.Color;
            color ??= ColorUtils.GetTabControlInteriorBorderColor();
            return color;
        }

        /// <summary>
        /// Called when size of the tab button is changed.
        /// </summary>
        /// <param name="sender">The event sender.</param>
        /// <param name="e">The event parameters.</param>
        protected virtual void OnButtonSizeChanged(object? sender, EventArgs e)
        {
            if (sender is AbstractControl control)
                ButtonSizeChanged?.Invoke(this, new BaseEventArgs<AbstractControl>(control));
        }

        /// <summary>
        /// Gets colors of the active or inactive tab.
        /// </summary>
        /// <param name="isActive">Whether to get colors for the active or inactive item.</param>
        /// <returns></returns>
        protected virtual IReadOnlyFontAndColor GetColors(bool isActive)
        {
            if (isActive)
                return GetActiveColors();
            return GetInactiveColors();
        }

        /// <summary>
        /// Gets colors of the active tab.
        /// </summary>
        /// <returns></returns>
        protected virtual IReadOnlyFontAndColor GetActiveColors()
        {
            var colors = ActiveTabColors ?? DefaultActiveTabColors;
            if (colors is not null)
                return colors;
            colors = new FontAndColor(ThemedColors.ControlText);
            return colors;
        }

        /// <summary>
        /// Gets colors of the inactive tab.
        /// </summary>
        /// <returns></returns>
        protected virtual IReadOnlyFontAndColor GetInactiveColors()
        {
            var colors = InactiveTabColors ?? DefaultInactiveTabColors;
            if (colors is not null)
                return colors;
            colors = new FontAndColor(ThemedColors.GrayText);
            return colors;
        }

        /// <summary>
        /// Updates tab properties.
        /// </summary>
        /// <param name="item">The item which properties to update.</param>
        protected virtual void UpdateTab(CardPanelHeaderItem item)
        {
            if (item is null)
                return;

            var canForeground = true;
            var canBackground = true;
            var useBold = !canForeground && !canBackground;

            var isSelected = item == selectedTab;

            if (UseTabBold || useBold)
            {
                item.HeaderButton.IsBold = isSelected;
            }

            var colors = GetColors(isSelected);
            if (colors is null)
                return;
            if (UseTabForegroundColor && canForeground)
            {
                item.HeaderButton.ForegroundColor = colors.ForegroundColor;
            }

            if (UseTabBackgroundColor && canBackground)
            {
                item.HeaderButton.BackgroundColor = colors.BackgroundColor;
            }

            item.HeaderButton.Margin = TabMargin ?? DefaultTabMargin;
            item.HeaderButton.Padding = TabPadding ?? DefaultTabPadding;
            item.HeaderButton.HorizontalAlignment = GetRealTabHorizontalAlignment();
            item.HeaderButton.IsVerticalText = IsVerticalText;
            item.HeaderButton.VertDirection = VertDirection;
            item.HeaderButton.ImageToText = ImageToText;
            item.HeaderButton.ImageHorizontalAlignment = ImageHorizontalAlignment;
            item.HeaderButton.ImageVerticalAlignment = ImageVerticalAlignment;

            if (isSelected)
            {
                item.HeaderButton.UseTheme = activeTabTheme;
            }
            else
            {
                item.HeaderButton.UseTheme = tabTheme;
            }
        }

        /// <summary>
        /// Updates all tabs properties and refreshes the control.
        /// </summary>
        protected virtual void UpdateTabs()
        {
            DoInsideLayout(Fn);

            void Fn()
            {
                foreach (var item in Tabs)
                {
                    var isSelected = item == selectedTab;

                    if (isSelected)
                    {
                        item.HeaderButton.HasBorder = activeTabHasBorder;
                    }
                    else
                    {
                        item.HeaderButton.HasBorder = tabHasBorder;
                    }

                    UpdateTab(item);
                }
            }

            InvalidateInterior();
        }

        /// <summary>
        /// Paints the right panel of the control.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="e">The event arguments containing information about the paint event.</param>
        protected virtual void OnSidePanelPaint(object? sender, PaintEventArgs e)
        {
            if (HasInteriorBorder)
            {
                e.Graphics.DrawBorderWithBrush(
                            GetInteriorBorderColor().GetColor(this).AsBrush,
                            e.ClientRectangle,
                            GetSidePanelBorder(TabsAlignment));
            }
        }

        /// <summary>
        /// Paints the fill panel of the control.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="e">The event arguments containing information about the paint event.</param>
        protected virtual void OnFillPanelPaint(object? sender, PaintEventArgs e)
        {
            if (HasInteriorBorder)
            {
                TabControlDrawInterior.TabHeaderInteriorDrawParams prm = new()
                {
                    Control = this,
                    Graphics = e.Graphics,
                    Bounds = e.ClientRectangle,
                    Brush = GetInteriorBorderColor().GetColor(this).AsBrush,
                    TabAlignment = TabsAlignment,
                    RoundCorners = UseRoundedCorners,
                    DrawTabSeparatorLines = drawTabSeparatorLines,
                };

                TabControlDrawInterior.Default.DrawTabHeaderInterior(ref prm);
            }
        }

        /// <summary>
        /// Called when tab is removed.
        /// </summary>
        /// <param name="sender">The sender of the event.</param>
        /// <param name="index">The index of the tab.</param>
        /// <param name="item">The tab which is removed.</param>
        protected virtual void OnTabsItemRemoved(object? sender, int index, CardPanelHeaderItem item)
        {
        }

        /// <summary>
        /// Called when the close button is clicked. Raises the <see cref="CloseButtonClick"/> event.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnCloseButtonClick(object? sender, EventArgs e)
        {
            if (ReadOnly)
                return;
            CloseButtonClick?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Called when the tab list button is clicked. Raises the <see cref="TabListButtonClick"/> event.
        /// </summary>
        /// <param name="sender">The event source.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnTabListButtonClick(object? sender, EventArgs e)
        {
            if (ReadOnly)
                return;
            TabListButtonClick?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Called when tab is inserted.
        /// </summary>
        /// <param name="sender">The sender of the event.</param>
        /// <param name="index">The index of the tab.</param>
        /// <param name="item">The tab which is inserted.</param>
        protected virtual void OnTabsItemInserted(object? sender, int index, CardPanelHeaderItem item)
        {
        }

        /// <summary>
        /// Creates a new instance of a close button with default settings.
        /// </summary>
        /// <remarks>This method initializes a <see cref="SpeedButton"/> configured as a close button.
        /// Subclasses can override this method to customize the creation of the close button.</remarks>
        /// <returns>A <see cref="SpeedButton"/> instance representing a close button.</returns>
        protected virtual SpeedButton CreateCloseButton()
        {
            SpeedButton result = new();
            InitSidePanelButton(result);
            result.SetSvgImage(null, KnownButton.Close);
            return result;
        }

        /// <summary>
        /// Creates a new instance of a tab list button with default settings.
        /// </summary>
        /// <remarks>This method initializes a <see cref="SpeedButton"/> configured as a tab list button.
        /// Subclasses can override this method to customize the creation of the tab list button.</remarks>
        /// <returns>A <see cref="SpeedButton"/> instance representing a tab list button.</returns>
        protected virtual SpeedButton CreateTabListButton()
        {
            SpeedButton result = new();
            InitSidePanelButton(result);
            result.SetSvgImage(KnownSvgImages.ImgAngleDown, null);
            return result;
        }

        /// <summary>
        /// Adds a button to the specified panel of the control.
        /// </summary>
        /// <param name="isLeft">Indicates whether the button should be added to the left panel.</param>
        /// <param name="svg">The SVG image for the button.</param>
        /// <param name="clickAction">The action to perform when the button is clicked.</param>
        /// <returns>The created SpeedButton.</returns>
        protected virtual SpeedButton AddPanelButton(bool isLeft, SvgImage? svg, Action? clickAction)
        {
            var button = new SpeedButton();
            InitSidePanelButton(button);
            button.SvgImage = svg;
            button.Alignment = HVAlignment.Center;
            button.Parent = isLeft ? LeftPanel : RightPanel;
            button.ClickAction = clickAction;
            return button;
        }

        /// <summary>
        /// Initializes the specified side panel button with default settings.
        /// </summary>
        /// <param name="button">The button to initialize.</param>
        protected virtual void InitSidePanelButton(SpeedButton button)
        {
            button.MinimumSize = DefaultMinSideButtonSize;
            button.SuggestedSize = DefaultSideButtonSize;
        }

        /// <summary>
        /// Gets the count of buttons in the right panel (close button and tab list button).
        /// </summary>
        /// <returns>The count of buttons in the right panel.</returns>
        protected virtual int GetRightPanelButtonsCount()
        {
            int count = 0;
            if (closeButton is not null)
                count++;
            if (tabListButton is not null)
                count++;
            return count;
        }

        /// <summary>
        /// Gets an array of buttons that are present in the right panel,
        /// including the close button and tab list button if they exist.
        /// </summary>
        /// <returns>An array of <see cref="SpeedButton"/> instances
        /// representing the buttons in the right panel.</returns>
        protected virtual SpeedButton[] GetRightPanelButtons()
        {
            int count = GetRightPanelButtonsCount();
            SpeedButton[] buttons = new SpeedButton[count];
            int index = 0;
            if (closeButton is not null)
                buttons[index++] = closeButton;
            if (tabListButton is not null)
                buttons[index++] = tabListButton;
            return buttons;
        }

        /// <summary>
        /// Updates the layout and properties of the buttons in the right panel
        /// based on the current state of the control.
        /// </summary>
        protected virtual void UpdateSidePanelButtons()
        {
            switch (tabAlignment)
            {
                case TabAlignment.Top:
                case TabAlignment.Bottom:
                    rightPanel.Layout = LayoutStyle.Horizontal;
                    leftPanel.Layout = LayoutStyle.Horizontal;
                    break;
                case TabAlignment.Left:
                case TabAlignment.Right:
                    rightPanel.Layout = LayoutStyle.Vertical;
                    leftPanel.Layout = LayoutStyle.Vertical;
                    break;
            }
        }

        /// <summary>
        /// Called when tab is clicked.
        /// </summary>
        /// <param name="sender">The sender of the event.</param>
        /// <param name="e">The event arguments.</param>
        protected virtual void OnItemClick(object? sender, EventArgs e)
        {
            if (ReadOnly)
                return;
            if (sender is not AbstractControl control)
                return;

            if (BeforeTabClick is not null)
            {
                BaseCancelEventArgs beforeArgs = new();
                BeforeTabClick(this, beforeArgs);
                if (beforeArgs.Cancel)
                    return;
            }

            foreach (var tab in tabs)
            {
                if (control == tab.HeaderButton || control.HasIndirectParent(tab.HeaderButton))
                {
                    var oldSelectedTab = SelectedTab;
                    SelectedTab = tab;
                    if (oldSelectedTab != SelectedTab)
                        TabClick?.Invoke(this, EventArgs.Empty);
                    return;
                }
            }
        }
    }
}