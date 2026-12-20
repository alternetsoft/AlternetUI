#:property TargetFramework=net10.0
#:property Nullable=enable
#:property ImplicitUsings=enable
#:package xunit.v3@3.2.1
#:package xunit.v3.runner.inproc.console@3.2.1
#:project ../../Alternet.UI.Common/Alternet.UI.Common.csproj

using Xunit;
using Xunit.Runner.InProc.SystemConsole;
using Alternet.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

// Run all xUnit tests in the current assembly.
return await ConsoleRunner.Run(args);


public class DateInfoManagerTests
{
    private static readonly DateOnly Date1 = new(2026, 12, 20);
    private static readonly DateOnly Date2 = new(2026, 12, 21);
    private static readonly DateOnly Date3 = new(2027, 1, 1);

    private static DateInfoManager<string, int> CreateManager()
    {
        return new DateInfoManager<string, int>();
    }

    [Fact]
    public void NewManager_IsEmpty()
    {
        using var manager = CreateManager();

        Assert.Equal(0, manager.YearCount);
        Assert.Equal(0, manager.DataCount);
        Assert.Equal(0, manager.SelectedCount);

        Assert.Null(manager.GetMinYear());
        Assert.Null(manager.GetMaxYear());

        Assert.Empty(manager.Years);
        Assert.Empty(manager.GetDatesWithData());
        Assert.Empty(manager.GetSelectedDates());
        Assert.Empty(manager.GetDateValues());

        Assert.False(manager.HasAnyData());
        Assert.False(manager.HasAnySelection());
    }

    [Fact]
    public void DayIndexer_SetAndGet_Works()
    {
        using var manager = CreateManager();

        manager[Date1] = 100;
        manager[Date2] = 200;

        Assert.Equal(100, manager[Date1]);
        Assert.Equal(200, manager[Date2]);

        Assert.Equal(0, manager[new DateOnly(2026, 12, 22)]);

        Assert.Equal(1, manager.YearCount);
        Assert.Equal(2, manager.DataCount);
    }

    [Fact]
    public void DayIndexer_DefaultValue_IsStillData()
    {
        using var manager = CreateManager();

        manager[Date1] = default;

        Assert.True(manager.ContainsDate(Date1));
        Assert.True(manager.TryGetValue(Date1, out int value));

        Assert.Equal(0, value);
        Assert.Equal(1, manager.DataCount);
    }

    [Fact]
    public void TryGetValue_UnassignedDate_ReturnsFalse()
    {
        using var manager = CreateManager();

        Assert.False(manager.TryGetValue(Date1, out int value));
        Assert.Equal(0, value);

        Assert.False(manager.ContainsDate(Date1));
        Assert.Equal(0, manager.YearCount);
    }

    [Fact]
    public void TryGetValue_WithSelection_ReturnsConsistentInformation()
    {
        using var manager = CreateManager();

        manager[Date1] = 123;
        manager.Select(Date1);

        Assert.True(manager.TryGetValue(
            Date1,
            out int value,
            out bool selected));

        Assert.Equal(123, value);
        Assert.True(selected);

        var info = manager.GetDateInfo(Date1);

        Assert.True(info.HasData);
        Assert.True(info.IsSelected);
        Assert.Equal(123, info.Value);
    }

    [Fact]
    public void YearIndexer_SetAndGet_Works()
    {
        using var manager = CreateManager();

        manager[2026] = "Year 2026";
        manager[2027] = "Year 2027";

        Assert.Equal("Year 2026", manager[2026]);
        Assert.Equal("Year 2027", manager[2027]);

        Assert.Equal(2, manager.YearCount);

        Assert.True(manager.TryGetYearValue(2026, out var value));
        Assert.Equal("Year 2026", value);
    }

