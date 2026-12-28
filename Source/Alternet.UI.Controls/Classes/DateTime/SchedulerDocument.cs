using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

using Microsoft.Data.Sqlite;

namespace Alternet.UI
{
    /// <summary>
    /// Represents the kinds of table names used in the database for the scheduler document.
    /// </summary>
    public enum SchedulerTableKind
    {
        /// <summary>
        /// Represents the "Events" table in the database.
        /// </summary>
        Events,
    }

    /// <summary>
    /// Represents a document that contains a collection of <see cref="CalendarItem"/> and other
    /// objects for scheduling purposes.
    /// </summary>
    public partial class SchedulerDocument : SerializableObject
    {
        /// <summary>
        /// Gets or sets a value indicating whether the seconds component of the time should be cleared.
        /// </summary>
        public static bool DefaultClearSeconds = true;

        private static SchedulerDocument? instance;
        private bool? clearSeconds;
        private readonly ListSource<CalendarItem> items = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="SchedulerDocument"/> class.
        /// </summary>
        public SchedulerDocument()
        {
            items.ItemInserted += OnItemInserted;
            items.ItemRemoved += OnItemRemoved;
        }

        /// <summary>
        /// Gets the singleton instance of <see cref="SchedulerDocument"/>.
        /// This instance can be used as a default document for scheduling purposes.
        /// </summary>
        public static SchedulerDocument Instance
        {
            get
            {
                return instance ??= new();
            }
        }

