using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a data source that provides data from a <see cref="DataTable"/> for use in data-bound controls.
    /// </summary>
    public class DataTableDataSource : DisposableObject, IReadOnlyDataSource
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataTableDataSource"/> class
        /// with the specified <see cref="DataTable"/>.
        /// </summary>
        /// <param name="table">The <see cref="DataTable"/> to use as the data source.</param>
        public DataTableDataSource(DataTable table)
        {
            Table = table;
        }

        /// <summary>
        /// Gets the <see cref="DataTable"/> that is the source of data for this data source.
        /// </summary>
        public DataTable Table { get; }

        /// <inheritdoc/>
        public int RowCount => Table.DefaultView.Count;

        /// <inheritdoc/>
        public int ColumnCount => Table.Columns.Count;

        /// <inheritdoc/>
        public string GetColumnName(int column)
        {
            return Table.Columns[column].ColumnName;
        }

        /// <inheritdoc/>
        public Type GetColumnType(int column)
        {
            return Table.Columns[column].DataType;
        }

        /// <inheritdoc/>
        public object? GetValue(int row, int column)
        {
            var value = Table.DefaultView[row][column];

            return value == DBNull.Value ? null : value;
        }

        /// <inheritdoc/>
        public bool SetValue(int row, int column, object? value)
        {
            Table.DefaultView[row][column] = value ?? DBNull.Value;
            return true;
        }
    }
}
