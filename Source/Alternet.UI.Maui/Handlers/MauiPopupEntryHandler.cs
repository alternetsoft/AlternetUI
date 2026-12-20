using System;
using System.Collections.Generic;
using System.Text;

using Alternet.Drawing;
using Alternet.Maui.Extensions;
using Alternet.UI;
using Alternet.UI.Extensions;

using Microsoft.Maui.Controls;

namespace Alternet.Maui
{
    /// <summary>
    /// Represents a handler for popup entry controls in a Maui application.
    /// It provides methods to manage popup entries, including closing all entries, closing active entries,
    /// checking for active entries, and showing new entries. This class implements
    /// the <see cref="IPopupEntryHandler"/> interface for handling popup entries in a Maui application.
    /// </summary>
    public partial class MauiPopupEntryHandler : IPopupEntryHandler
    {
        /// <summary>
        /// Gets or sets a value indicating whether the default behavior of selecting all text
        /// on focus is enabled for popup entry controls.
        /// </summary>
        public static bool DefaultSelectAllOnFocus { get; set; } = false;

        /// <summary>
        /// Gets default height of the popup entry control. This value is used when
        /// it is not possible to get height of the popup entry control dynamically.
        /// </summary>
        public static float DefaultPopupEntryHeight { get; set; } = 32;

        /// <summary>
        /// Gets dictionary of the popup entry heights. The key is the font.
        /// The value is the height of the popup entry control for the specified font.
        /// </summary>
        public static readonly BaseDictionary<Alternet.Drawing.Font, float> PopupEntryHeights = new();

        private readonly List<WeakReferenceValue<IMauiPopupEntry>> activeEntries = new();

        static MauiPopupEntryHandler()
        {
            if (App.IsAndroidOS)
            {
                DefaultSelectAllOnFocus = false;
            }
        }

        /// <inheritdoc/>
        public virtual bool CloseActivePopupEntry(ObjectUniqueId id, ModalResult result)
        {
            var removed = false;

            for (int i = activeEntries.Count - 1; i >= 0; i--)
            {
                var entry = activeEntries[i].Value;
                if (entry is not null && entry.Params.TargetControl?.UniqueId == id)
                {
                    entry.ResetEventActions();
                    entry.IsVisible = false;
                    entry.Params = new();

                    var view = entry as Microsoft.Maui.Controls.View;
                    (view?.Parent as AbsoluteLayout)?.Children.Remove(view);
                    activeEntries.RemoveAt(i);
                    removed = true;
                }
            }

            return removed;
        }

        /// <inheritdoc/>
        public virtual void CloseAllPopupEntries()
        {
            foreach (var entry in activeEntries)
            {
                var value = entry.Value;

                if (value is not null)
                {
                    value.ResetEventActions();
                    value.IsVisible = false;
                    value.Params = new();
                    var view = value as Microsoft.Maui.Controls.View;
                    (view?.Parent as AbsoluteLayout)?.Children.Remove(view);
                }
            }

            activeEntries.Clear();
        }

        /// <inheritdoc/>
        public virtual IPopupEntry? GetPopupEntry(ObjectUniqueId id)
        {
            for (int i = activeEntries.Count - 1; i >= 0; i--)
            {
                var entry = activeEntries[i].Value;
                if (entry is not null && entry.Params.TargetControl?.UniqueId == id)
                {
                    return entry;
                }
            }

            return null;
        }

        /// <inheritdoc/>
        public virtual bool HasActivePopupEntry(ObjectUniqueId id)
        {
            return GetPopupEntry(id) != null;
        }

