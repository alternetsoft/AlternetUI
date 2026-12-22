using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;
using System.Reflection;
using Alternet.Base.Collections;
using Alternet.Drawing;
using Alternet.Drawing.Printing;
using Alternet.UI;
using Alternet.UI.Localization;
using System.Diagnostics;

namespace PropertyGridSample
{
    public partial class ObjectInit
    {
        public static readonly List<Type> LimitedTypes = new();

        private static bool added = false;
        private static ImageLists? imageLists;
        private static ImageLists? genericImageLists;

        static ObjectInit()
        {
        }

        public static void ToolBoxAdd<T>()
        {
            LimitedTypes.Add(typeof(T));
        }

        public static void ToolBoxAddComponent<T>(Action<T> action)
        {
            LimitedTypes.Add(typeof(T));
            ObjectInit.AddAction<T>(action);
        }

        public static void ToolBoxAdd<T>(Action<T> action)
            where T : AbstractControl
        {
            LimitedTypes.Add(typeof(T));
            ObjectInit.AddAction<T>(action);
        }

        private static ControlsPreviewPanel.ControlListBoxItem CreateDialogItem<T>(Action<T>? action = null)
            where T : CommonDialog
        {
            if (action != null)
                ObjectInit.AddAction<T>(action);

            var dialog = (T)ControlsPreviewPanel.ControlListBoxItem.CreateInstance(typeof(T))!;
            var button = new ControlsPreviewPanel.ShowDialogButton
            {
                Dialog = dialog,
            };
            var item = new ControlsPreviewPanel.ControlListBoxItem(typeof(T), button)
            {
                PropInstance = dialog,
                EventInstance = new object(),
                HasMargins = true,
            };
            return item;
        }

