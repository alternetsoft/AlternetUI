using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Defines a delegate for handling events related to changes in a data source,
    /// such as when a new row is added, a row is changed, or a column is changed.
    /// </summary>
    /// <param name="sender"> The source of the event. </param>
    /// <param name="e"> A <see cref="DataSourceNewRowEventArgs"/> that contains the event data. </param>
    public delegate void DataSourceNewRowEventHandler(object sender, DataSourceNewRowEventArgs e);

    /// <summary>
    /// Defines a delegate for handling events related to changes in a data source row,
    /// such as when a row is added, changed, or deleted.
    /// </summary>
    /// <param name="sender"> The source of the event. </param>
    /// <param name="e"> A <see cref="DataSourceChangeEventArgs"/> that contains the event data. </param>
    public delegate void DataSourceRowChangeEventHandler(object sender, DataSourceChangeEventArgs e);

    /// <summary>
    /// Defines a delegate for handling events related to changes in a data source column,
    /// such as when a column is added, changed, or deleted.
    /// </summary>
    /// <param name="sender"> The source of the event. </param>
    /// <param name="e"> A <see cref="DataSourceColumnChangeEventArgs"/> that contains the event data. </param>
    public delegate void DataSourceColumnChangeEventHandler(object sender, DataSourceColumnChangeEventArgs e);

    /// <summary>
    /// Defines a generic interface for a collection of items in a data source,
    /// providing methods for adding, removing, and accessing items by index or value.
    /// </summary>
    /// <typeparam name="TItem">The type of items in the collection.</typeparam>
    public interface IDataSourceItemCollection<TItem> : IEnumerable<TItem>
    {
        /// <summary>
        /// Gets the number of items in the collection.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Gets the item at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the item.</param>
        /// <returns>The item at the specified index.</returns>
        TItem this[int index] { get; }

        /// <summary>
        /// Adds an item to the collection.
        /// </summary>
        /// <param name="item">The item to add.</param>
        void Add(TItem item);
        
        /// <summary>
        /// Removes an item from the collection.
        /// </summary>
        /// <param name="item">The item to remove.</param>
        void Remove(TItem item);

        /// <summary>
        /// Removes the item at the specified index from the collection.
        /// </summary>
        /// <param name="index">The zero-based index of the item to remove.</param>
        void RemoveAt(int index);

        /// <summary>
        /// Clears all items from the collection, effectively removing
        /// all items while keeping the collection structure intact.
        /// </summary>
        void Clear();

        /// <summary>
        /// Determines whether the collection contains a specific item.
        /// </summary>
        /// <param name="item">The item to locate in the collection.</param>
        /// <returns>true if the item is found; otherwise, false.</returns>
        bool Contains(TItem item);

        /// <summary>
        /// Returns the zero-based index of the first occurrence of a specific item in the collection.
        /// </summary>
        /// <param name="item">The item to locate in the collection.</param>
        /// <returns>The zero-based index of the first occurrence of the item if found; otherwise, -1.</returns>
        int IndexOf(TItem item);
    }

    /// <summary>
    /// Defines an interface for a collection of columns in a data source,
    /// providing methods for adding, removing, and accessing columns by index or name.
    /// </summary>
    public interface IDataSourceColumnCollection : IDataSourceItemCollection<IDataSourceColumn>
    {
        /// <summary>
        /// Gets the column with the specified name from the collection.
        /// </summary>
        /// <param name="name">The name of the column to get.</param>
        /// <returns>The column with the specified name, or null if not found.</returns>
        IDataSourceColumn? this[string name] { get; }

        /// <summary>
        /// Adds a new column with the specified name and type to the collection.
        /// </summary>
        /// <param name="name">The name of the column to add.</param>
        /// <param name="type">The type of the column to add.</param>
        /// <returns>The newly added column.</returns>
        IDataSourceColumn Add(string name, Type type);

        /// <summary>
        /// Determines whether the collection contains a column with the specified name.
        /// </summary>
        /// <param name="name">The name of the column to locate in the collection.</param>
        /// <returns>true if the column is found; otherwise, false.</returns>
        bool Contains(string name);

        /// <summary>
        /// Returns the zero-based index of the first occurrence of a column with the specified name in the collection.
        /// </summary>
        /// <param name="name">The name of the column to locate in the collection.</param>
        /// <returns>The zero-based index of the first occurrence of the column if found; otherwise, -1.</returns>
        int IndexOf(string name);
    }

    /// <summary>
    /// Defines an interface for a collection of rows in a data source,
    /// providing methods for adding, removing, and accessing rows by index.
    /// </summary>
    public interface IDataSourceRowCollection : IDataSourceItemCollection<IDataSourceRow>
    {
        /// <summary>
        /// Inserts a row into the collection at the specified index,
        /// shifting existing rows starting at that index to the next higher index.
        /// </summary>
        /// <param name="row">The row to insert.</param>
        /// <param name="index">The zero-based index at which to insert the row.</param>
        void InsertAt(IDataSourceRow row, int index);

        /// <summary>
        /// Adds a new row to the collection with the specified values for each column.
        /// </summary>
        /// <param name="values">The values for each column in the new row.</param>
        /// <returns>The newly added row.</returns>
        IDataSourceRow Add(params object?[] values);
    }

    /// <summary>
    /// Defines an interface for a read-only data source that provides access to tabular data,
    /// including rows and columns.
    /// </summary>
    public interface IReadOnlyDataSource : IDisposableObject
    {
        /// <summary>
        /// Gets the number of rows in the data source.
        /// </summary>
        int RowCount { get; }

        /// <summary>
        /// Gets the number of columns in the data source.
        /// </summary>
        int ColumnCount { get; }

        /// <summary>
        /// Gets the name of the column at the specified index.
        /// </summary>
        /// <param name="column">The zero-based index of the column.</param>
        /// <returns>The name of the column.</returns>
        string GetColumnName(int column);

        /// <summary>
        /// Gets the type of the column at the specified index.
        /// </summary>
        /// <param name="column">The zero-based index of the column.</param>
        /// <returns>The type of the column.</returns>
        Type GetColumnType(int column);

        /// <summary>
        /// Gets the value at the specified row and column indices.
        /// </summary>
        /// <param name="row">The zero-based index of the row.</param>
        /// <param name="column">The zero-based index of the column.</param>
        /// <returns>The value at the specified row and column indices.</returns>
        object? GetValue(int row, int column);
    }

    /// <summary>
    /// Defines an interface for a data source that provides access to tabular data,
    /// including rows and columns, and supports events for changes to the data.
    /// </summary>
    public interface IDataSource : IReadOnlyDataSource
    {
        /// <summary>
        /// Sets the value at the specified row and column indices.
        /// </summary>
        /// <param name="row">The zero-based index of the row.</param>
        /// <param name="column">The zero-based index of the column.</param>
        /// <param name="value">The value to set.</param>
        /// <returns>true if the value was set successfully; otherwise, false.</returns>
        bool SetValue(int row, int column, object? value);

        /// <summary>
        /// Gets the collection of rows in the data source.
        /// </summary>
        IDataSourceRowCollection Rows { get; }

        /// <summary>
        /// Gets the collection of columns in the data source.
        /// </summary>
        IDataSourceColumnCollection Columns { get; }

        /// <summary>
        /// Creates a new row in the data source and returns it.
        /// </summary>
        /// <returns>The newly created row.</returns>
        IDataSourceRow NewRow();

        /// <summary>
        /// Clears all rows from the data source,
        /// effectively removing all data while keeping the column structure intact.
        /// </summary>
        void Clear();

        /// <summary>
        /// Commits all changes made to the data source since the last time AcceptChanges was called,
        /// effectively making all changes permanent.
        /// </summary>
        void AcceptChanges();

        /// <summary>
        /// Rolls back all changes made to the data source since the last time AcceptChanges was called,
        /// effectively undoing all changes.
        /// </summary>
        void RejectChanges();

        /*
                /// <summary>
                /// Occurs when a column in the data source is about to be changed,
                /// </summary>
                event DataSourceColumnChangeEventHandler? ColumnChanging;

                /// <summary>
                /// Occurs after a column in the data source has been changed,
                /// </summary>
                event DataSourceColumnChangeEventHandler? ColumnChanged;

                /// <summary>
                /// Occurs when a row in the data source is about to be changed,
                /// allowing subscribers to handle any necessary actions before the change occurs.
                /// </summary>
                event DataSourceRowChangeEventHandler? RowChanging;

                /// <summary>
                /// Occurs after a row in the data source has been changed,
                /// allowing subscribers to handle any necessary actions after the change has occurred.
                /// </summary>
                event DataSourceRowChangeEventHandler? RowChanged;

                /// <summary>
                /// Occurs when a row in the data source is about to be deleted,
                /// allowing subscribers to handle any necessary actions before the deletion occurs.
                /// </summary>
                event DataSourceRowChangeEventHandler? RowDeleting;

                /// <summary>
                /// Occurs after a row in the data source has been deleted,
                /// allowing subscribers to handle any necessary actions after the deletion has occurred.
                /// </summary>
                event DataSourceRowChangeEventHandler? RowDeleted;

                /// <summary>
                /// Occurs when a new row is added to the data source,
                /// allowing subscribers to handle any necessary actions related to the new row.
                /// </summary>
                event DataSourceNewRowEventHandler? NewRow;

                /// <summary>
                /// Occurs when the data source is about to be cleared,
                /// allowing subscribers to handle any necessary cleanup or preparation before the data is removed.
                /// </summary>
                event EventHandler? Clearing;

                /// <summary>
                /// Occurs after the data source has been cleared.
                /// </summary>
                event EventHandler? Cleared;
        */
    }

    /// <summary>
    /// Provides data for the row changing, changed, deleting and deleted events. 
    /// </summary>
    public class DataSourceChangeEventArgs : BaseEventArgs
    {
        /// <summary>
        /// Initializes a new instance of the <see cref='DataSourceChangeEventArgs'/> class.
        /// </summary>
        public DataSourceChangeEventArgs(IDataSourceRow row, DataRowAction action)
        {
            Row = row;
            Action = action;
        }

        /// <summary>
        /// Gets the row upon which an action has occurred.
        /// </summary>
        public IDataSourceRow Row { get; set; }

        /// <summary>
        /// Gets the action that has occurred on a <see cref='System.Data.DataRow'/>.
        /// </summary>
        public DataRowAction Action { get; set; }
    }

    /// <summary>
    /// Provides data for the new row event,
    /// which occurs when a new row is added to the data source.
    /// </summary>
    public class DataSourceNewRowEventArgs : BaseEventArgs
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataSourceNewRowEventArgs"/> class
        /// </summary>
        /// <param name="dataRow"></param>
        public DataSourceNewRowEventArgs(IDataSourceRow dataRow)
        {
            Row = dataRow;
        }

        /// <summary>
        /// Gets or sets the new row that is being added to the data source.
        /// </summary>
        public IDataSourceRow Row { get; set; }
    }

    /// <summary>
    /// Provides data for the column changing and column changed events.
    /// </summary>
    public class DataSourceColumnChangeEventArgs : BaseEventArgs
    {
        private IDataSourceColumn? column;

        internal DataSourceColumnChangeEventArgs(IDataSourceRow row)
        {
            Row = row;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref='DataSourceColumnChangeEventArgs'/> class.
        /// </summary>
        public DataSourceColumnChangeEventArgs(IDataSourceRow row, IDataSourceColumn? column, object? value)
        {
            Row = row;
            this.column = column;
            ProposedValue = value;
        }

        /// <summary>
        /// Gets or sets the column whose value is changing.
        /// </summary>
        public IDataSourceColumn? Column
        {
            get
            {
                return column;
            }

            set
            {
                column = value;
            }
        }

        /// <summary>
        /// Gets or sets the row whose value is changing.
        /// </summary>
        public IDataSourceRow Row { get; set; }

        /// <summary>
        /// Gets or sets the proposed value.
        /// </summary>
        public object? ProposedValue { get; set; }
    }
}