        /// <inheritdoc/>
        public float GetPopupEntryHeight(AbstractControl? control, Font font, bool hasBorder)
        {
            if (PopupEntryHeights.TryGetValue(font, out var height))
                return height;

            AbsoluteLayout? absLayout = null;

            absLayout = MauiUtils.GetObjectAbsoluteLayout(control);

            absLayout ??= MauiUtils.GetObjectAbsoluteLayout(MauiUtils.FirstWindow?.Page);

            if (absLayout is null)
                return DefaultPopupEntryHeight;

            var entry = MauiUtils.FindViewInContainer<MeasurementEntry>(absLayout);
            if (entry is null)
            {
                entry = new();
                entry.IsVisible = false;

                entry.SizeChangedAction = () =>
                {
                    PopupEntryHeights.Add(font, (float)entry.Height);
                };

                entry.Text = "Wg";
                RectD r = (-5000, -5000, -1, -1);
                MauiUtils.SetChildBoundsAbsoluteLayout(entry, r.ToMaui());
                absLayout.Children.Add(entry);
                entry.IsVisible = true;
            }
            else
            {
            }

            if (PopupEntryHeights.TryGetValue(font, out height))
                return height;

            return DefaultPopupEntryHeight;
        }

        /// <inheritdoc/>
        public virtual bool ShowPopupEntry(PopupEntryParams prm)
        {
            var uiControl = prm.ItemContainer;

            if (uiControl is null)
                return false;

            var container = ControlView.GetContainer(uiControl);

            if (container is null)
                return false;

            var absLayout = MauiUtils.GetObjectAbsoluteLayout(uiControl);

            if (absLayout is null)
                return false;

            InputView? entry = MauiUtils.FindViewInContainer<BasePopupEntry>(absLayout);

            IMauiPopupEntry? entryInterface = entry as IMauiPopupEntry;

            if (entry is null)
            {
                entry = new BasePopupEntry(prm);
                entryInterface = entry as IMauiPopupEntry;
                if (entryInterface is not null)
                    activeEntries.Add(new WeakReferenceValue<IMauiPopupEntry>(entryInterface));
                entry.ZIndex = int.MaxValue - 1;
            }
            else
            {
                entryInterface?.Params = prm;
            }

            entry.IsVisible = false;

            if (entry.Parent is null)
            {
                absLayout.Children.Add(entry);
            }
            else
            {
            }

            var absPosition = MauiUtils.GetAbsolutePositionInParent(container, absLayout);
            var r = prm.ItemRect;
            r.Offset(absPosition.X, absPosition.Y);
            r.Height = -1;

            if (entryInterface is not null)
            {
                entryInterface.ResetEventActions();
                entryInterface.WantTab = true;

                // This is commented out because sometimes raises exceptions
                /* entry.SetFont(prm.Font); */

                entryInterface.WantEscape = true;
                entryInterface.SizeChangedAction = OnEntrySizeChanged;
                entryInterface.TextChangedAction = OnEntryTextChanged;
                entryInterface.CompletedAction = OnEntryCompleted;
                entryInterface.EscapeClickedAction = OnEntryEscapeClicked;
                entryInterface.TabClickedAction = OnEntryTabClicked;
                entryInterface.UnfocusedAction = OnEntryUnfocused;
            }


            var backColor = prm.BackColor?.GetColor(uiControl);
            var foreColor = prm.ForeColor?.GetColor(uiControl);

            if (foreColor is null || backColor is null)
            {
                foreColor = Alternet.Drawing.DefaultColors.ControlForeColor.GetColor(uiControl);
                backColor = Alternet.Drawing.DefaultColors.ControlBackColor.GetColor(uiControl);
            }

            entry.BackgroundColor = backColor.ToMaui();
            entry.TextColor = foreColor.ToMaui();

            var isDark = backColor.IsDark();

            entryInterface.SetCursorColors(isDark);

            entry.Text = prm.GetItemText?.Invoke();
            entry.Placeholder = prm.EmptyTextHint;
            entryInterface.SelectAllOnFocus = DefaultSelectAllOnFocus;

            if (entry.Height > 0)
            {
                OnEntrySizeChanged();
            }
            else
            {
                MauiUtils.SetChildBoundsAbsoluteLayout(entry, r.ToMaui());
            }

            entry.IsVisible = true;
            entry.Focus();

            BaseObject.Post(() =>
            {
                if (DefaultSelectAllOnFocus)
                    entryInterface.SelectAll();
            });

            return true;

            void OnEntryEscapeClicked()
            {
                prm.EscapePressed?.Invoke(KeyEventArgs.CreateWithKey(Key.Escape));
                if (!prm.HideOnEscape)
                    return;
                CloseEntry(ModalResult.Canceled);
            }

            void OnEntryTabClicked()
            {
                prm.TabPressed?.Invoke(KeyEventArgs.CreateWithKey(Key.Tab));
            }

            void CloseEntry(ModalResult result)
            {
                entryInterface.ResetEventActions();
                var id = prm.TargetControl?.UniqueId;
                if (id is not null)
                    CloseActivePopupEntry(id.Value, result);
            }

            void OnEntryUnfocused()
            {
                CloseEntry(ModalResult.Canceled);
            }

            void OnEntryCompleted()
            {
                prm.EnterPressed?.Invoke(KeyEventArgs.CreateWithKey(Key.Enter));
                if (!prm.HideOnEnter)
                    return;
                prm.SetItemText?.Invoke(entry.Text);
                CloseEntry(ModalResult.Accepted);
            }

            void OnEntryTextChanged(string oldText, string newText)
            {
                if (!prm.CommitTextOnKeyPress)
                    return;
                prm.SetItemText?.Invoke(newText);
            }

            void OnEntrySizeChanged()
            {
                var entryHeight = (float)entry.Height;
                prm.EntryHeightChanged?.Invoke(entryHeight);

                var itemHeight = prm.ItemRect.Height;

                r.Top -= (entryHeight - itemHeight) / 2;
                MauiUtils.SetChildBoundsAbsoluteLayout(entry, r.ToMaui());
            }
        }

