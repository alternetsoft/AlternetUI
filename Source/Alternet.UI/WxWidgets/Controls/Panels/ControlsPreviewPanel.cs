using Alternet.Base.Collections;
using Alternet.Drawing;
using Alternet.UI;
using Alternet.UI.Extensions;
using Alternet.UI.Localization;
using Alternet.UI.Native;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a panel that contains a categorized list of controls, a PropertyGrid
    /// and a live preview of controls.
    /// </summary>
    public partial class ControlsPreviewPanel : Panel
    {
        /// <summary>
        /// Gets or sets a dictionary of actions that can be performed on controls in the preview panel.
        /// </summary>
        public static readonly Dictionary<Type, Action<Object>> Actions = new();

        /// <summary>
        /// Gets or sets a value indicating whether to perform sample localization
        /// of the PropertyGrid and other controls.
        /// </summary>
        public static bool DoSampleLocalization = true;

        internal readonly SplittedPropertyGridPanel panel = new();

        private readonly ContextMenuStrip propGridContextMenu = new();
        private MenuItem? resetMenu;

        private bool showDesignCorners;

        static ControlsPreviewPanel()
        {
            // Registers known collection property editors.
            PropertyGridUtils.RegisterCollectionEditors();
        }

        /// <summary>
        /// Gets or sets a value indicating whether to show design corners
        /// for the selected control in the preview panel.
        /// </summary>
        public static bool DesignCorners { get; set; }

        private static void InitSampleLocalization()
        {
            if (!DoSampleLocalization)
                return;
            DoSampleLocalization = false;

            // Sample localization of "Custom" color item (which calls color dialog)
            KnownColorStrings.Default.Custom = "Custom...";

            // Sample localization of color name
            KnownColorStrings.Default.Azure = "Azure color";

            // Sample localization of Enum property values
            var brushTypeChoices = PropertyGridUtils.GetChoices<BrushType>();

            brushTypeChoices.SetLabelForValue<BrushType>(
                BrushType.LinearGradient,
                "Linear Gradient");

            brushTypeChoices.SetLabelForValue<BrushType>(
                BrushType.RadialGradient,
                "Radial Gradient");

            // Sample of hiding Enum value in PropertyGrid
            var knownColorsChoices = PropertyGridUtils.GetChoices<PropertyGridKnownColors>();
            knownColorsChoices.RemoveValue<PropertyGridKnownColors>(PropertyGridKnownColors.Custom);
            knownColorsChoices.RemoveValue<PropertyGridKnownColors>(PropertyGridKnownColors.Black);

            // Sample localization of the property label
            var prm = PropertyGridUtils.GetNewItemParams(typeof(AbstractControl), "Name");
            if (prm is not null)
                prm.Label = "(name)";
        }

        private static void InitIgnorePropNames(ICollection<string> items)
        {
            items.Add("Width");
            items.Add("Height");
            items.Add("Left");
            items.Add("Top");
        }

        private bool ShowDesignCorners
        {
            get => showDesignCorners;
            set
            {
                showDesignCorners = value;
            }
        }

        /// <summary>
        /// Gets the PropertyGrid control.
        /// </summary>
        public PropertyGrid PropGrid => panel.PropGrid;

        /// <summary>
        /// Gets the FillPanel control.
        /// </summary>
        public AbstractControl ControlParent => panel.FillPanel;

        /// <summary>
        /// Gets the main panel that contains the controls preview and PropertyGrid.
        /// </summary>
        public SplittedPropertyGridPanel MainPanel => panel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlsPreviewPanel"/> class.
        /// </summary>
        public ControlsPreviewPanel()
        {
            InitSampleLocalization();

            DoInsideLayout(Fn);
            panel.PropGrid.SuggestedInitDefaults();

            void Fn()
            {
                SetBackground(SystemColors.Window);

                Title = "Alternet UI PropertyGrid Sample";
                Activated += MainWindow_Activated;
                Deactivated += MainWindow_Deactivated;
                SizeChanged += MainWindow_SizeChanged;

                resetMenu = propGridContextMenu.Add(CommonStrings.Default.ButtonReset);
                resetMenu.Click += ResetMenu_Click;

                propGridContextMenu.Opening += PropGridContextMenu_Opening;

                panel.BindApplicationLog();

                PropGrid.ApplyFlags |= PropertyGridApplyFlags.PropInfoSetValue
                    | PropertyGridApplyFlags.ReloadAllAfterSetValue;
                PropGrid.PropertyRightClick += PropGrid_PropertyRightClick;
                PropGrid.Features = PropertyGridFeature.QuestionCharInNullable;
                PropGrid.ProcessException += PropertyGrid_ProcessException;
                InitIgnorePropNames(PropGrid.IgnorePropNames);

                Children.Add(panel);

                ToolBox.SelectionChanged += ControlsListBox_SelectionChanged;
                panel.LogControl.Required();
                panel.LogControl.BindApplicationLog();

                panel.PropGrid.Required();
                panel.InfoTextBox.Required();
                panel.ActionsControl.Required();

                panel.FillPanel.MinChildMargin = 10;
                panel.FillPanel.Paint += (s, e) =>
                {
                    if (!ShowDesignCorners)
                        return;
                    var rect = panel.FillPanel.FirstVisibleChild?.Bounds;
                    if (rect is not null)
                    {
                        var inflated = rect.Value.Inflated();
                        BorderSettings.DrawDesignCorners(
                            e.Graphics,
                            inflated,
                            IsDarkBackground,
                            BorderSettings.DebugBorder);
                    }
                };

                PropGrid.PropertyCustomCreate += PropGrid_PropertyCustomCreate;

                // Ctrl+Down moves to next property in PropertyGrid
                PropGrid.AddActionTrigger(
                    PropertyGridKeyboardAction.ActionNextProperty,
                    Key.DownArrow,
                    Alternet.UI.ModifierKeys.Control);

                ComponentDesigner.InitDefault();
                ComponentDesigner.SafeDefault.ObjectPropertyChanged += Designer_PropertyChanged;
                ComponentDesigner.SafeDefault.MouseLeftButtonDown += Designer_MouseLeftButtonDown;

                Invoke(UpdatePropertyGrid);

                ControlParent.HasBorder = true;

                toolBoxFilterEdit.EmptyTextHint = "Filter controls...";
                toolBoxFilterEdit.VerticalAlignment = VerticalAlignment.Top;
                toolBoxFilterEdit.MarginBottom = 5;
                toolBoxFilterEdit.MarginTop = 5;

                panel.LeftPanel.Children.Prepend(toolBoxFilterEdit);


                panel.LeftPanel.Layout = LayoutStyle.Vertical;
            }

            panel.AfterDoubleClickAction += (s, e) =>
                    {
                        PropGrid.ReloadPropertyValues();
                    };

            App.AddIdleTask(() =>
            {
                ToolBox.FirstItem?.Expand();
                var itemIndex = ToolBox.ListBox.FindAndSelect("UI.StdButton", 0, true, true);
                if(itemIndex < 0)
                    ToolBox.SelectedItem = ToolBox.FirstItem?.FirstItem;
            });

            toolBoxFilterEdit.DelayedTextChanged += (s, e) =>
            {
                if (DisposingOrDisposed)
                    return;
                var filter = toolBoxFilterEdit.TextBox.Text;

                if(string.IsNullOrEmpty(filter))
                {
                    ToolBox.RootItem.DoInsideUpdate(() =>
                    {
                        ToolBox.RootItem.CollapseAll();
                        ToolBox.ApplyVisibility(true);
                    });
                    return;
                }

                bool Fn(TreeViewItem item)
                {
                    var result = item.Parent == item.Root || ToolBox.ItemContainsText(item, filter);
                    return result;
                }

                ToolBox.RootItem.DoInsideUpdate(() =>
                {
                    ToolBox.RootItem.ExpandAll();
                    ToolBox.ApplyVisibilityFilter(Fn);

                    ToolBox.ApplyVisibilityFilter((item) =>
                    {
                        if(!item.IsVisible)
                            return false;
                        return !item.HasItems || item.HasVisibleItems;
                    });
                });
            };
        }

        private readonly SearchTextPicker toolBoxFilterEdit = new()
        {
        };

        /// <summary>
        /// Gets the FilterEdit control used to filter the controls in the ToolBox.
        /// </summary>
        public SearchTextPicker FilterEdit => toolBoxFilterEdit;

        /// <summary>
        /// Gets the ToolBox control.
        /// </summary>
        public XTreeView ToolBox => panel.LeftListBox;

        /// <summary>
        /// Initializes the look of the panel with borders.
        /// </summary>
        public virtual void InitLookWithBorders()
        {
            MainPanel.LeftTreeView.HasBorder = true;
            MainPanel.LogControl.HasBorder = true;
            FilterEdit.SquareCorners();
            FilterEdit.MarginTop = 0;

            foreach (var splitter in MainPanel.Splitters)
            {
                splitter.ParentBackColor = true;
            }
        }

        private void PropGrid_PropertyCustomCreate(object? sender, CreatePropertyEventArgs e)
        {
        }

        private void MainWindow_SizeChanged(object? sender, EventArgs e)
        {
            App.LogIf($"Window SizeChanged {Bounds}", false);
        }

        private void MainWindow_Deactivated(object? sender, EventArgs e)
        {
            App.LogIf("Window Deactivated", false);
        }

        private void MainWindow_Activated(object? sender, EventArgs e)
        {
            App.LogIf("Window Activated", false);
        }

        private void PropGrid_PropertyRightClick(object? sender, EventArgs e)
        {
            var selectedProp = PropGrid.GetSelection();
            if (selectedProp == null)
                return;
            PropGrid.ShowPopupMenu(propGridContextMenu);
        }

        private void ResetMenu_Click(object? sender, EventArgs e)
        {
            var selectedProp = PropGrid.GetSelection();
            App.Log($"Reset: {selectedProp?.DefaultName}");
            PropGrid.ResetProp(selectedProp);
        }

        private void PropGridContextMenu_Opening(object? sender, CancelEventArgs e)
        {
            var mousePos = Mouse.GetPosition(PropGrid);
            var column = PropGrid.GetHitTestColumn(mousePos);
            if (column != 0)
            {
                e.Cancel = true;
                return;
            }

            var selectedProp = PropGrid.GetSelection();

            resetMenu?.SetEnabled(PropGrid.CanResetProp(selectedProp));
        }

        private static void Designer_MouseLeftButtonDown(object? sender, MouseEventArgs e)
        {
        }

        private void Designer_PropertyChanged(object? sender, ObjectPropertyChangedEventArgs e)
        {
            Post(() =>
            {
                if (DisposingOrDisposed)
                    return;
                if (PropGrid.FirstItemInstance == e.Instance)
                {
                    Invoke(() =>
                    {
                        PropGrid.SetProps(e.Instance, sort: true);
                        AfterSetProps();
                        Post(ControlParent.Refresh);
                    });
                }
            });
        }

        private void PropertyGrid_ProcessException(object? sender, ThrowExceptionEventArgs e)
        {
            App.LogFileIsEnabled = true;
            LogUtils.LogException(e.InnerException);
        }

        private void ControlsListBox_SelectionChanged(object? sender, EventArgs e)
        {
            Invoke(UpdatePropertyGrid);
        }

        internal void AfterSetProps()
        {

        }

        internal void UpdatePropertyGrid()
        {
            UpdatePropertyGrid(null);
        }

        internal void UpdatePropertyGrid(object? instance)
        {
            if (instance != null)
            {
                if (PropGrid.FirstItemInstance == instance)
                    return;
                PropGrid.SetProps(instance, sort: true);
                AfterSetProps();
                return;
            }

            void DoAction()
            {
                ControlParent.GetVisibleChildOrNull()?.Hide();

                if (ToolBox.SelectedItem is not ControlListBoxItem item)
                {
                    PropGrid.Clear();
                    return;
                }

                var type = item.InstanceType;

                if (item.Instance is AbstractControl control)
                {
                    var hasBorder = DesignCorners
                    && item.HasTicks
                    && !control.FlagsAndAttributes.HasFlag("NoDesignBorder");

                    ControlParent.DoInsideLayout(() =>
                    {

                        if (control.Name == null)
                        {
                            var s = control.GetType().ToString();
                            var splittedText = s.Split('.');
                            control.Name
                            = splittedText[splittedText.Length - 1] + LogUtils.GenNewId().ToString();
                        }

                        if (control.Parent == null)
                        {
                            if(!control.FlagsAndAttributes.HasFlag("NoTopAlignment"))
                                control.VerticalAlignment = VerticalAlignment.Top;
                            control.Parent = ControlParent;
                        }

                        control.Visible = true;
                        control.Refresh();
                    });

                    ShowDesignCorners = hasBorder;
                }
                else
                {
                    ShowDesignCorners = false;
                }

                ControlParent.Refresh();

                App.AddIdleTask(() =>
                {
                    PropGrid.SetProps(item.PropInstance, true);
                    PropGrid.Refresh();
                    AfterSetProps();
                });

                SetBackground(null);

                App.AddIdleTask(() =>
                {
                    panel.BeginUpdateActions();
                    try
                    {
                        panel.RemoveActions();
                        panel.AddAction("Toggle design corners", () =>
                        {
                            DesignCorners = !DesignCorners;
                            UpdatePropertyGrid();
                        });
                        panel.SetMethodsAndActions(
                            type,
                            GetSelectedControl<Control>(),
                            addMethods: true,
                            clear: false);
                    }
                    finally
                    {
                        panel.EndUpdateActions();
                    }
                });

                App.AddIdleTask(() =>
                {
                    ControlParent.Refresh();
                });
            }

            DoAction();

        }

        private void LogEvent(string name, bool logAlways = false)
        {
            IPropertyGridItem? item = PropGrid.EventProperty;

            if (item is null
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

        /// <inheritdoc/>
        protected override void OnSystemColorsChanged(EventArgs e)
        {
            base.OnSystemColorsChanged(e);
            UpdatePropertyGrid();
        }

        /// <inheritdoc/>
        protected override void DisposeManaged()
        {
            panel.LogControl.UnbindApplicationLog();

            ComponentDesigner.SafeDefault.ObjectPropertyChanged -= Designer_PropertyChanged;
            ComponentDesigner.SafeDefault.MouseLeftButtonDown -= Designer_MouseLeftButtonDown;

            base.DisposeManaged();
        }

        private void SetBackground(Color? color)
        {
        }
    }
}