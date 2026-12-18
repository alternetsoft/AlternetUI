using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Provides a helper class for working with data-related operations.
    /// </summary>
    public class DataHelper
    {
        /// <summary>
        /// Gets or sets the default instance of <see cref="DataHelper"/>
        /// </summary>
        public static DataHelper Instance { get; set; } = new DataHelper();

        /// <summary>
        /// Logs the data from the specified <see cref="IDataReader" /> to the console.
        /// </summary>
        /// <param name="reader">The data reader containing the data to log.</param>
        /// <param name="maxRecords">The maximum number of records to log.</param>
        /// <param name="logWriter">The log writer to use for logging.</param>
        public virtual void LogDataReader(
            IDataReader reader,
            int maxRecords = 100,
            IStructuredTextWriter? logWriter = null)
        {
            if (reader is null || maxRecords <= 0)
                return;

            var console = logWriter ?? LogWriter.Application;

            int fieldCount = reader.FieldCount;

            // Log column names.
            var sb = new StringBuilder();

            for (int i = 0; i < fieldCount; i++)
            {
                if (i > 0)
                    sb.Append(" | ");

                sb.Append(reader.GetName(i));
            }

            console.WriteLine(sb.ToString());

            // Log records.
            int count = 0;

            while (count < maxRecords && reader.Read())
            {
                sb.Clear();

                for (int i = 0; i < fieldCount; i++)
                {
                    if (i > 0)
                        sb.Append(" | ");

                    sb.Append(reader.IsDBNull(i)
                        ? "NULL"
                        : reader.GetValue(i)?.ToString());
                }

                console.WriteLine(sb.ToString());
                count++;
            }

            console.WriteLine($"Records logged: {count}");
        }

        /// <summary>
        /// Converts the data from an <see cref="IDataReader"/> to a <see cref="DataTable"/>.
        /// </summary>
        /// <param name="reader">The data reader containing the data to convert.</param>
        /// <param name="loadOption">The load option to use when loading the data.</param>
        /// <param name="errorHandler">The error handler to use when loading the data.</param>
        /// <returns>A <see cref="DataTable"/> containing the data from the reader.</returns>
        public virtual DataTable ToDataTable(
            IDataReader reader,
            LoadOption loadOption = LoadOption.PreserveChanges,
            FillErrorEventHandler? errorHandler = null)
        {
            var table = new DataTable();
            table.Load(reader, loadOption, errorHandler);
            return table;
        }
    }
}
