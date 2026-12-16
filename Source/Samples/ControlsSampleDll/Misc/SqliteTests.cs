using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.Sqlite;

namespace ControlsSample
{
    public static class SqliteTests
    {
        public static string NorthwindDatabasePath { get; } = PathUtils.GetAppSubFolder("Databases") + "northwind.sqlite";

        public static Lazy<SqliteConnection> NorthwindConnection { get; } = new Lazy<SqliteConnection>(() =>
        {
            var result = SqliteHelper.Instance.CreateConnection(NorthwindDatabasePath);
            result.Open();

            return result;
        });

        public static void LogTables()
        {
            var tables = SqliteHelper.Instance.GetTableNames(NorthwindConnection.Value);
            foreach (var table in tables)
            {
                App.Log($"Table: {table}");
            }
        }

        public static void TestSqlite()
        {
            LogTables();
        }
    }
}
