using System;
using System.Collections.Generic;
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

        private static void SampleUpdateRecord(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText =
            """
UPDATE Persons
SET Name = $name,
    Age = $age
WHERE Id = $id;
""";

            command.Parameters.AddWithValue("$id", 1);
            command.Parameters.AddWithValue("$name", "John Smith");
            command.Parameters.AddWithValue("$age", 35);

            var rowsAffected = command.ExecuteNonQuery();

            Console.WriteLine($"Updated rows: {rowsAffected}");
        }

        private static void SampleDeleteRecord(SqliteConnection connection)
        {
            using var command = connection.CreateCommand();
            command.CommandText =
            """
DELETE FROM Persons
WHERE Id = $id;
""";

            command.Parameters.AddWithValue("$id", 1);

            var rowsAffected = command.ExecuteNonQuery();

            Console.WriteLine($"Deleted rows: {rowsAffected}");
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
