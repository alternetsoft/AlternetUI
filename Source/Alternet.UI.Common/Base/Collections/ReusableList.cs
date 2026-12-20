using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a collection that reuses the indices of removed items
    /// without shifting the remaining items.
    /// </summary>
    /// <typeparam name="TItem">The type of items in the collection.</typeparam>
    /// <remarks>
    /// Removed items are placed in an internal free list, allowing their indices
    /// to be reused when new items are added. Indices of other active items
    /// remain unchanged.
    /// </remarks>
    public class ReusableList<TItem>
    {
        private struct Slot
        {
            private const int ActiveSlot = -2;

            public TItem Item;
            public int NextFree;

            public bool IsFree
            {
                readonly get => NextFree != ActiveSlot;
                set
                {
                    if (!value)
                        NextFree = ActiveSlot;
                    else if (NextFree == ActiveSlot)
                        NextFree = -1;
                }
            }

            public Slot(TItem item)
            {
                Item = item;
                NextFree = ActiveSlot;
            }
        }

        private readonly List<Slot> items;
        private int firstFree = -1;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReusableList{TItem}"/> class.
        /// </summary>
        public ReusableList()
        {
            items = new List<Slot>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReusableList{TItem}"/>
        /// class with the specified initial capacity.
        /// </summary>
        /// <param name="capacity">
        /// The initial number of slots that the collection can accommodate
        /// without resizing. If the value is less than or equal to zero,
        /// the collection is initialized without preallocating storage.
        /// </param>
        public ReusableList(int capacity)
        {
            items = capacity > 0
                ? new List<Slot>(capacity)
                : new List<Slot>();
        }

        /// <summary>
        /// Gets the number of slots currently available for reuse.
        /// </summary>
        public int FreeCount => SlotCount - Count;

        /// <summary>
        /// Gets the number of active items in the collection.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// Gets the total number of slots that can be stored without
        /// resizing the internal collection.
        /// </summary>
        public int Capacity => items.Capacity;

        /// <summary>
        /// Gets the number of allocated slots, including those available for reuse.
        /// </summary>
        public int SlotCount => items.Count;

        /// <summary>
        /// Adds an item to the collection, reusing a previously removed
        /// item's index when available.
        /// </summary>
        /// <param name="item">The item to add.</param>
        /// <returns>The index at which the item was stored.</returns>
        public int Add(TItem item)
        {
            if (firstFree >= 0)
            {
                int index = firstFree;
                Slot slot = items[index];

                firstFree = slot.NextFree;
                items[index] = new Slot(item);

                Count++;
                return index;
            }

            items.Add(new Slot(item));
            Count++;
            return items.Count - 1;
        }

        /// <summary>
        /// Attempts to remove the item at the specified index.
        /// </summary>
        /// <param name="index">The index of the item to remove.</param>
        /// <param name="item">
        /// When this method returns, contains the removed item if successful;
        /// otherwise, the default value of <typeparamref name="TItem"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if the item was removed;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        public bool TryRemoveAt(int index, out TItem item)
        {
            if (!IsValidIndex(index))
            {
                item = default!;
                return false;
            }

            item = items[index].Item;

            items[index] = new Slot
            {
                Item = default!,
                IsFree = true,
                NextFree = firstFree,
            };

            firstFree = index;
            Count--;

            return true;
        }

        /// <summary>
        /// Attempts to remove the item at the specified index.
        /// </summary>
        /// <param name="index">The index of the item to remove.</param>
        /// <returns>
        /// <see langword="true"/> if the item was removed;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        public bool TryRemoveAt(int index)
        {
            return TryRemoveAt(index, out _);
        }

        /// <summary>
        /// Attempts to retrieve the item at the specified index.
        /// </summary>
        /// <param name="index">The index of the item to retrieve.</param>
        /// <param name="item">
        /// When this method returns, contains the item if the index is valid;
        /// otherwise, the default value of <typeparamref name="TItem"/>.
        /// </param>
        /// <returns>
        /// <see langword="true"/> if an active item exists at the specified index;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        public bool TryGet(int index, out TItem item)
        {
            if (IsValidIndex(index))
            {
                item = items[index].Item;
                return true;
            }

            item = default!;
            return false;
        }

        /// <summary>
        /// Attempts to replace the item at the specified index.
        /// </summary>
        /// <param name="index">The index of the item to replace.</param>
        /// <param name="item">The new item value.</param>
        /// <returns>
        /// <see langword="true"/> if the item was replaced;
        /// otherwise, <see langword="false"/> if the index is invalid
        /// or refers to a removed item.
        /// </returns>
        public bool TrySet(int index, TItem item)
        {
            if (!IsValidIndex(index))
                return false;

            Slot slot = items[index];
            slot.Item = item;
            items[index] = slot;

            return true;
        }

        /// <summary>
        /// Determines whether the specified index refers to an active item.
        /// </summary>
        /// <param name="index">The index to validate.</param>
        /// <returns>
        /// <see langword="true"/> if the index refers to an active item;
        /// otherwise, <see langword="false"/>.
        /// </returns>
        public bool IsValidIndex(int index)
        {
            return index >= 0
                && index < items.Count
                && !items[index].IsFree;
        }

        /// <summary>
        /// Removes all items from the collection and resets the free list.
        /// </summary>
        /// <remarks>
        /// The allocated capacity of the internal collection is preserved.
        /// </remarks>
        public void Clear()
        {
            items.Clear();
            firstFree = -1;
            Count = 0;
        }

        /// <summary>
        /// Ensures that the collection can accommodate at least the specified
        /// number of slots without resizing its internal storage.
        /// </summary>
        /// <param name="capacity">
        /// The minimum required capacity. Values less than or equal to zero are ignored.
        /// </param>
        /// <returns>
        /// The current capacity of the collection, which may be greater than
        /// the requested capacity.
        /// </returns>
        public int EnsureCapacity(int capacity)
        {
            if (capacity > 0)
                items.EnsureCapacity(capacity);

            return items.Capacity;
        }
    }
}
