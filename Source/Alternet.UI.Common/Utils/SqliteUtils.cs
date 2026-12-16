using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Microsoft.Data.Sqlite;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a column to order by in a SQLite query, along with its sort direction, null sort order, and collation.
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
    public static class SqliteUtils
    {
        /// <summary>
        /// Gets the connection string for the specified SQLite database path.
        /// </summary>
        /// <param name="databasePath">The path to the SQLite database file.</param>
        /// <param name="mode">The SQLite open mode.</param>
        /// <returns>The connection string.</returns>
        public static string GetConnectionString(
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
        public static SqliteConnectionStringBuilder CreateConnectionStringBuilder(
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
        public static SqliteConnection CreateMemoryConnection(SqliteCacheMode cacheMode = SqliteCacheMode.Default)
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
        public static SqliteConnection CreateConnection(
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
        public static IEnumerable<string> GetTableNames(
            SqliteConnection connection,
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
        public static string ColumnNameToParameterName(string columnName, string prefix = "$")
        {
            if (string.IsNullOrEmpty(columnName))
                throw new ArgumentException("Column name cannot be null or empty.", nameof(columnName));
            var parameterName = columnName.Replace(" ", "_").Replace("-", "_");
            return $"{prefix}{parameterName}";
        }

        /// <summary>
        /// Represents the parameters for updating a record in a SQLite table.
        /// </summary>
        /// <param name="TableName">The name of the table.</param>
        /// <param name="Columns">The columns to update.</param>
        /// <param name="Values">The values to update the columns with.</param>
        /// <param name="WhereColumns">The columns to use in the WHERE clause.</param>
        /// <param name="WhereValues">The values to use in the WHERE clause.</param>
        public record UpdateRecordParameters(
            string TableName,
            string[] Columns,
            object?[] Values,
            string[] WhereColumns,
            object?[] WhereValues);

        /// <summary>
        /// Adds parameters with values to the specified <see cref="SqliteParameterCollection" />.
        /// </summary>
        /// <param name="parameters">The parameter collection to add the parameters to.</param>
        /// <param name="columns">The columns to use as parameter names.</param>
        /// <param name="values">The values to assign to the parameters.</param>
        public static void AddWithValue(
            SqliteParameterCollection parameters,
            string[] columns,
            object?[] values)
        {
            for (int i = 0; i < columns.Length; i++)
            {
                parameters.AddWithValue(
                    ColumnNameToParameterName(columns[i]), values[i] ?? DBNull.Value);
            }
        }

        /// <summary>
        /// Updates a record in the specified SQLite table.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="prm">The parameters for the update operation.</param>
        /// <returns>The number of rows affected.</returns>
        public static int UpdateRecord(
            SqliteConnection connection,
            UpdateRecordParameters prm)
        {
            string setClause = string.Join(", ", prm.Columns
                .Select((col, index) => $"{col} = {ColumnNameToParameterName(col)}"));
            string whereClause = string.Join(" AND ", prm.WhereColumns
                .Select((col, index) => $"{col} = {ColumnNameToParameterName(col)}"));

            using var command = connection.CreateCommand();
            command.CommandText =
$"""
UPDATE {prm.TableName}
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
        /// Represents the parameters for deleting a record from a SQLite table.
        /// </summary>
        /// <param name="TableName">The name of the table to delete the record from.</param>
        /// <param name="WhereColumns">The columns to use in the WHERE clause.</param>
        /// <param name="WhereValues">The values to use in the WHERE clause.</param>
        public record DeleteRecordParameters(
            string TableName,
            string[] WhereColumns,
            object?[] WhereValues);

        /// <summary>
        /// Deletes a record from the specified SQLite table based on the provided parameters.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="prm">The parameters for the delete operation.</param>
        /// <returns>The number of rows affected.</returns>
        public static int DeleteRecord(SqliteConnection connection, DeleteRecordParameters prm)
        {
            string whereClause = string.Join(" AND ", prm.WhereColumns
                .Select((col, index) => $"{col} = {ColumnNameToParameterName(col)}"));

            using var command = connection.CreateCommand();
            command.CommandText =
$"""
DELETE FROM {prm.TableName}
WHERE {whereClause};
""";

            AddWithValue(command.Parameters, prm.WhereColumns, prm.WhereValues);

            var rowsAffected = command.ExecuteNonQuery();
            return rowsAffected;
        }

        /// <summary>
        /// Represents the parameters for inserting a record into a SQLite table.
        /// </summary>
        /// <param name="TableName">The name of the table.</param>
        /// <param name="Columns">The columns to insert values into.</param>
        /// <param name="Values">The values to insert into the columns.</param>
        public record InsertRecordParameters(
            string TableName,
            string[] Columns,
            object?[] Values);

        /// <summary>
        /// Inserts a record into the specified SQLite table and returns the last inserted row ID.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="prm">The parameters for the insert operation.</param>
        /// <returns>The last inserted row ID.</returns>
        public static long? InsertRecordAndGetId(SqliteConnection connection, InsertRecordParameters prm)
        {
            string valuesClause = string.Join(", ", prm.Columns
                .Select((col, index) => $"{ColumnNameToParameterName(col)}"));

            using var command = connection.CreateCommand();

            command.CommandText =
$"""
INSERT INTO {prm.TableName} ({string.Join(", ", prm.Columns)})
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
        public static int InsertRecord(SqliteConnection connection, InsertRecordParameters prm)
        {
            string valuesClause = string.Join(", ", prm.Columns
                .Select((col, index) => $"{ColumnNameToParameterName(col)}"));

            using var command = connection.CreateCommand();

            command.CommandText =
$"""
INSERT INTO {prm.TableName} ({string.Join(", ", prm.Columns)})
VALUES ({valuesClause});
""";
            AddWithValue(command.Parameters, prm.Columns, prm.Values);
            var rowsAffected = command.ExecuteNonQuery();

            return rowsAffected;
        }

        /// <summary>
        /// Represents the parameters for querying data from a SQLite table.
        /// </summary>
        /// <param name="TableName">The name of the table to query.</param>
        /// <param name="Columns">The columns to select.</param>
        /// <param name="OrderByColumns">The columns to order the results by.</param>
        public record QueryDataParameters(
            string TableName,
            string[] Columns,
            SqliteOrderByColumn[] OrderByColumns);

        /// <summary>
        /// Gets the SQL representation of the specified <see cref="SqliteOrderByColumn" />.
        /// </summary>
        /// <param name="columnt">The column to get the SQL representation for.</param>
        /// <returns>The SQL representation of the column.</returns>
        public static string GetSQL(SqliteOrderByColumn columnt)
        {
            var sb = new StringBuilder();
            sb.Append(columnt.ColumnName);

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
        public static SqliteDataReader QueryData(SqliteConnection connection, QueryDataParameters prm)
        {
            var command = connection.CreateCommand();
            var s =
$"""
SELECT {string.Join(", ", prm.Columns)}
FROM {prm.TableName}
""";

            if(prm.OrderByColumns.Length > 0)
            {
                string orderByColumns = string.Join(", ", prm.OrderByColumns
                    .Select((col, index) => $"{GetSQL(col)}"));

                s += $"ORDER BY {orderByColumns}";
            }

            command.CommandText = s;

            var reader = command.ExecuteReader();
            return reader;
        }

        private static void SampleQueryData(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText =
$"""
SELECT Id, Name, Age
FROM Persons
ORDER BY Name;
""";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                var id = reader.GetInt64(0);
                var name = reader.GetString(1);
                var age = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2);

                Console.WriteLine($"{id}: {name}, {age}");
            }
        }

        private static void SampleCreateTable(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText =
            """
CREATE TABLE IF NOT EXISTS Persons
(
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Age INTEGER
);
""";
            command.ExecuteNonQuery();
        }

        /*
SQLite	C#
INTEGER	long (Int64)
REAL	double
TEXT	string
BLOB	byte[]
NULL	null
        
CREATE TABLE Persons
(
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    Age INTEGER NOT NULL
);
        SqliteType
        */
    }
}
