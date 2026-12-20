#:property TargetFramework=net10.0
#:property Nullable=enable
#:property ImplicitUsings=enable
#:package xunit.v3@3.2.1
#:package xunit.v3.runner.inproc.console@3.2.1
#:project ../../Alternet.UI.Common/Alternet.UI.Common.csproj

using Xunit;
using Xunit.Runner.InProc.SystemConsole;
using Alternet.UI;

// Run all xUnit tests in the current assembly.
return await ConsoleRunner.Run(args);

public class ReusableListTests
{
    [Fact]
    public void NewList_IsEmpty()
    {
        var list = new ReusableList<string>();

        Assert.Equal(0, list.Count);
        Assert.Equal(0, list.SlotCount);
        Assert.False(list.IsValidIndex(0));
    }

    [Fact]
    public void Add_AssignsSequentialIndices()
    {
        var list = new ReusableList<string>();

        Assert.Equal(0, list.Add("A"));
        Assert.Equal(1, list.Add("B"));
        Assert.Equal(2, list.Add("C"));

        Assert.Equal(3, list.Count);
        Assert.Equal(3, list.SlotCount);
    }

    [Fact]
    public void Add_ReusesRemovedIndicesInLifoOrder()
    {
        var list = new ReusableList<string>();

        list.Add("A");
        list.Add("B");
        list.Add("C");
        list.Add("D");

        Assert.True(list.TryRemoveAt(1));
        Assert.True(list.TryRemoveAt(3));

        Assert.Equal(3, list.Add("E"));
        Assert.Equal(1, list.Add("F"));

        Assert.Equal(4, list.Count);
        Assert.Equal(4, list.SlotCount);

        Assert.True(list.TryGet(3, out var item3));
        Assert.Equal("E", item3);

        Assert.True(list.TryGet(1, out var item1));
        Assert.Equal("F", item1);
    }

    [Fact]
    public void RemoveLastItem_ReusesItsIndex()
    {
        var list = new ReusableList<string>();

        list.Add("A");
        list.Add("B");

        Assert.True(list.TryRemoveAt(1));

        Assert.Equal(1, list.Count);
        Assert.Equal(2, list.SlotCount);

        Assert.Equal(1, list.Add("C"));
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void TryRemoveAt_ReturnsRemovedItem()
    {
        var list = new ReusableList<string>();

        int index = list.Add("A");

        Assert.True(list.TryRemoveAt(index, out var item));
        Assert.Equal("A", item);

        Assert.Equal(0, list.Count);
        Assert.False(list.IsValidIndex(index));
    }

    [Fact]
    public void TryRemoveAt_RejectsInvalidIndices()
    {
        var list = new ReusableList<string>();

        list.Add("A");

        Assert.False(list.TryRemoveAt(-1));
        Assert.False(list.TryRemoveAt(1));
        Assert.False(list.TryRemoveAt(int.MaxValue));

        Assert.Equal(1, list.Count);
    }

    [Fact]
    public void TryRemoveAt_RejectsRepeatedRemoval()
    {
        var list = new ReusableList<string>();

        int index = list.Add("A");

        Assert.True(list.TryRemoveAt(index));
        Assert.False(list.TryRemoveAt(index));

        Assert.Equal(0, list.Count);
        Assert.Equal(1, list.SlotCount);

        // Repeated removal must not corrupt the free list.
        Assert.Equal(index, list.Add("B"));
        Assert.Equal(1, list.Add("C"));
    }

    [Fact]
    public void TryGet_ReturnsCorrectItems()
    {
        var list = new ReusableList<string>();

        list.Add("A");
        list.Add("B");

        Assert.True(list.TryGet(0, out var first));
        Assert.Equal("A", first);

        Assert.True(list.TryGet(1, out var second));
        Assert.Equal("B", second);
    }

    [Fact]
    public void TryGet_ReturnsFalseForInvalidOrRemovedIndices()
    {
        var list = new ReusableList<string>();

        list.Add("A");
        list.Add("B");
        list.TryRemoveAt(0);

        Assert.False(list.TryGet(-1, out _));
        Assert.False(list.TryGet(0, out var removed));
        Assert.Null(removed);
        Assert.False(list.TryGet(2, out _));
    }

    [Fact]
    public void TrySet_UpdatesExistingItem()
    {
        var list = new ReusableList<string>();

        int index = list.Add("A");

        Assert.True(list.TrySet(index, "B"));

        Assert.True(list.TryGet(index, out var item));
        Assert.Equal("B", item);
        Assert.Equal(1, list.Count);
    }

    [Fact]
    public void TrySet_RejectsInvalidOrRemovedIndices()
    {
        var list = new ReusableList<string>();

        int index = list.Add("A");
        list.TryRemoveAt(index);

        Assert.False(list.TrySet(index, "B"));
        Assert.False(list.TrySet(-1, "C"));
        Assert.False(list.TrySet(10, "D"));

        Assert.Equal(0, list.Count);
    }

    [Fact]
    public void Add_AllowsNullAndDefaultValues()
    {
        var list = new ReusableList<string?>();

        int index = list.Add(null);

        Assert.True(list.TryGet(index, out var item));
        Assert.Null(item);

        Assert.True(list.TryRemoveAt(index, out item));
        Assert.Null(item);

        Assert.Equal(index, list.Add("A"));
    }

    [Fact]
    public void Clear_RemovesAllItemsAndResetsIndices()
    {
        var list = new ReusableList<string>(100);

        list.Add("A");
        list.Add("B");
        list.Add("C");

        list.TryRemoveAt(1);

        int capacity = list.Capacity;

        list.Clear();

        Assert.Equal(0, list.Count);
        Assert.Equal(0, list.SlotCount);
        Assert.Equal(capacity, list.Capacity);

        Assert.False(list.IsValidIndex(0));
        Assert.Equal(0, list.Add("D"));
    }

    [Theory]
    [InlineData(-10)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100)]
    public void Constructor_AcceptsAnyCapacity(int capacity)
    {
        var list = new ReusableList<int>(capacity);

        Assert.Equal(0, list.Count);
        Assert.Equal(0, list.SlotCount);

        if (capacity > 0)
            Assert.True(list.Capacity >= capacity);
    }

