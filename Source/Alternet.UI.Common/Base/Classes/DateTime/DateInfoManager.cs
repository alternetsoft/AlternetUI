using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a snapshot of information associated with a date.
    /// </summary>
    /// <typeparam name="TDayItem">The type of day value.</typeparam>
    /// <param name="Value">The stored value.</param>
    /// <param name="HasData">Whether a value has been assigned.</param>
    /// <param name="IsSelected">Whether the date is selected.</param>
    public readonly record struct DateInfoSnapshot<TDayItem>(
        TDayItem Value,
        bool HasData,
        bool IsSelected);

    /// <summary>
    /// Manages year and day information and date selection states
    /// using synchronized storage organized by year.
    /// </summary>
    /// <typeparam name="TYearItem">The type of year value.</typeparam>
    /// <typeparam name="TDayItem">The type of day value.</typeparam>
    public class DateInfoManager<TYearItem, TDayItem> : DisposableObject
    {
        [Flags]
        private enum DateInfoFlags : byte
        {
            None = 0,
            HasData = 1,
            IsSelected = 2,
        }

        [Flags]
        private enum ChangeFlags : byte
        {
            None = 0,
            YearInfo = 1,
            DateInfo = 2,
            Selection = 4,
        }

        private struct DayInfo
        {
            public TDayItem Value;
            public DateInfoFlags Flags;

            public readonly bool HasData =>
                (Flags & DateInfoFlags.HasData) != 0;

            public readonly bool IsSelected =>
                (Flags & DateInfoFlags.IsSelected) != 0;
        }

        private sealed class YearInfo
        {
            public readonly DayInfo[] Days = new DayInfo[367];

            public TYearItem Value = default!;

            public bool HasData;
        }

        private readonly Lock syncRoot = new();

        private readonly Dictionary<int, YearInfo> years = new();

        private int updateCount;

        private ChangeFlags pendingChanges;

        /// <summary>
        /// Occurs when year information changes.
        /// </summary>
        public event EventHandler? YearInfoChanged;

        /// <summary>
        /// Occurs when date information changes.
        /// </summary>
        public event EventHandler? DateInfoChanged;

        /// <summary>
        /// Occurs when date selection changes.
        /// </summary>
        public event EventHandler? SelectionChanged;

        /// <summary>
        /// Gets or sets the value associated with a date.
        /// </summary>
        public TDayItem this[DateOnly date]
        {
            get => TryGetValue(date, out var value)
                ? value
                : default!;

            set => Modify(() =>
            {
                var year = GetOrCreateYear(date.Year);

                ref var info = ref year.Days[date.DayOfYear];

                info.Value = value;
                info.Flags |= DateInfoFlags.HasData;

                return ChangeFlags.DateInfo;
            });
        }

        /// <summary>
        /// Gets or sets the value associated with a year.
        /// </summary>
        public TYearItem this[int year]
        {
            get => TryGetYearValue(year, out var value)
                ? value
                : default!;

            set => SetYearValue(year, value);
        }

        /// <summary>
        /// Gets the number of allocated years.
        /// </summary>
        public int YearCount => Read(() => years.Count);

        /// <summary>
        /// Gets a sorted snapshot of allocated years.
        /// </summary>
        public IEnumerable<int> Years =>
            Read(() => years.Keys.OrderBy(x => x).ToArray())
            ?? Array.Empty<int>();

        /// <summary>
        /// Gets the number of dates containing assigned values.
        /// </summary>
        public int DataCount => CountDates(DateInfoFlags.HasData);

        /// <summary>
        /// Gets the number of selected dates.
        /// </summary>
        public int SelectedCount => CountDates(DateInfoFlags.IsSelected);

        /// <summary>
        /// Gets the smallest year present in storage.
        /// </summary>
        /// <returns>The smallest year, or null if storage is empty.</returns>
        public int? GetMinYear()
        {
            return Read(() =>
            {
                if (years.Count == 0)
                    return (int?)null;

                return years.Keys.Min();
            });
        }

        /// <summary>
        /// Gets the largest year present in storage.
        /// </summary>
        /// <returns>The largest year, or null if storage is empty.</returns>
        public int? GetMaxYear()
        {
            return Read(() =>
            {
                if (years.Count == 0)
                    return (int?)null;

                return years.Keys.Max();
            });
        }

        /// <summary>
        /// Suspends change notifications.
        /// Calls can be nested.
        /// </summary>
        public void BeginUpdate()
        {
            lock (syncRoot)
            {
                if (DisposingOrDisposed)
                    return;

                updateCount++;
            }
        }

        /// <summary>
        /// Resumes change notifications.
        /// </summary>
        /// <param name="callChanged">
        /// Whether accumulated notifications should be raised
        /// when the outermost update operation finishes.
        /// </param>
        public void EndUpdate(bool callChanged = true)
        {
            ChangeFlags changes = ChangeFlags.None;

            lock (syncRoot)
            {
                if (DisposingOrDisposed || updateCount == 0)
                    return;

                updateCount--;

                if (updateCount == 0)
                {
                    if (callChanged)
                        changes = pendingChanges;

                    pendingChanges = ChangeFlags.None;
                }
            }

            RaiseChanged(changes);
        }

        /// <summary>
        /// Attempts to retrieve the value associated with a date.
        /// </summary>
        public bool TryGetValue(DateOnly date, out TDayItem value)
        {
            var info = GetDateInfo(date);

            value = info.Value;
            return info.HasData;
        }

        /// <summary>
        /// Attempts to retrieve a date's value and selection state.
        /// </summary>
        public bool TryGetValue(
            DateOnly date,
            out TDayItem value,
            out bool selected)
        {
            var info = GetDateInfo(date);

            value = info.Value;
            selected = info.IsSelected;

            return info.HasData;
        }

        /// <summary>
        /// Gets a snapshot of information associated with a date.
        /// </summary>
        public DateInfoSnapshot<TDayItem> GetDateInfo(DateOnly date)
        {
            return Read(() =>
            {
                if (!years.TryGetValue(date.Year, out var year))
                    return new(default!, false, false);

                ref readonly var info = ref year.Days[date.DayOfYear];

                return new DateInfoSnapshot<TDayItem>(
                    info.Value,
                    info.HasData,
                    info.IsSelected);
            });
        }

        /// <summary>
        /// Determines whether the specified date contains data.
        /// </summary>
        public bool ContainsDate(DateOnly date) =>
            GetDateInfo(date).HasData;

        /// <summary>
        /// Removes a date's value while preserving selection.
        /// </summary>
        public bool RemoveValue(DateOnly date)
        {
            bool removed = false;

            Modify(() =>
            {
                if (!years.TryGetValue(date.Year, out var year))
                    return ChangeFlags.None;

                ref var info = ref year.Days[date.DayOfYear];

                if (!info.HasData)
                    return ChangeFlags.None;

                info.Value = default!;
                info.Flags &= ~DateInfoFlags.HasData;

                removed = true;

                return ChangeFlags.DateInfo;
            });

            return removed;
        }

        /// <summary>
        /// Clears the value and selection state of a date.
        /// </summary>
        public void ClearDate(DateOnly date)
        {
            Modify(() =>
            {
                if (!years.TryGetValue(date.Year, out var year))
                    return ChangeFlags.None;

                ref var info = ref year.Days[date.DayOfYear];

                ChangeFlags changes = ChangeFlags.None;

                if (info.HasData)
                    changes |= ChangeFlags.DateInfo;

                if (info.IsSelected)
                    changes |= ChangeFlags.Selection;

                info = default;

                return changes;
            });
        }

        /// <summary>
        /// Attempts to retrieve the value associated with a year.
        /// Invalid years return false.
        /// </summary>
        public bool TryGetYearValue(int year, out TYearItem value)
        {
            value = default!;

            if (!IsYearValid(year))
                return false;

            var result = Read(() =>
            {
                if (!years.TryGetValue(year, out var info))
                    return (false, default(TYearItem)!);

                return (info.HasData, info.Value);
            });

            value = result.Item2;
            return result.Item1;
        }

        /// <summary>
        /// Sets the value associated with a year.
        /// Invalid years are ignored.
        /// </summary>
        public void SetYearValue(int year, TYearItem value)
        {
            if (!IsYearValid(year))
                return;

            Modify(() =>
            {
                var info = GetOrCreateYear(year);

                info.Value = value;
                info.HasData = true;

                return ChangeFlags.YearInfo;
            });
        }

        /// <summary>
        /// Removes a year's value while preserving its day information.
        /// </summary>
        public bool RemoveYearValue(int year)
        {
            if (!IsYearValid(year))
                return false;

            bool removed = false;

            Modify(() =>
            {
                if (!years.TryGetValue(year, out var info))
                    return ChangeFlags.None;

                if (!info.HasData)
                    return ChangeFlags.None;

                info.Value = default!;
                info.HasData = false;

                removed = true;

                return ChangeFlags.YearInfo;
            });

            return removed;
        }

        /// <summary>
        /// Gets whether the specified date is selected.
        /// </summary>
        public bool GetSelected(DateOnly date) =>
            GetDateInfo(date).IsSelected;

        /// <summary>
        /// Determines whether the specified date is selected.
        /// </summary>
        public bool IsSelected(DateOnly date) =>
            GetSelected(date);

        /// <summary>
        /// Sets the selection state of a date.
        /// </summary>
        public void SetSelected(DateOnly date, bool selected)
        {
            Modify(() =>
            {
                if (!selected &&
                    !years.TryGetValue(date.Year, out _))
                    return ChangeFlags.None;

                var year = GetOrCreateYear(date.Year);

                ref var info = ref year.Days[date.DayOfYear];

                if (info.IsSelected == selected)
                    return ChangeFlags.None;

                SetSelectionFlag(ref info, selected);

                return ChangeFlags.Selection;
            });
        }

        /// <summary>
        /// Sets selection within an inclusive date range.
        /// </summary>
        public void SetSelected(
            DateOnly startDate,
            DateOnly endDate,
            bool selected)
        {
            if (startDate > endDate)
                return;

            Modify(() =>
            {
                bool changed = false;

                for (int yearNumber = startDate.Year;
                     yearNumber <= endDate.Year;
                     yearNumber++)
                {
                    if (!selected &&
                        !years.TryGetValue(yearNumber, out _))
                        continue;

                    var year = GetOrCreateYear(yearNumber);

                    int firstDay = yearNumber == startDate.Year
                        ? startDate.DayOfYear
                        : 1;

                    int lastDay = yearNumber == endDate.Year
                        ? endDate.DayOfYear
                        : GetDaysInYear(yearNumber);

                    for (int day = firstDay; day <= lastDay; day++)
                    {
                        ref var info = ref year.Days[day];

                        if (info.IsSelected == selected)
                            continue;

                        SetSelectionFlag(ref info, selected);
                        changed = true;
                    }
                }

                return changed
                    ? ChangeFlags.Selection
                    : ChangeFlags.None;
            });
        }

        /// <summary>
        /// Sets selection for an arbitrary collection of dates.
        /// </summary>
        public void SetSelected(
            IEnumerable<DateOnly> dates,
            bool selected)
        {
            if (dates is null || DisposingOrDisposed)
                return;

            // Materialize outside the lock.
            var snapshot = dates.ToArray();

            Modify(() =>
            {
                bool changed = false;

                foreach (var date in snapshot)
                {
                    if (!selected &&
                        !years.TryGetValue(date.Year, out _))
                        continue;

                    var year = GetOrCreateYear(date.Year);

                    ref var info = ref year.Days[date.DayOfYear];

                    if (info.IsSelected == selected)
                        continue;

                    SetSelectionFlag(ref info, selected);
                    changed = true;
                }

                return changed
                    ? ChangeFlags.Selection
                    : ChangeFlags.None;
            });
        }

        /// <summary>
        /// Selects the specified date.
        /// </summary>
        public void Select(DateOnly date) =>
            SetSelected(date, true);

        /// <summary>
        /// Unselects the specified date.
        /// </summary>
        public void Unselect(DateOnly date) =>
            SetSelected(date, false);

        /// <summary>
        /// Atomically toggles selection of the specified date.
        /// </summary>
        /// <returns>The new selection state.</returns>
        public bool ToggleSelected(DateOnly date)
        {
            bool selected = false;

            Modify(() =>
            {
                var year = GetOrCreateYear(date.Year);

                ref var info = ref year.Days[date.DayOfYear];

                info.Flags ^= DateInfoFlags.IsSelected;
                selected = info.IsSelected;

                return ChangeFlags.Selection;
            });

            return selected;
        }

        /// <summary>
        /// Clears all selections while preserving stored values.
        /// </summary>
        public void ClearSelection()
        {
            Modify(() =>
            {
                bool changed = false;

                foreach (var year in years.Values)
                {
                    for (int day = 1; day <= 366; day++)
                    {
                        ref var info = ref year.Days[day];

                        if (!info.IsSelected)
                            continue;

                        info.Flags &= ~DateInfoFlags.IsSelected;
                        changed = true;
                    }
                }

                return changed
                    ? ChangeFlags.Selection
                    : ChangeFlags.None;
            });
        }

        /// <summary>
        /// Clears selection within an inclusive date range.
        /// </summary>
        public void ClearSelection(
            DateOnly startDate,
            DateOnly endDate)
        {
            SetSelected(startDate, endDate, false);
        }

        /// <summary>
        /// Clears all year and day values while preserving selections.
        /// </summary>
        public void ClearData()
        {
            Modify(() =>
            {
                ChangeFlags changes = ChangeFlags.None;

                foreach (var year in years.Values)
                {
                    if (year.HasData)
                        changes |= ChangeFlags.YearInfo;

                    year.Value = default!;
                    year.HasData = false;

                    for (int day = 1; day <= 366; day++)
                    {
                        ref var info = ref year.Days[day];

                        if (info.HasData)
                            changes |= ChangeFlags.DateInfo;

                        info.Value = default!;
                        info.Flags &= ~DateInfoFlags.HasData;
                    }
                }

                return changes;
            });
        }

        /// <summary>
        /// Gets a snapshot of dates containing assigned values.
        /// </summary>
        public IEnumerable<DateOnly> GetDatesWithData() =>
            EnumerateDates(DateInfoFlags.HasData, null, null);

        /// <summary>
        /// Gets dates containing assigned values in a year.
        /// Returns an empty collection for invalid years.
        /// </summary>
        public IEnumerable<DateOnly> GetDatesWithData(int year)
        {
            if (!IsYearValid(year))
                return Array.Empty<DateOnly>();

            return EnumerateDates(
                DateInfoFlags.HasData,
                new DateOnly(year, 1, 1),
                new DateOnly(year, 12, 31));
        }

        /// <summary>
        /// Gets dates containing assigned values in an inclusive range.
        /// </summary>
        public IEnumerable<DateOnly> GetDatesWithData(
            DateOnly startDate,
            DateOnly endDate) =>
            EnumerateDates(DateInfoFlags.HasData, startDate, endDate);

        /// <summary>
        /// Gets a snapshot of all selected dates.
        /// </summary>
        public IEnumerable<DateOnly> GetSelectedDates() =>
            EnumerateDates(DateInfoFlags.IsSelected, null, null);

        /// <summary>
        /// Gets selected dates within an inclusive range.
        /// </summary>
        public IEnumerable<DateOnly> GetSelectedDates(
            DateOnly startDate,
            DateOnly endDate) =>
            EnumerateDates(DateInfoFlags.IsSelected, startDate, endDate);

        /// <summary>
        /// Gets a snapshot of dates and their assigned values.
        /// </summary>
        public IEnumerable<KeyValuePair<DateOnly, TDayItem>> GetDateValues()
        {
            return Read(() =>
            {
                var result =
                    new List<KeyValuePair<DateOnly, TDayItem>>();

                foreach (var pair in years)
                {
                    int yearNumber = pair.Key;
                    var year = pair.Value;
                    var firstDate = new DateOnly(yearNumber, 1, 1);

                    for (int day = 1;
                         day <= GetDaysInYear(yearNumber);
                         day++)
                    {
                        ref readonly var info = ref year.Days[day];

                        if (info.HasData)
                        {
                            result.Add(new(
                                firstDate.AddDays(day - 1),
                                info.Value));
                        }
                    }
                }

                result.Sort((a, b) => a.Key.CompareTo(b.Key));

                return result.ToArray();
            }) ?? Array.Empty<KeyValuePair<DateOnly, TDayItem>>();
        }

        /// <summary>
        /// Gets a snapshot of day values for the specified year.
        /// Returns null for invalid or unallocated years.
        /// </summary>
        public TDayItem[]? GetYearItems(int year)
        {
            if (!IsYearValid(year))
                return null;

            return Read(() =>
            {
                if (!years.TryGetValue(year, out var info))
                    return null;

                var result = new TDayItem[367];

                for (int day = 1; day <= 366; day++)
                {
                    if (info.Days[day].HasData)
                        result[day] = info.Days[day].Value;
                }

                return result;
            });
        }

        /// <summary>
        /// Determines whether any date contains assigned data.
        /// </summary>
        public bool HasAnyData() =>
            HasAny(DateInfoFlags.HasData);

        /// <summary>
        /// Determines whether any date is selected.
        /// </summary>
        public bool HasAnySelection() =>
            HasAny(DateInfoFlags.IsSelected);

        /// <summary>
        /// Determines whether storage exists for a year.
        /// </summary>
        public bool ContainsYear(int year)
        {
            if (!IsYearValid(year))
                return false;

            return Read(() => years.ContainsKey(year));
        }

        /// <summary>
        /// Clears all information for a year without removing its storage.
        /// </summary>
        public void ClearYear(int year)
        {
            if (!IsYearValid(year))
                return;

            Modify(() =>
            {
                if (!years.TryGetValue(year, out var info))
                    return ChangeFlags.None;

                ChangeFlags changes = ChangeFlags.None;

                if (info.HasData)
                    changes |= ChangeFlags.YearInfo;

                for (int day = 1; day <= 366; day++)
                {
                    if (info.Days[day].HasData)
                        changes |= ChangeFlags.DateInfo;

                    if (info.Days[day].IsSelected)
                        changes |= ChangeFlags.Selection;
                }

                info.Value = default!;
                info.HasData = false;
                Array.Clear(info.Days);

                return changes;
            });
        }

        /// <summary>
        /// Removes a year and all its associated information.
        /// </summary>
        public bool RemoveYear(int year)
        {
            if (!IsYearValid(year))
                return false;

            bool removed = false;

            Modify(() =>
            {
                if (!years.Remove(year, out var info))
                    return ChangeFlags.None;

                removed = true;

                ChangeFlags changes = ChangeFlags.YearInfo;

                for (int day = 1; day <= 366; day++)
                {
                    if (info.Days[day].HasData)
                        changes |= ChangeFlags.DateInfo;

                    if (info.Days[day].IsSelected)
                        changes |= ChangeFlags.Selection;
                }

                return changes;
            });

            return removed;
        }

        /// <summary>
        /// Removes all stored years and their information.
        /// </summary>
        public void Clear()
        {
            Modify(() =>
            {
                if (years.Count == 0)
                    return ChangeFlags.None;

                ChangeFlags changes = ChangeFlags.YearInfo;

                foreach (var year in years.Values)
                {
                    for (int day = 1; day <= 366; day++)
                    {
                        if (year.Days[day].HasData)
                            changes |= ChangeFlags.DateInfo;

                        if (year.Days[day].IsSelected)
                            changes |= ChangeFlags.Selection;
                    }
                }

                years.Clear();

                return changes;
            });
        }

        /// <summary>
        /// Releases managed resources owned by the manager.
        /// </summary>
        protected override void DisposeManaged()
        {
            lock (syncRoot)
            {
                years.Clear();

                updateCount = 0;
                pendingChanges = ChangeFlags.None;

                YearInfoChanged = null;
                DateInfoChanged = null;
                SelectionChanged = null;
            }

            base.DisposeManaged();
        }

        private TResult Read<TResult>(Func<TResult> action)
        {
            lock (syncRoot)
            {
                if (DisposingOrDisposed)
                    return default!;

                return action();
            }
        }

        private void Modify(Func<ChangeFlags> action)
        {
            ChangeFlags immediateChanges;

            lock (syncRoot)
            {
                if (DisposingOrDisposed)
                    return;

                ChangeFlags changes = action();

                immediateChanges = RegisterChanges(changes);
            }

            RaiseChanged(immediateChanges);
        }

        private ChangeFlags RegisterChanges(ChangeFlags changes)
        {
            // Called only while holding syncRoot.
            if (changes == ChangeFlags.None)
                return ChangeFlags.None;

            if (updateCount > 0)
            {
                pendingChanges |= changes;
                return ChangeFlags.None;
            }

            return changes;
        }

        private void RaiseChanged(ChangeFlags changes)
        {
            if (changes == ChangeFlags.None || DisposingOrDisposed)
                return;

            if ((changes & ChangeFlags.YearInfo) != 0)
            {
                if (DisposingOrDisposed)
                    return;

                YearInfoChanged?.Invoke(this, EventArgs.Empty);
            }

            if ((changes & ChangeFlags.DateInfo) != 0)
            {
                if (DisposingOrDisposed)
                    return;

                DateInfoChanged?.Invoke(this, EventArgs.Empty);
            }

            if ((changes & ChangeFlags.Selection) != 0)
            {
                if (DisposingOrDisposed)
                    return;

                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private YearInfo GetOrCreateYear(int year)
        {
            // Called only while holding syncRoot.
            if (!years.TryGetValue(year, out var info))
            {
                info = new YearInfo();
                years.Add(year, info);
            }

            return info;
        }

        private DateOnly[] EnumerateDates(
            DateInfoFlags flag,
            DateOnly? startDate,
            DateOnly? endDate)
        {
            if (startDate > endDate)
                return [];

            return Read(() =>
            {
                var result = new List<DateOnly>();

                foreach (var pair in years)
                {
                    int yearNumber = pair.Key;

                    if (startDate.HasValue &&
                        yearNumber < startDate.Value.Year)
                        continue;

                    if (endDate.HasValue &&
                        yearNumber > endDate.Value.Year)
                        continue;

                    int firstDay =
                        startDate.HasValue &&
                        yearNumber == startDate.Value.Year
                            ? startDate.Value.DayOfYear
                            : 1;

                    int lastDay =
                        endDate.HasValue &&
                        yearNumber == endDate.Value.Year
                            ? endDate.Value.DayOfYear
                            : GetDaysInYear(yearNumber);

                    var firstDate = new DateOnly(yearNumber, 1, 1);

                    for (int day = firstDay; day <= lastDay; day++)
                    {
                        if ((pair.Value.Days[day].Flags & flag) != 0)
                        {
                            result.Add(firstDate.AddDays(day - 1));
                        }
                    }
                }

                result.Sort();
                return result.ToArray();
            }) ?? Array.Empty<DateOnly>();
        }

        private int CountDates(DateInfoFlags flag)
        {
            return Read(() =>
            {
                int count = 0;

                foreach (var year in years.Values)
                {
                    for (int day = 1; day <= 366; day++)
                    {
                        if ((year.Days[day].Flags & flag) != 0)
                            count++;
                    }
                }

                return count;
            });
        }

        private bool HasAny(DateInfoFlags flag)
        {
            return Read(() =>
            {
                foreach (var year in years.Values)
                {
                    for (int day = 1; day <= 366; day++)
                    {
                        if ((year.Days[day].Flags & flag) != 0)
                            return true;
                    }
                }

                return false;
            });
        }

        private static void SetSelectionFlag(
            ref DayInfo info,
            bool selected)
        {
            if (selected)
                info.Flags |= DateInfoFlags.IsSelected;
            else
                info.Flags &= ~DateInfoFlags.IsSelected;
        }

        private static int GetDaysInYear(int year) =>
            DateTime.IsLeapYear(year) ? 366 : 365;

        private static bool IsYearValid(int year) =>
            year is >= 1 and <= 9999;
    }
}