        private partial class MeasurementEntry : BaseEntry
        {
            public MeasurementEntry()
            {
            }
        }

        private interface IMauiPopupEntry : IPopupEntry
        {
            event EventHandler? TabClicked;

            event EventHandler? EscapeClicked;

            PopupEntryParams Params { get; set; }

            bool IsVisible { get; set; }

            Action<Alternet.UI.KeyEventArgs>? KeyDownAction { get; set; }

            Action? SizeChangedAction { get; set; }

            Action? CompletedAction { get; set; }

            Action? TabClickedAction { get; set; }

            Action? EscapeClickedAction { get; set; }

            Action<string, string>? TextChangedAction { get; set; }

            Action? FocusedAction { get; set; }

            Action? UnfocusedAction { get; set; }

            bool SelectAllOnFocus { get; set; }

            bool WantTab { get; set; }

            bool WantEscape { get; set; }

            void SetCursorColors(bool? isDark = null);

            void SetCursorColors(Alternet.Drawing.Color? caretColor, Alternet.Drawing.Color? handleColor);

            void ResetEventActions();

            void SelectAll();
        }

        private partial class BasePopupEditor : Editor
        {
            private PopupEntryParams prm;

            public BasePopupEditor()
            {
                this.prm = new();
            }

            public BasePopupEditor(PopupEntryParams prm)
            {
                this.prm = prm;
            }

            public PopupEntryParams Params
            {
                get => prm;
                set => prm = value;
            }
        }

        private partial class BasePopupEntry : BaseEntry, IMauiPopupEntry
        {
            private PopupEntryParams prm;

            public BasePopupEntry()
            {
                this.prm = new();
            }

            public BasePopupEntry(PopupEntryParams prm)
            {
                this.prm = prm;
            }

            public PopupEntryParams Params
            {
                get => prm;
                set => prm = value;
            }

            int? IPopupEntry.SelectionStart
            {
                get;
                set;
            }

            int? IPopupEntry.SelectionLength
            {
                get;
                set;
            }

            PointI? IPopupEntry.CaretPosition
            {
                get;
                set;
            }
        }
    }
}
