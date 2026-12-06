using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Abstract list control with <see cref="ListControlItem"/> support.
    /// </summary>
    public abstract partial class VirtualListControl : ListControl<ListControlItem>,
        ICustomListBox<ListControlItem>, IListControlItemContainer, IListControlItemDefaults,
        ICheckListBox<ListControlItem>
    {
        /// <summary>
        /// Gets or sets default minimal item height.
        /// </summary>
        public static Coord DefaultMinItemHeight = 24;

        /// <summary>
        /// Gets or sets default item margin.
        /// </summary>
        public static Thickness DefaultItemMargin = 2;

        /// <summary>
        /// Gets or sets default selected item text color for the unfocused container.
        /// </summary>
        public static ThemedColor DefaultUnfocusedSelectedItemTextColor
            = Color.LightDark(light: Color.Black, dark: Color.White);

        /// <summary>
        /// Gets or sets default selected item background color for the unfocused container.
        /// </summary>
        public static ThemedColor DefaultUnfocusedSelectedItemBackColor
            = Color.LightDark(light: (227, 227, 227), dark: (61, 61, 61));

        /// <summary>
        /// Gets or sets default selected item text color.
        /// </summary>
        public static ThemedColor DefaultSelectedItemTextColor
            = Color.LightDark(SystemColors.HighlightText);

        /// <summary>
        /// Gets or sets default selected item background color.
        /// </summary>
        public static ThemedColor DefaultSelectedItemBackColor
            = Color.LightDark(SystemColors.Highlight);

        /// <summary>
        /// Gets or sets default disabled item text color.
        /// </summary>
        public static ThemedColor DefaultDisabledItemTextColor
            = Color.LightDark(SystemColors.GrayText);

        /// <summary>
        /// Gets or sets default item text color.
        /// </summary>
        public static ThemedColor DefaultItemTextColor
            = Color.LightDark(SystemColors.WindowText);

        /// <summary>
        /// Gets or sets default border color for the current item.
        /// This is used when <see cref="DefaultCurrentItemBorder"/>
        /// is created.
        /// </summary>
        public static ThemedColor DefaultCurrentItemBorderColor
            = Color.LightDark(light: Color.Gray600, dark: Color.White);

        private static BorderSettings? defaultCurrentItemBorder;

        private ThemedColor? selectedItemTextColor;
        private ThemedColor? itemTextColor;
        private ThemedColor? selectedItemBackColor;
        private ThemedColor? disabledItemTextColor;
        private ThemedColor? unfocusedSelectedItemBackColor;
        private ThemedColor? unfocusedSelectedItemTextColor;

        private bool showAccentMarker;
        private Thickness itemMargin = DefaultItemMargin;
        private IListBoxItemPainter? painter;
        private Coord minItemHeight = DefaultMinItemHeight;
        private BorderSettings? currentItemBorder;
        private BorderSettings? selectionBorder;
        private WeakReferenceValue<ImageList> imageList = new();
        private BaseCollection<ListControlColumn>? columns;
        private WeakReferenceValue<IListBoxHeader> headerReference = new();

        private bool selectedIsBold;
        private bool textVisible = true;
        private bool currentItemBorderVisible = true;
        private bool selectionVisible = true;
        private bool checkBoxesVisible;
        private bool checkBoxThreeState;
        private bool selectionUnderImage = true;

        private HVAlignment itemAlignment = ListControlItem.DefaultItemAlignment;
        private SelectionBasedVisibility selectionBasedItemBorder = SelectionBasedVisibility.Multiple;

        static VirtualListControl()
        {
            if (App.IsTabletOrPhoneDevice)
            {
                DefaultMinItemHeight = 32;
            }
        }

        /// <summary>
        /// Occurs when the checked state of an item changes.
        /// </summary>
        [Category(KnownMemberCategory.Behavior)]
        public event EventHandler? CheckedChanged;

        /// <summary>
        /// Occurs when the selection state of a cell changes.
        /// </summary>
        public event EventHandler<CellSelectionEventArgs>? CellSelectionChanged;

        /// <summary>
        /// Gets or sets default border of the current item.
        /// </summary>
        public static BorderSettings DefaultCurrentItemBorder
        {
            get
            {
                if (defaultCurrentItemBorder is null)
                {
                    defaultCurrentItemBorder = new();
                    defaultCurrentItemBorder.Color = DefaultCurrentItemBorderColor;
                }

                return defaultCurrentItemBorder;
            }

            set
            {
                defaultCurrentItemBorder = value;
            }
        }

        AbstractControl? IListControlItemContainer.Control => this;

        /// <summary>
        /// Gets or sets the <see cref="ImageList"/> associated with the control.
        /// </summary>
        /// <value>An <see cref="ImageList"/> that contains the images to be used by the control.
        /// If no <see cref="ImageList"/> is set, this property returns null.</value>
        public virtual ImageList? ImageList
        {
            get
            {
                return imageList.Value;
            }

            set
            {
                if (ImageList == value)
                    return;
                imageList.Value = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets default size of the svg images.
        /// </summary>
        /// <remarks>
        /// Each item has <see cref="ListControlItem.SvgImageSize"/> property where
        /// this setting can be overridden. If <see cref="SvgImageSize"/> is not specified,
        /// default toolbar image size is used. Currently only rectangular svg images
        /// are supported.
        /// </remarks>
        [Browsable(false)]
        public virtual SizeI? SvgImageSize { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the checkbox should be
        /// toggled when an item is clicked on the checkbox area.
        /// </summary>
        public virtual bool CheckOnClick { get; set; } = true;

        /// <summary>
        /// Gets or sets the header control for the list box.
        /// </summary>
        [Browsable(false)]
        public virtual IListBoxHeader? HeaderControl
        {
            get
            {
                return headerReference.Value;
            }

            set
            {
                headerReference.Value = value;
            }
        }

        /// <summary>
        /// Gets or sets current item border. If it is <c>null</c> (default value),
        /// <see cref="DefaultCurrentItemBorder"/> is used.
        /// </summary>
        [Browsable(false)]
        public virtual BorderSettings? CurrentItemBorder
        {
            get
            {
                return currentItemBorder;
            }

            set
            {
                if (currentItemBorder == value)
                    return;
                currentItemBorder = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets a value indicating whether the control has columns defined.
        /// </summary>
        /// <value>
        /// <c>true</c> if the control has one or more columns; otherwise, <c>false</c>.
        /// </value>
        [Browsable(false)]
        public virtual bool HasColumns
        {
            get
            {
                return columns is not null && columns.Count > 0;
            }
        }

        IReadOnlyList<ListControlColumn> IListControlItemContainer.Columns => Columns;

        /// <summary>
        /// Gets or sets the width of the column separator. Default is <c>null</c>.
        /// If not specified, it is suggested to use the default width, which is specified in
        /// <see cref="ListControlColumn.DefaultColumnSeparatorWidth"/>.
        /// </summary>
        public virtual Coord? ColumnSeparatorWidth { get; set; }

        /// <summary>
        /// Gets or sets the collection of list control columns.
        /// </summary>
        /// <remarks>
        /// This collection defines the structure of the list control by managing multiple columns.
        /// Each column represents an individual segment of the control with specific layout properties.
        /// Currently this is under development and is not working yet.
        /// </remarks>
        public virtual BaseCollection<ListControlColumn> Columns
        {
            get
            {
                if (columns is null)
                {
                    Columns = new NotNullCollection<ListControlColumn>();
                }

                return columns!;
            }

            set
            {
                if (columns == value)
                    return;
                if (columns is not null)
                {
                    columns.ItemInserted -= OnColumnsItemInserted;
                    columns.ItemRemoved -= OnColumnsItemRemoved;
                    columns.CollectionChanged -= OnColumnsChanged;
                }

                columns = value;

                if (columns is not null)
                {
                    columns.ItemInserted += OnColumnsItemInserted;
                    columns.ItemRemoved += OnColumnsItemRemoved;
                    columns.CollectionChanged += OnColumnsChanged;
                }
            }
        }

        /// <summary>
        /// Gets or sets whether to show accent marker for the current item.
        /// </summary>
        public virtual bool ShowAccentMarker
        {
            get
            {
                return showAccentMarker;
            }

            set
            {
                if (showAccentMarker == value)
                    return;
                showAccentMarker = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets a collection that contains the zero-based indexes of
        /// all currently checked items in the control.
        /// </summary>
        /// <remarks>
        /// Indexes are returned in the descending order (maximal index
        /// is the first).
        /// </remarks>
        /// <value>
        /// An <see cref="IReadOnlyList{T}"/> containing the indexes of the
        /// currently checked items in the control.
        /// If no items are currently selected, an empty
        /// <see cref="IReadOnlyList{T}"/> is returned.
        /// </value>
        [Browsable(false)]
        public virtual IReadOnlyList<int> CheckedIndicesDescending
        {
            get
            {
#pragma warning disable
                int[] sortedCopy =
                    CheckedIndices.OrderByDescending(i => i).ToArray();
#pragma warning restore
                return sortedCopy;
            }
        }

        IListControlItemDefaults IListControlItemContainer.Defaults
        {
            get => this;
        }

        /// <summary>
        /// Gets or sets the zero-based index of the currently checked item
        /// in a control.
        /// </summary>
        /// <value>A zero-based index of the currently checked item. A value
        /// of <c>null</c> is returned if no item is checked.</value>
        [Browsable(false)]
        public virtual int? CheckedIndex
        {
            get
            {
                if (DisposingOrDisposed)
                    return default;

                var indexes = CheckedIndices;
                if (indexes.Count > 0)
                    return indexes[0];
                return null;
            }

            set
            {
                if (DisposingOrDisposed)
                    return;

                if (value != null && (value < 0 || value >= Count))
                    value = null;

                ClearChecked();
                if (value != null)
                    SetChecked(value.Value, true);
            }
        }

        /// <summary>
        /// Gets a collection that contains the zero-based indexes of all
        /// currently checked items in the control.
        /// </summary>
        /// <value>
        /// An <see cref="IReadOnlyList{T}"/> containing the indexes of the
        /// currently checked items in the control.
        /// If no items are currently checked, an empty
        /// <see cref="IReadOnlyList{T}"/> is returned.
        /// </value>
        [Browsable(false)]
        public virtual IReadOnlyList<int> CheckedIndices
        {
            get
            {
                var checkedCount = CheckedCount;
                if (checkedCount == 0)
                    return Array.Empty<int>();
                int[] result = new int[checkedCount];
                var index = 0;

                for (int i = 0; i < Count; i++)
                {
                    var item = GetItem(i);
                    if (item is null)
                        continue;
                    if (item.CheckState == CheckState.Checked)
                    {
                        result[index] = i;
                        index++;
                    }
                }

                return result;
            }

            set
            {
                var changed = ClearChecked(false);

                foreach (var index in value)
                {
                    if (SetItemCheckedCore(index, true))
                    {
                        changed = true;
                    }
                }

                if (changed)
                {
                    Invalidate();
                    RaiseCheckedChanged(EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether checkbox will
        /// allow three check states rather than two.
        /// </summary>
        /// <returns>
        /// <see langword="true"/> if the checkbox is able to display
        /// three check states; otherwise, <see langword="false" />. The default value
        /// is <see langword="false"/>.
        /// </returns>
        [DefaultValue(false)]
        public virtual bool CheckBoxThreeState
        {
            get => checkBoxThreeState;

            set
            {
                if (checkBoxThreeState == value)
                    return;
                checkBoxThreeState = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets number of checked items.
        /// </summary>
        [DefaultValue(false)]
        [Browsable(false)]
        public virtual int CheckedCount
        {
            get
            {
                var result = 0;
                for (int i = 0; i < Count; i++)
                {
                    var item = GetItem(i);
                    if (item is null)
                        continue;
                    if (item.CheckState == CheckState.Checked)
                        result++;
                }

                return result;
            }
        }

        /// <summary>
        /// Gets or sets whether user can set the checkboxes to
        /// the third state by clicking.
        /// </summary>
        /// <remarks>
        /// By default a user can't set a 3-state checkboxes to the third state. It can only
        /// be done from code. Using this flags allows the user to set the checkboxes to
        /// the third state by clicking.
        /// </remarks>
        [DefaultValue(false)]
        public virtual bool CheckBoxAllowAllStatesForUser { get; set; }

        /// <summary>
        /// Gets or sets whether to show checkboxes in the items.
        /// </summary>
        public virtual bool CheckBoxVisible
        {
            get
            {
                return checkBoxesVisible;
            }

            set
            {
                if (checkBoxesVisible == value)
                    return;
                checkBoxesVisible = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets selection border.
        /// </summary>
        [Browsable(false)]
        public virtual BorderSettings? SelectionBorder
        {
            get
            {
                return selectionBorder;
            }

            set
            {
                if (selectionBorder == value)
                    return;
                selectionBorder = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets whether selection background is visible.
        /// </summary>
        public virtual bool SelectionVisible
        {
            get
            {
                return selectionVisible;
            }

            set
            {
                if (selectionVisible == value)
                    return;
                selectionVisible = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets item border visibility behavior depending on selection mode.
        /// </summary>
        public SelectionBasedVisibility SelectionBasedItemBorder
        {
            get => selectionBasedItemBorder;

            set
            {
                if (selectionBasedItemBorder == value)
                    return;
                selectionBasedItemBorder = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets whether current item border is visible.
        /// </summary>
        [Browsable(false)]
        public virtual bool CurrentItemBorderVisible
        {
            get
            {
                return currentItemBorderVisible && GetSelectionBasedVisibility();

                bool GetSelectionBasedVisibility()
                {
                    switch (selectionBasedItemBorder)
                    {
                        case SelectionBasedVisibility.None:
                            return false;
                        case SelectionBasedVisibility.Always:
                            return true;
                        case SelectionBasedVisibility.Multiple:
                            return IsSelectionModeMultiple;
                        case SelectionBasedVisibility.Single:
                            return IsSelectionModeSingle;
                        default:
                            return true;
                    }
                }
            }

            set
            {
                if (currentItemBorderVisible == value)
                    return;
                currentItemBorderVisible = value;
                Invalidate();
            }
        }

        /// <inheritdoc/>
        public virtual bool SelectionUnderImage
        {
            get
            {
                return selectionUnderImage;
            }

            set
            {
                if (selectionUnderImage == value)
                    return;
                selectionUnderImage = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets whether item text is displayed.
        /// </summary>
        public virtual bool TextVisible
        {
            get
            {
                return textVisible;
            }

            set
            {
                if (textVisible == value)
                    return;
                textVisible = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets minimal height of the items. Default is <see cref="DefaultMinItemHeight"/>.
        /// </summary>
        public virtual Coord MinItemHeight
        {
            get
            {
                return minItemHeight;
            }

            set
            {
                if (minItemHeight == value)
                    return;
                minItemHeight = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets disabled item text color.
        /// </summary>
        [Browsable(false)]
        public virtual ThemedColor? DisabledItemTextColor
        {
            get
            {
                return disabledItemTextColor;
            }

            set
            {
                if (disabledItemTextColor == value)
                    return;
                disabledItemTextColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets item painter associated with the control.
        /// </summary>
        [Browsable(false)]
        public virtual IListBoxItemPainter? ItemPainter
        {
            get
            {
                return painter;
            }

            set
            {
                if (painter == value)
                    return;
                painter = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets whether <see cref="ListControl{T}.SelectedItem"/> has bold font.
        /// </summary>
        public virtual bool SelectedItemIsBold
        {
            get
            {
                return selectedIsBold;
            }

            set
            {
                if (selectedIsBold == value)
                    return;
                selectedIsBold = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets selected item text color.
        /// </summary>
        [Browsable(false)]
        public virtual ThemedColor? SelectedItemTextColor
        {
            get
            {
                return selectedItemTextColor;
            }

            set
            {
                if (selectedItemTextColor == value)
                    return;
                selectedItemTextColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets selected item back color.
        /// </summary>
        [Browsable(false)]
        public virtual ThemedColor? SelectedItemBackColor
        {
            get
            {
                return selectedItemBackColor;
            }

            set
            {
                if (selectedItemBackColor == value)
                    return;
                selectedItemBackColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets selected item text color for the unfocused control.
        /// </summary>
        [Browsable(false)]
        public virtual ThemedColor? UnfocusedSelectedItemTextColor
        {
            get
            {
                return unfocusedSelectedItemTextColor;
            }

            set
            {
                if (unfocusedSelectedItemTextColor == value)
                    return;
                unfocusedSelectedItemTextColor = value;
                if (!Focused)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets selected item back color for the unfocused control.
        /// </summary>
        [Browsable(false)]
        public virtual ThemedColor? UnfocusedSelectedItemBackColor
        {
            get
            {
                return unfocusedSelectedItemBackColor;
            }

            set
            {
                if (unfocusedSelectedItemBackColor == value)
                    return;
                unfocusedSelectedItemBackColor = value;
                if (!Focused)
                    Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets item text color.
        /// </summary>
        [Browsable(false)]
        public virtual ThemedColor? ItemTextColor
        {
            get
            {
                return itemTextColor;
            }

            set
            {
                if (itemTextColor == value)
                    return;
                itemTextColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets default alignment of the items.
        /// </summary>
        /// <remarks>
        /// In order to set individual item alignment, item must be <see cref="ListControlItem"/>
        /// descendant, it has <see cref="ListControlItem.Alignment"/> property.
        /// </remarks>
        [Browsable(false)]
        public virtual HVAlignment ItemAlignment
        {
            get
            {
                return itemAlignment;
            }

            set
            {
                if (itemAlignment == value)
                    return;
                itemAlignment = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets item margin.
        /// </summary>
        public virtual Thickness ItemMargin
        {
            get
            {
                return itemMargin;
            }

            set
            {
                if (itemMargin == value)
                    return;
                itemMargin = value;
                Invalidate();
            }
        }

        [Browsable(false)]
        internal new string Text
        {
            get => base.Text;
            set => base.Text = value;
        }

        internal new float PaddingTop
        {
            get => base.PaddingTop;
            set => base.PaddingTop = value;
        }

        internal new float PaddingBottom
        {
            get => base.PaddingBottom;
            set => base.PaddingBottom = value;
        }

        internal new float PaddingLeft
        {
            get => base.PaddingLeft;
            set => base.PaddingLeft = value;
        }

        internal new float PaddingRight
        {
            get => base.PaddingRight;
            set => base.PaddingRight = value;
        }

        /// <summary>
        /// Gets item font. It must not be <c>null</c>.
        /// </summary>
        /// <returns></returns>
        public virtual Font GetItemFont(int itemIndex, bool isSelected)
        {
            return ListControlItem.GetFont(GetItem(itemIndex), this, isSelected);
        }

        /// <summary>
        /// Returns the zero-based index of the item, if the mouse cursor is over an item
        /// in the control; otherwise, returns <c>null</c>.
        /// </summary>
        /// <returns>The zero-based index of the item, or <c>null</c> if the mouse cursor is not over any item.</returns>
        public int? HitTest()
        {
            var mousePos = Mouse.GetPosition(this);
            var itemIndex = HitTest(mousePos);
            return itemIndex;
        }

        /// <summary>
        /// Returns the zero-based index of the item at the specified coordinates.
        /// </summary>
        /// <param name="position">A <see cref="PointD"/> object containing
        /// the coordinates used to obtain the item
        /// index.</param>
        /// <returns>The zero-based index of the item found at the specified
        /// coordinates; returns <see langword="null"/>
        /// if no match is found.</returns>
        public abstract int? HitTest(PointD position);

        /// <summary>
        /// Gets only valid indexes from the list of indexes in
        /// the control.
        /// </summary>
        public virtual IReadOnlyList<int> GetValidIndexes(params int[] indexes)
        {
            var validIndexes = new List<int>();

            foreach (int index in indexes)
            {
                if (IsValidIndex(index))
                    validIndexes.Add(index);
            }

            return validIndexes;
        }

        /// <summary>
        /// Checks whether index is valid in the control.
        /// </summary>
        public virtual bool IsValidIndex(int index)
        {
            return index >= 0 && index < Count;
        }

        /// <summary>
        /// Unchecks all items in the control and optionally calls
        /// <see cref="RaiseCheckedChanged"/>.
        /// </summary>
        public virtual bool ClearChecked(bool raiseEvents)
        {
            if (Count == 0)
                return false;
            bool changed = false;
            for (int i = 0; i < Count; i++)
            {
                var item = GetItem(i);
                if (item is null)
                    continue;
                if (item.CheckState != CheckState.Unchecked)
                {
                    item.CheckState = CheckState.Unchecked;
                    changed = true;
                }
            }

            if (changed && raiseEvents)
            {
                Invalidate();
                RaiseCheckedChanged(EventArgs.Empty);
            }

            return changed;
        }

        /// <summary>
        /// Checks or clears the check state for the specified item.
        /// </summary>
        /// <param name="index">The zero-based index of the item in the control
        /// to set or clear the check state.</param>
        /// <param name="value"><c>true</c> to check the specified item;
        /// otherwise, false.</param>
        /// <remarks>
        /// This method doesn't repaint control and raises no events.
        /// </remarks>
        public virtual bool SetItemCheckedCore(int index, bool value)
        {
            if (value)
                return SetItemCheckStateCore(index, CheckState.Checked);
            else
                return SetItemCheckStateCore(index, CheckState.Unchecked);
        }

        /// <summary>
        /// Changes the check state for the specified item.
        /// </summary>
        /// <param name="index">The zero-based index of the item in the control
        /// to change the check state.</param>
        /// <param name="value">New value.</param>
        /// <remarks>
        /// This method doesn't repaint control and raises no events.
        /// </remarks>
        public virtual bool SetItemCheckStateCore(int index, CheckState value)
        {
            var item = GetItem(index);
            if (item is null)
                return false;
            if (item.CheckState == value)
                return false;
            item.CheckState = value;
            return true;
        }

        /// <summary>
        /// Draws background for the item with the specified index.
        /// If <see cref="ItemPainter"/> is assigned, uses
        /// <see cref="IListBoxItemPainter.PaintBackground"/>, otherwise calls
        /// <see cref="DefaultDrawItemBackground"/>.
        /// </summary>
        /// <param name="e">Draw parameters.</param>
        public virtual void DrawItemBackground(ListBoxItemPaintEventArgs e)
        {
            var result = painter?.PaintBackground(this, e) ?? false;
            if (!result)
                DefaultDrawItemBackground(e);
        }

        /// <summary>
        /// Draws default background for the item with the specified index.
        /// Used inside <see cref="DrawItemBackground"/>.
        /// </summary>
        /// <param name="e">Draw parameters.</param>
        public virtual void DefaultDrawItemBackground(ListBoxItemPaintEventArgs e)
        {
            var item = e.Item;
            if (item is null)
                ListControlItem.DefaultDrawBackground(this, e);
            else
                item.DrawBackground(this, e);
        }

        /// <summary>
        /// Checks or clears the check state for the specified item.
        /// </summary>
        /// <param name="index">The zero-based index of the item in the control
        /// to set or clear the check state.</param>
        /// <param name="value"><c>true</c> to check the specified item;
        /// otherwise, false.</param>
        /// <remarks>
        /// This method repaints control and raises events.
        /// Use <see cref="VirtualListControl.SetItemCheckedCore(int, bool)"/>
        /// method to change checked state without raising events and repainting the
        /// control.
        /// </remarks>
        public virtual bool SetItemChecked(int index, bool value)
        {
            var result = SetItemCheckedCore(index, value);
            if (result)
            {
                Invalidate();
                RaiseCheckedChanged(EventArgs.Empty);
            }

            return result;
        }

        /// <summary>
        /// Gets whether control has items.
        /// </summary>
        public virtual bool HasItems()
        {
            return Count > 0;
        }

        /// <summary>
        /// Removes checked items from the control.
        /// </summary>
        public virtual void RemoveCheckedItems()
        {
            RemoveItems(CheckedIndicesDescending);
        }

        /// <summary>
        /// Checks items with specified indexes.
        /// </summary>
        public virtual void CheckItems(params int[] indexes)
        {
            CheckedIndices = GetValidIndexes(indexes);
        }

        /// <summary>
        /// Changes the check state for the specified item.
        /// </summary>
        /// <param name="index">The zero-based index of the item in the control
        /// to change the check state.</param>
        /// <param name="value">New value.</param>
        /// <remarks>
        /// This method repaints control and raises events.
        /// Use <see cref="VirtualListControl.SetItemCheckStateCore"/>
        /// method to change checked state without raising events and repainting the
        /// control.
        /// </remarks>
        public virtual bool SetItemCheckState(int index, CheckState value)
        {
            var result = SetItemCheckStateCore(index, value);
            if (result)
            {
                Invalidate();
                RaiseCheckedChanged(EventArgs.Empty);
            }

            return result;
        }

        /// <summary>
        /// Draws item with the specified index.  If <see cref="ItemPainter"/> is assigned, uses
        /// <see cref="IListBoxItemPainter.Paint"/>, otherwise calls
        /// <see cref="DefaultDrawItemForeground"/>.
        /// </summary>
        /// <param name="e">Draw parameters.</param>
        public virtual void DrawItemForeground(ListBoxItemPaintEventArgs e)
        {
            e.ClientRectangle = e.ClientRectangle.WithMargin(ItemMargin);

            if (painter is null)
            {
                DefaultDrawItemForeground(e);
                return;
            }

            painter.Paint(this, e);
        }

        /// <summary>
        /// Raises the <see cref="CheckedChanged"/> event and calls
        /// <see cref="OnCheckedChanged(EventArgs)"/>.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> that contains the
        /// event data.</param>
        public void RaiseCheckedChanged(EventArgs e)
        {
            if (DisposingOrDisposed)
                return;
            OnCheckedChanged(e);
            CheckedChanged?.Invoke(this, e);
        }

        /// <summary>
        /// Gets whether item with the specified index is current.
        /// </summary>
        /// <param name="index">Item index.</param>
        /// <returns></returns>
        public bool IsCurrent(int index)
        {
            return index == SelectedIndex;
        }

        /// <summary>
        /// Gets whether item with the specified index is selected.
        /// </summary>
        /// <param name="index">Item index.</param>
        /// <returns></returns>
        public virtual bool IsSelected(int index)
        {
            if (IsSelectionModeSingle)
            {
                return index == SelectedIndex;
            }
            else
            {
                var item = GetItem(index);
                return item?.IsSelected(this) ?? false;
            }
        }

        /// <summary>
        /// Gets item as object.
        /// </summary>
        /// <param name="index">Index of the item.</param>
        /// <returns></returns>
        public object? GetItemAsObject(int index)
        {
            return GetItem(index);
        }

        /// <summary>
        /// Gets item alignment.
        /// </summary>
        /// <param name="itemIndex">Index of the item.</param>
        /// <returns></returns>
        public HVAlignment GetItemAlignment(int itemIndex)
        {
            return ListControlItem.GetAlignment(GetItem(itemIndex), this);
        }

        /// <summary>
        /// Gets item minimal height.
        /// </summary>
        /// <param name="itemIndex">Index of the item.</param>
        /// <returns></returns>
        public Coord GetItemMinHeight(int itemIndex)
        {
            return ListControlItem.GetMinHeight(GetItem(itemIndex), this);
        }

        /// <summary>
        /// Gets item image.
        /// </summary>
        /// <param name="itemIndex">Index of the item.</param>
        /// <param name="svgColor">Color of the svg image when item is selected.</param>
        /// <returns></returns>
        public EnumArrayStateImages GetItemImages(int itemIndex, Color? svgColor)
        {
            return ListControlItem.GetItemImages(GetItem(itemIndex), this, svgColor);
        }

        /// <summary>
        /// Gets whether user can set the checkbox of the item to
        /// the third state by clicking.
        /// </summary>
        public virtual bool GetItemCheckBoxAllowAllStatesForUser(ListControlItem item)
        {
            bool result = CheckBoxAllowAllStatesForUser;
            if (result && item.CheckBoxAllowAllStatesForUser is not null)
                result = item.CheckBoxAllowAllStatesForUser.Value;
            return result;
        }

        /// <summary>
        /// Gets whether checkbox is shown in the item.
        /// </summary>
        /// <param name="item">Item.</param>
        /// <returns></returns>
        public bool GetItemShowCheckBox(ListControlItem item)
        {
            return item.GetShowCheckBox(this);
        }

        /// <summary>
        /// Resets the borders for the current item and the selection to their default states.
        /// </summary>
        public virtual void ResetSelectionAndCurrentItemBorders()
        {
            CurrentItemBorder = null;
            SelectionBorder = null;
        }

        /// <summary>
        /// Configures the selection and current item borders to be rounded or not,
        /// with optional customization of the corner radius.
        /// </summary>
        /// <remarks>When <paramref name="isRound"/> is <see langword="true"/>, the method
        /// applies the specified corner radius and percentage mode to both the selection and
        /// current item borders. If <paramref name="isRound"/> is <see langword="false"/>,
        /// default borders are restored.</remarks>
        /// <param name="isRound"><see langword="true"/> to apply rounded borders to the
        /// selection and current item; otherwise, <see langword="false"/> to reset borders.</param>
        /// <param name="radiusIsPercent"><see langword="true"/> if the corner radius
        /// is specified as a percentage of the item's dimensions;
        /// otherwise, <see langword="false"/>. The default value is <see langword="true"/>.</param>
        /// <param name="cornerRadius">The corner radius to apply to the rounded borders.
        /// The default value is 15.</param>
        public virtual void SetSelectionAndCurrentItemRoundBorders(
            bool isRound = true,
            bool radiusIsPercent = true,
            Coord cornerRadius = 15)
        {
            if (isRound)
            {
                BorderSettings border = VirtualListControl.DefaultCurrentItemBorder.Clone();
                border.UniformRadiusIsPercent = radiusIsPercent;
                border.UniformCornerRadius = cornerRadius;

                CurrentItemBorder = border;
                SelectionBorder = border;
            }
            else
            {
                ResetSelectionAndCurrentItemBorders();
            }
        }

        /// <summary>
        /// Gets selected item text color. Default is <see cref="SelectedItemTextColor"/>
        /// (if it is not <c>null</c>) or <see cref="DefaultSelectedItemTextColor"/>.
        /// </summary>
        /// <returns></returns>
        public ThemedColor? GetSelectedItemTextColor(int itemIndex)
        {
            return ListControlItem.GetSelectedTextColor(GetItem(itemIndex), this);
        }

        /// <summary>
        /// Gets item text color. Default is <see cref="ItemTextColor"/> (if it is not <c>null</c>)
        /// or <see cref="DefaultItemTextColor"/>.
        /// </summary>
        /// <returns></returns>
        public ThemedColor? GetItemTextColor(int itemIndex)
        {
            return ListControlItem.GetItemTextColor(GetItem(itemIndex), this);
        }

        /// <summary>
        /// Gets selected item back color. Default is <see cref="SelectedItemBackColor"/>
        /// (if it is not <c>null</c>) or <see cref="DefaultSelectedItemBackColor"/>.
        /// </summary>
        /// <returns></returns>
        public ThemedColor? GetSelectedItemBackColor(int itemIndex)
        {
            return ListControlItem.GetSelectedItemBackColor(GetItem(itemIndex), this);
        }

        /// <summary>
        /// Sets colors used in the control to the specified theme.
        /// </summary>
        /// <param name="isDark">A boolean value indicating whether to use the dark theme.
        /// If null, the default theme is used.</param>
        public virtual void SetColorTheme(bool? isDark)
        {
            if (isDark == null)
                SetColorThemeToDefault();
            else if (isDark.Value)
                SetColorThemeToDark();
            else
                SetColorThemeToLight();
        }

        /// <summary>
        /// Sets colors used in the control to the dark theme.
        /// </summary>
        public virtual void SetColorThemeToDark()
        {
            DoInsideUpdate(() =>
            {
                ResetCachedImages();
                BackgroundColor = DefaultColors.ControlBackColor;
                ForegroundColor = DefaultColors.ControlForeColor;

                SelectedItemTextColor = null;
                SelectedItemBackColor = null;
                CurrentItemBorder ??= new();
                CurrentItemBorder.SetColor(DefaultCurrentItemBorderColor);
                ItemTextColor = new(new Color(204, 204, 204));
            });
        }

        /// <summary>
        /// Sets colors used in the control to the default theme.
        /// </summary>
        public virtual void SetColorThemeToDefault()
        {
            DoInsideUpdate(() =>
            {
                ResetCachedImages();
                BackgroundColor = DefaultColors.ControlBackColor;
                ForegroundColor = DefaultColors.ControlForeColor;

                SelectedItemTextColor = null;
                SelectedItemBackColor = null;
                CurrentItemBorder ??= new();
                CurrentItemBorder.SetColor(VirtualListBox.DefaultCurrentItemBorderColor);
                ItemTextColor = null;
            });
        }

        /// <summary>
        /// Sets colors used in the control to the light theme.
        /// </summary>
        public virtual void SetColorThemeToLight()
        {
            DoInsideUpdate(() =>
            {
                ResetCachedImages();
                BackgroundColor = DefaultColors.ControlBackColor;
                ForegroundColor = DefaultColors.ControlForeColor;

                SelectedItemTextColor = null;
                SelectedItemBackColor = null;
                CurrentItemBorder ??= new();
                CurrentItemBorder.SetColor(VirtualListBox.DefaultCurrentItemBorderColor);
                ItemTextColor = null;
            });
        }

        /// <summary>
        /// Gets disabled item text color.
        /// </summary>
        /// <returns></returns>
        public ThemedColor? GetDisabledItemTextColor(int itemIndex)
        {
            return ListControlItem.GetDisabledTextColor(GetItem(itemIndex), this);
        }

        /// <summary>
        /// Default method which draws items. Called from <see cref="DrawItemForeground"/>.
        /// </summary>
        public virtual void DefaultDrawItemForeground(ListBoxItemPaintEventArgs e)
        {
            var item = GetItem(e.ItemIndex);
            if (item is null)
                ListControlItem.DefaultDrawForeground(this, e);
            else
                item.DrawForeground(this, e);
        }

        /// <inheritdoc/>
        public void ClearChecked()
        {
            ClearChecked(true);
        }

        /// <inheritdoc/>
        public void SetChecked(int index, bool value)
        {
            SetItemChecked(index, value);
        }

        /// <summary>
        /// Allows to set items from the <see cref="IEnumerable{T}"/> with huge number of items which
        /// is "yield" constructed. This method can be called from the
        /// another thread which is different
        /// from UI thread.
        /// </summary>
        /// <typeparam name="TSource">The type of the item in the source enumerable.</typeparam>
        /// <param name="source">The <see cref="IEnumerable{T}"/> instance which
        /// is "yield" constructed in the another thread.</param>
        /// <param name="convertItem">The function which is called to convert
        /// <paramref name="source"/> items
        /// to the items which can be used in this control. If this function returns Null,
        /// source item is ignored. This function is called from the thread that
        /// provides <paramref name="source"/> so do not access UI elements from it.</param>
        /// <param name="continueFunc">The function which is called to check whether to continue
        /// the conversion. You can return False to stop the conversion. This function
        /// is called from the
        /// main thread so it can access UI elements.</param>
        /// <param name="bufferSize">Size of the items buffer. Optional. Default is 10.</param>
        /// <param name="sleepAfterBufferMsec">The value in milliseconds to wait after buffer is
        /// converted and all buffered items were added to the control.
        /// Optional. Default is 150.</param>
        public virtual void AddItemsThreadSafe<TSource>(
           IEnumerable<TSource> source,
           Func<TSource, ListControlItem?> convertItem,
           Func<bool> continueFunc,
           int bufferSize = 10,
           int sleepAfterBufferMsec = 150)
        {
            bool AddToDestination(IEnumerable<ListControlItem> items)
            {
                var result = true;
                var ttt = items.ToArray();
                Invoke(() =>
                {
                    if (DisposingOrDisposed || !continueFunc())
                        result = false;
                    DoInsideUpdate(() =>
                    {
                        Items.AddRange(ttt);
                    });
                });
                Thread.Sleep(sleepAfterBufferMsec);
                return result;
            }

            EnumerableUtils.ConvertItems<TSource, ListControlItem>(
                        convertItem,
                        AddToDestination,
                        source,
                        bufferSize);
        }

        /// <summary>
        /// Sets items from the specified collection to the control's items as fast as possible.
        /// </summary>
        /// <typeparam name="TItemFrom">Type of the item in the other collection
        /// that will be assigned to the control's items.</typeparam>
        /// <param name="from">The collection to be assigned to item of the control.</param>
        /// <param name="fnAssign">Assign item action. Must assign item data.</param>
        /// <param name="fnCreateItem">Create item action.</param>
        public virtual void SetItemsFast<TItemFrom>(
            IEnumerable<TItemFrom> from,
            Action<ListControlItem, TItemFrom> fnAssign,
            Func<ListControlItem> fnCreateItem)
        {
            var count = from.Count();

            BeginUpdate();
            try
            {
                Items.SetCount(count, fnCreateItem);
                var i = 0;
                foreach (var itemFrom in from)
                {
                    var itemTo = GetItem(i);
                    if (itemTo is not null)
                        fnAssign(itemTo, itemFrom);
                    i++;
                }
            }
            finally
            {
                EndUpdate();
            }

            SelectedIndex = -1;
        }

        int IListControlItemContainer.GetItemCount()
        {
            return Count;
        }

        /// <summary>
        /// Retrieves information about the checkbox associated with a specific item in the control.
        /// </summary>
        /// <param name="itemIndex">The zero-based index of the item in the control.</param>
        /// <param name="rect">The bounding rectangle of the item.</param>
        /// <returns>
        /// An <see cref="ListControlItem.ItemCheckBoxInfo"/> object containing
        /// details about the checkbox,
        /// or <c>null</c> if the item does not have a checkbox.
        /// </returns>
        public ListControlItem.ItemCheckBoxInfo? GetCheckBoxInfo(int itemIndex, RectD rect)
        {
            var item = GetItem(itemIndex);
            if (item is null)
                return null;
            rect.ApplyMargin(item.ForegroundMargin);
            return item.GetCheckBoxInfo(this, rect);
        }

        /// <summary>
        /// Called when when the checkbox state of the item has changed.
        /// </summary>
        /// <param name="e">An <see cref="EventArgs"/> that contains the
        /// event data.</param>
        /// <remarks>See <see cref="CheckedChanged"/> for details.</remarks>
        protected virtual void OnCheckedChanged(EventArgs e)
        {
        }

        /// <summary>
        /// Handles the event when a new column is inserted into the columns collection.
        /// </summary>
        /// <remarks>This method is called whenever a column is added to the columns collection.
        /// Override this method in a derived class to perform custom actions when
        /// a column is inserted.</remarks>
        /// <param name="sender">The source of the event, typically
        /// the collection where the column was inserted.</param>
        /// <param name="index">The zero-based index at which the column was inserted.</param>
        /// <param name="item">The <see cref="ListControlColumn"/> that was inserted.</param>
        protected virtual void OnColumnsItemInserted(object? sender, int index, ListControlColumn item)
        {
            if (item.ColumnKey is null && HeaderControl is not null)
            {
                var id = HeaderControl.AddColumn(item.Title, item.SuggestedWidth);
                item.ColumnKey = id;
                item.PropertyChanged += OnColumnsItemPropertyChanged;
            }
        }

        /// <summary>
        /// Handles the <see cref="BaseObjectWithNotify.PropertyChanged"/> event for items
        /// within the columns collection.
        /// </summary>
        /// <param name="sender">The source of the event, typically the column
        /// whose property has changed.</param>
        /// <param name="e">An object that contains the event data, including the name
        /// of the property that changed.</param>
        protected virtual void OnColumnsItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (HeaderControl is null)
                return;

            if (sender is not ListControlColumn item)
                return;

            var button = HeaderControl.GetColumnControl(item.ColumnKey);

            if (button is null)
                return;

            if (e.PropertyName == nameof(ListControlColumn.Title))
            {
                button.Text = item.Title ?? string.Empty;
            }
            else
                if (e.PropertyName == nameof(ListControlColumn.SuggestedWidth))
                {
                    button.Width = item.SuggestedWidth;
                }
        }

        /// <summary>
        /// Allows derived classes to modify the checkbox information for a specific item.
        /// </summary>
        /// <param name="item">The list control item for which to modify the checkbox information.</param>
        /// <param name="checkBoxInfo">The checkbox information to be modified.</param>
        protected virtual void CoerceCheckBoxInfo(ListControlItem item, ListControlItem.ItemCheckBoxInfo checkBoxInfo)
        {
        }

        void IListControlItemContainer.CoerceCheckBoxInfo(ListControlItem item, ListControlItem.ItemCheckBoxInfo checkBoxInfo)
        {
            CoerceCheckBoxInfo(item, checkBoxInfo);
        }

        /// <summary>
        /// Handles the event when a column is removed from the columns collection.
        /// </summary>
        /// <param name="sender">The source of the event, typically the collection
        /// from which the column was removed.</param>
        /// <param name="index">The zero-based index at which the column was removed.</param>
        /// <param name="item">The <see cref="ListControlColumn"/> instance that
        /// was removed from the collection.</param>
        protected virtual void OnColumnsItemRemoved(object? sender, int index, ListControlColumn item)
        {
            item.PropertyChanged -= OnColumnsItemPropertyChanged;

            if (HeaderControl is not null)
            {
                HeaderControl.DeleteColumn(item.ColumnKey);
                item.ColumnKey = null;
            }
        }

        /// <summary>
        /// Handles changes to the columns collection.
        /// </summary>
        /// <param name="sender">The source of the change event.</param>
        /// <param name="e">Details about the collection change, including added
        /// or removed items.</param>
        /// <remarks>
        /// This method is triggered when the column collection is modified.
        /// Override it to implement custom behavior for handling column updates.
        /// </remarks>
        protected virtual void OnColumnsChanged(object? sender, ListChangedEventArgs e)
        {
            Invalidate();
        }

        /// <inheritdoc/>
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            RunSelectedItemClickAction();
        }

        /// <inheritdoc/>
        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            RunSelectedItemDoubleClickAction();
        }

        /// <summary>
        /// Determines whether the specified item and cell context correspond to a selected cell.
        /// </summary>
        /// <param name="item">The item to check.</param>
        /// <param name="prm">The cell context to check.</param>
        /// <returns><c>true</c> if the specified item and cell context correspond to a selected cell;
        /// otherwise, <c>false</c>.</returns>
        public virtual bool IsSelectedCell(ListControlItem item, ListControlItem.ItemCellContext prm)
        {
            return item.IsCellSelectedInContainer(this);
        }

        void IListControlItemContainer.CellSelectionChanged(ListControlItem item, bool selected)
        {
            OnCellSelectionChanged(item, selected);
        }

        /// <summary>
        /// Called when the selection state of a cell changes.
        /// </summary>
        /// <param name="item">The cell which selection state has changed.</param>
        /// <param name="selected">The new selection state of the cell.</param>
        protected virtual void OnCellSelectionChanged(ListControlItem item, bool selected)
        {
            if (CellSelectionChanged is not null)
                CellSelectionChanged.Invoke(this, new CellSelectionEventArgs(item, selected));
        }
    }
}