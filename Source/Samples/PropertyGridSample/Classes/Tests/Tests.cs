using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alternet.UI;
using Alternet.Base.Collections;
using Alternet.Drawing;
using System.Diagnostics;
using System.ComponentModel;
using System.IO;

namespace PropertyGridSample
{
    public partial class ControlsPreviewPanel
    {
        private static bool alreadyRegistered;

        public BaseCollection<string> ItemsString { get; set; } = NewCollection<string>();
        public BaseCollection<object> ItemsObject { get; set; } = NewCollection<object>();
        public Brush BrushValue { get; set; } = Brush.Default;
        public Pen PenValue { get; set; } = Pen.Default;

        internal void RunTests()
        {
        }

        void AddControlAction<T>(string title, Action<T> action)
            where T : AbstractControl
        {
            PropertyGridUtils.AddSimpleAction<T>(title, () =>
            {
                var selectedControl = GetSelectedControl<T>();
                if (selectedControl is null)
                    return;
                action(selectedControl);
            });
        }

        [Conditional("DEBUG")]
        void InitTestsAll()
        {
            if (alreadyRegistered)
                return;
            alreadyRegistered = true;

            InitTestsButton();
            InitTestsDateTime();
            InitTestsLabel();
            InitTestsListBox();
            InitTestsPanel();
            InitTestsPictureBox();
            InitTestsScrollBar();
            InitTestsShapeControl();
            InitTestsSlider();
            InitTestsSpeedButton();
            InitTestsTabControl();
            InitTestsTextBox();
            InitTestsTextBoxAndButton();
            InitTestsToolBar();
            InitTestsXTreeView();

            PropertyGridUtils.AddSimpleAction<PanelOkCancelButtons>("Reorder buttons", ReorderButtonsTest);
        }

        void InitTestsShapeControl()
        {
            ShapeControl? FindRectangleShapeControl(AbstractControl? control)
            {
                if (control is null)
                    return null;
                foreach (var child in control.Children)
                {
                    if (child is ShapeControl shapeControl && shapeControl.ShapeType == DrawingShapeType.Rectangle)
                        return shapeControl;
                }

                return null;
            }

            AddControlAction<ShapeControl>("BringToFront rectangle", (c) =>
            {
                FindRectangleShapeControl(c)?.BringToFront();
            });

            AddControlAction<ShapeControl>("SendToBack rectangle", (c) =>
            {
                FindRectangleShapeControl(c)?.SendToBack();
            });
        }

        void InitTestsDateTime()
        {
            AddControlAction<DateTimeIntervalPicker>("Kind = Date", (c) =>
            {
                c.Kind = DateTimePickerKind.Date;
            });

            AddControlAction<DateTimeIntervalPicker>("Kind = Time", (c) =>
            {
                c.Kind = DateTimePickerKind.Time;
            });

            AddControlAction<DateTimeIntervalPicker>("Kind = DateTime", (c) =>
            {
                c.Kind = DateTimePickerKind.DateTime;
            });

            AddControlAction<DateTimePicker>("Kind = Date", (c) =>
            {
                c.Kind = DateTimePickerKind.Date;
            });

            AddControlAction<DateTimePicker>("Kind = Time", (c) =>
            {
                c.Kind = DateTimePickerKind.Time;
            });

            AddControlAction<DateTimePicker>("Kind = DateTime", (c) =>
            {
                c.Kind = DateTimePickerKind.DateTime;
            });
        }

        void InitTestsPanel()
        {
            AddControlAction<Panel>("Add Paint event", (c) =>
            {
                c.Paint += (s, e) =>
                {
                    e.Graphics.DrawText("Hello", (10, 10));
                };

                c.Refresh();
            });

            AddControlAction<ScrollableCalendarItemPicker>("Scroll to beginning", (c) =>
            {
                c.DoActionScrollToFirstLine();
            });
        }

