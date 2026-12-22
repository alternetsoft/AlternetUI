using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alternet.UI;
using Alternet.Base.Collections;
using Alternet.Drawing;
using System.Diagnostics;
using System.IO;

namespace Alternet.UI
{
    public partial class ControlsPreviewPanel
    {
        /// <summary>
        /// Gets the list of control types that are available in the tool box.
        /// </summary>
        public static readonly List<Type> ToolBoxTypes = new();

        /// <summary>
        /// Adds a control type to the tool box without registering any action
        /// to be executed when the control is created.
        /// </summary>
        /// <typeparam name="T">The type of the control.</typeparam>
        public static void ToolBoxAdd<T>()
        {
            ToolBoxTypes.Add(typeof(T));
        }

        /// <summary>
        /// Adds a control type to the tool box and registers an action to be executed when the control is created.
        /// </summary>
        /// <typeparam name="T">The type of the control.</typeparam>
        /// <param name="action">The action to be executed when the control is created.</param>
        public static void ToolBoxAddComponent<T>(Action<T> action)
        {
            ToolBoxTypes.Add(typeof(T));
            ControlsPreviewPanel.AddCreateAction<T>(action);
        }

        /// <summary>
        /// Adds a control type to the tool box and registers an action to be executed when the control is created.
        /// </summary>
        /// <typeparam name="T">The type of the control.</typeparam>
        /// <param name="action">The action to be executed when the control is created.</param>
        public static void ToolBoxAdd<T>(Action<T>? action)
            where T : AbstractControl
        {
            ToolBoxTypes.Add(typeof(T));
            if (action != null)
                ControlsPreviewPanel.AddCreateAction<T>(action);
        }

        /// <summary>
        /// Creates a <see cref="ControlListBoxItem"/> for the specified dialog type and adds
        /// an optional action to be executed when the dialog is created.
        /// </summary>
        /// <typeparam name="T">The type of the dialog.</typeparam>
        /// <param name="action">The action to be executed when the dialog is created.</param>
        /// <returns>The created <see cref="ControlListBoxItem"/>.</returns>
        public static ControlsPreviewPanel.ControlListBoxItem CreateDialogItem<T>(Action<T>? action = null)
            where T : CommonDialog
        {
            if (action != null)
                ControlsPreviewPanel.AddCreateAction<T>(action);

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

        /// <summary>
        /// Adds an action for the specified control type to the global actions dictionary.
        /// This action is fired when control is created.
        /// </summary>
        /// <typeparam name="T">The type of the control.</typeparam>
        /// <param name="action">The action to add.</param>
        public static void AddCreateAction<T>(Action<T> action)
        {
            ControlsPreviewPanel.Actions.Add(typeof(T), (o) =>
            {
                if (o is T tObject)
                    action(tObject);
            });
        }

        /// <summary>
        /// Adds a collection of control types to the tool box, organizing
        /// them into categories based on their control types.
        /// </summary>
        /// <param name="types">The types of controls to add.</param>
        /// <param name="noTicks">The types of controls that should not have ticks. Optional.</param>
        public void Add(IEnumerable<Type> types, IEnumerable<Type>? noTicks = null)
        {
            var items = CreateItems(types, noTicks);
            items.Sort();
            Add(items);
        }

        /// <summary>
        /// Adds a collection of <see cref="ControlListBoxItem"/> instances to the tool box,
        /// organizing them into categories based on their control types.
        /// </summary>
        /// <param name="items">The <see cref="ControlListBoxItem"/> instances to add.</param>
        public void Add(IEnumerable<ControlListBoxItem> items)
        {
            ToolBox.DoInsideUpdate(() =>
            {
                BaseDictionary<string, TreeViewItem> categories = new();

                var otherCat = new ControlCategoryAttribute("Other");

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
                        ToolBox.Add(categoryItem);
                    }

                    categoryItem.Add(elem);
                }

                ToolBox.RootItem.Sort();
            });
        }

        /// <summary>
        /// Creates a list of <see cref="ControlListBoxItem"/> instances for the specified control types.
        /// </summary>
        /// <param name="types">The types of controls to create items for.</param>
        /// <param name="noTicks">The types of controls that should not have ticks.</param>
        /// <returns>A list of <see cref="ControlListBoxItem"/> instances.</returns>
        public List<ControlsPreviewPanel.ControlListBoxItem> CreateItems(
            IEnumerable<Type> types,
            IEnumerable<Type>? noTicks = null)
        {
            bool logAddedControls = false;

            List<ControlsPreviewPanel.ControlListBoxItem> items = new();

            ControlsPreviewPanel.ControlListBoxItem item;

            foreach (Type type in types)
            {
                item = new(type)
                {
                    HasTicks = noTicks?.Contains(type) ?? false,
                    HasMargins = true,
                };

                if (logAddedControls)
                    App.Log($"typeof({type.FullName}),");
                items.Add(item);
            }

            return items;
        }

        /// <summary>
        /// Gets the selected control of the specified type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T? GetSelectedControl<T>()
        {
            if (ToolBox.SelectedItem is not ControlListBoxItem item)
                return default;
            if (item.Instance is T control)
                return control;
            return default;
        }

