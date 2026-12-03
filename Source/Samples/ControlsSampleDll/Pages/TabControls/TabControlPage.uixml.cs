using System;
using System.Linq;
using System.Reflection;

using Alternet.UI;
using Alternet.Drawing;

namespace ControlsSample
{
    public partial class TabControlPage : Panel
    {
        private const string ResPrefixSmall = "embres:ControlsSampleDll.Resources.ToolBarPng.Small.";
        private const string ResPrefixLarge = "embres:ControlsSampleDll.Resources.ToolBarPng.Large.";

        private readonly TabControl tabControl = new()
        {
            Margin = 5,
        };

        private int newItemIndex;

        static TabControlPage()
        {
        }

        public TabControlPage()
        {
            DoInsideLayout(Fn);

            void Fn()
            {
                tabControl.Parent = this;
                InitializeComponent();

                var page0 = InsertPage<SpeedButton>();
                var page1 = InsertPage<SpeedButton>();
                var page2 = InsertPage<SpeedButton>();

                tabAlignmentComboBox.EnumType = typeof(TabAlignment);
                tabAlignmentComboBox.Value = TabAlignment.Top;
                tabAlignmentComboBox.ValueChanged +=
                    TabAlignmentComboBox_SelectedItemChanged;

                ImageSet image;

                if (UseSmallImages)
                {
                    image = ImageSet.FromUrl($"{ResPrefixSmall}Calendar16.png");
                }
                else
                {
                    image = ImageSet.FromUrl($"{ResPrefixLarge}Calendar32.png");
                }

                tabControl.SetTabImage(0, image);
                tabControl.SetTabSvg(2, KnownSvgImages.ImgGear, null, ThemedColors.Blue.GetColor(this));

                tabControl.TabSizeChanged += TabControl_TabSizeChanged;
                tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;

                var button = tabControl.GetHeaderButtonAt(1);
                if (button is not null)
                {
                    button.ContextMenuStrip.Add("Sample command", () => App.Log("Sample command clicked"));
                    var item = button.ContextMenuStrip.Add(
                        "Disabled command",
                        () => App.Log("Disabled command clicked"));
                    item.Enabled = false;
                }

                var button2 = tabControl.GetHeaderButton(page2);
                if (button2 is not null)
                {
                    button2.ContextMenuStrip.Add(
                        "Another sample command",
                        () => App.Log("Another sample command clicked"));
                    var item = button2.ContextMenuStrip.Add(
                        "Disabled command 2",
                        () => App.Log("Disabled command 2 clicked"));
                    item.Enabled = false;
                }

                tabControl.VertDirection = VerticalTextDirection.BottomToTop;

                this.ContextMenuStrip.Add("Toggle vertical text", () =>
                {
                    ToggleVerticalText();
                });

                this.ContextMenuStrip.Add("Set animated image", () =>
                {
                    var newButton = new AnimatedSpeedButton();

                    newButton.SvgImage = KnownSvgImages.ImgBell;
                    newButton.AnimatedImage
                        = AnimatedImage.CreateBlinkingColor(KnownSvgImages.ImgBell, 32, ThemedColors.Red).Light;
                    newButton.IsAnimated = true;
                    newButton.Text = "AnimatedSpeedButton";
                    newButton.TextVisible = true;

                    tabControl.HeaderControl.ChangeHeaderButton(0, newButton);
                });

                this.ContextMenuStrip.Add("Toggle vertical direction", () =>
                {
                    if (tabControl.VertDirection == VerticalTextDirection.TopToBottom)
                        tabControl.VertDirection = VerticalTextDirection.BottomToTop;
                    else
                        tabControl.VertDirection = VerticalTextDirection.TopToBottom;
                });

                this.ContextMenuStrip.Add("Toggle interior border", () =>
                {
                    tabControl.HasInteriorBorder = !tabControl.HasInteriorBorder;
                });

                this.ContextMenuStrip.Add("Toggle content visibility", () =>
                {
                    tabControl.ContentVisible = !tabControl.ContentVisible;
                });

                this.ContextMenuStrip.Add("Toggle Tab List button", () =>
                {
                    tabControl.HasTabListButton = !tabControl.HasTabListButton;
                });

                var addButtonsToRightPanel = this.ContextMenuStrip.Add("Toggle Left Panel Buttons", () =>
                {
                    var p = tabControl.HeaderControl.LeftPanel;

                    if (p.HasChildren)
                    {
                        p.RemoveAndDisposeChildren();
                        p.Visible = false;
                        return;
                    }

                    var buttonLeft = tabControl.HeaderControl
                    .AddLeftPanelButton(KnownSvgImages.ImgAngleLeft, () => App.Log("Left button clicked"));
                    var buttonRight = tabControl.HeaderControl
                    .AddLeftPanelButton(KnownSvgImages.ImgAngleRight, () => App.Log("Right button clicked"));

                    p.Visible = true;
                });

                tabControl.MinHeight = 300;
                tabControl.HasCloseButton = true;
                tabControl.HasTabListButton = true;

                var tabListMenu = new ContextMenuStrip();
                tabControl.TabListButton.DropDownMenu = tabListMenu;

                tabListMenu.Add("Tab List Command 1", () => App.Log("Tab List Command 1 clicked"));
                tabListMenu.Add("Tab List Command 2", () => App.Log("Tab List Command 2 clicked"));

                tabControl.TabListButtonClick += (s, e) =>
                {
                    App.Log("Tab List button clicked");
                };

                tabControl.CloseButtonClick += (s, e) =>
                {
                    App.Log("Close button clicked");
                };
            }
        }