        internal void InitTestsLabel()
        {
            AddControlAction<Label>("Log mouse events", (c) =>
            {
                ObjectInit.LogMouseEventsIf(true, c);
            });

            AddControlAction<Label>("MakeComplexLabel", (c) =>
            {
                ObjectInit.MakeComplexLabel(c);
            });

            AddControlAction<Label>("Set LoremIpsum", (c) =>
            {
                c.Text = DemoUtils.LoremIpsum;
                c.WordWrap = true;
            });

            AddControlAction<Label>("Set bold for text part", (c) =>
            {
                c.DrawLabelFlags = DrawLabelFlags.TextHasBold;
                c.Text = "Label with <b>bold</b> text";
            });

            AddControlAction<Label>("Toggle complex formatted text", (c) =>
            {
                if (c.UpdateDrawParamsAction is null)
                {
                    c.UpdateDrawParamsAction = UpdateDrawParams;
                    c.PerformLayoutAndInvalidate();

                    void UpdateDrawParams(ref Graphics.DrawLabelParams prm)
                    {
                        prm.TextAndFontStyle = new TextAndFontStyle[]
                        {
                                new ("Complex", FontStyle.Regular, Color.Black, Color.Gray),
                                new (" ", FontStyle.Regular),
                                new ("formatted ", FontStyle.Bold, ThemedColors.Red.GetColor(c)),
                                new ("label", FontStyle.Underline, ThemedColors.Green.GetColor(c)),
                        };
                    }
                }
                else
                {
                    c.UpdateDrawParamsAction = null;
                    c.Text = "Simple text";
                }

            });
        }

        internal void InitTestsSlider()
        {
            AddControlAction<XSlider>("SetSpacerColor", (c) =>
            {
                c.SetSpacerColor(ThemedColors.Red);
            });

            AddControlAction<XSlider>("SetSliderRange(50,120)", (s) =>
            {
                s.Minimum = 50;
                s.Maximum = 120;
            });
        }

        internal void InitTestsTabControl()
        {
            AddControlAction<TabControl>("Hide Bottom Tab Header Outer Button Borders", (c) =>
            {
                c.HideBottomTabHeaderOuterButtonBorders();
            });

            AddControlAction<CardPanelHeader>("Apply Default Theme", (c) =>
            {
                c.ApplyKnownTheme(CardPanelHeader.KnownTheme.Default);
            });

            AddControlAction<CardPanelHeader>("Apply SpeedButton Theme", (c) =>
            {
                c.ApplyKnownTheme(CardPanelHeader.KnownTheme.SpeedButton);
            });

            AddControlAction<CardPanelHeader>("Apply PushButton Theme", (c) =>
            {
                c.ApplyKnownTheme(CardPanelHeader.KnownTheme.PushButton);
            });

            AddControlAction<TabControl>("Apply Default Theme to Header", (c) =>
            {
                c.ApplyThemeToHeader(CardPanelHeader.KnownTheme.Default);
            });

            AddControlAction<TabControl>("Apply SpeedButton Theme to Header", (c) =>
            {
                c.ApplyThemeToHeader(CardPanelHeader.KnownTheme.SpeedButton);
            });

            AddControlAction<TabControl>("Apply PushButton Theme to Header", (c) =>
            {
                c.ApplyThemeToHeader(CardPanelHeader.KnownTheme.PushButton);
            });

            AddControlAction<TabControl>("Align text vertically", (c) =>
            {
                c.TabAlignment = TabAlignment.Left;
                c.ImageToText = ImageToText.Vertical;
                c.IsVerticalText = true;
            });

            AddControlAction<TabControl>("Enum loaded pages", (c) =>
            {
                LogUtils.LogRange(c.LoadedPages.Select(x => x.GetType()));
            });
        }

        internal void InitTestsButton()
        {
            AddControlAction<XButton>("Set Command", (c) =>
            {
                c.Command = NamedCommands.CommandAppLog;
                c.CommandParameter = "Button.Command executed";
            });

            AddControlAction<XButton>("Set SvgImage", (c) =>
            {
                c.Image = null;
                c.SvgImage = KnownSvgImages.ImgHourglass;
            });
        }

