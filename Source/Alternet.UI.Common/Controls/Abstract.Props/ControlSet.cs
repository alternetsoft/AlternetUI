using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a collection of controls of a specified type, providing batch operations and layout utilities for
    /// managing and configuring multiple controls as a group.
    /// </summary>
    /// <remarks>The ControlSet{T} class enables collective manipulation of multiple controls, such as setting
    /// properties, handling layout, and responding to events. It is designed to simplify bulk operations and ensure
    /// consistency across related controls. Many methods return the current instance to support fluent call chaining.
    /// Some operations require the contained controls to implement specific interfaces, such as IControlAndLabel, for
    /// certain features to be available.</remarks>
    /// <typeparam name="T">The type of controls contained in the set.
    /// Must derive from <see cref="AbstractControl"/>.</typeparam>
    public partial class ControlSet<T> : BaseObject, IEnumerable<T>, IEnumerable
        where T : AbstractControl
    {
        private readonly IReadOnlyList<T> items;

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlSet"/> class.
        /// </summary>
        /// <param name="controls">Controls.</param>
        public ControlSet(params T[] controls)
        {
            items = controls;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlSet"/> class.
        /// </summary>
        /// <param name="controls">Controls.</param>
        public ControlSet(IReadOnlyList<T> controls)
        {
            items = controls;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlSet"/> class.
        /// </summary>
        /// <param name="controls">Controls.</param>
        public ControlSet(IEnumerable<T> controls)
        {
            items = controls.ToArray();
        }

        /// <summary>
        /// Gets whether <see cref="Items"/> collection is empty.
        /// </summary>
        public bool IsEmpty
        {
            get
            {
                return items.Count == 0;
            }
        }

        /// <summary>
        /// Gets first item in the <see cref="Items"/> collection or Null.
        /// </summary>
        public T? First
        {
            get
            {
                if (items.Count == 0)
                    return null;
                return items[0];
            }
        }

        /// <summary>
        /// Gets all controls which will be affected by the group operations.
        /// </summary>
        public IReadOnlyList<T> Items => items;

        /// <summary>
        /// Gets the number of controls in the set.
        /// </summary>
        public int Count => items.Count;

        /// <summary>
        /// Gets the maximum width among all controls in the set.
        /// </summary>
        public virtual Coord MaxWidth
        {
            get
            {
                Coord result = 0;
                foreach (var item in items)
                    result = Math.Max(result, item.Width);
                return result;
            }
        }

        /// <summary>
        /// Gets the maximum preferred width among all controls in the set.
        /// </summary>
        public virtual Coord MaxPreferredWidth
        {
            get
            {
                Coord result = 0;
                foreach (var item in items)
                    result = Math.Max(result, item.GetPreferredSize().Width);
                return result;
            }
        }

        /// <summary>
        /// Gets the maximum preferred height among all controls in the set.
        /// </summary>
        public virtual Coord MaxPreferredHeight
        {
            get
            {
                Coord result = 0;
                foreach (var item in items)
                    result = Math.Max(result, item.GetPreferredSize().Height);
                return result;
            }
        }

        /// <summary>
        /// Gets the maximum preferred size among all controls in the set.
        /// <see cref="AbstractControl.GetPreferredSize()"/> is called for each control
        /// to determine its preferred size, and the maximum width
        /// and height are returned as a <see cref="Size"/> object.
        /// </summary>
        public virtual SizeD MaxPreferredSize
        {
            get
            {
                SizeD result = SizeD.Empty;
                foreach (var item in items)
                    result = SizeD.Max(result, item.GetPreferredSize());
                return result;
            }
        }

        /// <summary>
        /// Gets the maximum inner label width among all controls in the set.
        /// Control must implement <see cref="IControlAndLabel"/> interface in order
        /// to allow this method to work.
        /// </summary>
        public virtual Coord LabelMaxWidth
        {
            get
            {
                Coord result = 0;
                foreach (var item in items)
                {
                    if (item is IControlAndLabel control)
                    {
                        var preferredWidth = control.Label.GetPreferredSize().Width;
                        result = Math.Max(result, preferredWidth);
                    }
                }

                return result;
            }
        }

        /// <summary>
        /// Gets the maximum inner control width among all controls in the set.
        /// </summary>
        /// <remarks>
        /// Control must implement <see cref="IControlAndLabel"/> interface in order
        /// to allow this method to work.
        /// This function works with <see cref="IControlAndLabel.MainControl"/>.
        /// </remarks>
        public virtual Coord InnerMaxWidth
        {
            get
            {
                Coord result = 0;
                foreach (var item in items)
                {
                    if (item is IControlAndLabel control)
                        result = Math.Max(result, control.MainControl.Width);
                }

                return result;
            }
        }

        /// <summary>
        /// Gets the maximum height among all controls in the set.
        /// </summary>
        public virtual Coord MaxHeight
        {
            get
            {
                Coord result = 0;
                foreach (var item in items)
                    result = Math.Max(result, item.Height);
                return result;
            }
        }

        /// <summary>
        /// Gets the largest size among all items in the collection.
        /// </summary>
        /// <remarks>If the collection contains no items, the default value of <see cref="SizeD"/> is
        /// returned. This property is useful for determining layout constraints or rendering bounds based on the
        /// maximum item size.</remarks>
        public virtual SizeD MaxSize
        {
            get
            {
                SizeD result = SizeD.Empty;
                foreach (var item in items)
                    result = SizeD.Max(result, item.Size);
                return result;
            }
        }

        /// <summary>
        /// Gets or sets the element at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the element
        /// to get or set.</param>
        /// <returns>The element at the specified index.</returns>
        public T this[int index] => items[index];

        /// <summary>
        /// Sets vertical alignment for all the controls in the set.
        /// </summary>
        /// <param name="value">A vertical alignment setting.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> VerticalAlignment(VerticalAlignment value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.VerticalAlignment = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.HasBorder"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">A boolean value indicating whether the controls should have a border.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> HasBorder(bool value)
        {
            foreach (var item in items)
                item.HasBorder = value;
            return this;
        }

        /// <summary>
        /// Sets font for all the controls in the set.
        /// </summary>
        /// <param name="value">New font.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Font(Font? value)
        {
            value ??= Control.DefaultFont;

            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.Font = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.IsBold"/> for all the controls in the set.
        /// </summary>
        /// <param name="value">New value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> IsBold(bool value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.IsBold = value;
            });
        }

        /// <summary>
        /// Sets background color for all the controls in the set.
        /// </summary>
        /// <param name="value">New font.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> BackgroundColor(ThemedColor? value)
        {
            foreach (var item in items)
                item.BackgroundColor = value;
            return this;
        }

        /// <summary>
        /// Sets background color for all the controls in the set.
        /// </summary>
        /// <param name="value">New font.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> ForegroundColor(ThemedColor? value)
        {
            foreach (var item in items)
                item.ForegroundColor = value;
            return this;
        }

        /// <summary>
        /// Calls <see cref="AbstractControl.SuspendLayout()"/> for all parents
        /// of the controls in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> SuspendLayout()
        {
            foreach (var item in items)
            {
                item.Parent?.SuspendLayout();
            }

            return this;
        }

        /// <summary>
        /// Calls <see cref="AbstractControl.SuspendLayout()"/> for all parents
        /// of the controls in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> ResumeLayout()
        {
            foreach (var item in items)
            {
                item.Parent?.ResumeLayout();
            }

            return this;
        }

        /// <summary>
        /// Gets all controls in the set which are of the specified type <typeparamref name="T"/>.
        /// </summary>
        public virtual IEnumerable<TItem> ItemsOfType<TItem>()
        {
            foreach (var item in items)
            {
                if (item is TItem itemOfType)
                    yield return itemOfType;
            }
        }

        /// <summary>
        /// Executes <paramref name="action"/> between calls to <see cref="SuspendLayout"/>
        /// and <see cref="ResumeLayout"/>.
        /// </summary>
        /// <param name="action">Action that will be executed.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> DoInsideLayout(Action action)
        {
            SuspendLayout();
            try
            {
                action();
                return this;
            }
            finally
            {
                ResumeLayout();
            }
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.Visible"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">New property value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Visible(bool value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.Visible = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.Enabled"/> property for the specified control in the set.
        /// </summary>
        /// <param name="value">New 'Enabled' property value.</param>
        /// <param name="index">Index of the control.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Enabled(int index, bool value)
        {
            items[index].Enabled = value;
            return this;
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.Enabled"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">New 'Enabled' property value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Enabled(bool value)
        {
            foreach (var item in items)
                item.Enabled = value;
            return this;
        }

        /// <summary>
        /// Executes specified action for all the controls in the set.
        /// </summary>
        /// <typeparam name="TItem">Type of the action parameter.</typeparam>
        /// <param name="action">Action to execute.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Action<TItem>(Action<TItem> action)
        {
            foreach (var item in items)
            {
                if(item is TItem t)
                    action(t);
            }

            return this;
        }

        /// <summary>
        /// Executes specified action for all the controls in the set.
        /// </summary>
        /// <param name="action">Action to execute.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Action(Action<T> action)
        {
            foreach (var item in items)
            {
                if (item is T t)
                    action(t);
            }

            return this;
        }

        /// <summary>
        /// Sets suggested width for all the controls to the max value in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> SuggestedWidthToMax()
        {
            var v = MaxWidth;
            return SuggestedWidth(v);
        }

        /// <summary>
        /// Sets minimum width for all the controls to the maximum preferred size in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> MinWidthToMaxPreferred()
        {
            return MinWidth(MaxPreferredWidth);
        }

        /// <summary>
        /// Sets suggested width for all the controls to the max value in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> WidthToMax()
        {
            var v = MaxWidth;
            return Width(v);
        }

        /// <summary>
        /// Sets suggested height for all the controls to the max value in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> SuggestedHeightToMax()
        {
            return SuggestedHeight(MaxHeight);
        }

        /// <summary>
        /// Sets the suggested width for all the controls in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> SuggestedWidth(Coord width)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                {
                    item.SuggestedWidth = width;
                }
            });
        }

        /// <summary>
        /// Sets the width for all the controls in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Width(Coord width)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                {
                    item.Width = width;
                }
            });
        }

        /// <summary>
        /// Sets the suggested height for all the controls in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> SuggestedHeight(Coord height)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.SuggestedHeight = height;
            });
        }

        /// <summary>
        /// Sets the suggested size for each item in the control set to the specified value.
        /// </summary>
        /// <remarks>This method updates the suggested size of all items in the control set, which may
        /// affect the layout and rendering of the controls.</remarks>
        /// <param name="size">The size to suggest for each item in the control set.</param>
        /// <returns>A ControlSet instance representing the updated state after applying the suggested sizes.</returns>
        public virtual ControlSet<T> SuggestedSize(SizeD size)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.SuggestedSize = size;
            });
        }

        /// <summary>
        /// Sets horizontal alignment for all the controls in the set.
        /// </summary>
        /// <param name="value">A horizontal alignment setting.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> HorizontalAlignment(HorizontalAlignment value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.HorizontalAlignment = value;
            });
        }

        /// <summary>
        /// Sets alignment for all the controls in the set.
        /// </summary>
        /// <param name="value">An alignment setting.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Alignment(HVAlignment value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.Alignment = value;
            });
        }

        /// <summary>
        /// Binds the SizeChanged events of all items in the ControlSet
        /// to automatically update the suggested width based on the current
        /// maximum width value.
        /// </summary>
        /// <remarks>This method ensures that the suggested width is updated whenever the control's size
        /// changes. If the MaxWidth property is less than or equal to zero, the suggested width is set to NaN,
        /// effectively removing any width constraint.</remarks>
        /// <returns>The current instance of the ControlSet, enabling method chaining.</returns>
        public virtual ControlSet<T> MaxWidthOnSizeChanged()
        {
            SizeChanged((s, e) =>
            {
                var maxWidth = MaxWidth;
                SuggestedWidth(maxWidth > 0 ? maxWidth : float.NaN);
            });

            return this;
        }

        /// <summary>
        /// Binds the SizeChanged events of all items in the ControlSet
        /// to automatically update the suggested height based on the current
        /// maximum height value.
        /// </summary>
        /// <returns>The current instance of the ControlSet, enabling method chaining.</returns>
        public virtual ControlSet<T> MaxHeightOnSizeChanged()
        {
            SizeChanged((s, e) =>
            {
                var maxHeight = MaxHeight;
                SuggestedHeight(maxHeight > 0 ? maxHeight : float.NaN);
            });

            return this;
        }

        /// <summary>
        /// Registers a handler for the control's size change event to update the suggested size according to the
        /// maximum size constraints.
        /// </summary>
        /// <remarks>This method ensures that the control's suggested size is adjusted whenever its size
        /// changes, respecting the maximum width and height specified by the <see cref="MaxSize"/> property. If either
        /// dimension of <see cref="MaxSize"/> is less than or equal to zero,
        /// that dimension is considered unbounded and
        /// will not restrict the suggested size.</remarks>
        /// <returns>The current instance of the <see cref="ControlSet{T}"/> to allow for method chaining.</returns>
        public virtual ControlSet<T> MaxSizeOnChanged()
        {
            SizeChanged((s, e) =>
            {
                var maxSize = MaxSize;
                SizeD size = new (
                    maxSize.Width > 0 ? maxSize.Width : float.NaN,
                    maxSize.Height > 0 ? maxSize.Height : float.NaN);
                SuggestedSize(size);
            });

            return this;
        }

        /// <summary>
        /// Registers an event handler to be invoked when the size of any item in the control set changes.
        /// </summary>
        /// <remarks>This method attaches the specified event handler to the SizeChanged event of every
        /// control contained in the set. Use this to respond to dynamic
        /// layout changes or to update related UI elements
        /// when the size of any contained control changes.</remarks>
        /// <param name="value">The event handler to associate
        /// with the SizeChanged event of each item in the control set.
        /// Cannot be null.</param>
        /// <returns>The current instance of the ControlSet, enabling method chaining.</returns>
        public virtual ControlSet<T> SizeChanged(EventHandler value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.SizeChanged += value;
            });
        }

        /// <summary>
        /// Sets group name for all the controls in the set.
        /// </summary>
        /// <param name="value">The group name to set for all controls.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> GroupName(string? value)
        {
            foreach (var item in items)
                item.GroupName = value;
            return this;
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.Margin"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">An outer margin of a control.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Margin(Thickness value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.Margin = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.Padding"/> property for all the controls in the set.
        /// </summary>
        /// <param name="left">The left padding of the control.</param>
        /// <param name="top">The top padding of the control.</param>
        /// <param name="right">The right padding of the control.</param>
        /// <param name="bottom">The bottom padding of the control.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public ControlSet<T> Padding(float left, float top, float right, float bottom)
        {
            return Padding(new Thickness(left, top, right, bottom));
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.Padding"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">A padding of a control.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Padding(Thickness value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.Padding = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.Size"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">size of a control.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Size(SizeD value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.Size = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.MinimumSize"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">Minimum size of a control.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> MinSize(SizeD value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.MinimumSize = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.MinWidth"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">Minimum width of a control.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> MinWidth(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.MinWidth = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.MinHeight"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">Minimum height of a control.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> MinHeight(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.MinHeight = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.Margin"/> property for all the controls in the set.
        /// </summary>
        /// <param name="left">The margin for the left side.</param>
        /// <param name="top">The margin for the top side.</param>
        /// <param name="right">The margin for the right side.</param>
        /// <param name="bottom">The margin for the bottom side.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Margin(Coord left, Coord top, Coord right, Coord bottom)
        {
            return DoInsideLayout(() =>
            {
                Thickness value = new(left, top, right, bottom);
                foreach (var item in items)
                    item.Margin = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.MarginTop"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">The margin value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> MarginTop(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.MarginTop = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.MarginBottom"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">The margin value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> MarginBottom(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.MarginBottom = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.MarginLeft"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">The margin value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> MarginLeft(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.MarginLeft = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.MarginRight"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">The margin value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> MarginRight(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.MarginRight = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.SuggestedWidth"/> property for
        /// the inner labels of all controls in the set.
        /// Control must implement <see cref="IControlAndLabel"/> interface in order
        /// to allow this method to work.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> LabelSuggestedWidth(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in Items)
                {
                    if (item is IControlAndLabel control)
                        control.Label.SuggestedWidth = value;
                }
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.PaddingTop"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">The margin value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> PaddingTop(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.PaddingTop = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.PaddingBottom"/> property for all the
        /// controls in the set.
        /// </summary>
        /// <param name="value">The margin value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> PaddingBottom(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.PaddingBottom = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.PaddingLeft"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">The margin value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> PaddingLeft(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.PaddingLeft = value;
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.PaddingRight"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">The margin value.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> PaddingRight(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in items)
                    item.PaddingRight = value;
            });
        }

        /// <summary>
        /// Sets suggested width for inner children of the controls in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> InnerSuggestedWidthToMax()
        {
            var v = InnerMaxWidth;
            return InnerSuggestedWidth(v);
        }

        /// <summary>
        /// Sets suggested width for all the controls in the set.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> LabelSuggestedWidthToMax()
        {
            var v = LabelMaxWidth;
            return LabelSuggestedWidth(v);
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.SuggestedWidth"/> property for the
        /// main child of all the controls in the set.
        /// Control must implement <see cref="IControlAndLabel"/> interface in order
        /// to allow this method to work.
        /// </summary>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> InnerSuggestedWidth(Coord value)
        {
            return DoInsideLayout(() =>
            {
                foreach (var item in Items)
                {
                    if (item is IControlAndLabel control)
                        control.MainControl.SuggestedWidth = value;
                }
            });
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.ParentForeColor"/> property for all the controls in the set.
        /// </summary>
        public virtual ControlSet<T> ParentForeColor(bool value)
        {
            foreach (var item in Items)
            {
                item.ParentForeColor = value;
            }

            return this;
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.ParentBackColor"/> property for all the
        /// controls in the set.
        /// </summary>
        public virtual ControlSet<T> ParentBackColor(bool value)
        {
            foreach (var item in Items)
            {
                item.ParentBackColor = value;
            }

            return this;
        }

        /// <summary>
        /// Sets <see cref="AbstractControl.Parent"/> property for all the controls in the set.
        /// </summary>
        /// <param name="value">Parent control.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Parent(AbstractControl? value)
        {
            foreach (var item in items)
                item.Parent = value;
            return this;
        }

        /// <summary>
        /// Sets the 'Checked' property for all controls in the set that implement the <see cref="ICheckedProperty"/> interface.
        /// </summary>
        /// <param name="value">The value to set the 'Checked' property to.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Checked(bool value = true)
        {
            foreach (var item in items)
            {
                if (item is ICheckedProperty checkProperty)
                    checkProperty.Checked = value;
            }

            return this;
        }

        /// <summary>
        /// Sets the 'Checked' property for all controls in the set that implement the <see cref="ICheckedProperty"/> interface
        /// based on the specified value returned by the predicate.
        /// </summary>
        /// <param name="getValue">A predicate that determines the value to set for the 'Checked' property.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> Checked(Predicate<T> getValue)
        {
            foreach (var item in items)
            {
                if (item is ICheckedProperty checkProperty)
                {
                    checkProperty.Checked = getValue(item);
                }
            }

            return this;
        }

        /// <summary>
        /// Adds event handler to 'CheckedChanged' event for all controls in the set
        /// that implement the <see cref="ICheckedProperty"/> interface.
        /// </summary>
        /// <param name="evt">Event Handler.</param>
        /// <returns>Returns this object instance for use in the call sequences.</returns>
        public virtual ControlSet<T> WhenCheckedChanged(EventHandler evt)
        {
            foreach (var item in items)
            {
                if (item is ICheckedProperty checkProperty)
                    checkProperty.CheckedChanged += evt;
            }

            return this;
        }

        /// <summary>
        /// Executes the specified <paramref name="action"/> on each
        /// visible <see cref="AbstractControl"/>
        /// contained in the current collection.
        /// </summary>
        /// <param name="action">
        /// The <see cref="Action{AbstractControl}"/> to perform on each visible item.
        /// </param>
        /// <remarks>
        /// This method filters the items by their <c>Visible</c> property and
        /// applies the provided action
        /// only to those that are currently displayed or intended to be rendered.
        /// </remarks>
        public virtual ControlSet<T> ForEachVisible(Action<T> action)
        {
            foreach (var item in items)
            {
                if (item.Visible)
                    action(item);
            }

            return this;
        }

        /// <summary>
        /// Sets the theme for all <see cref="SpeedButton"/> controls
        /// </summary>
        /// <param name="theme">The theme to apply to the <see cref="SpeedButton"/>.</param>
        public virtual ControlSet<T> SetUseTheme(SpeedButton.KnownTheme theme)
        {
            foreach (var item in items)
            {
                if (item is SpeedButton button)
                    button.UseTheme = theme;
            }

            return this;
        }

        /// <summary>
        /// Executes the specified <paramref name="action"/> on every
        /// <see cref="AbstractControl"/>
        /// in the current collection, regardless of visibility.
        /// </summary>
        /// <param name="action">
        /// The <see cref="Action{AbstractControl}"/> to perform on each item.
        /// </param>
        /// <remarks>
        /// This method iterates through all items without filtering, allowing
        /// bulk operations or analysis
        /// over the entire set of controls.
        /// </remarks>
        public virtual ControlSet<T> ForEach(Action<T> action)
        {
            foreach (var item in items)
            {
                action(item);
            }

            return this;
        }

        /// <summary>
        /// Returns an enumerator that iterates through the collection of controls in the set.
        /// </summary>
        /// <returns>An enumerator for the collection of controls.</returns>
        public IEnumerator<T> GetEnumerator()
        {
            return Items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    /// <summary>
    /// Represents a set of controls that can be managed as a group.
    /// This class provides methods to apply common properties and actions
    /// to all controls in the set, such as setting visibility, enabling/disabling,
    /// adjusting layout properties, and more.
    /// </summary>
    public partial class ControlSet : ControlSet<AbstractControl>
    {
        /// <summary>
        /// Gets <see cref="ControlSet"/> without items.
        /// </summary>
        public static readonly ControlSet Empty = new(Array.Empty<AbstractControl>());

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlSet"/> class with the specified controls.
        /// </summary>
        /// <param name="items">The controls to include in the set.</param>
        public ControlSet(params AbstractControl[] items)
            : base(items)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlSet"/> class.
        /// </summary>
        /// <param name="controls">Controls.</param>
        public ControlSet(IReadOnlyList<AbstractControl> controls)
            : base(controls)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlSet"/> class.
        /// </summary>
        /// <param name="controls">Controls.</param>
        public ControlSet(IEnumerable<AbstractControl> controls)
            : base(controls)
        {
        }

        /// <summary>
        /// Creates two dimensional array 'Control[,]' from the specified columns with controls.
        /// </summary>
        /// <param name="columns">Columns with the controls</param>
        public static AbstractControl[,] GridFromColumns(params ControlSet<AbstractControl>[] columns)
        {
            var colCount = columns.Length;
            var rowCount = columns[0].Items.Count;

            var result = new AbstractControl[rowCount, colCount];

            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < colCount; j++)
                {
                    var column = columns[j];
                    var item = column[i];
                    result[i, j] = item;
                }
            }

            return result;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlSet"/> class.
        /// </summary>
        /// <param name="controls">Controls.</param>
        public static ControlSet New(params AbstractControl[] controls) => new(controls);

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlSet"/> class.
        /// </summary>
        /// <param name="controls">Controls.</param>
        public static ControlSet New(IReadOnlyList<AbstractControl> controls) => new(controls);
    }
}