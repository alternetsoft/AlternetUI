using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Defines the interface for a data source column, providing properties and methods
    /// to access and manipulate column metadata and values within a data source.
    /// </summary>
    public interface IDataSourceColumn
    {
        /// <summary>
        /// Gets the data source that this column belongs to.
        /// </summary>
        IDataSource? DataSource { get; }
        
        /// <summary>
        /// Gets or sets the name of the column.
        /// </summary>
        string ColumnName { get; set; }
        
        /// <summary>
        /// Gets the zero-based ordinal position of the column within the data source.
        /// </summary>
        int Ordinal { get; }

        /// <summary>
        /// Gets or sets the data type of the column.
        /// </summary>
        Type DataType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the column allows null values.
        /// </summary>
        bool AllowDBNull { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the column is read-only.
        /// </summary>
        bool ReadOnly { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the column is unique within the data source.
        /// </summary>
        bool Unique { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the column is an auto-incrementing column.
        /// </summary>
        bool AutoIncrement { get; set; }

        /// <summary>
        /// Gets or sets the seed value for an auto-incrementing column.
        /// This value is used as the starting point for generating new values in the column.
        /// </summary>
        long AutoIncrementSeed { get; set; }

        /// <summary>
        /// Gets or sets the increment value for an auto-incrementing column.
        /// This value is added to the seed value to generate new values in the column.
        /// </summary>
        long AutoIncrementStep { get; set; }

        /// <summary>
        /// Gets or sets the default value for the column.
        /// </summary>
        object? DefaultValue { get; set; }

        /// <summary>
        /// Gets or sets the caption for the column.
        /// </summary>
        string? Caption { get; set; }

        /// <summary>
        /// Gets or sets the expression for the column.
        /// </summary>
        string? Expression { get; set; }

        /// <summary>
        /// Gets or sets the maximum length of the column.
        /// </summary>  
        int? MaxLength { get; set; }
    }
}