        internal void InitTestsScrollBar()
        {
            AddControlAction<XScrollBar>("Toggle arrows", (c) =>
            {
                c.ArrowsVisible = !c.ArrowsVisible;
                c.Invalidate();
            });

            AddControlAction<XScrollBar>("Set auto theme", (c) =>
            {
                c.ColorMode = null;
            });

            AddControlAction<XScrollBar>("Set dark theme", (c) =>
            {
                c.ColorMode = ControlColorMode.Dark;
            });

            AddControlAction<XScrollBar>("Set light theme", (c) =>
            {
                c.ColorMode = ControlColorMode.Light;
            });
        }

        internal void InitTestsSpeedButton()
        {           
            AddControlAction<SpeedButton>("Configure as Link Label", (c) =>
            {
                c.ConfigureAsLinkLabel();
            });

            AddControlAction<SpeedButton>("Set svg for normal and hovered states", (c) =>
            {
                c.SvgImage = KnownSvgImages.ImgDismiss;
                c.HoveredSvgImage = KnownSvgImages.ImgDismissCircleFilled;
            });

            AddControlAction<SpeedButton>("Set Icon as Image", (c) =>
            {
                c.SetIconAsImage(KnownIcons.Default);
            });

            AddControlAction<SpeedButton>("Set Right Side", (c) =>
            {
                c.ShortcutKeys = Keys.Control | Keys.F;
                c.ConfigureAsMenuItem();
            });

            AddControlAction<SpeedButton>("Set DropDown", (c) =>
            {
                c.DropDownMenu = new ContextMenu();
                c.DropDownMenu.Add("Item 1", () => App.Log("Item 1 clicked"));
                c.DropDownMenu.Add("Item 2", () => App.Log("Item 2 clicked"));
            });

            AddControlAction<SpeedButton>("Set Command", (c) =>
            {
                c.Command = NamedCommands.CommandAppLog;
                c.CommandParameter = "SpeedButton.Command executed";
            });

            AddControlAction<SpeedButton>("Setup as CheckBox with border", (c) =>
            {
                c.Sticky = true;
                c.StickyToggleOnClick = true;
                c.UseThemeForSticky = SpeedButton.KnownTheme.CheckBorder;
                c.UseTheme = SpeedButton.KnownTheme.StaticBorder;
            });

            AddControlAction<SpeedButton>("Setup as Checkable PushButton", (c) =>
            {
                c.Sticky = true;
                c.StickyToggleOnClick = true;
                c.UseThemeForSticky = SpeedButton.KnownTheme.PushButtonHovered;
                c.UseTheme = SpeedButton.KnownTheme.PushButton;
            });

            AddControlAction<SpeedButton>("Add mouse events logging", (c) =>
            {
                c.MouseDown += (s, e) => App.Log("SpeedButton MouseDown");
                c.MouseUp += (s, e) => App.Log("SpeedButton MouseUp");
            });
        }