    [Fact]
    public void EnsureCapacity_ReservesStorageWithoutAddingSlots()
    {
        var list = new ReusableList<int>();

        int capacity = list.EnsureCapacity(100);

        Assert.True(capacity >= 100);
        Assert.Equal(capacity, list.Capacity);
        Assert.Equal(0, list.Count);
        Assert.Equal(0, list.SlotCount);

        Assert.Equal(0, list.Add(123));
    }

    [Fact]
    public void EnsureCapacity_DoesNotReduceCapacity()
    {
        var list = new ReusableList<int>(100);

        int originalCapacity = list.Capacity;

        Assert.Equal(originalCapacity, list.EnsureCapacity(10));
        Assert.Equal(originalCapacity, list.EnsureCapacity(0));
        Assert.Equal(originalCapacity, list.EnsureCapacity(-10));
    }

    [Fact]
    public void Remove_DoesNotChangeOtherIndices()
    {
        var list = new ReusableList<string>();

        int a = list.Add("A");
        int b = list.Add("B");
        int c = list.Add("C");

        list.TryRemoveAt(b);

        Assert.True(list.TryGet(a, out var first));
        Assert.Equal("A", first);

        Assert.True(list.TryGet(c, out var third));
        Assert.Equal("C", third);

        Assert.False(list.IsValidIndex(b));
    }

    [Fact]
    public void MultipleRemovals_DoNotCorruptFreeList()
    {
        var list = new ReusableList<int>();

        for (int i = 0; i < 100; i++)
            list.Add(i);

        for (int i = 0; i < 100; i += 2)
            Assert.True(list.TryRemoveAt(i));

        Assert.Equal(50, list.Count);
        Assert.Equal(100, list.SlotCount);

        for (int i = 0; i < 50; i++)
            list.Add(100 + i);

        Assert.Equal(100, list.Count);
        Assert.Equal(100, list.SlotCount);

        for (int i = 0; i < 100; i++)
            Assert.True(list.IsValidIndex(i));

        // Verify that the original odd-indexed items were preserved.
        for (int i = 1; i < 100; i += 2)
        {
            Assert.True(list.TryGet(i, out int value));
            Assert.Equal(i, value);
        }
    }

    [Fact]
    public void RepeatedAddRemove_ReusesSingleSlot()
    {
        var list = new ReusableList<int>();

        for (int i = 0; i < 10000; i++)
        {
            int index = list.Add(i);

            Assert.Equal(0, index);
            Assert.Equal(1, list.Count);

            Assert.True(list.TryRemoveAt(index));

            Assert.Equal(0, list.Count);
        }

        Assert.Equal(1, list.SlotCount);
    }

    [Fact]
    public void RemoveAll_ThenAdd_ReusesExistingSlots()
    {
        var list = new ReusableList<int>();

        for (int i = 0; i < 100; i++)
            list.Add(i);

        for (int i = 0; i < 100; i++)
            Assert.True(list.TryRemoveAt(i));

        Assert.Equal(0, list.Count);
        Assert.Equal(100, list.SlotCount);

        for (int i = 0; i < 100; i++)
            list.Add(i);

        Assert.Equal(100, list.Count);
        Assert.Equal(100, list.SlotCount);
    }
}