    [Fact]
    public void YearIndexer_NullValue_IsStillData()
    {
        using var manager = CreateManager();

        manager[2026] = null!;

        Assert.True(manager.TryGetYearValue(2026, out var value));
        Assert.Null(value);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(10000)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void InvalidYear_IsIgnored(int year)
    {
        using var manager = CreateManager();

        manager[year] = "Invalid";
        manager.SetYearValue(year, "Invalid");

        Assert.Null(manager[year]);

        Assert.False(manager.TryGetYearValue(year, out _));
        Assert.False(manager.ContainsYear(year));
        Assert.False(manager.RemoveYearValue(year));
        Assert.False(manager.RemoveYear(year));

        manager.ClearYear(year);

        Assert.Null(manager.GetYearItems(year));
        Assert.Empty(manager.GetDatesWithData(year));

        Assert.Equal(0, manager.YearCount);
    }

    [Fact]
    public void GetMinYearAndGetMaxYear_ReturnStorageBoundaries()
    {
        using var manager = CreateManager();

        manager[2030] = "2030";
        manager[2020] = "2020";
        manager[2026] = "2026";

        Assert.Equal(2020, manager.GetMinYear());
        Assert.Equal(2030, manager.GetMaxYear());

        Assert.Equal(new[] { 2020, 2026, 2030 }, manager.Years);

        manager.RemoveYear(2020);

        Assert.Equal(2026, manager.GetMinYear());

        manager.Clear();

        Assert.Null(manager.GetMinYear());
        Assert.Null(manager.GetMaxYear());
    }

    [Fact]
    public void LeapYear_Day366_IsStoredCorrectly()
    {
        using var manager = CreateManager();

        var leapDate = new DateOnly(2028, 12, 31);
        var nextDate = new DateOnly(2029, 1, 1);

        manager[leapDate] = 366;
        manager[nextDate] = 1;

        Assert.Equal(366, manager[leapDate]);
        Assert.Equal(1, manager[nextDate]);

        Assert.Equal(2, manager.YearCount);
        Assert.Equal(2, manager.DataCount);

        Assert.Equal(
            new[] { leapDate, nextDate },
            manager.GetDatesWithData());
    }

    [Fact]
    public void Selection_IsIndependentOfData()
    {
        using var manager = CreateManager();

        manager.Select(Date1);

        Assert.True(manager.IsSelected(Date1));
        Assert.True(manager.GetSelected(Date1));

        Assert.False(manager.ContainsDate(Date1));
        Assert.False(manager.HasAnyData());

        Assert.True(manager.HasAnySelection());
        Assert.Equal(1, manager.SelectedCount);

        manager[Date1] = 100;

        Assert.True(manager.IsSelected(Date1));
        Assert.True(manager.ContainsDate(Date1));
    }

    [Fact]
    public void SelectAndUnselect_Work()
    {
        using var manager = CreateManager();

        manager.Select(Date1);

        Assert.True(manager.IsSelected(Date1));

        manager.Unselect(Date1);

        Assert.False(manager.IsSelected(Date1));
        Assert.Equal(0, manager.SelectedCount);
    }

    [Fact]
    public void ToggleSelected_ReturnsNewState()
    {
        using var manager = CreateManager();

        Assert.True(manager.ToggleSelected(Date1));
        Assert.True(manager.IsSelected(Date1));

        Assert.False(manager.ToggleSelected(Date1));
        Assert.False(manager.IsSelected(Date1));
    }

    [Fact]
    public void SetSelected_Range_IsInclusive()
    {
        using var manager = CreateManager();

        var start = new DateOnly(2026, 12, 30);
        var end = new DateOnly(2027, 1, 2);

        manager.SetSelected(start, end, true);

        var expected = new[]
        {
            new DateOnly(2026, 12, 30),
            new DateOnly(2026, 12, 31),
            new DateOnly(2027, 1, 1),
            new DateOnly(2027, 1, 2),
        };

        Assert.Equal(expected, manager.GetSelectedDates());
        Assert.Equal(4, manager.SelectedCount);

        manager.SetSelected(start, end, false);

        Assert.Empty(manager.GetSelectedDates());
        Assert.Equal(0, manager.SelectedCount);
    }

    [Fact]
    public void SetSelected_ReversedRange_DoesNothing()
    {
        using var manager = CreateManager();

        manager.SetSelected(Date2, Date1, true);

        Assert.Empty(manager.GetSelectedDates());
        Assert.Equal(0, manager.YearCount);
    }

    [Fact]
    public void SetSelected_Collection_SupportsNoncontiguousDates()
    {
        using var manager = CreateManager();

        var dates = new[]
        {
            Date1,
            Date3,
            Date1.AddDays(10),
        };

        manager.SetSelected(dates, true);

        Assert.Equal(
            dates.OrderBy(x => x),
            manager.GetSelectedDates());

        manager.SetSelected(dates, false);

        Assert.Empty(manager.GetSelectedDates());
    }

    [Fact]
    public void SetSelected_DuplicateDates_DoesNotDuplicateSelection()
    {
        using var manager = CreateManager();

        manager.SetSelected(
            new[] { Date1, Date1, Date1 },
            true);

        Assert.Equal(1, manager.SelectedCount);
        Assert.Equal(new[] { Date1 }, manager.GetSelectedDates());
    }

    [Fact]
    public void ClearSelection_PreservesData()
    {
        using var manager = CreateManager();

        manager[Date1] = 100;
        manager[Date2] = 200;

        manager.Select(Date1);
        manager.Select(Date2);

        manager.ClearSelection();

        Assert.Equal(0, manager.SelectedCount);
        Assert.Equal(2, manager.DataCount);

        Assert.Equal(100, manager[Date1]);
        Assert.Equal(200, manager[Date2]);
    }

    [Fact]
    public void ClearSelection_Range_OnlyAffectsSpecifiedDates()
    {
        using var manager = CreateManager();

        manager.SetSelected(
            Date1,
            Date1.AddDays(5),
            true);

        manager.ClearSelection(Date1.AddDays(1), Date1.AddDays(3));

        Assert.Equal(
            new[]
            {
                Date1,
                Date1.AddDays(4),
                Date1.AddDays(5),
            },
            manager.GetSelectedDates());
    }

    [Fact]
    public void RemoveValue_PreservesSelection()
    {
        using var manager = CreateManager();

        manager[Date1] = 100;
        manager.Select(Date1);

        Assert.True(manager.RemoveValue(Date1));
        Assert.False(manager.RemoveValue(Date1));

        Assert.False(manager.ContainsDate(Date1));
        Assert.True(manager.IsSelected(Date1));
    }

    [Fact]
    public void ClearDate_RemovesDataAndSelection()
    {
        using var manager = CreateManager();

        manager[Date1] = 100;
        manager.Select(Date1);

        manager.ClearDate(Date1);

        Assert.False(manager.ContainsDate(Date1));
        Assert.False(manager.IsSelected(Date1));

        Assert.Equal(0, manager.DataCount);
        Assert.Equal(0, manager.SelectedCount);
    }

    [Fact]
    public void ClearData_PreservesSelection()
    {
        using var manager = CreateManager();

        manager[2026] = "Year";
        manager[Date1] = 100;
        manager.Select(Date1);

        manager.ClearData();

        Assert.False(manager.TryGetYearValue(2026, out _));
        Assert.False(manager.ContainsDate(Date1));

        Assert.True(manager.IsSelected(Date1));
        Assert.Equal(1, manager.YearCount);
    }

    [Fact]
    public void ClearYear_PreservesYearStorage()
    {
        using var manager = CreateManager();

        manager[2026] = "Year";
        manager[Date1] = 100;
        manager.Select(Date1);

        manager.ClearYear(2026);

        Assert.True(manager.ContainsYear(2026));

        Assert.False(manager.TryGetYearValue(2026, out _));
        Assert.False(manager.ContainsDate(Date1));
        Assert.False(manager.IsSelected(Date1));

        Assert.Equal(1, manager.YearCount);
    }

    [Fact]
    public void RemoveYear_RemovesAllAssociatedInformation()
    {
        using var manager = CreateManager();

        manager[2026] = "Year";
        manager[Date1] = 100;
        manager.Select(Date1);

        Assert.True(manager.RemoveYear(2026));
        Assert.False(manager.RemoveYear(2026));

        Assert.False(manager.ContainsYear(2026));

        Assert.Equal(0, manager.YearCount);
        Assert.Equal(0, manager.DataCount);
        Assert.Equal(0, manager.SelectedCount);
    }

    [Fact]
    public void GetDatesWithData_ReturnsSortedDates()
    {
        using var manager = CreateManager();

        manager[Date3] = 300;
        manager[Date2] = 200;
        manager[Date1] = 100;

        Assert.Equal(
            new[] { Date1, Date2, Date3 },
            manager.GetDatesWithData());

        Assert.Equal(
            new[] { Date1, Date2 },
            manager.GetDatesWithData(2026));

        Assert.Equal(
            new[] { Date2, Date3 },
            manager.GetDatesWithData(Date2, Date3));
    }

    [Fact]
    public void GetDateValues_ReturnsDatesAndValues()
    {
        using var manager = CreateManager();

        manager[Date2] = 200;
        manager[Date1] = 100;

        var values = manager.GetDateValues().ToArray();

        Assert.Equal(2, values.Length);

        Assert.Equal(Date1, values[0].Key);
        Assert.Equal(100, values[0].Value);

        Assert.Equal(Date2, values[1].Key);
        Assert.Equal(200, values[1].Value);
    }

    [Fact]
    public void GetYearItems_ReturnsCopy()
    {
        using var manager = CreateManager();

        manager[Date1] = 100;

        var items = manager.GetYearItems(2026);

        Assert.NotNull(items);
        Assert.Equal(367, items.Length);

        Assert.Equal(100, items[Date1.DayOfYear]);

        items[Date1.DayOfYear] = 999;

        Assert.Equal(100, manager[Date1]);
    }

    [Fact]
    public void Enumeration_ReturnsSnapshot()
    {
        using var manager = CreateManager();

        manager[Date1] = 100;

        var snapshot = manager.GetDatesWithData().ToArray();

        manager[Date2] = 200;

        Assert.Equal(new[] { Date1 }, snapshot);

        Assert.Equal(
            new[] { Date1, Date2 },
            manager.GetDatesWithData());
    }

    [Fact]
    public void Events_AreRaisedForCorrespondingChanges()
    {
        using var manager = CreateManager();

        int yearChanged = 0;
        int dateChanged = 0;
        int selectionChanged = 0;

        manager.YearInfoChanged += (_, _) => yearChanged++;
        manager.DateInfoChanged += (_, _) => dateChanged++;
        manager.SelectionChanged += (_, _) => selectionChanged++;

        manager[2026] = "Year";
        manager[Date1] = 100;
        manager.Select(Date1);

        Assert.Equal(1, yearChanged);
        Assert.Equal(1, dateChanged);
        Assert.Equal(1, selectionChanged);
    }

    [Fact]
    public void SelectionChanged_IsNotRaisedForUnchangedSelection()
    {
        using var manager = CreateManager();

        int count = 0;

        manager.SelectionChanged += (_, _) => count++;

        manager.Select(Date1);
        manager.Select(Date1);
        manager.Unselect(Date1);
        manager.Unselect(Date1);

        Assert.Equal(2, count);
    }

    [Fact]
    public void BeginUpdate_SuppressesEventsUntilEndUpdate()
    {
        using var manager = CreateManager();

        int yearChanged = 0;
        int dateChanged = 0;
        int selectionChanged = 0;

        manager.YearInfoChanged += (_, _) => yearChanged++;
        manager.DateInfoChanged += (_, _) => dateChanged++;
        manager.SelectionChanged += (_, _) => selectionChanged++;

        manager.BeginUpdate();

        manager[2026] = "Year";
        manager[Date1] = 100;
        manager[Date2] = 200;
        manager.Select(Date1);
        manager.Select(Date2);

        Assert.Equal(0, yearChanged);
        Assert.Equal(0, dateChanged);
        Assert.Equal(0, selectionChanged);

        manager.EndUpdate(true);

        Assert.Equal(1, yearChanged);
        Assert.Equal(1, dateChanged);
        Assert.Equal(1, selectionChanged);
    }

    [Fact]
    public void NestedUpdates_RaiseEventsOnlyAfterOutermostEndUpdate()
    {
        using var manager = CreateManager();

        int count = 0;

        manager.DateInfoChanged += (_, _) => count++;

        manager.BeginUpdate();
        manager.BeginUpdate();

        manager[Date1] = 100;
        manager[Date2] = 200;

        manager.EndUpdate(true);

        Assert.Equal(0, count);

        manager.EndUpdate(true);

        Assert.Equal(1, count);
    }

    [Fact]
    public void EndUpdateFalse_DiscardsPendingNotifications()
    {
        using var manager = CreateManager();

        int count = 0;

        manager.DateInfoChanged += (_, _) => count++;

        manager.BeginUpdate();

        manager[Date1] = 100;

        manager.EndUpdate(false);

        Assert.Equal(0, count);

        // The actual data changes remain.
        Assert.Equal(100, manager[Date1]);
    }

    [Fact]
    public void Events_CanAccessManagerWithoutDeadlock()
    {
        using var manager = CreateManager();

        bool callbackExecuted = false;

        manager.DateInfoChanged += (_, _) =>
        {
            callbackExecuted = true;

            Assert.True(manager.ContainsDate(Date1));
            Assert.Equal(100, manager[Date1]);
        };

        manager[Date1] = 100;

        Assert.True(callbackExecuted);
    }

    [Fact]
    public void ConcurrentWrites_ToDifferentDates_PreserveAllValues()
    {
        using var manager = CreateManager();

        var start = new DateOnly(2026, 1, 1);

        Parallel.For(0, 365, i =>
        {
            manager[start.AddDays(i)] = i + 1;
        });

        Assert.Equal(365, manager.DataCount);

        for (int i = 0; i < 365; i++)
        {
            Assert.Equal(
                i + 1,
                manager[start.AddDays(i)]);
        }
    }

    [Fact]
    public void ConcurrentToggleSelected_IsAtomic()
    {
        using var manager = CreateManager();

        const int iterations = 1000;

        Parallel.For(0, iterations, _ =>
        {
            manager.ToggleSelected(Date1);
        });

        // An even number of toggles restores the initial state.
        Assert.False(manager.IsSelected(Date1));
        Assert.Equal(0, manager.SelectedCount);
    }

    [Fact]
    public void ConcurrentReadsAndWrites_DoNotCorruptStorage()
    {
        using var manager = CreateManager();

        var start = new DateOnly(2026, 1, 1);

        Parallel.For(0, 1000, i =>
        {
            var date = start.AddDays(i % 365);

            manager[date] = i;
            manager.Select(date);

            _ = manager.GetDateInfo(date);
            _ = manager.GetDatesWithData().ToArray();
            _ = manager.GetSelectedDates().ToArray();
        });

        Assert.Equal(365, manager.DataCount);
        Assert.Equal(365, manager.SelectedCount);
    }

    [Fact]
    public void Dispose_ClearsStorageAndIgnoresFurtherOperations()
    {
        var manager = CreateManager();

        manager[2026] = "Year";
        manager[Date1] = 100;
        manager.Select(Date1);

        manager.Dispose();

        Assert.Equal(0, manager.YearCount);
        Assert.Equal(0, manager.DataCount);
        Assert.Equal(0, manager.SelectedCount);

        Assert.Null(manager.GetMinYear());
        Assert.Null(manager.GetMaxYear());

        Assert.False(manager.ContainsYear(2026));
        Assert.False(manager.ContainsDate(Date1));
        Assert.False(manager.IsSelected(Date1));

        Assert.Empty(manager.GetDatesWithData());
        Assert.Empty(manager.GetSelectedDates());

        manager[2026] = "New year";
        manager[Date1] = 200;
        manager.Select(Date1);

        Assert.Equal(0, manager.YearCount);
    }
}