        internal void InitTestsListBox()
        {
            ObjectUniqueId? overlayId = null;

            AddControlAction<VirtualListBox>("Set empty text", (c) =>
            {
                c.EmptyText = "No items in the list";
            });

            AddControlAction<VirtualListBox>("Init thin scroll bars", (c) =>
            {
                c.Interior.SetThinScrollBars();
            });

            AddControlAction<VirtualListBox>("Show simple tooltip", (c) =>
            {
                overlayId = c.ShowOverlayToolTipSimple(
                    "This is tooltip text",
                    null,
                    null,
                    OverlayToolTipFlags.UseSystemColors | OverlayToolTipFlags.DismissAfterInterval);
            });

            AddControlAction<VirtualListBox>("Add tooltip overlay", (c) =>
            {
                OverlayToolTipParams data = new()
                {
                    Title = "This is title",
                    Text = "This is tooltip text",
                    Icon = MessageBoxIcon.Information,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center,
                };

                overlayId = c.ShowOverlayToolTip(data);
            });

            AddControlAction<VirtualListBox>("Add overlay", (c) =>
            {
                var overlay = new ControlOverlayWithText()
                {
                    Text = "Overlay text",
                    Location = (10, 10),
                    TextColor = new(Color.Red),
                    BackColor = new(Color.FromArgb(128, Color.Yellow)),
                    Font = c.Font,
                };

                overlayId = overlay.UniqueId;

                c.AddOverlay(overlay);

                overlay.SetRemovalTimer(1500, c);
            });

            AddControlAction<VirtualListBox>("Remove overlay", (c) =>
            {
                if (overlayId is not null)
                {
                    c.RemoveOverlay(overlayId.Value);
                    overlayId = null;
                }
            });

            AddControlAction<VirtualListBox>("Add 5000 items", (c) =>
            {
                ObjectInit.AddManyItems(c);
            });

            AddControlAction<VirtualListBox>("Clear", (c) =>
            {
                c.RemoveAll();
            });

            AddControlAction<VirtualListBox>("Add item with NewLineWrap=true", (c) =>
            {
                ListControlItem item = new(DemoUtils.LoremIpsumWithSingleNewLines);
                item.NewLineWrap = true;
                c.Add(item);
            });

            AddControlAction<VirtualListBox>("Add item with WordWrap=true", (c) =>
            {
                ListControlItem item = new(DemoUtils.LoremIpsumWithSingleNewLines);
                item.WordWrap = true;
                c.Add(item);
            });

            AddControlAction<VirtualListBox>("Add item WordWrap=true, MaxLines=3", (c) =>
            {
                ListControlItem item = new(DemoUtils.LoremIpsumWithSingleNewLines);
                item.WordWrap = true;
                item.MaxLines = 3;
                c.Add(item);
            });

            AddControlAction<XCheckListBox>("Recreate Native Window", (c) =>
            {
                c.Handler.RecreateWindow();
            });

            AddControlAction<XListBox>("Recreate Native Window", (c) =>
            {
                c.Handler.RecreateWindow();
            });

            AddControlAction<ColorListBox>("Set system colors", (c) =>
            {
                c.RemoveAll();
                c.AddColors([KnownColorCategory.System], false);
            });

            AddControlAction<ColorListBox>("Show Collection Editor", (c) =>
            {
                var source = new ListEditSourceForListBox();
                source.Instance = c;

                WindowCollectionEditor.ShowCollectionEditor(source);
            });
        }

        internal void TestMemoFindReplace(bool replace)
        {
            var control = GetSelectedControl<MultilineTextBox>();
            if (control is null)
                return;
            var pair = FindReplaceControl.CreateInsideDialog(replace);
            pair.Dialog.Show();
        }

        internal void LogPropGridColors()
        {
            var color = panel.PropGrid.GetCurrentColors();
            (color as PropertyGridColors)?.LogToFile();
        }

        internal static IDataObject GetDataObject()
        {
            var result = new DataObject();
            result.SetData(DataFormats.Text, "Test data string.");
            return result;
        }

        private void ControlPanel_DragStart(object? sender, DragStartEventArgs e)
        {
/*

            if (e.DistanceIsLess)
                return;

            // if (e.TimeIsGreater)
            // {
            //     e.Cancel = true;
            //     return;
            // }

            e.DragStarted = true;
            var distance = MathUtils.GetDistance(e.MouseDownLocation, e.MouseClientLocation);
            Application.Log($"DragStart {e.MouseDownLocation} {e.MouseClientLocation} {!e.DistanceIsLess} {distance}");
            DoDragDrop(GetDataObject(), DragDropEffects.Copy | DragDropEffects.Move);
*/
        }

        private void ControlPanel_MouseDown(object? sender, MouseEventArgs e)
        {
            if (sender == ControlParent && e.RightButton == MouseButtonState.Pressed)
                UpdatePropertyGrid(ControlParent);
        }

