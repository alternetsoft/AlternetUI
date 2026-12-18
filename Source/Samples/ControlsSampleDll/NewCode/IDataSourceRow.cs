using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace Alternet.UI
{
    /// <summary>
    /// Defines the interface for a data source row, providing access to the underlying
    /// data source and methods for manipulating the row's data and state.
    /// </summary>
    public interface IDataSourceRow
    {
        /// <summary>
        /// Gets the data source associated with this row.
        /// </summary>
        IDataSource DataSource { get; }

        /// <summary>
        /// Gets or sets the value of the specified column in this row by column index.
        /// </summary>
        /// <param name="columnIndex">The zero-based index of the column.</param>
        /// <returns>The value of the specified column.</returns>
        object this[int columnIndex] { get; set; }

        /// <summary>
        /// Gets or sets the value of the specified column in this row by column name.
        /// </summary>
        /// <param name="columnName">The name of the column.</param>
        /// <returns>The value of the specified column.</returns>
        object this[string columnName] { get; set; }

        /// <summary>
        /// Gets or sets the value of the specified column in this row by column reference.
        /// </summary>
        /// <param name="column">The column reference.</param>
        /// <returns>The value of the specified column.</returns>
        object this[IDataSourceColumn column] { get; set; }

        /// <summary>
        /// Gets the state of the row.
        /// </summary>
        DataRowState RowState { get; }

        /// <summary>
        /// Gets a value indicating whether the row has errors.
        /// </summary>
        bool HasErrors { get; }

        /// <summary>
        /// Gets or sets the error description for the row.
        /// </summary>
        string RowError { get; set; }

        /// <summary>
        /// Gets a value indicating whether the specified column is null.
        /// </summary>
        /// <param name="columnIndex">The zero-based index of the column.</param>
        /// <returns>true if the specified column is null; otherwise, false.</returns>
        bool IsNull(int columnIndex);

        /// <summary>
        /// Gets a value indicating whether the specified column is null.
        /// </summary>
        /// <param name="columnName">The name of the column.</param>
        /// <returns>true if the specified column is null; otherwise, false.</returns>
        bool IsNull(string columnName);

        /// <summary>
        /// Begins an edit operation on the row.
        /// </summary>
        void BeginEdit();

        /// <summary>
        /// Ends the current edit operation on the row.
        /// </summary>
        void EndEdit();

        /// <summary>
        /// Cancels the current edit operation on the row.
        /// </summary>
        void CancelEdit();

        /// <summary>
        /// Accepts all changes made to the row since the last time AcceptChanges was called.
        /// </summary>
        void AcceptChanges();

        /// <summary>
        /// Rejects all changes made to the row since the last time AcceptChanges was called.
        /// </summary>
        void RejectChanges();

        /// <summary>
        /// Deletes the row.
        /// </summary>
        void Delete();
    }
}
