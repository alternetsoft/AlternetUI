using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Data.Sqlite;

namespace ControlsSample
{
    public static class SqliteTests
    {
        public static string NorthwindDatabasePath { get; } = PathUtils.GetAppSubFolder("Databases") + "northwind.sqlite";

        private static Lazy<PopupListBox> popupListBox { get; } = new Lazy<PopupListBox>(() =>
        {
            var result = new PopupListBox();
            return result;
        });

        public static Lazy<SqliteConnection> NorthwindConnection { get; } = new Lazy<SqliteConnection>(() =>
        {
            var result = SqliteHelper.Instance.CreateConnection(NorthwindDatabasePath);
            result.Open();

            return result;
        });

        public static void ShowTablesPopup()
        {
            var tables = SqliteHelper.Instance.GetTableNames(NorthwindConnection.Value);
            popupListBox.Value.MainControl.RemoveAll();
            popupListBox.Value.MainControl.AddRange(tables);
            popupListBox.Value.AfterHide -= PopupListBox_AfterHide;
            popupListBox.Value.AfterHide += PopupListBox_AfterHide;
            popupListBox.Value.ShowPopup(null, HVDropDownAlignment.Center);

            void PopupListBox_AfterHide(object? sender, EventArgs e)
            {
                popupListBox.Value.AfterHide -= PopupListBox_AfterHide;

                if (popupListBox.Value.PopupResult == ModalResult.Accepted)
                {
                    var tableName = popupListBox.Value.ResultItem?.Text;

                    if (tableName is not null)
                    {
                        App.Log($"Selected table: {tableName}");

                        var prm = new SqliteQueryDataParameters
                        {
                            TableName = tableName,
                            Limit = 50,
                        };

                        var reader = SqliteHelper.Instance.QueryData(NorthwindConnection.Value, prm);

                        SqliteHelper.Instance.LogDataReader(reader);
                    }
                }
            }
        }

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
            ShowTablesPopup();
        }
    }
}
