using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Microsoft.Data.Sqlite;

namespace Alternet.UI
{
    /// <summary>
    /// Provides utility methods for working with SQLite databases.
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

        private static void SampleInsertAndGetGeneratedId(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText =
            """
INSERT INTO Persons (Name, Age)
VALUES ($name, $age);

SELECT last_insert_rowid();
""";

            command.Parameters.AddWithValue("$name", "John");
            command.Parameters.AddWithValue("$age", 30);

            var id = command.ExecuteScalar() as long?;

            Console.WriteLine($"New Id = {id}");
        }

        private static void SampleAddRecord(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText =
            """
INSERT INTO Persons (Name, Age)
VALUES ($name, $age);
""";

            command.Parameters.AddWithValue("$name", "John");
            command.Parameters.AddWithValue("$age", 30);

            var rowsAffected = command.ExecuteNonQuery();

            Console.WriteLine($"Inserted rows: {rowsAffected}");
        }

        private static void SampleQueryWithParameters(SqliteConnection connection)
        {
            var command = connection.CreateCommand();
            command.CommandText =
            """
SELECT Id, Name, Age
FROM Persons
WHERE Age >= $minAge;
""";

            command.Parameters.AddWithValue("$minAge", 18);

            using var reader = command.ExecuteReader();
        }

        private static void SampleQueryData(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText =
            """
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

        */
    }
}
