using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// <see cref="ToolBarSet"/> is a container for multiple <see cref="ToolBar"/> controls.
    /// It doesn't support any other child controls except <see cref="ToolBar"/>.
    /// It is used to group multiple toolbars together.
    /// </summary>
    [ControlCategory(KnownControlCategory.MenusAndToolbars)]
    public partial class ToolBarSet : TransparentPanel
    {
        /// <summary>
        /// Gets or sets default distance (in dips) between toolbars.
        /// </summary>
        public static Coord DefaultToolBarDistance = 2;

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolBarSet"/> class.
        /// </summary>
        /// <param name="parent">Parent of the control.</param>
        public ToolBarSet(AbstractControl parent)
            : this()
        {
            Parent = parent;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ToolBarSet"/> class.
        /// </summary>
        public ToolBarSet()
        {
            ParentBackColor = true;
            ParentForeColor = true;
            Layout = LayoutStyle.Vertical;
            ToolBarCount = 1;
            IsGraphicControl = true;
        }

        /// <summary>
        /// Gets or sets distance (in dips) between toolbars.
        /// </summary>
        public virtual Coord? ToolBarDistance { get; set; }

        /// <summary>
        /// Gets or sets the number of toolbars.
        /// </summary>
        /// <remarks>
        /// Minimal and default toolbar count is 1.
        /// </remarks>
        [Browsable(false)]
        public virtual int ToolBarCount
        {
            get
            {
                return Children.Count;
            }

            set
            {
                value = Math.Max(value, 1);
                if (value == ToolBarCount)
                    return;
                Children.SetCount(value, CreateToolBarInternal);

                ToolBar CreateToolBarInternal()
                {
                    var result = CreateToolBar();
                    InitializeToolBar(result);
                    return result;
                }
            }
        }

        /// <summary>
        /// Gets the last toolbar.
        /// </summary>
        [Browsable(false)]
        public ToolBar? LastToolBar => ToolBarCount > 0 ? this[ToolBarCount - 1] : null;

        /// <summary>
        /// Gets the first toolbar.
        /// </summary>
        [Browsable(false)]
        public ToolBar? FirstToolBar => ToolBarCount > 0 ? this[0] : null;

        /// <summary>
        /// Gets or sets <see cref="ToolBar.ItemSize"/> for the child toolbars.
        /// </summary>
        [Browsable(false)]
        public virtual Coord ItemSize
        {
            get
            {
                return this[0].ItemSize;
            }

            set
            {
                if (ItemSize == value)
                    return;

                DoInsideLayout(() =>
                {
                    for (int i = 0; i < ToolBarCount; i++)
                    {
                        this[i].ItemSize = value;
                    }
                });
            }
        }

        [Browsable(false)]
        internal new LayoutStyle? Layout
        {
            get => base.Layout;
            set => base.Layout = value;
        }

        [Browsable(false)]
        internal new bool IsBold
        {
            get => base.IsBold;
            set => base.IsBold = value;
        }

        [Browsable(false)]
        internal new string Text
        {
            get => base.Text;
            set => base.Text = value;
        }

        /// <summary>
        /// Gets toolbar at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the toolbar
        /// to get.</param>
        /// <returns>The toolbar at the specified index.</returns>
        public ToolBar this[int index]
        {
            get => GetToolBar(index);
        }

        /// <summary>
        /// Gets toolbar with the specified index.
        /// </summary>
        /// <param name="index">Toolbar index.</param>
        /// <returns></returns>
        public virtual ToolBar GetToolBar(int index)
        {
            if (ToolBarCount <= index)
                ToolBarCount = index + 1;
            return (ToolBar)Children[index];
        }

        /// <summary>
        /// Creates toolbar.
        /// </summary>
        /// <remarks>
        /// Used when <see cref="ToolBarCount"/> property is changed
        /// and new toolbars need to be created.
        /// </remarks>
        /// <returns></returns>
        protected virtual ToolBar CreateToolBar()
        {
            ToolBar result = new();
            return result;
        }

        /// <summary>
        /// Initializes toolbar.
        /// </summary>
        /// <param name="toolBar">The toolbar to initialize.</param>
        protected virtual void InitializeToolBar(ToolBar toolBar)
        {
            toolBar.ParentBackColor = true;
            toolBar.ParentFont = true;
            toolBar.ParentForeColor = true;

            var distance = ToolBarDistance ?? DefaultToolBarDistance;
            toolBar.Margin = distance;
        }
    }
}
