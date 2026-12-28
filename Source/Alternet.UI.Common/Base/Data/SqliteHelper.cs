using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;

using Microsoft.Data.Sqlite;

namespace Alternet.UI
{
    /// <summary>
    /// Specifies the mode for saving a database record, indicating whether to insert a new record,
    /// update an existing record, or perform an upsert operation (insert or update).
    /// </summary>
    public enum DatabaseRecordSaveMode
    {
        /// <summary>
        /// Specifies that a new record should be inserted into the database.
        /// </summary>
        Insert,

        /// <summary>
        /// Specifies that an existing record should be updated in the database.
        /// </summary>
        Update,

        /// <summary>
        /// Specifies that the operation should perform an upsert,
        /// which means it will insert a new record if it does not exist,
        /// or update the existing record if it does.
        /// </summary>
        Upsert,
    }

    /// <summary>
    /// Represents the parameters for creating a SQLite table, including the table name, schema name,
    /// and various options such as whether the table is temporary, without row ID, or strict.
    /// </summary>
    public record SqliteCreateTableParameters
    {
        /// <summary>
        /// Gets or sets the name of the table to be created in the SQLite database.
        /// </summary>
        public required string TableName { get; set; }

        /// <summary>
        /// Gets or sets the name of the schema in which the table will be created.
        /// </summary>
        public string? SchemaName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the table should be created only if it does not already exist.
        /// </summary>
        public bool IfNotExists { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the table should be created as a temporary table.
        /// </summary>
        public bool Temporary { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the table should be created without a row ID.
        /// </summary>
        public bool WithoutRowId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the table should be created with strict mode enabled.
        /// </summary>
        public bool Strict { get; set; }

        /// <summary>
        /// Gets or sets the list of column definitions for the table.
        /// </summary>
        public List<SqliteColumnDefinition> Columns { get; set; } = new List<SqliteColumnDefinition>();

        /// <summary>
        /// Gets or sets the list of table constraints for the table.
        /// </summary>
        public List<SqliteTableConstraint> Constraints { get; set; } = new List<SqliteTableConstraint>();
    }

    /// <summary>
    /// Represents the definition of a column in a SQLite table, including its name, data type,
    /// and various constraints such as primary key, uniqueness, and default values.
    /// </summary>
    public record SqliteColumnDefinition
    {
        /// <summary>
        /// Gets or sets the name of the column.
        /// </summary>
        public required string Name { get; set; }

        /// <summary>
        /// Gets or sets the .NET data type of the column.
        /// </summary>
        public required Type DataType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the column is a primary key.
        /// </summary>
        public bool PrimaryKey { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the column is auto-incrementing.
        /// </summary>
        public bool AutoIncrement { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the column allows NULL values.
        /// </summary>
        public bool NotNull { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the column has a unique constraint.
        /// </summary>
        public bool Unique { get; set; }

        /// <summary>
        /// Gets or sets the default expression for the column, which defines the default value for new rows.
        /// </summary>
        public string? DefaultExpression { get; set; }

        /// <summary>
        /// Gets or sets the check expression for the column,
        /// which defines a constraint that must be satisfied for values in the column.
        /// </summary>
        public string? CheckExpression { get; set; }

        /// <summary>
        /// Gets or sets the collation sequence for the column, which defines
        /// how text values are compared and sorted.
        /// </summary>
        public string? Collation { get; set; }

        /// <summary>
        /// Gets or sets the name of the table that this column references, if it is a foreign key.
        /// </summary>
        public string? ReferencesTable { get; set; }

        /// <summary>
        /// Gets or sets the name of the column in the referenced
        /// table that this column references, if it is a foreign key.
        /// </summary>
        public string? ReferencesColumn { get; set; }
    }

    /// <summary>
    /// Represents a table constraint in a SQLite database, such as a primary key,
    /// unique constraint, or check constraint.
    /// </summary>
    public record SqliteTableConstraint
    {
        /// <summary>
        /// Gets or sets the name of the constraint.
        /// This is optional and can be null if the constraint does not have a specific name.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the expression that defines the constraint.
        /// </summary>
        public required string Expression { get; set; }
    }

    /// <summary>
    /// Represents the parameters for querying data from a SQLite table.
    /// </summary>
    public record SqliteQueryDataParameters
    {
        /// <summary>
        /// Gets the name of the table to query.
        /// </summary>
        public required string TableName { get; set; }

        /// <summary>
        /// Gets the columns to select from the table. If null or empty, all columns will be selected.
        /// </summary>
        public string[]? Columns { get; set; }

        /// <summary>
        /// Gets the columns to order the results by. If null or empty, no ordering will be applied.
        /// </summary>
        public SqliteOrderByColumn[]? OrderByColumns { get; set; }

        /// <summary>
        /// Gets the maximum number of rows to return. If null, no limit will be applied.
        /// </summary>
        public int? Limit { get; set; }

        /// <summary>
        /// Gets the number of rows to skip before starting to return rows. If null, no offset will be applied.
        /// </summary>
        public int? Offset { get; set; }
    }

    /// <summary>
    /// Represents the parameters for deleting a record from a SQLite table.
    /// </summary>
    /// <param name="TableName">The name of the table to delete the record from.</param>
    /// <param name="WhereColumns">The columns to use in the WHERE clause.</param>
    /// <param name="WhereValues">The values to use in the WHERE clause.</param>
    public record SqliteDeleteRecordParameters(
        string TableName,
        string[] WhereColumns,
        object?[] WhereValues);

    /// <summary>
    /// Represents the parameters for updating a record in a SQLite table.
    /// </summary>
    /// <param name="TableName">The name of the table.</param>
    /// <param name="Columns">The columns to update.</param>
    /// <param name="Values">The values to update the columns with.</param>
    /// <param name="WhereColumns">The columns to use in the WHERE clause.</param>
    /// <param name="WhereValues">The values to use in the WHERE clause.</param>
    public record SqliteUpdateRecordParameters(
        string TableName,
        string[] Columns,
        object?[] Values,
        string[] WhereColumns,
        object?[] WhereValues);

    /// <summary>
    /// Represents the parameters for inserting a record into a SQLite table.
    /// </summary>
    /// <param name="TableName">The name of the table.</param>
    /// <param name="Columns">The columns to insert values into.</param>
    /// <param name="Values">The values to insert into the columns.</param>
    public record SqliteInsertRecordParameters(
        string TableName,
        string[] Columns,
        object?[] Values);

    /// <summary>
    /// Represents the parameters for performing an upsert operation (insert or update) on a SQLite table.
    /// </summary>
    public record SqliteUpsertRecordParameters()
    {
        /// <summary>
        /// Gets or sets the parameters for the update operation, which will be used if the record already exists.
        /// </summary>
        public required SqliteUpdateRecordParameters UpdateParameters;

        /// <summary>
        /// Gets or sets the parameters for the insert operation, which will be used if the record does not already exist.
        /// </summary>
        public required SqliteInsertRecordParameters InsertParameters;
    };

    /// <summary>
    /// Represents a column to order by in a SQLite query, along with
    /// its sort direction, null sort order, and collation.
    /// </summary>
    /// <param name="ColumnName">The name of the column.</param>
    /// <param name="SortDirection">The sort direction.</param>
    /// <param name="NullSortOrder">The sort order for NULL values.</param>
    /// <param name="Collation">The collation sequence.</param>
    public record SqliteOrderByColumn(
        string ColumnName,
        SqliteSortDirection SortDirection = SqliteSortDirection.Ascending,
        SqliteNullSortOrder NullSortOrder = SqliteNullSortOrder.NotSpecified,
        SqliteCollation Collation = SqliteCollation.NotSpecified);

    /// <summary>
    /// Specifies the sort direction for SQLite queries.
    /// </summary>
    public enum SqliteSortDirection
    {
        /// <summary>
        /// Specifies ascending sort order.
        /// </summary>
        Ascending,

        /// <summary>
        /// Specifies descending sort order.
        /// </summary>
        Descending,
    }

    /// <summary>
    /// Specifies the sort order for NULL values in SQLite queries.
    /// </summary>
    public enum SqliteNullSortOrder
    {
        /// <summary>
        /// No specific sort order for NULL values is specified, and the default behavior will be used.
        /// </summary>
        NotSpecified,

        /// <summary>
        /// Specifies that NULL values should be sorted first in the result set.
        /// </summary>
        First,

        /// <summary>
        /// Specifies that NULL values should be sorted last in the result set.
        /// </summary>
        Last,
    }

    /// <summary>
    /// Specifies the collation sequence to use for sorting and comparing text in SQLite queries.
    /// </summary>
    public enum SqliteCollation
    {
        /// <summary>
        /// No specific collation sequence is specified, and the default collation will be used.
        /// </summary>
        NotSpecified,

        /// <summary>
        /// Specifies binary collation, which compares text based on the numeric values of the characters.
        /// </summary>
        Binary,

        /// <summary>
        /// Specifies case-insensitive collation, which compares text without regard to case.
        /// </summary>
        NoCase,

        /// <summary>
        /// Specifies collation that ignores trailing spaces when comparing text.
        /// </summary>
        RTrim,
    }

    /// <summary>
    /// Provides utility methods for working with SQLite databases.
    /// <br/>
    /// Sqlite docs: <see href="https://www.sqlite.org/docs.html"/>.
    /// </summary>
    public partial class SqliteHelper
    {
        /// <summary>
        /// Gets the singleton instance of the <see cref="SqliteHelper" /> class.
        /// </summary>
        public static SqliteHelper Instance { get; set; } = new SqliteHelper();

        /// <summary>
        /// Gets the SQLite data type corresponding to the specified .NET type.
        /// </summary>
        /// <param name="type">The .NET type.</param>
        /// <returns>The corresponding SQLite data type as a string, or <c>null</c> if the type is not supported.</returns>
        public virtual string? GetSqliteType(Type type)
        {
            ArgumentNullException.ThrowIfNull(type);

            type = Nullable.GetUnderlyingType(type) ?? type;

            if (type.IsEnum)
                type = Enum.GetUnderlyingType(type);

            if (type == typeof(bool) ||
                type == typeof(byte) ||
                type == typeof(sbyte) ||
                type == typeof(short) ||
                type == typeof(ushort) ||
                type == typeof(int) ||
                type == typeof(uint) ||
                type == typeof(long) ||
                type == typeof(ulong))
            {
                return "INTEGER";
            }

            if (type == typeof(float) ||
                type == typeof(double))
            {
                return "REAL";
            }

            if (type == typeof(byte[]))
                return "BLOB";

            if (type == typeof(string) ||
                type == typeof(char) ||
                type == typeof(decimal) ||
                type == typeof(DateTime) ||
                type == typeof(DateTimeOffset) ||
                type == typeof(DateOnly) ||
                type == typeof(TimeOnly) ||
                type == typeof(TimeSpan) ||
                type == typeof(Guid))
            {
                return "TEXT";
            }

            return null;
        }

        /// <summary>
        /// Gets the connection string for the specified SQLite database path.
        /// </summary>
        /// <param name="databasePath">The path to the SQLite database file.</param>
        /// <param name="mode">The SQLite open mode.</param>
        /// <returns>The connection string.</returns>
        public virtual string GetConnectionString(
            string? databasePath,
            SqliteOpenMode mode = SqliteOpenMode.ReadWriteCreate)
        {
            var builder = CreateConnectionStringBuilder(databasePath, mode);
            return builder.ToString();
        }

        /// <summary>
        /// Creates a new <see cref="SqliteConnectionStringBuilder" /> for
        /// the specified database path and open mode.
        /// </summary>
        /// <param name="databasePath">The path to the SQLite database file.</param>
        /// <param name="mode">The SQLite open mode.</param>
        /// <returns>A new <see cref="SqliteConnectionStringBuilder" /> instance.</returns>
        public virtual SqliteConnectionStringBuilder CreateConnectionStringBuilder(
            string? databasePath,
            SqliteOpenMode mode = SqliteOpenMode.ReadWriteCreate)
        {
            var builder = new SqliteConnectionStringBuilder
            {
                Mode = mode,
                Cache = SqliteCacheMode.Default,
            };

            if (!string.IsNullOrEmpty(databasePath))
            {
                builder.DataSource = databasePath;
            }

            return builder;
        }

        /// <summary>
        /// Creates a new <see cref="SqliteConnection" /> for an in-memory database.
        /// </summary>
        /// <param name="cacheMode">The SQLite cache mode.</param>
        /// <returns>A new <see cref="SqliteConnection" /> instance.</returns>
        public virtual SqliteConnection CreateMemoryConnection(SqliteCacheMode cacheMode = SqliteCacheMode.Default)
        {
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = ":memory:",
                Mode = SqliteOpenMode.Memory,
                Cache = cacheMode,
            };
            return new SqliteConnection(builder.ToString());
        }

        /// <summary>
        /// Creates a new <see cref="SqliteConnection" /> for the specified database path and open mode.
        /// </summary>
        /// <param name="databasePath">The path to the SQLite database file.</param>
        /// <param name="mode">The SQLite open mode.</param>
        /// <returns>A new <see cref="SqliteConnection" /> instance.</returns>
        public virtual SqliteConnection CreateConnection(
            string? databasePath,
            SqliteOpenMode mode = SqliteOpenMode.ReadWriteCreate)
        {
            var connectionString = GetConnectionString(databasePath, mode);
            return new SqliteConnection(connectionString);
        }

        /// <summary>
        /// Gets the names of all tables in the specified SQLite connection.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="includeInternalTables">Whether to include internal SQLite tables.</param>
        /// <returns>An enumerable of table names.</returns>
        public virtual IEnumerable<string> GetTableNames(
            DbConnection connection,
            bool includeInternalTables = false)
        {
            using var command = connection.CreateCommand();

            command.CommandText =
$"""
SELECT name
FROM sqlite_master
WHERE type = 'table'{(includeInternalTables ? "" : " AND name NOT LIKE 'sqlite_%'")}
ORDER BY name;
""";
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                yield return reader.GetString(0);
            }
        }

        /// <summary>
        /// Converts a column name to a parameter name by replacing spaces and special
        /// characters with underscores and adding a prefix.
        /// </summary>
        /// <param name="columnName">The name of the column.</param>
        /// <param name="prefix">The prefix to use for the parameter name. Optional. Default is "$".</param>
        /// <returns>The parameter name.</returns>
        /// <exception cref="ArgumentException">Thrown when the column name is null or empty.</exception>
        public virtual string ColumnNameToParameterName(string columnName, string prefix = "$")
        {
            if (string.IsNullOrEmpty(columnName))
                throw new ArgumentException("Column name cannot be null or empty.", nameof(columnName));
            var parameterName = columnName.Trim('"').Replace(" ", "_").Replace("-", "_");

            if (StringUtils.IsIdentifier(parameterName))
            {
                return $"{prefix}{parameterName}";
            }
            else
            {
                return $"{prefix}p" + Convert.ToHexString(System.Text.Encoding.UTF8.GetBytes(columnName));
            }
        }

        /// <summary>
        /// Gets the row count of the specified table in the SQLite database.
        /// </summary>
        /// <param name="connection">The SQLite connection to use.</param>
        /// <param name="tableName">The name of the table.</param>
        /// <returns>The row count of the table, or null if the count could not be determined.</returns>
        public virtual long? GetRowCount(DbConnection connection, string tableName)
        {
            using var command = connection.CreateCommand();
            command.CommandText = $"SELECT COUNT(*) FROM {EscapeTableName(tableName)}";
            return (long?)command.ExecuteScalar();
        }

        /// <summary>
        /// Converts a .NET object value to a database-compatible value for SQLite.
        /// </summary>
        /// <param name="value">The .NET object value to convert.</param>
        /// <returns>The database-compatible value.</returns>
        public virtual object? ValueToDbValue(object? value)
        {
            if (value is null)
                return DBNull.Value;
            if (value is ObjectUniqueId id)
                return id.ToString();
            return value;
        }

        /// <summary>
        /// Adds parameters with values to the specified <see cref="SqliteParameterCollection" />.
        /// </summary>
        /// <param name="parameters">The parameter collection to add the parameters to.</param>
        /// <param name="columns">The columns to use as parameter names.</param>
        /// <param name="values">The values to assign to the parameters.</param>
        public virtual void AddWithValue(
            SqliteParameterCollection parameters,
            string[] columns,
            object?[] values)
        {
            for (int i = 0; i < columns.Length; i++)
            {
                parameters.AddWithValue(
                    ColumnNameToParameterName(columns[i]), ValueToDbValue(values[i]));
            }
        }

        /// <summary>
        /// Escapes a table name for use in a SQLite query by wrapping it in double quotes if necessary.
        /// If the table name is already escaped or is a valid identifier, it will be returned as-is.
        /// </summary>
        /// <param name="tableName">The name of the table to escape.</param>
        /// <returns>The escaped table name.</returns>
        public virtual string EscapeTableName(string tableName)
        {
            return EscapeColumnName(tableName);
        }

        /// <summary>
        /// Escapes a column name for use in a SQLite query by wrapping it in double quotes if necessary.
        /// If the column name is already escaped or is a valid identifier, it will be returned as-is.
        /// </summary>
        /// <param name="columnName">The name of the column to escape.</param>
        /// <returns>The escaped column name.</returns>
        /// <exception cref="ArgumentException">Thrown if the column name is null or empty.</exception>
        public virtual string EscapeColumnName(string columnName)
        {
            if (string.IsNullOrEmpty(columnName))
                throw new ArgumentException("Column name cannot be null or empty.", nameof(columnName));

            if (columnName.StartsWith("\"") && columnName.EndsWith("\""))
            {
                return columnName;
            }

            if (StringUtils.IsIdentifier(columnName))
            {
                return columnName;
            }

            // Escape double quotes in the column name
            var escapedColumnName = columnName.Replace("\"", "\"\"");

            // Wrap the column name in double quotes
            return $"\"{escapedColumnName}\"";
        }

        /// <summary>
        /// Inserts or updates a record in the specified SQLite table based on the provided save mode.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="saveMode">The save mode indicating whether to insert, update, or upsert the record.</param>
        /// <param name="prm">The parameters for the upsert operation.</param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public virtual void UpsertRecord(
            SqliteConnection connection,
            DatabaseRecordSaveMode saveMode,
            SqliteUpsertRecordParameters prm)
        {
            switch(saveMode)
            {
                case DatabaseRecordSaveMode.Insert:
                    InsertRecord(connection, prm.InsertParameters);
                    break;
                case DatabaseRecordSaveMode.Update:
                    UpdateRecord(connection, prm.UpdateParameters);
                    break;
                case DatabaseRecordSaveMode.Upsert:
                    var rowsAffected = UpdateRecord(connection, prm.UpdateParameters);
                    if (rowsAffected == 0)
                    {
                        InsertRecord(connection, prm.InsertParameters);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(saveMode), saveMode, null);
            }
        }

        /// <summary>
        /// Updates a record in the specified SQLite table.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="prm">The parameters for the update operation.</param>
        /// <returns>The number of rows affected.</returns>
        public virtual int UpdateRecord(
            SqliteConnection connection,
            SqliteUpdateRecordParameters prm)
        {
            string setClause = string.Join(", ", prm.Columns
                .Select((col, index) => $"{EscapeColumnName(col)} = {ColumnNameToParameterName(col)}"));
            string whereClause = string.Join(" AND ", prm.WhereColumns
                .Select((col, index) => $"{EscapeColumnName(col)} = {ColumnNameToParameterName(col)}"));

            using var command = connection.CreateCommand();
            command.CommandText =
$"""
UPDATE {EscapeTableName(prm.TableName)}
SET
    {setClause}
WHERE
    {whereClause};
""";

            AddWithValue(command.Parameters, prm.Columns, prm.Values);
            AddWithValue(command.Parameters, prm.WhereColumns, prm.WhereValues);

            var rowsAffected = command.ExecuteNonQuery();
            return rowsAffected;
        }

        /// <summary>
        /// Deletes all records from the specified SQLite table.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="tableName">The name of the table.</param>
        public virtual void DeleteAllRecords(SqliteConnection connection, string tableName)
        {
            using var command = connection.CreateCommand();
            command.CommandText =
$"""
DELETE FROM {EscapeTableName(tableName)};
""";
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Deletes a record from the specified SQLite table based on the provided parameters.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="prm">The parameters for the delete operation.</param>
        /// <returns>The number of rows affected.</returns>
        public virtual int DeleteRecord(SqliteConnection connection, SqliteDeleteRecordParameters prm)
        {
            string whereClause = string.Join(" AND ", prm.WhereColumns
                .Select((col, index) => $"{EscapeColumnName(col)} = {ColumnNameToParameterName(col)}"));

            using var command = connection.CreateCommand();
            command.CommandText =
$"""
DELETE FROM {EscapeTableName(prm.TableName)}
WHERE {whereClause};
""";

            AddWithValue(command.Parameters, prm.WhereColumns, prm.WhereValues);

            var rowsAffected = command.ExecuteNonQuery();
            return rowsAffected;
        }

        /// <summary>
        /// Gets a comma-separated list of escaped column names for use in a SQLite query.
        /// </summary>
        /// <param name="columns">The columns to escape.</param>
        /// <returns>A comma-separated list of escaped column names.</returns>
        public virtual string GetEscapedColumnList(string[] columns)
        {
            var columnList = string.Join(", ", columns.Select((col, index) => $"{EscapeColumnName(col)}"));
            return columnList;
        }

        /// <summary>
        /// Executes the specified function inside a SQLite transaction.
        /// If the function completes successfully, the transaction is committed; otherwise, it is rolled back.
        /// </summary>
        /// <typeparam name="TResult">The type of the result returned by the function.</typeparam>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="func">The function to execute inside the transaction.</param>
        /// <returns>The result returned by the function.</returns>
        public virtual TResult DoInsideTransaction<TResult>(SqliteConnection connection, Func<TResult> func)
        {
            using var transaction = connection.BeginTransaction();
            try
            {
                var result = func();
                transaction.Commit();
                return result;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Executes the specified action inside a SQLite transaction.
        /// If the action completes successfully, the transaction is committed; otherwise, it is rolled back.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="action">The action to execute inside the transaction.</param>
        public virtual void DoInsideTransaction(SqliteConnection connection, Action action)
        {
            using var transaction = connection.BeginTransaction();
            try
            {
                action();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Inserts a record into the specified SQLite table and returns the last inserted row ID.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="prm">The parameters for the insert operation.</param>
        /// <returns>The last inserted row ID.</returns>
        public virtual long? InsertRecordAndGetId(SqliteConnection connection, SqliteInsertRecordParameters prm)
        {
            string valuesClause = string.Join(", ", prm.Columns
                .Select((col, index) => $"{ColumnNameToParameterName(col)}"));

            using var command = connection.CreateCommand();

            var columnList = GetEscapedColumnList(prm.Columns);

            command.CommandText =
$"""
INSERT INTO {EscapeTableName(prm.TableName)} ({columnList})
VALUES ({valuesClause});
SELECT last_insert_rowid();
""";
            AddWithValue(command.Parameters, prm.Columns, prm.Values);

            var id = command.ExecuteScalar() as long?;
            return id;
        }

        /// <summary>
        /// Inserts a record into the specified SQLite table and returns the number of rows affected.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="prm">The parameters for the insert operation.</param>
        /// <returns>The number of rows affected.</returns>
        public virtual int InsertRecord(SqliteConnection connection, SqliteInsertRecordParameters prm)
        {
            string valuesClause = string.Join(", ", prm.Columns
                .Select((col, index) => $"{ColumnNameToParameterName(col)}"));

            using var command = connection.CreateCommand();

            var columnList = GetEscapedColumnList(prm.Columns);

            command.CommandText =
$"""
INSERT INTO {EscapeTableName(prm.TableName)} ({columnList})
VALUES ({valuesClause});
""";
            AddWithValue(command.Parameters, prm.Columns, prm.Values);
            var rowsAffected = command.ExecuteNonQuery();

            return rowsAffected;
        }

        /// <summary>
        /// Gets the SQL representation of the specified <see cref="SqliteOrderByColumn" />.
        /// </summary>
        /// <param name="columnt">The column to get the SQL representation for.</param>
        /// <returns>The SQL representation of the column.</returns>
        public virtual string GetSQL(SqliteOrderByColumn columnt)
        {
            var sb = new StringBuilder();
            sb.Append(EscapeColumnName(columnt.ColumnName));

            if (columnt.Collation != SqliteCollation.NotSpecified)
            {
                sb.Append($" COLLATE {columnt.Collation.ToString().ToUpperInvariant()}");
            }

            if (columnt.SortDirection != SqliteSortDirection.Ascending)
            {
                sb.Append($" {columnt.SortDirection.ToString().ToUpperInvariant()}");
            }

            if (columnt.NullSortOrder != SqliteNullSortOrder.NotSpecified)
            {
                sb.Append($" NULLS {columnt.NullSortOrder.ToString().ToUpperInvariant()}");
            }

            return sb.ToString();
        }

        /// <summary>
        /// Queries data from the specified SQLite table based on the provided parameters
        /// and returns a <see cref="SqliteDataReader" />.
        /// <br/>
        /// More info about SELECT statement: <see href="https://www.sqlite.org/lang_select.html"/>
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="prm">The parameters for the query operation.</param>
        /// <returns>A <see cref="SqliteDataReader" /> containing the query results.</returns>
        public virtual SqliteDataReader QueryData(SqliteConnection connection, SqliteQueryDataParameters prm)
        {
            var command = connection.CreateCommand();

            var s = new StringBuilder();

            var columnList = prm.Columns == null || prm.Columns.Length == 0 ? "*" : GetEscapedColumnList(prm.Columns);

            s.Append(
$"""
SELECT {columnList}
FROM {EscapeTableName(prm.TableName)}
""");

            if (prm.OrderByColumns is not null && prm.OrderByColumns.Length > 0)
            {
                string orderByColumns = string.Join(", ", prm.OrderByColumns
                    .Select((col, index) => $"{GetSQL(col)}"));

                s.AppendLine($"ORDER BY {orderByColumns}");
            }

            if (prm.Limit.HasValue)
            {
                s.AppendLine($" LIMIT {prm.Limit.Value}");
            }

            if (prm.Offset.HasValue)
            {
                s.AppendLine($" OFFSET {prm.Offset.Value}");
            }

            command.CommandText = s.ToString();

            var reader = command.ExecuteReader();
            return reader;
        }

        /// <summary>
        /// Creates a new table in the specified SQLite connection based on the provided parameters.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="prm">The parameters for creating the table.</param>
        public virtual void CreateTable(DbConnection connection, SqliteCreateTableParameters prm)
        {
            ArgumentNullException.ThrowIfNull(connection);
            ArgumentNullException.ThrowIfNull(prm);

            string sql = GetCreateTableSql(prm);

            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Creates a new <see cref="SqliteColumnDefinition" /> based
        /// on the provided <see cref="InstanceFieldDescriptor" />.
        /// </summary>
        /// <param name="descriptor">The instance field descriptor.</param>
        /// <returns>The corresponding SQLite column definition.</returns>
        public virtual SqliteColumnDefinition CreateColumnDefinition(InstanceFieldDescriptor descriptor)
        {
            var isNullable = AssemblyUtils.IsNullableType(descriptor.FieldType);

            var columnDefinition = new SqliteColumnDefinition
            {
                Name = descriptor.Name,
                DataType = descriptor.FieldType,
                NotNull = !isNullable,
            };

            return columnDefinition;
        }

        /// <summary>
        /// Creates a new <see cref="SqliteCreateTableParameters" /> instance based on the provided table name,
        /// instance field descriptors, and optional ID field name.
        /// </summary>
        /// <param name="tableName">The name of the table.</param>
        /// <param name="descriptors">The instance field descriptors.</param>
        /// <param name="idFieldName">The optional ID field name.</param>
        /// <returns>The corresponding <see cref="SqliteCreateTableParameters" /> instance.</returns>
        public virtual SqliteCreateTableParameters? CreateTableParameters(
            string tableName,
            IEnumerable<InstanceFieldDescriptor>? descriptors,
            string? idFieldName)
        {
            if (descriptors is null || !descriptors.Any())
                return null;

            var prm = new SqliteCreateTableParameters
            {
                TableName = tableName,
                IfNotExists = true,
                Strict = false,
            };

            if (idFieldName is not null)
            {
                var idField = new SqliteColumnDefinition
                {
                    Name = idFieldName,
                    DataType = typeof(int),
                    PrimaryKey = true,
                    AutoIncrement = true,
                    NotNull = true,
                };

                prm.Columns.Add(idField);
            }

            foreach(var descriptor in descriptors)
            {
                if (descriptor.Name == idFieldName)
                    continue;
                var columnDefinition = CreateColumnDefinition(descriptor);
                prm.Columns.Add(columnDefinition);
            }

            return prm;
        }

        /// <summary>
        /// Generates the SQL statement for creating a new table based on the provided parameters.
        /// </summary>
        /// <param name="prm">The parameters for creating the table.</param>
        /// <returns>The SQL statement for creating the table.</returns>
        public virtual string GetCreateTableSql(SqliteCreateTableParameters prm)
        {
            ArgumentNullException.ThrowIfNull(prm);

            if (prm.Columns.Count == 0)
                throw new ArgumentException(
                    "At least one column is required.", nameof(prm));

            if (prm.Temporary &&
                !string.IsNullOrEmpty(prm.SchemaName) &&
                !string.Equals(prm.SchemaName, "temp",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Temporary tables must use the temp schema.",
                    nameof(prm));
            }

            var sql = new StringBuilder();

            sql.Append("CREATE ");

            if (prm.Temporary)
                sql.Append("TEMP ");

            sql.Append("TABLE ");

            if (prm.IfNotExists)
                sql.Append("IF NOT EXISTS ");

            if (!string.IsNullOrEmpty(prm.SchemaName))
            {
                sql.Append(EscapeColumnName(prm.SchemaName));
                sql.Append('.');
            }

            sql.Append(EscapeTableName(prm.TableName));
            sql.AppendLine();
            sql.AppendLine("(");

            var definitions = new List<string>();

            foreach (var column in prm.Columns)
            {
                definitions.Add("    " + GetColumnSql(column, prm));
            }

            foreach (var constraint in prm.Constraints)
            {
                definitions.Add("    " + GetConstraintSql(constraint));
            }

            sql.AppendLine(string.Join("," + Environment.NewLine,
                definitions));

            sql.Append(')');

            var options = new List<string>();

            if (prm.WithoutRowId)
                options.Add("WITHOUT ROWID");

            if (prm.Strict)
                options.Add("STRICT");

            if (options.Count > 0)
            {
                sql.Append(' ');
                sql.Append(string.Join(", ", options));
            }

            sql.Append(';');

            return sql.ToString();
        }

        /// <summary>
        /// Gets the SQL representation of the specified <see cref="SqliteColumnDefinition" />.
        /// </summary>
        /// <param name="column">The column definition.</param>
        /// <param name="prm">The create table parameters.</param>
        /// <returns>The SQL representation of the column.</returns>
        /// <exception cref="ArgumentException"></exception>
        protected virtual string GetColumnSql(SqliteColumnDefinition column, SqliteCreateTableParameters prm)
        {
            var sql = new StringBuilder();

            sql.Append(EscapeColumnName(column.Name));
            sql.Append(' ');
            sql.Append(GetSqliteType(column.DataType) ?? "TEXT");

            if (column.AutoIncrement &&
                (!column.PrimaryKey ||
                 column.DataType != typeof(long) &&
                 column.DataType != typeof(int) ||
                 prm.WithoutRowId))
            {
                throw new ArgumentException(
                    $"Invalid AUTOINCREMENT column '{column.Name}'.");
            }

            if (column.PrimaryKey)
                sql.Append(" PRIMARY KEY");

            if (column.AutoIncrement)
                sql.Append(" AUTOINCREMENT");

            if (column.NotNull)
                sql.Append(" NOT NULL");

            if (column.Unique)
                sql.Append(" UNIQUE");

            if (!string.IsNullOrEmpty(column.DefaultExpression))
            {
                sql.Append(" DEFAULT ");
                sql.Append(column.DefaultExpression);
            }

            if (!string.IsNullOrEmpty(column.CheckExpression))
            {
                sql.Append(" CHECK (");
                sql.Append(column.CheckExpression);
                sql.Append(')');
            }

            if (!string.IsNullOrEmpty(column.Collation))
            {
                sql.Append(" COLLATE ");
                sql.Append(EscapeColumnName(column.Collation));
            }

            if (!string.IsNullOrEmpty(column.ReferencesTable))
            {
                sql.Append(" REFERENCES ");
                sql.Append(EscapeTableName(column.ReferencesTable));

                if (!string.IsNullOrEmpty(column.ReferencesColumn))
                {
                    sql.Append('(');
                    sql.Append(EscapeColumnName(column.ReferencesColumn));
                    sql.Append(')');
                }
            }

            return sql.ToString();
        }

        /// <summary>
        /// Gets the SQL representation of the specified <see cref="SqliteTableConstraint" />.
        /// </summary>
        /// <param name="constraint">The table constraint.</param>
        /// <returns>The SQL representation of the table constraint.</returns>
        protected virtual string GetConstraintSql(SqliteTableConstraint constraint)
        {
            var sql = new StringBuilder();

            if (!string.IsNullOrEmpty(constraint.Name))
            {
                sql.Append("CONSTRAINT ");
                sql.Append(EscapeColumnName(constraint.Name));
                sql.Append(' ');
            }

            sql.Append(constraint.Expression);

            return sql.ToString();
        }
    }
}