        /// <summary>
        /// Gets a collection of <see cref="CalendarItem"/> objects.
        /// </summary>
        public ListSource<CalendarItem> Items
        {
            get
            {
                return items;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the seconds component of the time should
        /// be cleared each time a <see cref="CalendarItem"/> is modified.
        /// </summary>
        public virtual bool? ClearSeconds
        {
            get
            {
                return clearSeconds;
            }
            set
            {
                if (clearSeconds == value)
                    return;
                clearSeconds = value;
            }
        }

        /// <summary>
        /// Gets the effective value indicating whether the seconds component of the time should be cleared.
        /// </summary>
        /// <returns> <c>true</c> if the seconds component should be cleared; otherwise, <c>false</c>.</returns>
        public virtual bool EffectiveClearSeconds()
        {
            return ClearSeconds ?? DefaultClearSeconds;
        }

        /// <summary>
        /// Creates a new instance of <see cref="CalendarItem"/> and returns it.
        /// This method can be overridden in derived classes to create custom calendar items.
        /// This method does not add the created item to the <see cref="Items"/> collection;
        /// it only creates and returns a new instance. Use the <see cref="Add(CalendarItem)"/> method
        /// to add the created item to the source.
        /// </summary>
        /// <returns>A new instance of <see cref="CalendarItem"/>.</returns>
        public virtual CalendarItem CreateItem()
        {
            var item = new CalendarItem();
            return item;
        }

        /// <summary>
        /// Creates a new instance of <see cref="CalendarItem"/> with the specified unique id and returns it.
        /// </summary>
        /// <param name="uniqueId">The unique identifier for the new <see cref="CalendarItem"/>.</param>
        /// <returns>A new instance of <see cref="CalendarItem"/> with the specified unique id.</returns>
        public virtual CalendarItem CreateItem(ObjectUniqueId uniqueId)
        {
            var item = new CalendarItem(uniqueId);
            return item;
        }

        /// <summary>
        /// Finds a <see cref="CalendarItem"/> in the source by its unique id.
        /// </summary>
        /// <param name="uniqueId">The unique identifier of the <see cref="CalendarItem"/> to find.</param>
        /// <returns>The <see cref="CalendarItem"/> with the specified unique id,
        /// or <c>null</c> if not found.</returns>
        public virtual CalendarItem? FindItem(ObjectUniqueId uniqueId)
        {
            foreach (var item in Items)
            {
                if (item.UniqueId == uniqueId)
                    return item;
            }

            return null;
        }

        /// <summary>
        /// Adds a <see cref="CalendarItem"/> to the source.
        /// </summary>
        /// <param name="item">The <see cref="CalendarItem"/> to add.</param>
        public virtual void Add(CalendarItem item)
        {
            items.Add(item);
        }

        /// <summary>
        /// Gets a <see cref="DateRangeData{TData}"/> indicating the number of items
        /// associated with each date in the specified range.
        /// </summary>
        /// <param name="prm">The parameters for getting the dates.</param>
        /// <returns>A <see cref="DateRangeData{TData}"/> indicating the number
        /// of items associated with each date.</returns>
        public virtual DateRangeData<int> GetItemsCountByDate(PatternRuleGetDatesParams prm)
        {
            var rangeData = new DateRangeData<int>(prm.MinDate, prm.MaxDate);
            foreach (var instance in GetInstances(prm))
            {
                var date = instance.StartDate;
                rangeData[date] += 1;
            }

            return rangeData;
        }

        /// <summary>
        /// Gets a <see cref="DateRangeData{TData}"/> indicating whether any items
        /// exist for each date in the specified range.
        /// </summary>
        /// <param name="prm">The parameters for getting the dates.</param>
        /// <returns>A <see cref="DateRangeData{TData}"/> indicating whether
        /// any items exist for each date.</returns>
        public virtual DateRangeData<bool> GetItemsExistByDate(PatternRuleGetDatesParams prm)
        {
            var rangeData = new DateRangeData<bool>(prm.MinDate, prm.MaxDate);
            foreach (var instance in GetInstances(prm))
            {
                var date = instance.StartDate;
                rangeData[date] = true;
            }

            return rangeData;
        }

        /// <summary>
        /// Gets the <see cref="CalendarItemsByDate"/> for the specified parameters.
        /// </summary>
        /// <param name="prm">The parameters for getting the items by date.</param>
        /// <returns>A <see cref="CalendarItemsByDate"/> containing the items
        /// for the specified date range.</returns>
        public virtual CalendarItemsByDate GetItemsByDate(PatternRuleGetDatesParams prm)
        {
            var rangeData = new CalendarItemsByDate(prm.MinDate, prm.MaxDate);

            foreach (var instance in GetInstances(prm))
            {
                var item = instance.Item;
                var date = instance.StartDate;
                rangeData.AddItem(date, item);
            }

            return rangeData;
        }

        /// <summary>
        /// Gets the instances of <see cref="CalendarItem"/> that match the specified repeat pattern rule.
        /// </summary>
        /// <param name="prm">The parameters for getting the dates.</param>
        /// <returns>An enumerable of <see cref="CalendarItemInstance"/> objects.</returns>
        public virtual IEnumerable<CalendarItemInstance> GetInstances(PatternRuleGetDatesParams prm)
        {
            foreach (var item in Items)
            {
                foreach (var instance in item.GetInstances(prm))
                {
                    yield return instance;
                }
            }
        }

        /// <inheritdoc/>
        public override bool LoadFrom(ISerializableObjectContext? context)
        {
            if (context == null)
                return false;

            var propertyBag = context.PropertyBag;

            if (propertyBag == null)
                return false;

            var prefix = context.Prefix;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            return DoInsideTransaction(() =>
            {
                Items.DoInsideUpdate(() =>
                {
                    Items.Clear();

                    propertyBag.TryGetCollectionProperty(prefix + nameof(Items), out var itemsCollection);

                    if (itemsCollection != null)
                    {
                        foreach (var pb in itemsCollection)
                        {
                            CalendarItem calendarItem;

                            if (pb.TryGetUniqueIdProperty(prefix + nameof(UniqueId), out var uniqueId))
                            {
                                calendarItem = CreateItem(uniqueId);
                            }
                            else
                            {
                                calendarItem = CreateItem();
                            }

                            calendarItem.LoadFrom(new SerializableObjectContext(pb));
                            Add(calendarItem);
                        }
                    }
                });

                return true;
            });
        }

        /// <summary>
        /// Saves the current <see cref="SchedulerDocument"/> to the specified SQLite database.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        public override bool SaveToDatabase(SqliteConnection connection)
        {
            SqliteHelper.Instance.DoInsideTransaction(connection, () =>
            {
                CreateEventsTableIfNotExists(connection);

                var tableName = GetTableName(SchedulerTableKind.Events);
                var rowCount = SqliteHelper.Instance.GetRowCount(connection, tableName);

                if (Items.Count == 0)
                {
                    if (rowCount == 0)
                        return;
                    SqliteHelper.Instance.DeleteAllRecords(connection, tableName);
                    return;
                }

                DatabaseRecordSaveMode saveMode = rowCount == 0 ? DatabaseRecordSaveMode.Insert : DatabaseRecordSaveMode.Upsert;

                var firstItem = Items[0];

                var descriptors = firstItem.GetFlattenedFieldDescriptors(new FieldDescriptorContext(FieldDescriptorPurpose.Serialization));

                if (descriptors is null)
                    return;

                foreach (var item in Items)
                {
                    var serializedDescriptors = descriptors.Where(d => d.IsSerialized is null || d.IsSerialized(item)).ToList();
                    var insertNamesAndValues = item.GetFieldNamesAndValues(descriptors);
                    var updateNamesAndValues = insertNamesAndValues.Where(x => x.Name != nameof(UniqueId));

                    var insertColumns = insertNamesAndValues.Select(x => x.Name).ToArray();
                    var insertValues = insertNamesAndValues.Select(x => x.Value).ToArray();

                    var updateColumns = updateNamesAndValues.Select(x => x.Name).ToArray();
                    var updateValues = updateNamesAndValues.Select(x => x.Value).ToArray();

                    SqliteUpdateRecordParameters prmUpdate = new
                    (
                        tableName,
                        updateColumns,
                        updateValues,
                        WhereColumns: [nameof(UniqueId)],
                        WhereValues: [UniqueId.ToString()]
                    );

                    SqliteInsertRecordParameters prmInsert = new(tableName, insertColumns, insertValues);

                    SqliteUpsertRecordParameters prmUpsert = new()
                    {
                        UpdateParameters = prmUpdate,
                        InsertParameters = prmInsert,
                    };

                    SqliteHelper.Instance.UpsertRecord(connection, saveMode, prmUpsert);
                }
            });

            return true;
        }

        /// <summary>
        /// Gets the table name for the specified <see cref="SchedulerTableKind"/>.
        /// </summary>
        /// <param name="kind">The kind of the scheduler table.</param>
        /// <returns>The name of the table.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the specified <paramref name="kind"/> is not recognized.</exception>
        public virtual string GetTableName(SchedulerTableKind kind)
        {
            return kind switch
            {
                SchedulerTableKind.Events => "Events",
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
            };
        }

        /// <summary>
        /// Creates the "Events" table in the SQLite database if it does not already exist.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        public virtual bool CreateEventsTableIfNotExists(SqliteConnection connection)
        {
            var prm = CreateEventsTableParameters();
            if (prm is null)
                return false;
            SqliteHelper.Instance.CreateTable(connection, prm);
            return true;
        }

        /// <summary>
        /// Creates the parameters for creating the "Events" table in SQLite based on the <see cref="CalendarItem"/> descriptors.
        /// </summary>
        /// <returns>The corresponding <see cref="SqliteCreateTableParameters" /> instance.</returns>
        public virtual SqliteCreateTableParameters? CreateEventsTableParameters()
        {
            return SqliteHelper.Instance.CreateTableParameters(
                GetTableName(SchedulerTableKind.Events),
                CalendarItem.SampleImmutableItem.Value.GetFlattenedFieldDescriptors(new(FieldDescriptorPurpose.Serialization)),
                "Id");
        }

        /// <inheritdoc/>
        public override bool SaveTo(ISerializableObjectContext? context)
        {
            if (context == null)
                return false;

            var propertyBag = context.PropertyBag;
            var prefix = context.Prefix;

            if (propertyBag == null)
                return false;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            propertyBag.ElementName ??= GetElementName();
            propertyBag.IsRoot = true;

            propertyBag.SetCollectionProperty(prefix + nameof(Items), Items);

            return true;
        }

        /// <summary>
        /// Called when an item is removed from the <see cref="Items"/> collection.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="index">The index of the removed item.</param>
        /// <param name="item">The item that was removed.</param>
        protected virtual void OnItemRemoved(object? sender, int index, CalendarItem item)
        {
            if (item.Document == this)
            {
                item.Document = null;
            }
        }

        /// <summary>
        /// Called when an item is inserted into the <see cref="Items"/> collection.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="index">The index of the inserted item.</param>
        /// <param name="item">The item that was inserted.</param>
        protected virtual void OnItemInserted(object? sender, int index, CalendarItem item)
        {
            if (item.Document is not null && item.Document != this)
            {
                throw new InvalidOperationException(
                    "The CalendarItem is already associated with a SchedulerDocument.");
            }

            item.Document = this;
        }

        /// <summary>
        /// Gets the name of the root element that represents this object when serialized.
        /// </summary>
        /// <returns>The name of the root element.</returns>
        protected virtual string GetElementName()
        {
            return "SchedulerDocument";
        }
    }
}