        internal void AddMainWindow()
        {
            ToolBox.Add(new ControlListBoxItem(typeof(Window), this.ParentWindow));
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

        /// <summary>
        /// Represents a button that shows a dialog when clicked.
        /// </summary>
        public class ShowDialogButton : XButton
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="ShowDialogButton"/> class.
            /// </summary>
            public ShowDialogButton()
            {
                Text = "Show Dialog";
                Click += ShowDialogButton_Click;
            }

            private void ShowDialogButton_Click(object? sender, EventArgs e)
            {
                Dialog?.ShowAsync(ParentWindow, (result) =>
                {
                    ComponentDesigner.SafeDefault.RaisePropertyChanged(Dialog, null);

                    if (result)
                    {
                        App.Log($"Dialog result: OK");

                        if (Dialog is OpenFileDialog fileOpenDialog)
                        {
                            if (fileOpenDialog.FileName is null)
                                return;

                            App.Log($"Selected file: {fileOpenDialog.FileName}");

                            var ext = Path.GetExtension(fileOpenDialog.FileName);

                            if (ext == ".ttf")
                            {
                                var family = FontFamily.FromFile(fileOpenDialog.FileName);
                                var font = new Font(family, 12);
                                font.LogGlyphs();
                            }
                        }
                    }
                    else
                    {
                        App.Log($"Dialog result: Cancel");
                    }
                });
            }

            /// <summary>
            /// Gets or sets the dialog associated with this button.
            /// </summary>
            public CommonDialog? Dialog { get; set; }
        }

        internal class ShowContextMenuButton : XButton
        {
            public ShowContextMenuButton()
            {
                Text = "Show Context Menu";
                Click += Button_Click;
            }

            private void Button_Click(object? sender, EventArgs e)
            {
                Menu!.Show(this);
            }

            public ContextMenu? Menu { get; set; }
        }

        /// <summary>
        /// Represents a list box item that contains a control type and its instance.
        /// </summary>
        public class ControlListBoxItem
            : TreeViewItem, IEquatable<ControlListBoxItem>, IComparable<ControlListBoxItem>
        {
            private object? instance;
            private object? propInstance;
            private object? eventInstance;
            private readonly Type type;

            /// <summary>
            /// Initializes a new instance of the <see cref="ControlListBoxItem"/> class.
            /// </summary>
            /// <param name="type"></param>
            /// <param name="instance"></param>
            public ControlListBoxItem(Type type, object? instance = null)
            {
                this.type = type;
                this.instance = instance;
                Text = type.FullName ?? type.Name;

                if (Text.StartsWith("Alternet.UI."))
                    Text = Text.Remove(0, 9);
            }

            /// <summary>
            /// Gets the type of the control represented by this item.
            /// </summary>
            public Type InstanceType => type;

            /// <summary>
            /// Gets or sets a value indicating whether this item has ticks.
            /// </summary>
            public bool HasTicks { get; set; }

            /// <summary>
            /// Gets or sets a value indicating whether this item has margins.
            /// </summary>
            public bool HasMargins { get; set; }

            /// <summary>
            /// Gets or sets the event instance associated with this item.
            /// </summary>
            public object? EventInstance
            {
                get
                {
                    if (eventInstance == null)
                        return Instance;
                    return eventInstance;
                }

                set
                {
                    eventInstance = value;
                }
            }

            /// <summary>
            /// Gets or sets the property instance associated with this item.
            /// </summary>
            public object? PropInstance
            {
                get
                {
                    if (propInstance == null)
                        return Instance;
                    return propInstance;
                }

                set
                {
                    propInstance = value;
                }
            }

            /// <summary>
            /// Gets the instance of the control represented by this item.
            /// </summary>
            public object Instance
            {
                get
                {
                    instance ??= CreateInstance(type);

                    return instance!;
                }
            }

            /// <summary>
            /// Creates an instance of the specified type and applies any registered initialization actions.
            /// </summary>
            /// <param name="type">The type of the object to create.</param>
            /// <returns>The created instance.</returns>
            public static object CreateInstance(Type type)
            {
                var instance = Activator.CreateInstance(type);
                if (!Actions.TryGetValue(
                    type,
                    out Action<Object>? action))
                    return instance!;
                action?.Invoke(instance!);
                return instance!;
            }

            /// <inheritdoc/>
            public override bool Equals(object? obj)
            {
                if (obj is not ControlListBoxItem item)
                    return false;
                return EqualsInternal(item);
            }

            /// <inheritdoc/>
            public override int GetHashCode()
            {
                return type.GetHashCode();
            }

            /// <summary>
            /// Determines whether the specified <see cref="ControlListBoxItem"/>
            /// is equal to the current <see cref="ControlListBoxItem"/>.
            /// </summary>
            /// <param name="other">The other <see cref="ControlListBoxItem"/> to compare with.</param>
            /// <returns><c>true</c> if the specified <see cref="ControlListBoxItem"/>
            /// is equal to the current <see cref="ControlListBoxItem"/>; otherwise, <c>false</c>.</returns>
            public bool Equals(ControlListBoxItem? other) => EqualsInternal(other);

            /// <summary>
            /// Compares this instance with another <see cref="ControlListBoxItem"/>
            /// and returns an integer that indicates whether this instance precedes,
            /// follows, or occurs in the same position in the sort order as the other object.
            /// </summary>
            /// <param name="other">The other <see cref="ControlListBoxItem"/> to compare with.</param>
            /// <returns>A value that indicates the relative order of the objects being compared.</returns>
            public int CompareTo(ControlListBoxItem? other)
            {
                return string.Compare(type.FullName, other?.type.FullName);
            }

            private bool EqualsInternal(ControlListBoxItem? other)
            {
                if (other is null)
                    return false;
                return type == other.type;
            }
        }
    }
}