        public static void InitToolBox(ControlsPreviewPanel owner)
        {
            void Fn()
            {
                if (added)
                    return;

                added = true;

                List<Type> noTicks = new();

                noTicks.Add(typeof(ResizableBorder));
                noTicks.Add(typeof(ResizableWindowBorder));

                bool logAddedControls = false;
                bool logNotAddedControls = false;


                ToolBoxAdd<AnimatedSpeedButton>(ObjectInit.InitAnimatedSpeedButton);
                ToolBoxAdd<AnimationPlayer>(ObjectInit.InitAnimationPlayer);
                ToolBoxAdd<Border>(ObjectInit.InitBorder);
                ToolBoxAdd<Calculator>();
                ToolBoxAdd<CalendarAlarmPicker>(ObjectInit.InitCalendarAlarmPicker);
                ToolBoxAdd<CardPanel>(ObjectInit.InitCardPanel);
                ToolBoxAdd<CardPanelHeader>(ObjectInit.InitCardPanelHeader);
                ToolBoxAdd<ColorListBox>();
                ToolBoxAdd<ColorPicker>(ObjectInit.InitColorPicker);
                ToolBoxAdd<ColorPickerAndButton>();
                ToolBoxAdd<ComboBoxAndButton>(ObjectInit.InitComboBoxAndButton);
                ToolBoxAdd<ComboBoxAndLabel>();
                ToolBoxAdd<DatePicker>(ObjectInit.InitDatePicker);
                ToolBoxAdd<DateTimeIntervalPicker>(ObjectInit.InitDateTimeIntervalPicker);
                ToolBoxAdd<DateTimePicker>(ObjectInit.InitDateTimePicker);
                ToolBoxAdd<DayOfWeekPicker>();
                ToolBoxAdd<DrawingResourcePicker>(ObjectInit.InitDrawingResourcePicker);
                ToolBoxAdd<EditableListPicker>(ObjectInit.InitListPicker);
                ToolBoxAdd<EnumPicker>(ObjectInit.InitEnumPicker);
                ToolBoxAdd<EnumPickerAndButton>(ObjectInit.InitEnumPickerAndButton);
                ToolBoxAdd<FileListBox>(ObjectInit.InitFileListBox);
                ToolBoxAdd<FileNamePicker>();
                ToolBoxAdd<FindReplaceControl>(ObjectInit.InitFindReplaceControl);
                ToolBoxAdd<FontListBox>();
                ToolBoxAdd<FontNamePicker>(ObjectInit.InitFontNamePicker);
                ToolBoxAdd<FontSizePicker>();
                ToolBoxAdd<GenericBorder>(ObjectInit.InitGenericBorder);
                ToolBoxAdd<GenericItemControl>(ObjectInit.InitGenericListItemControl);
                ToolBoxAdd<HorizontalStackPanel>(ObjectInit.InitStackPanel);
                ToolBoxAdd<IntPicker>();
                ToolBoxAdd<Label>(ObjectInit.InitGenericLabel);
                ToolBoxAdd<LabelAndButton>(ObjectInit.InitLabelAndButton);
                ToolBoxAdd<LinkLabel>(ObjectInit.InitLinkLabel);
                ToolBoxAdd<ListPicker>(ObjectInit.InitListPicker);
                ToolBoxAdd<MonthPicker>();
                ToolBoxAdd<MultilineTextBox>(ObjectInit.InitMultilineTextBox);
                ToolBoxAdd<MultilineTextPicker>(ObjectInit.InitMultilineTextPicker);
                ToolBoxAdd<NumericUpDown>(ObjectInit.InitNumericUpDown);
                ToolBoxAdd<Panel>(ObjectInit.InitPanel);
                ToolBoxAdd<PanelOkCancelButtons>(ObjectInit.InitPanelOkCancelButtons);
                ToolBoxAdd<PanelSettings>(ObjectInit.InitPanelSettings);
                ToolBoxAdd<PanelDateCollectionEditor>();
                ToolBoxAdd<PictureBox>(ObjectInit.InitPictureBox);
                ToolBoxAdd<PinCodePicker>();
                ToolBoxAdd<RelativeWeekdayOfMonthPicker>();
                ToolBoxAdd<RelativeWeekdayPicker>();
                ToolBoxAdd<ResizableBorder>(ObjectInit.InitResizableBorder);
                ToolBoxAdd<ResizableWindowBorder>(ObjectInit.InitResizableWindowBorder);
                ToolBoxAdd<RichToolTip>(ObjectInit.InitRichToolTip);
                ToolBoxAdd<ScrollableCalendarItemPicker>(ObjectInit.InitScrollableCalendarItemPicker);
                ToolBoxAdd<ScrollablePanelSettings>(ObjectInit.InitScrollablePanelSettings);
                ToolBoxAdd<ScrollableRepeatPatternPicker>(ObjectInit.InitRepeatPatternPicker);
                ToolBoxAdd<ScrollViewer>(ObjectInit.InitScrollViewer);
                ToolBoxAdd<SectionPanel>(ObjectInit.InitSectionPanel);
                ToolBoxAdd<ShapeControl>(ObjectInit.InitShapeControl);
                ToolBoxAdd<SideBarPanel>(ObjectInit.InitSideBarPanel);
                ToolBoxAdd<SnoozeSpeedButton>(ObjectInit.InitSnoozeSpeedButton);
                ToolBoxAdd<SpeedButton>(ObjectInit.InitSpeedButton);
                ToolBoxAdd<SpeedButtonWithListPopup>(ObjectInit.InitSpeedButtonWithListPopup);
                ToolBoxAdd<SpeedColorButton>(ObjectInit.InitSpeedColorButton);
                ToolBoxAdd<SpeedDateButton>();
                ToolBoxAdd<SpeedEnumButton>(ObjectInit.InitSpeedEnumButton);
                ToolBoxAdd<SpeedTextButton>(ObjectInit.InitSpeedTextButton);
                ToolBoxAdd<SplittedPanel>(ObjectInit.InitSplittedPanel);
                ToolBoxAdd<StackPanel>(ObjectInit.InitStackPanel);
                ToolBoxAdd<StatusBar>(ObjectInit.InitStatusBar);
                ToolBoxAdd<TabControl>(ObjectInit.InitGenericTabControl);
                ToolBoxAdd<TextBox>(ObjectInit.InitTextBox);
                ToolBoxAdd<TextBoxAndButton>();
                ToolBoxAdd<TextBoxWithListPopup>();
                ToolBoxAdd<MemoAndButton>();
                ToolBoxAdd<TextBoxAndLabel>(ObjectInit.InitTextBoxAndLabel);
                ToolBoxAdd<TextPicker>();
                ToolBoxAdd<TextPickerAndImage>(ObjectInit.InitTextPickerAndImage);
                ToolBoxAdd<TextRendererControl>(ObjectInit.InitTextRendererControl);
                ToolBoxAdd<TimePeriodPicker>(ObjectInit.InitTimePeriodPicker);
                ToolBoxAdd<TimePicker>(ObjectInit.InitTimePicker);
                ToolBoxAdd<TimeZonePicker>();
                ToolBoxAdd<ToggleSwitch>(ObjectInit.InitToggleSwitch);
                ToolBoxAdd<ToolBar>(ObjectInit.InitGenericToolBar);
                ToolBoxAdd<ToolBarSet>(ObjectInit.InitGenericToolBarSet);
                ToolBoxAdd<UpDownAndLabel>(ObjectInit.InitUpDownAndLabel);
                ToolBoxAdd<UserControl>(ObjectInit.InitUserControl);
                ToolBoxAdd<ValueEditorByte>(ObjectInit.InitValueEditorByte);
                ToolBoxAdd<ValueEditorDouble>(ObjectInit.InitValueEditorDouble);
                ToolBoxAdd<ValueEditorEMail>(ObjectInit.InitValueEditorEMail);
                ToolBoxAdd<ValueEditorInt16>(ObjectInit.InitValueEditorInt16);
                ToolBoxAdd<ValueEditorInt32>(ObjectInit.InitValueEditorInt32);
                ToolBoxAdd<ValueEditorInt64>(ObjectInit.InitValueEditorInt64);
                ToolBoxAdd<ValueEditorSByte>(ObjectInit.InitValueEditorSByte);
                ToolBoxAdd<ValueEditorSingle>(ObjectInit.InitValueEditorSingle);
                ToolBoxAdd<ValueEditorString>(ObjectInit.InitValueEditorString);
                ToolBoxAdd<ValueEditorUDouble>(ObjectInit.InitValueEditorUDouble);
                ToolBoxAdd<ValueEditorUInt16>(ObjectInit.InitValueEditorUInt16);
                ToolBoxAdd<ValueEditorUInt32>(ObjectInit.InitValueEditorUInt32);
                ToolBoxAdd<ValueEditorUInt64>(ObjectInit.InitValueEditorUInt64);
                ToolBoxAdd<ValueEditorUrl>(ObjectInit.InitValueEditorUrl);
                ToolBoxAdd<ValueEditorUSingle>(ObjectInit.InitValueEditorUSingle);
                ToolBoxAdd<VerticalStackPanel>(ObjectInit.InitStackPanel);
                ToolBoxAdd<VirtualListBox>(DemoUtils.InitVirtualListBox);
                ToolBoxAdd<XButton>(ObjectInit.InitStdButton);
                ToolBoxAdd<XCalendar>();
                ToolBoxAdd<XCheckBox>(ObjectInit.InitXCheckBox);
                ToolBoxAdd<XCheckListBox>(ObjectInit.InitCheckListBox);
                ToolBoxAdd<XComboBox>(ObjectInit.InitStdComboBox);
                ToolBoxAdd<XIntPicker>();
                ToolBoxAdd<XListBox>(ObjectInit.InitStdListBox);
                ToolBoxAdd<XProgressBar>(ObjectInit.InitXProgressBar);
                ToolBoxAdd<XRadioButton>(ObjectInit.InitXRadioButton);
                ToolBoxAdd<XScrollBar>(ObjectInit.InitXScrollBar);
                ToolBoxAdd<XSlider>(ObjectInit.InitXSlider);
                ToolBoxAdd<XTreeView>(ObjectInit.InitXTreeView);
                ToolBoxAdd<YearPicker>();

                if (DebugUtils.IsDebugDefined)
                {
                }

                var otherCat = new ControlCategoryAttribute("Other");

                if (logNotAddedControls)
                {
                    logNotAddedControls = false;
                    LogNotShownTypes();
                }

                void LogNotShownTypes()
                {
                    var exportedTypes = AssemblyUtils.GetExportedTypesSafe(KnownAssemblies.LibraryCommon);
                    foreach (var type in exportedTypes)
                    {
                        if (LimitedTypes.Contains(type))
                            continue;
                        if (!typeof(Control).IsAssignableFrom(type))
                            continue;
                        if (type.IsAbstract || type.IsInterface)
                            continue;

                        var categoryAttr = AssemblyUtils.GetControlCategory(type) ?? otherCat;

                        if (categoryAttr.IsHidden || categoryAttr.IsInternal)
                            continue;

                        Debug.WriteLine($"Not added to ToolBox: {type.FullName}");
                    }
                }

                List<ControlsPreviewPanel.ControlListBoxItem> items = new();

                ControlsPreviewPanel.ControlListBoxItem item;

                foreach (Type type in LimitedTypes)
                {
                    item = new(type)
                    {
                        HasTicks = noTicks.IndexOf(type) < 0,
                        HasMargins = true,
                    };

                    if (logAddedControls)
                        App.Log($"typeof({type.FullName}),");
                    items.Add(item);
                }

                items.Add(CreateDialogItem<ColorDialog>());
                items.Add(CreateDialogItem<OpenFileDialog>(ObjectInit.InitOpenFileDialog));
                items.Add(CreateDialogItem<SaveFileDialog>(ObjectInit.InitSaveFileDialog));
                items.Add(CreateDialogItem<SelectDirectoryDialog>());
                items.Add(CreateDialogItem<FontDialog>());
                items.Add(CreateDialogItem<PageSetupDialog>(ObjectInit.InitPageSetupDialog));
                items.Add(CreateDialogItem<PrintPreviewDialog>(ObjectInit.InitPrintPreviewDialog));
                items.Add(CreateDialogItem<PrintDialog>(ObjectInit.InitPrintDialog));

                items.Sort();

                BaseDictionary<string, TreeViewItem> categories = new();

                foreach (var elem in items)
                {
                    var type = elem.InstanceType;
                    var categoryAttr = AssemblyUtils.GetControlCategory(type) ?? otherCat;

                    if (categoryAttr.IsHidden || categoryAttr.IsInternal)
                        continue;

                    var categoryTitle = categoryAttr.CategoryTitle;

                    if (!categories.TryGetValue(categoryTitle, out var categoryItem))
                    {
                        categoryItem = new TreeViewItem(categoryTitle);
                        categoryItem.HideSelection = true;
                        categoryItem.ExpandOnClick = true;
                        categoryItem.AutoCollapseSiblings = true;
                        categories[categoryTitle] = categoryItem;
                        owner.ToolBox.Add(categoryItem);
                    }

                    categoryItem.Add(elem);

                }
            }

            owner.ToolBox.DoInsideUpdate(() =>
            {
                Fn();

                owner.ToolBox.RootItem.Sort();

                /*
                ControlListBoxItem item = new(typeof(SettingsControl))
                {
                    PropInstance = PropertyGridSettings.Default,
                    EventInstance = new object(),
                    Text = "Options",
                };
                ToolBox.Add(item);
                */
            });
        }