        private void LogEvent(string name, bool logAlways = false)
        {
            IPropertyGridItem? item = PropGrid.EventProperty;

            if(item is null
                || item.Instance is null || item.PropInfo is null)
            {
                var propValue = PropGrid.EventPropValue;
                if (propValue is Color color)
                    propValue = color.ToDebugString();
                propValue ??= "NULL";
                string propName = PropGrid.EventPropName;
                string s = $"Event: [{name}] {propName} = {propValue}";

                if (logAlways)
                    App.Log(s);
                else
                    App.LogReplace(s, s);
            }
            else
            {
                var value = item.PropInfo.GetValue(item.Instance);
                var type = item.Instance.GetType().Name;
                string s = $"Event: [{name}] {type}.{item.PropInfo.Name} = {value}";

                if (logAlways)
                    App.Log(s);
                else
                    App.LogReplace(s, s);
            }
        }

        private void PGPropertySelected(object? sender, EventArgs e)
        {
            if (PropertyGridSettings.Default!.LogPropertySelected)
                LogEvent("PropertySelected");
        }

        private void PGPropertyChanged(object? sender, EventArgs e)
        {
            ControlParent.Invalidate();
            if (PropertyGridSettings.Default!.LogPropertyChanged)
                LogEvent("PropertyChanged");
        }

        private void PGPropertyChanging(object? sender, CancelEventArgs e)
        {
            if (PropertyGridSettings.Default!.LogPropertyChanging)
                LogEvent("PropertyChanging");
            if (PropGrid.EventPropName == "Error")
                e.Cancel = true;
        }

        private void PGPropertyHighlighted(object? sender, EventArgs e)
        {
            if (PropertyGridSettings.Default!.LogPropertyHighlighted)
                LogEvent("PropertyHighlighted");
        }

        private void PGPropertyRightClick(object? sender, EventArgs e)
        {
            if (PropertyGridSettings.Default!.LogPropertyRightClick)
                LogEvent("PropertyRightClick");
        }

        private void PGPropertyDoubleClick(object? sender, EventArgs e)
        {
            if (PropertyGridSettings.Default!.LogPropertyDoubleClick)
                LogEvent("PropertyDoubleClick");
        }

        private void PGItemCollapsed(object? sender, EventArgs e)
        {
            if (PropertyGridSettings.Default!.LogItemCollapsed)
                LogEvent("ItemCollapsed");
        }

        private void PGItemExpanded(object? sender, EventArgs e)
        {
            if (PropertyGridSettings.Default!.LogItemExpanded)
                LogEvent("ItemExpanded");
        }

        private void PGLabelEditBegin(object? sender, CancelEventArgs e)
        {
            if (PropertyGridSettings.Default!.LogLabelEditBegin)
                LogEvent("LabelEditBegin");
        }

        private void PGLabelEditEnding(object? sender, CancelEventArgs e)
        {
            if (PropertyGridSettings.Default!.LogLabelEditEnding)
                LogEvent("LabelEditEnding");
        }

        private void PGColBeginDrag(object? sender, CancelEventArgs e)
        {
            if (PropertyGridSettings.Default!.LogColBeginDrag)
                LogEvent("ColBeginDrag");
        }

        private void PGColDragging(object? sender, EventArgs e)
        {
            if (PropertyGridSettings.Default!.LogColDragging)
                LogEvent("ColDragging");
        }

        private void PGColEndDrag(object? sender, EventArgs e)
        {
            if (PropertyGridSettings.Default!.LogColEndDrag)
                LogEvent("ColEndDrag");
        }

        private void PropertyGrid_ButtonClick(object? sender, EventArgs e)
        {
            if (PropertyGridSettings.Default!.LogButtonClick)
                LogEvent("ButtonClick", true);
        }

        internal static BaseCollection<T> NewCollection<T>()
            where T : class
        {
            var result = new BaseCollection<T>();
            result.AddRange(ObjectInit.GetTenItems().Cast<T>());
            return result;
        }

        internal static void TestIsNullableClass()
        {
#pragma warning disable
            var fontInfo = AssemblyUtils.GetPropInfo(WelcomeProps.Default, "AsFont")!.PropertyType;
            var fontNullableInfo =
                AssemblyUtils.GetPropInfo(NullableProps.Default, "AsFontN")!.PropertyType;
#pragma warning restore
        }
    }
}
