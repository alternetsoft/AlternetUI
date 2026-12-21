using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alternet.UI;
using Alternet.Base.Collections;
using Alternet.Drawing;
using System.Diagnostics;

namespace PropertyGridSample
{
    public partial class ControlsPreviewPanel
    {
        public static readonly List<Type> LimitedTypesStatic = new();

        readonly List<Type> LimitedTypes = new();

        private void InitToolBox()
        {
            InitTestsAll();

            void Fn()
            {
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

                LimitedTypes.AddRange(LimitedTypesStatic);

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

                List<ControlListBoxItem> items = new();

                ControlListBoxItem item;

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

                    if(categoryAttr.IsHidden || categoryAttr.IsInternal)
                        continue;

                    var categoryTitle = categoryAttr.CategoryTitle;

                    if (!categories.TryGetValue(categoryTitle, out var categoryItem))
                    {
                        categoryItem = new TreeViewItem(categoryTitle);
                        categoryItem.HideSelection = true;
                        categoryItem.ExpandOnClick = true;
                        categoryItem.AutoCollapseSiblings = true;
                        categories[categoryTitle] = categoryItem;
                        ToolBox.Add(categoryItem);
                    }

                    categoryItem.Add(elem);

                }
            }

            ToolBox.DoInsideUpdate(() =>
            {
                Fn();

                ToolBox.RootItem.Sort();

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

        private T? GetSelectedControl<T>()
        {
            if (ToolBox.SelectedItem is not ControlListBoxItem item)
                return default;
            if (item.Instance is T control)
                return control;
            return default;
        }

        void ReorderButtonsTest()
        {
            var control = GetSelectedControl<PanelOkCancelButtons>();
            if (control is null)
                return;
            control.SetChildIndex(control.CancelButton, 0);
            control.SetChildIndex(control.OkButton, -1);
        }

        void ToolBoxAdd<T>()
        {
            LimitedTypes.Add(typeof(T));
        }

        void ToolBoxAddComponent<T>(Action<T> action)
        {
            LimitedTypes.Add(typeof(T));
            ObjectInit.AddAction<T>(action);
        }

        void ToolBoxAdd<T>(Action<T> action)
            where T : AbstractControl
        {
            LimitedTypes.Add(typeof(T));
            ObjectInit.AddAction<T>(action);

            AddControlAction<T>("ColorMode = null", (c) =>
            {
                c.ColorMode = null;
                c.Invalidate();
            });

            AddControlAction<T>("ColorMode = Light", (c) =>
            {
                c.ColorMode = ControlColorMode.Light;
                c.Invalidate();
            });

            AddControlAction<T>("ColorMode = Dark", (c) =>
            {
                c.ColorMode = ControlColorMode.Dark;
                c.Invalidate();
            });
        }

        internal void AddMainWindow()
        {
            ToolBox.Add(new ControlListBoxItem(typeof(Window), this.ParentWindow));
        }

        private ControlListBoxItem CreateDialogItem<T>(Action<T>? action = null)
            where T : CommonDialog
        {
            if (action != null)
                ObjectInit.AddAction<T>(action);

            var dialog = (T)ControlListBoxItem.CreateInstance(typeof(T))!;
            var button = new ShowDialogButton
            {
                Dialog = dialog,
            };
            var item = new ControlListBoxItem(typeof(T), button)
            {
                PropInstance = dialog,
                EventInstance = new object(),
                HasMargins = true,
            };
            return item;
        }

        internal void AddContextMenu<T>()
            where T : ContextMenu
        {
            var menu = (T)ControlListBoxItem.CreateInstance(typeof(T))!;

            var button = new ShowContextMenuButton
            {
                Menu = menu,
            };
            var item = new ControlListBoxItem(typeof(T), button)
            {
                PropInstance = menu,
                EventInstance = new object(),
            };
            ToolBox.Add(item);
        }
    }
}