        public static void InitUserControl(UserControl control)
        {
            control.HasBorder = true;
            control.SuggestedSize = 200;
            control.ParentBackColor = true;
            control.Paint += (sender, e) =>
            {
                e.Graphics.FillRectangle(control.RealBackgroundColor.GetColor(control).AsBrush, e.ClientRectangle);
                (sender as UserControl)?.DrawDefaultBackground(e);
            };
        }

        public static void InitSaveFileDialog(SaveFileDialog control)
        {
            control.Title = "Some title";
        }

        public static void InitOpenFileDialog(OpenFileDialog control)
        {
            control.Title = "Some title";
        }

        public static void InitNumericUpDown(NumericUpDown control)
        {
            control.SuggestedWidth = 200;
        }

        public static void InitBorder(Border border)
        {
            border.ParentBackColor = false;
            border.ParentForeColor = false;
            border.SuggestedSize = DemoUtils.DefaultListSize;

            border.Layout = LayoutStyle.Vertical;
            XButton button = new();
            button.Text = "Click me";
            button.Parent = border;
            button.Click += Button_Click;

            border.VisualStateChanged += Border_VisualStateChanged;

            static void Button_Click(object? sender, EventArgs e)
            {
                App.Log("Button in Border clicked.");
            }

            static void Border_VisualStateChanged(object? sender, EventArgs e)
            {
                App.LogNameValueReplace("Border.VisualState", (sender as Border)?.VisualState);
            }
        }

