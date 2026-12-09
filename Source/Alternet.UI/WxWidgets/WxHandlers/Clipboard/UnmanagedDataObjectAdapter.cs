using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

using Alternet.Drawing;
using Alternet.UI.Native;

namespace Alternet.UI
{
    internal class UnmanagedDataObjectAdapter : IDataObject, IDoCommand
    {
        private readonly UnmanagedDataObject dataObject;

        internal UnmanagedDataObjectAdapter(UnmanagedDataObject dataObject)
        {
            this.dataObject = dataObject;
        }

        public object? GetData(string format)
        {
            try
            {
                if (format == DataFormats.Text)
                {
                    var s = NativeStringSpan.InvokeWithResult(format, dataObject.GetStringData);
                    return s.ToString();
                }

                if (format == DataFormats.Files)
                {
                    return NativeStringSpan.InvokeWithResult(format, span =>
                    {
                        return dataObject.GetFileNamesData(span).ToString().Split('|');
                    });
                }

                if (format == DataFormats.Bitmap)
                {
                    return NativeStringSpan.InvokeWithResult(format, span =>
                    {
                        return new Bitmap(new UnmanagedStreamAdapter(dataObject.GetStreamData(span)));
                    });
                }

                if (format == DataFormats.Serializable)
                {
                    var nativeStream = NativeUtils.Invoke(DataFormats.AlternetUISerializable, dataObject.GetStreamData);
                    if (nativeStream is null)
                        return null;
                    var stream = new UnmanagedStreamAdapter(nativeStream);
                    var data = DataObject.DeserializeDataObject(stream);
                    return data;
                }

                var nativeStream2 = NativeUtils.Invoke(format, dataObject.GetStreamData);
                if (nativeStream2 is null)
                    return null;
                var stream2 = new UnmanagedStreamAdapter(nativeStream2);
                var data2 = DataObject.DeserializeDataObject(stream2);
                return data2;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error retrieving data from clipboard for format '{format}': {ex.Message}");
                return null;
            }
        }

        public object? DoCommand(string cmdName, params object?[] args)
        {
            if(cmdName == "log")
            {
                Log();
            }

            return null;
        }

        public void Log()
        {
            App.LogBeginSection();

            for(int i = 1; i < (int)ClipboardDataFormatId.Max; i++)
            {
                var format = (ClipboardDataFormatId)i;
                var present = GetNativeDataPresent(format);

                if(present)
                {
                    App.Log($"Clipboard contains format: {format}");
                }
            }

            App.LogEndSection();
        }

        internal bool GetNativeDataPresent(ClipboardDataFormatId format)
        {
            if (!DataFormats.IsValidOnWindowsMacLinux(format))
                return false;
            return dataObject.GetNativeDataPresent((int)format);
        }

        public bool GetDataPresent(string format)
        {
            if (format == DataFormats.Serializable)
                format = DataFormats.AlternetUISerializable;

            return NativeStringSpan.InvokeWithResult(format, s => dataObject.GetDataPresent(s));
        }

        /// <inheritdoc/>
        public virtual bool GetDataPresent(Type format) => format is not null && GetDataPresent(format.FullName!);

        /// <inheritdoc/>
        public virtual object? GetData(Type format) => format is null ? null : GetData(format.FullName!);

        public string[] GetFormats()
        {
            var nativeFormats = NativeUtils.ToStringArray(dataObject.Formats);
            return nativeFormats;
        }

        public void SetData(string format, object data)
        {
            UnmanagedDataObjectService.SetData(dataObject, format, data);
        }

        public void SetData(object data)
        {
            SetData(ClipboardUtils.DetectFormatFromData(data), data);
        }

        public bool HasFormat(ClipboardDataFormatId format)
        {
            if (!DataFormats.IsValidOnWindowsMacLinux(format))
                return false;
            return dataObject.GetNativeDataPresent((int)format);
        }

        public bool HasFormat(string format)
        {
            return NativeStringSpan.InvokeWithResult(format, s => dataObject.GetDataPresent(s));
        }
    }
}