using System;
using System.Collections.Generic;
using System.Text;

using Alternet.Maui.Extensions;

using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

#if WINDOWS
using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
#endif

namespace Alternet.Maui
{
    /// <summary>
    /// Represents a view that is split into two panes with a movable splitter between them.
    /// </summary>
    public partial class SplittedContentView : Grid, UI.IRaiseSystemColorsChanged
    {
        /// <summary>
        /// Gets or sets the default thickness of the splitter.
        /// </summary>
        public static double DefaultSplitterThickness = 8;

        /// <summary>
        /// Gets or sets the default color of the splitter.
        /// </summary>
        public static Drawing.ThemedColor? DefaultSplitterColor;

        /// <summary>
        /// Gets or sets a default value indicating whether
        /// to use the hover color for the splitter when the pointer is over it.
        /// </summary>
        public static bool DefaultUseHoverSplitterColor = true;

        /// <summary>
        /// Gets or sets the default color of the splitter when the pointer is over it.
        /// </summary>
        public static Drawing.ThemedColor? DefaultHoverSplitterColor;

        /// <summary>
        /// Gets or sets a default value indicating whether to use the resize cursor for the splitter.
        /// </summary>
        public static bool DefaultUseResizeCursor = false;

        readonly ContentView firstPane;
        readonly ContentView secondPane;
        readonly UI.ControlView splitter;

        private double initialSize;
        private double fixedPaneSize = 200;
        private double splitterThickness = DefaultSplitterThickness;
        private bool isVertical = true;
        private bool isFixedVisible = true;
        private bool isFirstPaneFixed = true;
        private double minFixedPaneSize = 50;
        private Drawing.ThemedColor? savedSplitterColor;
        private double lastTotalX;
        private double lastTotalY;
        private bool isSplitterVisible = true;
        private int layoutSuspendCounter;
        private bool ignoreBackColorChanges;
        private bool useResizeCursor;

        /// <summary>
        /// Initializes a new instance of the <see cref="SplittedContentView"/> class.
        /// </summary>
        public SplittedContentView()
        {
            useResizeCursor = DefaultUseResizeCursor;

            splitter = CreateSplitter();

            splitter.ZIndex = 1000;

            firstPane = CreateFirstPane();
            secondPane = CreateSecondPane();
            ResetSplitterColor();

            var pan = new PanGestureRecognizer();
            pan.PanUpdated += OnPanUpdated;
            splitter.GestureRecognizers.Add(pan);

            var pointer = new PointerGestureRecognizer();

            splitter.Control?.BackColorChanged += (s, e) =>
            {
                if (ignoreBackColorChanges)
                    return;
                savedSplitterColor = splitter.Control?.RealBackgroundColor;
            };

            savedSplitterColor = splitter.Control?.RealBackgroundColor;

            pointer.PointerEntered += (s, e) =>
            {
                if (!AllowSplitterMoving)
                    return;

                if (UseResizeCursor)
                {
                    if (IsVertical)
                        splitter.Control?.Cursor = UI.Cursors.SizeWE;
                    else
                        splitter.Control?.Cursor = UI.Cursors.SizeNS;
                }

                SetHoveredSplitterColor();
            };

            pointer.PointerExited += (s, e) =>
            {
                if (UseResizeCursor)
                    splitter.Control?.Cursor = null;

                splitter.Control?.Cursor = null;

                if (!UseHoverSplitterColor)
                    return;

                if (savedSplitterColor != null)
                {
                    splitter.Control?.BackgroundColor = savedSplitterColor;
                }
                else
                    ResetSplitterColor();
            };

            splitter.GestureRecognizers.Add(pointer);

            RebuildLayout();
        }

        /// <summary>
        /// Occurs when the size of the fixed pane is changed.
        /// </summary>
        public event EventHandler? FixedPaneSizeChanged;

        /// <summary>
        /// Occurs when the size of the fixed pane is about to change.
        /// </summary>
        public event EventHandler? FixedPaneSizeChanging;

        /// <summary>
        /// Gets or sets a value indicating whether to use the hover color
        /// for the splitter when the pointer is over it.
        /// </summary>
        public virtual bool UseHoverSplitterColor { get; set; } = DefaultUseHoverSplitterColor;

