using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Alternet.UI
{
    /// <summary>
    /// Adds additional functionality to the <see cref="ConcurrentDictionary{TKey,TValue}"/>.
    /// </summary>
    /// <typeparam name="TKey">The type of the keys in the dictionary.</typeparam>
    /// <typeparam name="TValue">The type of the values in the dictionary.</typeparam>
    public class BaseDictionary<TKey, TValue> : ConcurrentDictionary<TKey, TValue>
        where TKey : notnull
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDictionary{TKey, TValue}"/>
        /// class that is empty, has the default concurrency level, has the default initial capacity,
        /// and uses the default equality comparer for the key type.
        /// </summary>
        public BaseDictionary()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDictionary{TKey, TValue}"/>
        /// class that contains elements copied from the specified collection
        /// and uses the default equality comparer for the key type.
        /// </summary>
        /// <param name="collection">The collection whose elements are copied to the new dictionary.</param>
        public BaseDictionary(IEnumerable<KeyValuePair<TKey, TValue>> collection)
            : base(collection)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDictionary{TKey, TValue}"/>
        /// class that is empty, has the default concurrency level, has the default initial capacity,
        /// and uses the specified equality comparer for the key type.
        /// </summary>
        /// <param name="comparer">The equality comparer to use for the key type.</param>
        public BaseDictionary(IEqualityComparer<TKey>? comparer)
            : base(comparer)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDictionary{TKey, TValue}"/>
        /// class that contains elements copied from the specified collection and uses
        /// the specified equality comparer for the key type.
        /// </summary>
        /// <param name="collection">The collection whose elements are copied to the new dictionary.</param>
        /// <param name="comparer">The equality comparer to use for the key type.</param>
        public BaseDictionary(IEnumerable<KeyValuePair<TKey, TValue>> collection, IEqualityComparer<TKey>? comparer)
            : base(collection, comparer)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDictionary{TKey, TValue}"/>
        /// class that is empty, has the specified concurrency level, and has the specified initial capacity.
        /// </summary>
        /// <param name="concurrencyLevel">The concurrency level.</param>
        /// <param name="capacity">The initial capacity.</param>
        public BaseDictionary(int concurrencyLevel, int capacity)
            : base(concurrencyLevel, capacity)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDictionary{TKey, TValue}"/>
        /// class that contains elements copied from the specified collection and uses
        /// the specified equality comparer for the key type.
        /// </summary>
        /// <param name="concurrencyLevel">The concurrency level.</param>
        /// <param name="collection">The collection whose elements are copied to the new dictionary.</param>
        /// <param name="comparer">The equality comparer to use for the key type.</param>
        public BaseDictionary(
            int concurrencyLevel,
            IEnumerable<KeyValuePair<TKey, TValue>> collection,
            IEqualityComparer<TKey>? comparer)
            : base(concurrencyLevel, collection, comparer)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDictionary{TKey, TValue}"/>
        /// class that is empty, has the specified concurrency level, and has the specified initial capacity.
        /// </summary>
        /// <param name="concurrencyLevel">The concurrency level.</param>
        /// <param name="capacity">The initial capacity.</param>
        /// <param name="comparer">The equality comparer to use for the key type.</param>
        public BaseDictionary(int concurrencyLevel, int capacity, IEqualityComparer<TKey>? comparer)
            : base(concurrencyLevel, capacity, comparer)
        {
        }

        /// <summary>
        /// Gets the value associated with the specified key.
        /// If the <paramref name="key"/> is not found in the dictionary,
        /// it is added there with the value provided by <paramref name="func"/>.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <param name="func">Value provider function.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TValue GetOrCreate(TKey key, Func<TValue> func)
        {
            return GetOrAdd(key, (k) => func());
        }

        /// <summary>
        /// Adds the specified key and value pair to the dictionary or updates value if
        /// key is already added.
        /// </summary>
        /// <param name="key">The key of the element to add.</param>
        /// <param name="value">The value of the element to add.
        /// The value can be null for reference types.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Add(TKey key, TValue value)
        {
            AddOrUpdate(key, (k) => value, (k, v) => value);
        }

        /// <summary>
        /// Attempts to remove the value with the specified key from the dictionary.
        /// </summary>
        /// <param name="key">The key of the element to remove.</param>
        /// <returns><c>true</c> if the object was removed successfully; otherwise, <c>false</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Remove(TKey key)
        {
            return TryRemove(key, out _);
        }

        /// <summary>
        /// Gets the value associated with the specified key.
        /// Returns <paramref name="defaultValue"/> if the key is not found.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <param name="defaultValue">Default value.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TValue GetValueOrDefault(TKey key, TValue defaultValue = default!)
        {
            return TryGetValue(key, out var value) ? value : defaultValue;
        }

        /// <summary>
        /// Gets the value associated with the specified <paramref name="key"/>.
        /// Returns a result of <paramref name="func"/> function call
        /// if the <paramref name="key"/> is not found.
        /// </summary>
        /// <param name="key">The key of the value to get.</param>
        /// <param name="func">Default value provider function.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TValue GetValueOrDefault(TKey key, Func<TValue> func)
        {
            return TryGetValue(key, out var value) ? value : func();
        }
    }
}