        public static void InitGenericBorder(GenericBorder border)
        {
            border.ParentBackColor = false;
            border.ParentForeColor = false;
            border.SuggestedSize = DemoUtils.DefaultListSize;

            border.Layout = LayoutStyle.Vertical;
            XButton button = new();
            button.Text = "Click me";
            button.Parent = border;
            button.Click += Button_Click;

            border.VisualStateChanged += Border_VisualStateChanged;

            static void Button_Click(object? sender, EventArgs e)
            {
                App.Log("Button in Border clicked.");
            }

            static void Border_VisualStateChanged(object? sender, EventArgs e)
            {
                App.LogNameValueReplace("Border.VisualState", (sender as Border)?.VisualState);
            }
        }

        public static void InitStatusBar(StatusBar control)
        {
            control.Panels.Add(new("text1"));
            control.Panels.Add(new("text2"));
        }

        public static void InitValueEditorDouble(Alternet.UI.ValueEditorDouble control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorSingle(Alternet.UI.ValueEditorSingle control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorUDouble(Alternet.UI.ValueEditorUDouble control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorUSingle(Alternet.UI.ValueEditorUSingle control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorInt16(Alternet.UI.ValueEditorInt16 control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorInt32(Alternet.UI.ValueEditorInt32 control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorInt64(Alternet.UI.ValueEditorInt64 control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorSByte(Alternet.UI.ValueEditorSByte control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorEMail(Alternet.UI.ValueEditorEMail control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorString(Alternet.UI.ValueEditorString control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorUrl(Alternet.UI.ValueEditorUrl control)
        {
            control.Title = "label";
        }

        public static void InitUpDownAndLabel(Alternet.UI.UpDownAndLabel control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorByte(Alternet.UI.ValueEditorByte control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorUInt16(Alternet.UI.ValueEditorUInt16 control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorUInt32(Alternet.UI.ValueEditorUInt32 control)
        {
            control.Title = "label";
        }

        public static void InitValueEditorUInt64(Alternet.UI.ValueEditorUInt64 control)
        {
            control.Title = "label";
        }

        public static void InitEnumPickerAndButton(Alternet.UI.EnumPickerAndButton control)
        {
            control.MainControl.EnumType = typeof(HorizontalAlignment);
            control.MainControl.Value = HorizontalAlignment.Center;
        }

        public static void InitSpeedEnumButton(Alternet.UI.SpeedEnumButton control)
        {
            control.EnumType = typeof(HorizontalAlignment);
            control.Value = HorizontalAlignment.Center;
        }

        public static void InitXTreeView(XTreeView treeView)
        {
            treeView.SuggestedSize = DemoUtils.DefaultListSize;
            InitVirtualTreeControl(treeView);
        }

        public static void InitResizableWindowBorder(ResizableWindowBorder control)
        {
            control.IgnoreLayout = true;
            control.HasBorder = true;
            control.Size = 300;
            control.Location = (10, 10);
            control.Title = "This is title";

            control.MinimizeEnabled = true;
            control.MaximizeEnabled = true;
            control.HasSystemMenu = true;
            control.MinimizeButtonClick += (s, e) => App.Log("Minimize button clicked");
            control.MaximizeButtonClick += (s, e) => App.Log("Maximize button clicked");
            control.CloseButtonClick += (s, e) => App.Log("Close button clicked");
            control.IconClick += (s, e) => App.Log("Icon clicked");
        }

        public static void InitResizableBorder(ResizableBorder control)
        {
            control.HasBorder = true;
            control.IgnoreLayout = true;
            control.Size = 300;
            control.Location = (10, 10);
        }

        public static void InitXProgressBar(XProgressBar control)
        {
            control.OrientationChanged += OrientationChanged;
            control.Value = 50;
            control.SuggestedWidth = 250;

            static void OrientationChanged(object? sender, EventArgs e)
            {
                if (sender is not XProgressBar control)
                    return;
                if (control.IsVertical)
                    control.SuggestedSize = (float.NaN, 250);
                else
                    control.SuggestedSize = (250, float.NaN);
            }
        }

        public static void InitPanelOkCancelButtons(PanelOkCancelButtons control)
        {
            control.HasBorder = true;
        }

        public static void InitXCheckBox(XCheckBox control)
        {
            control.Text = "XCheckBox";
        }

        public static void InitXRadioButton(XRadioButton control)
        {
            control.Text = "XRadioButton";
        }

        public static ImageLists LoadImageLists(bool generic = false)
        {
            if (generic)
            {
                genericImageLists ??= LoadImageListsCore(generic);
                return genericImageLists;
            }
            else
            {
                imageLists ??= LoadImageListsCore(generic);
                return imageLists;
            }
        }

        internal static string AsmResPrefix
            = AssemblyUtils.GetAssemblyResPrefix(typeof(DemoUtils).Assembly)+"Resources.";
        internal static string ResPrefixImage = $"{DemoUtils.UrlResPrefix}logo128x128.png";

        public static Image DefaultImage { get; } = Image.FromUrl(ResPrefixImage);

        public static ImageSet DefaultImageSet { get; } = ImageSet.FromUrl(ResPrefixImage);

        public static void SetBackgroundsNew(AbstractControl control)
        {
            if(control.IsDarkBackground)
            {
                control.Backgrounds = new()
                {
                    Normal = Color.PaleTurquoise.Darker().AsBrush,
                    Hovered = Color.IndianRed.Darker().AsBrush,
                    Disabled = Color.DarkGray.Darker().AsBrush,
                    Pressed = Color.Cornsilk.Darker().AsBrush,
                    Focused = Color.DarkOrange.Darker().AsBrush,
                };                
            }
            else
            {
                control.Backgrounds = new()
                {
                    Normal = Color.PaleTurquoise.AsBrush,
                    Hovered = Color.IndianRed.AsBrush,
                    Disabled = Color.DarkGray.AsBrush,
                    Pressed = Color.Cornsilk.AsBrush,
                    Focused = Color.DarkOrange.AsBrush,
                };
            }            
        }

        public static void InitPageSetupDialog(PageSetupDialog dialog)
        {
            dialog.Document = CreatePrintDocument();
        }

        public static void InitPrintPreviewDialog(PrintPreviewDialog dialog)
        {
            dialog.Document = CreatePrintDocument();
        }

        public static void InitPrintDialog(PrintDialog dialog)
        {
            dialog.Document = CreatePrintDocument();
        }

        public static PrintDocument CreatePrintDocument()
        {
            var document = new PrintDocument
            {
                OriginAtMargins = false,
                DocumentName = "Sample document",
            };

            document.PrinterSettings.FromPage = 1;
            document.PrinterSettings.MinimumPage = 1;

            var maxPage = 3 + 1;
            document.PrinterSettings.MaximumPage = maxPage;
            document.PrinterSettings.ToPage = maxPage;

            document.PageSettings.Color = true;
            document.PageSettings.Margins = 20;

            document.PrintPage += Document_PrintPage;

            return document;

            void Document_PrintPage(object? sender, PrintPageEventArgs e)
            {
                int pageNumber = e.PageNumber;

                var bounds = new RectD(new PointD(), e.PrintablePageBounds.Size);

                if (pageNumber == 1)
                {
                    PrintingSample.PrintingMainWindow.DrawFirstPage(
                        e.DrawingContext,
                        bounds);
                }
                else
                {
                    PrintingSample.PrintingMainWindow.DrawAdditionalPage(
                        e.DrawingContext,
                        pageNumber,
                        bounds);
                }

                var v = 3;

                e.HasMorePages = pageNumber - 1 < v;
            }
        }

        public static void InitCalendarAlarmPicker(CalendarAlarmPicker control)
        {
            control.ValueChanged += (s, e) =>
            {
                App.LogBeginSection($"CalendarAlarmPicker");
                App.Log($"{control.Value.AsJsonString}");
                App.LogEndSection();
            };
        }

        public static void InitComboBoxAndButton(ComboBoxAndButton control)
        {
        }

        public static void InitDateTimeIntervalPicker(DateTimeIntervalPicker control)
        {
            control.ValueChanged += (s, e) =>
            {
                App.LogReplace($"DateTimeIntervalPicker: {control.StartValue} - {control.EndValue}, {control.Value.Duration}, {control.Value.TimeZone}", "DateTimeIntervalPicker:");
            };
        }


        public static void InitDateTimePicker(DateTimePicker control)
        {
            control.Kind = DateTimePickerKind.DateTime;

            control.ValueChanged += (s, e) =>
            {
                App.LogReplace($"DateTimePicker: {control.Value}", "DateTimePicker:");
            };
        }

        public static string? json;

        public static void InitScrollableCalendarItemPicker(ScrollableCalendarItemPicker control)
        {
            control.SuggestedHeight = 400;
            InitCalendarItemPicker(control.ScrolledControl);
        }

        public static void InitCalendarItemPicker(CalendarItemPicker control)
        {
            control.ContextMenu.Add("Save to json", () =>
            {
                json = control.Value.AsJsonString;
                App.Log(json);
            });

            control.ContextMenu.Add("Load from json", () =>
            {
                if (json is not null)
                {
                    control.Value.AsJsonString = json;
                    App.Log(json);
                }
                else
                {
                    App.Log("No json to load");
                }
            });
        }

        public static void InitDatePicker(DatePicker control)
        {
        }

        public static void InitAnimatedSpeedButton(AnimatedSpeedButton control)
        {
            control.SvgImage = KnownSvgImages.ImgBell;
            control.AnimatedImage = AnimatedImage.CreateBlinkingColor(KnownSvgImages.ImgBell, 32, ThemedColors.Red).Light;
            control.IsAnimated = true;
            control.Text = "AnimatedSpeedButton";
            control.TextVisible = true;
        }

        public static void InitAnimationPlayer(AnimationPlayer control)
        {
            control.AnimatedImage = KnownAnimatedImages.DualRing64;
            control.Play();
        }

        public static void InitTextPickerAndImage(TextPickerAndImage control)
        {
            control.Label.SvgImage = KnownSvgImages.ImgLocation;
        }

        public static void InitTimePicker(TimePicker control)
        {
        }

        public static void InitTimePeriodPicker(TimePeriodPicker control)
        {
            control.ValueChanged += (s, e) =>
            {
                App.LogReplace($"TimePeriodPicker: {control.Value}");
            };
        }

        public static void Init(DrawingResourcePicker picker)
        {
            var brush1Light = new HatchBrush(BrushHatchStyle.Horizontal, ThemedColors.Red.Light, ThemedColors.Yellow.Light);
            var brush1Dark = new HatchBrush(BrushHatchStyle.Horizontal, ThemedColors.Red.Dark, ThemedColors.Yellow.Dark);

            var brush2Light = new HatchBrush(BrushHatchStyle.Vertical, ThemedColors.Blue.Light, ThemedColors.Yellow.Light);
            var brush2Dark = new HatchBrush(BrushHatchStyle.Vertical, ThemedColors.Blue.Dark, ThemedColors.Yellow.Dark);

            ThemedDrawingResource themed1 = new(brush1Light, brush1Dark, "Horizontal Red");
            ThemedDrawingResource themed2 = new(brush2Light, brush2Dark, "Vertical Blue");

            picker.Add(themed1);
            picker.Add(themed2);

            foreach (var item in KnownCalendarItemMarkers.Categories)
            {
                picker.Add(item);
            }

            foreach (var item in KnownCalendarItemMarkers.Statuses)
            {
                picker.Add(item);
            }

            picker.Value = themed1;
        }

        public static void InitDrawingResourcePicker(DrawingResourcePicker control)
        {
        }

        public static void InitListPicker(ListPicker control)
        {
            control.Add("Item 1");
            control.Add("Item 2");
            control.Add("Item 3");
            control.Add("Item 4");
            control.Add("Item 5");
            control.Add("Item 6");
            control.Add("Item 7");
            control.Add("Item 8");

            control.Value = "Item 4";
        }

        public static void InitEnumPicker(EnumPicker control)
        {
            control.EnumType = typeof(HorizontalAlignment);
            control.Value = HorizontalAlignment.Center;
        }

        public static void InitXSlider(XSlider control)
        {
            control.Value = 4;
            control.SuggestedWidth = 250;
            control.OrientationChanged += OrientationChanged;

            static void OrientationChanged(object? sender, EventArgs e)
            {
                if (sender is not XSlider control)
                    return;
                if (control.IsVertical)
                    control.SuggestedSize = (float.NaN, 250);
                else
                    control.SuggestedSize = (250, float.NaN);
                control.PerformLayout();
            }

            control.ValueChanged += (s,e) =>
            {
                App.Invoke(() =>
                {
                    App.LogReplace(
                        $"GenericSlider: V: {control.Value}, LTS: {control.LeftTopSpacerSize}, W:{control.MaxLeftTopSpacerSize}",
                        "GenericSlider:");
                });
            };
        }

        public static void InitFontNamePicker(FontNamePicker control)
        {
        }

        public static void InitColorPicker(ColorPicker control)
        {
        }

        public static void InitRichToolTip(RichToolTip control)
        {
            control.HorizontalAlignment = HorizontalAlignment.Stretch;
            control.MaxWidth = 450;
            control.MinHeight = 300;

            control.ShowToolTip(
                "This is title",
                DemoUtils.LoremIpsum,
                MessageBoxIcon.Information,
                0);
        }

        public static void AddAction<T>(Action<T> action)
        {
            ControlsPreviewPanel.Actions.Add(typeof(T), (o) =>
            {
                if (o is T tObject)
                    action(tObject);
            });
        }

        private static ControlStateImages? buttonImages;

        public static ControlStateImages GetButtonImages(AbstractControl control) =>
            buttonImages ??= LoadButtonImages();

        private static ControlStateImages LoadButtonImages()
        {
            static Image LoadImage(string stateName)
            {
                var s = $"{DemoUtils.UrlResPrefix}ButtonImages.ButtonImage{stateName}.png";
                return new Bitmap(s);
            }

            var normal = LoadImage("Normal");
            var disabled = normal.ToGrayScale();

            return new ControlStateImages
            {
                Normal = normal,
                Hovered = LoadImage("Hovered"),
                Pressed = LoadImage("Pressed"),
                Disabled = disabled,
                Focused = LoadImage("Focused"),
            };
        }

        public static void InitSectionPanel(SectionPanel control)
        {
            control.Padding = 5;
            control.Title = "SectionPanel";
            AddButtons(control, "SectionPanel");
        }

        private static void AddButtons(AbstractControl? container, string s)
        {
            for (int i = 1; i < 4; i++)
            {
                var button = new XButton()
                {
                    Text = s + " Button " + i.ToString(),
                    Margin = 5,
                };
                container?.Children.Add(button);
                button.Click += Button_Click;
            }

            static void Button_Click(object? sender, EventArgs e)
            {
                App.Log($"Button '{(sender as XButton)?.Text}' Click");
            }
        }

        private static StackPanel CreatePanelWithButtons(string s)
        {
            VerticalStackPanel panel = new()
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                Padding = 5,
                ParentBackColor = true,
                ParentForeColor = true,
            };

            AddButtons(panel, s);

            return panel;
        }

        public static IEnumerable<object> GetTenItems()
        {
            var items = new List<string>();

            items.Add("One");
            items.Add("Two");
            items.Add("Three");
            items.Add("Four");
            items.Add("Five");
            items.Add("Six");
            items.Add("Seven");
            items.Add("Eight");
            items.Add("Nine");
            items.Add("Ten");

            return items;
        }

        public static void InitScrollViewer(ScrollViewer sv)
        {
            sv.SuggestedHeight = 250;
            Label label = new();

            StringBuilder sb = new();

            for(int i = 1; i <= 20; i++)
            {
                sb.AppendLine(DemoUtils.LoremIpsum);
                sb.AppendLine(Environment.NewLine);
            }

            label.Text = sb.ToString();
            label.MaxWidth = 200;
            label.WordWrap = true;

            label.Parent = sv.Content;
        }

        public static void InitScrollablePanelSettings(ScrollablePanelSettings sv)
        {
            sv.SuggestedHeight = 300;
            InitPanelSettings(sv.ScrolledControl);
        }

        public static void InitStackPanel(StackPanel panel)
        {
            panel.SuggestedHeight = 250;
            panel.HasBorder = true;

#pragma warning disable
            XButton OkButton = new()
            {
                Text = "1",
                Margin = PanelOkCancelButtons.DefaultButtonMargin,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right,
                IsDefault = true,
                Parent = panel,
            };

            XButton CancelButton = new()
            {
                Text = "2",
                Margin = PanelOkCancelButtons.DefaultButtonMargin,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right,
                IsCancel = true,
                Parent = panel,
            };

            XButton ApplyButton = new()
            {
                Margin = PanelOkCancelButtons.DefaultButtonMargin,
                Text = "3",
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right,
                Parent = panel,
            };
#pragma warning restore

        }

        public static void InitContextMenu(ContextMenu contextMenu)
        {
            MenuItem menuItem1 = new()
            {
                Text = "Open...",
            };
            menuItem1.Click += (sender, e) => {  };

            MenuItem menuItem2 = new()
            {
                Text = "Save...",
            };
            menuItem2.Click += (sender, e) => { };

            contextMenu.Items.Add(menuItem1);
            contextMenu.Items.Add(menuItem2);
        }

        public static void InitRepeatPatternPicker(ScrollableRepeatPatternPicker picker)
        {

            picker.ValueChanged += (s, e) =>
            {
                App.Log("RepeatPatternPicker.ValueChanged");
            };
        }

        public static void InitVirtualTreeControl(XTreeView control)
        {
            if (App.SafeWindow.UseSmallImages)
                control.ImageList = LoadImageLists(generic: true).Small;
            else
                control.ImageList = LoadImageLists(generic: true).Large;

            control.HorizontalAlignment = HorizontalAlignment.Stretch;
            DemoUtils.AddItems(control, 10);
        }

        public static void InitTreeView(XTreeView control)
        {
            if (App.SafeWindow.UseSmallImages)
                control.ImageList = LoadImageLists(generic: true).Small;
            else
                control.ImageList = LoadImageLists(generic: true).Large;

            control.HorizontalAlignment = HorizontalAlignment.Stretch;
            DemoUtils.AddItems(control, 10);
        }

        private static ImageLists LoadImageListsCore(bool generic = false)
        {
            ImageList CreateImageList()
            {
                if(generic)
                {
                    return new GenericImageList();
                }
                else
                {
                    return new ImageList();
                }
            }

            var smallImageList = CreateImageList();
            var largeImageList = CreateImageList();

            largeImageList.ImageSize = new(32, 32);

            var assembly = typeof(DemoUtils).Assembly;
            var allResourceNames = assembly.GetManifestResourceNames();
            var allImageResourceNames =
                allResourceNames.Where(x => x.StartsWith(AsmResPrefix + "ImageListIcons."));
            var smallImageResourceNames =
                allImageResourceNames.Where(x => x.Contains(".Small.")).ToArray();
            var largeImageResourceNames =
                allImageResourceNames.Where(x => x.Contains(".Large.")).ToArray();
            if (smallImageResourceNames.Length != largeImageResourceNames.Length)
                throw new Exception();

            Image LoadImage(string name) =>
                new Bitmap(assembly.GetManifestResourceStream(name) ?? throw new Exception());

            for (int i = 0; i < smallImageResourceNames.Length; i++)
            {
                smallImageList.Images.Add(LoadImage(smallImageResourceNames[i]));
                largeImageList.Images.Add(LoadImage(largeImageResourceNames[i]));
            }

            return new ImageLists(smallImageList, largeImageList);
        }
    }
}