        /// <summary>
        /// Gets or sets a value indicating whether to use the resize cursor for the splitter.
        /// If false, the cursor will not change when hovering over the splitter.
        /// </summary>
        public virtual bool UseResizeCursor
        {
            get => useResizeCursor;
            set
            {
                if (useResizeCursor == value)
                    return;
                useResizeCursor = value;
                if (!value)
                    splitter.Control?.Cursor = null;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the splitter can be moved by the user.
        /// </summary>
        public virtual bool AllowSplitterMoving { get; set; } = true;

        /// <summary>
        /// Creates the splitter control that separates the two panes.
        /// </summary>
        /// <returns> The splitter control. </returns>
        protected virtual UI.ControlView CreateSplitter()
        {
            return new UI.ControlView<UI.Panel>();
        }

        /// <summary>
        /// Creates the second pane of the control.
        /// This method can be overridden in derived classes
        /// to provide a custom implementation of the second pane.
        /// </summary>
        /// <returns> The second pane control. </returns>
        protected virtual ContentView CreateSecondPane()
        {
            return new ContentView();
        }

        /// <summary>
        /// Creates the first pane of the control.
        /// This method can be overridden in derived classes
        /// to provide a custom implementation of the first pane.
        /// </summary>
        /// <returns> The first pane control. </returns>
        protected virtual ContentView CreateFirstPane()
        {
            return new ContentView();
        }

        /// <summary>
        /// Gets the splitter control that separates the two panes.
        /// </summary>
        public UI.ControlView Splitter => splitter;

        /// <summary>
        /// Gets the first pane of the control.
        /// </summary>
        public ContentView? FirstPane => firstPane;

        /// <summary>
        /// Gets the second pane of the control.
        /// </summary>
        public ContentView? SecondPane => secondPane;

        /// <summary>
        /// Gets or sets the content of the first pane.
        /// </summary>
        public View? FirstContent
        {
            get => firstPane.Content;
            set => firstPane.Content = value;
        }

        /// <summary>
        /// Gets or sets the content of the second pane.
        /// </summary>
        public View? SecondContent
        {
            get => secondPane.Content;
            set => secondPane.Content = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the fixed pane is visible.
        /// </summary>
        public virtual bool IsFixedPaneVisible
        {
            get => isFixedVisible;
            set
            {
                if (isFixedVisible == value)
                    return;
                isFixedVisible = value;
                RebuildLayout();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the splitter is visible.
        /// </summary>
        public virtual bool IsSplitterVisible
        {
            get => isSplitterVisible;
            set
            {
                if (isSplitterVisible == value)
                    return;
                isSplitterVisible = value;
                RebuildLayout();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the splitter is vertical or horizontal.
        /// </summary>
        public virtual bool IsVertical
        {
            get => isVertical;
            set
            {
                if (isVertical == value)
                    return;
                isVertical = value;
                RebuildLayout();
            }
        }

        /// <summary>
        /// Gets or sets the thickness of the splitter.
        /// </summary>
        public virtual double SplitterThickness
        {
            get => splitterThickness;
            set
            {
                if (splitterThickness == value)
                    return;
                splitterThickness = value;

                if (IsFixedPaneVisible && IsSplitterVisible)
                {
                    if (IsVertical)
                        ColumnDefinitions[1].Width = value;
                    else
                        RowDefinitions[1].Height = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the first pane has a fixed size.
        /// </summary>
        public virtual bool IsFirstPaneFixed
        {
            get
            {
                return isFirstPaneFixed;
            }

            set
            {
                if (isFirstPaneFixed == value)
                    return;
                isFirstPaneFixed = value;
                RebuildLayout();
            }
        }

        /// <summary>
        /// Gets or sets the size of the side bar.
        /// Side bar is the pane of the control which has a fixed size.
        /// By default the first pane is the side bar, but you can change it by
        /// setting <see cref="IsFirstPaneFixed"/> property.
        /// </summary>
        public virtual double FixedPaneSize
        {
            get => fixedPaneSize;
            set
            {
                if (value < MinFixedPaneSize)
                    value = MinFixedPaneSize;
                if (fixedPaneSize == value)
                    return;

                FixedPaneSizeChanging?.Invoke(this, EventArgs.Empty);

                fixedPaneSize = value;

                if (IsFixedPaneVisible)
                {
                    if (IsFirstPaneFixed)
                    {
                        if (IsVertical)
                            ColumnDefinitions[0].Width = value;
                        else
                            RowDefinitions[0].Height = value;
                    }
                    else
                    {
                        if (IsVertical)
                        {
                            if (ColumnDefinitions.Count > 2)
                                ColumnDefinitions[2].Width = value;
                        }
                        else
                        {
                            if (RowDefinitions.Count > 2)
                                RowDefinitions[2].Height = value;
                        }
                    }
                }

                FixedPaneSizeChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Resets the color of the splitter to the default color based on the current theme (light or dark).
        /// </summary>
        public virtual void ResetSplitterColor()
        {
            splitter.Control?.BackgroundColor = DefaultSplitterColor
                ?? Drawing.KnownOSColorConsts.WindowsLightOrDark.ExplorerSplitter;
        }

        /// <summary>
        /// Gets or sets the minimum size of the fixed pane.
        /// </summary>
        public virtual double MinFixedPaneSize
        {
            get => minFixedPaneSize;
            set
            {
                if (minFixedPaneSize == value)
                    return;
                minFixedPaneSize = value;
                if (FixedPaneSize < minFixedPaneSize)
                    FixedPaneSize = minFixedPaneSize;
            }
        }

        /// <summary>
        /// Suspends the layout of the control, preventing
        /// it from being rebuilt until <see cref="ResumeLayout"/> is called.
        /// </summary>
        public virtual void SuspendLayout()
        {
            layoutSuspendCounter++;
        }

        /// <summary>
        /// Resumes the layout of the control after it has been suspended.
        /// </summary>
        public virtual void ResumeLayout()
        {
            if (layoutSuspendCounter > 0)
                layoutSuspendCounter--;
            if (layoutSuspendCounter == 0)
                RebuildLayout();
        }

        /// <summary>
        /// Rebuilds the layout of the control based on the current orientation and sizes of the panes.
        /// </summary>
        protected virtual void RebuildLayout()
        {
            if (layoutSuspendCounter > 0)
                return;

            Internal();

            void Internal()
            {
                RowDefinitionCollection rowDefinitions = new();
                ColumnDefinitionCollection columnDefinitions = new();

                if (IsVertical)
                {
                    ColumnDefinition CreateFixedPaneColumn()
                    {
                        return new ColumnDefinition(FixedPaneSize);
                    }

                    ColumnDefinition CreateFirstPaneColumn()
                    {
                        if (IsFirstPaneFixed)
                            return CreateFixedPaneColumn();
                        else
                            return CreateFillPaneColumn();
                    }

                    ColumnDefinition CreateFillPaneColumn()
                    {
                        return new ColumnDefinition(Microsoft.Maui.GridLength.Star);
                    }

                    ColumnDefinition CreateSecondPaneColumn()
                    {
                        if (IsFirstPaneFixed)
                            return CreateFillPaneColumn();
                        else
                            return CreateFixedPaneColumn();
                    }

                    if (IsFixedPaneVisible)
                    {
                        columnDefinitions.Add(CreateFirstPaneColumn());

                        if (IsSplitterVisible)
                        {
                            columnDefinitions.Add(new ColumnDefinition(SplitterThickness));
                            SetColumn(splitter as IView, 1);
                        }

                        columnDefinitions.Add(CreateSecondPaneColumn());
                        SetColumn(firstPane as IView, 0);
                        SetColumn(secondPane as IView, IsSplitterVisible ? 2 : 1);
                    }
                    else
                    {
                        columnDefinitions.Add(CreateFillPaneColumn());

                        if (IsFirstPaneFixed)
                            SetColumn(secondPane as IView, 0);
                        else
                            SetColumn(firstPane as IView, 0);
                    }
                }
                else
                {
                    RowDefinition CreateFixedPaneRow()
                    {
                        return new RowDefinition(FixedPaneSize);
                    }

                    RowDefinition CreateFillPaneRow()
                    {
                        return new RowDefinition(Microsoft.Maui.GridLength.Star);
                    }

                    RowDefinition CreateFirstPaneRow()
                    {
                        if (IsFirstPaneFixed)
                            return CreateFixedPaneRow();
                        else
                            return CreateFillPaneRow();
                    }

                    RowDefinition CreateSecondPaneRow()
                    {
                        if (IsFirstPaneFixed)
                            return CreateFillPaneRow();
                        else
                            return CreateFixedPaneRow();
                    }

                    if (IsFixedPaneVisible)
                    {
                        rowDefinitions.Add(CreateFirstPaneRow());

                        if (IsSplitterVisible)
                        {
                            rowDefinitions.Add(new RowDefinition(SplitterThickness));
                            SetRow(splitter as IView, 1);
                        }
                        SetRow(firstPane as IView, 0);
                        rowDefinitions.Add(CreateSecondPaneRow());
                        SetRow(secondPane as IView, IsSplitterVisible ? 2 : 1);
                    }
                    else
                    {
                        rowDefinitions.Add(CreateFillPaneRow());

                        if (IsFirstPaneFixed)
                            SetRow(secondPane as IView, 0);
                        else
                            SetRow(firstPane as IView, 0);
                    }
                }

                RowDefinitions = rowDefinitions;
                ColumnDefinitions = columnDefinitions;

                if (IsFixedPaneVisible)
                {
                    bool HasChild(int index, View child)
                    {
                        if (Children.Count > index && Children[index] == child)
                            return true;
                        return false;
                    }

                    bool HasChilds(params View[] views)
                    {
                        for (int i = 0; i < views.Length; i++)
                        {
                            if (!HasChild(i, views[i]))
                                return false;
                        }

                        return true;
                    }

                    if (IsSplitterVisible)
                    {
                        if (!HasChilds(firstPane, splitter, secondPane))
                        {
                            Children.Clear();
                            Children.Add(firstPane);
                            Children.Add(splitter);
                            Children.Add(secondPane);
                        }
                    }
                    else
                    {
                        if (!HasChilds(firstPane, secondPane))
                        {
                            Children.Clear();
                            Children.Add(firstPane);
                            Children.Add(secondPane);
                        }
                    }
                }
                else
                {
                    if (IsFirstPaneFixed)
                    {
                        if (Children.Count != 1 || Children[0] != secondPane)
                        {
                            Children.Clear();
                            Children.Add(secondPane);
                        }
                    }
                    else
                    {
                        if (Children.Count != 1 || Children[0] != firstPane)
                        {
                            Children.Clear();
                            Children.Add(firstPane);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Handles the PanUpdated event of the splitter control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="PanUpdatedEventArgs"/> instance containing the event data.</param>
        protected virtual void OnPanUpdated(object? sender, PanUpdatedEventArgs e)
        {
            if (!IsFixedPaneVisible || !AllowSplitterMoving)
                return;

            switch (e.StatusType)
            {
                case GestureStatus.Started:
                    initialSize = FixedPaneSize;
                    break;
                case GestureStatus.Completed:
                    OnGestureCompleted();
                    break;
                case GestureStatus.Running:
                    lastTotalX = e.TotalX;
                    lastTotalY = e.TotalY;
                    OnSplitterRunning();
                    break;
            }

            void OnSplitterRunning()
            {
                if (IsVertical)
                {
                    splitter.TranslationX = e.TotalX;
                }
                else
                {
                    splitter.TranslationY = e.TotalY;
                }
            }

            void OnGestureCompleted()
            {
                splitter.TranslationX = 0;
                splitter.TranslationY = 0;

                if (IsVertical)
                {
                    double delta;
                    if (IsFirstPaneFixed)
                        delta = lastTotalX;
                    else
                        delta = -lastTotalX;

                    var width = Math.Max(MinFixedPaneSize, initialSize + delta);
                    FixedPaneSize = width;
                }
                else
                {
                    double delta;
                    if (IsFirstPaneFixed)
                        delta = lastTotalY;
                    else
                        delta = -lastTotalY;

                    var height = Math.Max(MinFixedPaneSize, initialSize + delta);
                    FixedPaneSize = height;
                }
            }
        }

        /// <inheritdoc/>
        public virtual void RaiseSystemColorsChanged()
        {
            ResetSplitterColor();
        }

        /// <summary>
        /// Sets the color of the splitter to the hover color (used when the pointer is over it).
        /// </summary>
        protected virtual void SetHoveredSplitterColor()
        {
            if (!UseHoverSplitterColor)
                return;

            var hoverColor = DefaultHoverSplitterColor ?? Drawing.DefaultColors.AccentColor;
            ignoreBackColorChanges = true;
            splitter.Control?.BackgroundColor = hoverColor;
            ignoreBackColorChanges = false;
        }
    }
}