        private void AddAnimatedTabButton_Click(object? sender, EventArgs e)
        {
            InsertPage<AnimatedSpeedButton>();
            var panel = tabControl.HeaderControl.Tabs.LastOrDefault();
            var button = panel?.HeaderButton;

            if (button is AnimatedSpeedButton animatedButton)
            {
                animatedButton.SvgImage = KnownSvgImages.ImgBell;

                var size = ToolBarUtils.GetDefaultImageSize(tabControl);

                animatedButton.AnimatedImage
                    = AnimatedImage.CreateBlinkingColor(KnownSvgImages.ImgBell, size.Width, ThemedColors.Red).Light;
                animatedButton.IsAnimated = true;
                animatedButton.Text = "AnimatedTab";
                animatedButton.TextVisible = true;
            }
        }

        private void TabControl_TabSizeChanged(object? sender, BaseEventArgs<AbstractControl> e)
        {
            App.DebugLogIf($"TabSizeChanged: {e.Value.Text}, {PixelFromDip(e.Value.Size)}, {e.Value.GetDPI()}", false);
        }

        private void TabControl_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var selected = tabControl.SelectedPage as TabPage;
            if (selected is not null)
                App.Log($"TabControl TabPage.Index: {selected.Index}");
            else
                App.Log($"TabControl SelectedIndex: {tabControl.SelectedIndex}");
        }

        private int GenItemIndex()
        {
            newItemIndex++;
            return newItemIndex;
        }

        private void ModifyPageTitleButton_Click(object? sender, EventArgs e)
        {
            var control = tabControl.SelectedControl;
            control?.SetTitle(control.Title + "X");
        }

        private void InsertLastPageSiblingButton_Click(object? sender, EventArgs e)
        {
            if (tabControl.TabCount == 0)
            {
                InsertPage<SpeedButton>();
                return;
            }

            InsertPage<SpeedButton>(tabControl.TabCount - 1);
        }

        private void RemoveSelectedPageButton_Click(object? sender, EventArgs e)
        {
            tabControl.RemoveAt(tabControl.SelectedIndex);
        }

        private void AppendPageButton_Click(object? sender, EventArgs e)
        {
            InsertPage<SpeedButton>();
        }

        private TabPage InsertPage<TSpeedButton>(int? index = null)
            where TSpeedButton : SpeedButton, new()
        {
            var s = "Page " + GenItemIndex();
            TabPage page = new()
            {
                Padding = 5,
            };

            VerticalStackPanel panel = new()
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                Padding = 5,
            };

            page.Children.Add(panel);

            for (int i = 1; i < 4; i++)
            {
                var button = new XButton()
                {
                    Text = s + " Button " + i.ToString(),
                    Margin = 5,
                    HorizontalAlignment = HorizontalAlignment.Left,
                };
                panel.Children.Add(button);
            }

            page.Disposed += Page_Disposed;

            page.Title = s;

            tabControl.Insert<TSpeedButton>(index, page);

            return page;
        }

        private void Page_Disposed(object? sender, EventArgs e)
        {
            App.DebugLogIf("Page Disposed", false);
        }

        private void ClearPagesButton_Click(object? sender, EventArgs e)
        {
            tabControl.RemoveAll();
        }

        private void ToggleVerticalText()
        {
            if (tabControl.IsVerticalText)
            {
                tabControl.ImageToText = ImageToText.Horizontal;
                tabControl.IsVerticalText = false;
            }
            else
            {
                tabControl.ImageToText = ImageToText.Vertical;
                tabControl.IsVerticalText = true;
            }

            UpdateOtherProperties();
        }

        private void ToggleVerticalTextButton_Click(object? sender, EventArgs e)
        {
            ToggleVerticalText();
        }

        private void ToggleCloseButton_Click(object? sender, EventArgs e)
        {
            tabControl.HasCloseButton = !tabControl.HasCloseButton;
        }

        private void UpdateOtherProperties()
        {
            var tabAlignment = tabControl.TabAlignment;
            var isTopOrBottom = tabAlignment == TabAlignment.Top || tabAlignment == TabAlignment.Bottom;
            var isLeftOrRight = tabAlignment == TabAlignment.Left || tabAlignment == TabAlignment.Right;
            var isVerticalText = tabControl.IsVerticalText;
            tabControl.DrawTabSeparatorLines = (isTopOrBottom && !isVerticalText) || (isLeftOrRight && isVerticalText);

            var isImageCentered = isVerticalText;
            tabControl.HeaderControl.ImageHorizontalAlignment = isImageCentered ? HorizontalAlignment.Center : HorizontalAlignment.Left;
        }

        private void TabAlignmentComboBox_SelectedItemChanged(object? sender, EventArgs e)
        {
            if (tabAlignmentComboBox.Value is not TabAlignment tabAlignment)
                return;
            tabControl.TabAlignment = tabAlignment;

            UpdateOtherProperties();

            var preferredSize = tabAlignmentComboBox.GetPreferredSize();
            var preferredSize2 = tabAlignmentComboBox.GetPreferredSize();

            App.DebugLogIf(
                $"tabAlignmentComboBox.PreferredSize = {preferredSize} {preferredSize2}",
                true);
        }
    }
}