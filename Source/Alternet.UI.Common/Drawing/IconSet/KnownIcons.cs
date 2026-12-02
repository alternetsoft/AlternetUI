using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SkiaSharp;

using Alternet.Drawing;

namespace Alternet.UI
{
    /// <summary>
    /// Provides access to commonly used icons.
    /// </summary>
    public static class KnownIcons
    {
        private static IconSet? defaultIcon;
        private static IconSet? dayNumberIcon;
        private static IconSet? schedulerIcon;

        static KnownIcons()
        {
        }

        /// <summary>
        /// Gets template for the resource URLs.
        /// </summary>
        public static string ResTemplate { get; } =
            "embres:Alternet.UI.Common.Resources.Ico.{0}.ico?assembly=Alternet.UI.Common";

        /// <summary>
        /// Gets or sets url used to load default icon.
        /// </summary>
        public static string UrlDefault { get; set; } = GetImageUrl("Sample");

        /// <summary>
        /// Gets or sets the default <see cref="IconSet"/> instance.
        /// If not assigned, it will be loaded from <see cref="UrlDefault"/>.
        /// </summary>
        public static IconSet? Default
        {
            get
            {
                return defaultIcon ??= IconSet.FromUrlOrNull(UrlDefault);
            }

            set => defaultIcon = value;
        }

        /// <summary>
        /// Gets the <see cref="IconSet"/> instance of the main window or the default icon
        /// if the main window or its icon is not available.
        /// </summary>
        public static IconSet? MainWindowOrDefault
        {
            get
            {
                return App.MainWindow?.Icon ?? Default;
            }
        }

        /// <summary>
        /// Gets or sets the day number <see cref="IconSet"/> instance.
        /// This icon contains a number of the current day on it.
        /// If not assigned, it will be created with the default settings.
        /// </summary>
        public static IconSet DayNumber
        {
            get
            {
                return dayNumberIcon ??= CreateIconWithText(txt: DateTime.Now.Day.ToString());
            }

            set
            {
                dayNumberIcon = value;
            }
        }

        /// <summary>
        /// Gets or sets the scheduler <see cref="IconSet"/> instance.
        /// </summary>
        public static IconSet Scheduler
        {
            get
            {
                return schedulerIcon ??= CreateIconWithText(txt: "sc");
            }

            set
            {
                schedulerIcon = value;
            }
        }

        /// <summary>
        /// Creates an icon with the specified background and foreground colors,
        /// and an optional text to display on the icon.
        /// </summary>
        /// <param name="backColor">The background color of the icon.</param>
        /// <param name="foreColor">The foreground color of the icon.</param>
        /// <param name="txt">An optional text to display on the icon.</param>
        /// <returns>The created <see cref="IconSet"/>.</returns>
        public static IconSet CreateIconWithText(
            SKColor? backColor = null,
            SKColor? foreColor = null,
            string txt = "")
        {
            var image16 = CreateBitmapWithText(16, backColor, foreColor, txt);
            var image32 = CreateBitmapWithText(32, backColor, foreColor, txt);
            var image48 = CreateBitmapWithText(48, backColor, foreColor, txt);
            var image64 = CreateBitmapWithText(64, backColor, foreColor, txt);

            Bitmap i16 = (Bitmap)image16;
            Bitmap i32 = (Bitmap)image32;
            Bitmap i48 = (Bitmap)image48;
            Bitmap i64 = (Bitmap)image64;

            IconSet result = new (i16, i32, i48, i64);
            return result;
        }

        /// <summary>
        /// Creates a bitmap with the specified size, background and foreground colors,
        /// and an optional text to display on the icon.
        /// </summary>
        /// <param name="size">The size of the icon.</param>
        /// <param name="backColor">The background color of the icon.</param>
        /// <param name="foreColor">The foreground color of the icon.</param>
        /// <param name="txt">An optional text to display on the icon.</param>
        /// <param name="font">An optional font to use for the text.</param>
        /// <returns>The created <see cref="SKBitmap"/>.</returns>
        public static SKBitmap CreateBitmapWithText(
            int size,
            SKColor? backColor = null,
            SKColor? foreColor = null,
            string txt = "",
            Font? font = null)
        {
            var bitmap = new SKBitmap(size, size);
            using var canvas = new SKCanvas(bitmap);
            DrawIconTextOnCanvas(canvas, size, backColor, foreColor, txt, font);
            return bitmap;
        }

        /// <summary>
        /// Creates a stream containing an SVG image with the specified size,
        /// background and foreground colors,
        /// and an optional text to display on the icon.
        /// </summary>
        /// <param name="stream">The stream to which the SVG image will be written.</param>
        /// <param name="size">The size of the icon.</param>
        /// <param name="backColor">The background color of the icon.</param>
        /// <param name="foreColor">The foreground color of the icon.</param>
        /// <param name="txt">An optional text to display on the icon.</param>
        /// <param name="font">An optional font to use for the text.</param>
        public static void WriteSvgStreamWithText(
            Stream stream,
            int size,
            SKColor? backColor = null,
            SKColor? foreColor = null,
            string txt = "",
            Font? font = null)
        {
            var bounds = new SKRect(0, 0, size, size);
            using var canvas = SKSvgCanvas.Create(bounds, stream);
            DrawIconTextOnCanvas(canvas, size, backColor, foreColor, txt, font);
            canvas.Flush();
        }

        /// <summary>
        /// Creates an SVG file with the specified size, background and foreground colors,
        /// and an optional text to display on the icon.
        /// </summary>
        /// <param name="filePath">The path to the file to create.</param>
        /// <param name="size">The size of the icon.</param>
        /// <param name="backColor">The background color of the icon.</param>
        /// <param name="foreColor">The foreground color of the icon.</param>
        /// <param name="txt">An optional text to display on the icon.</param>
        /// <param name="font">An optional font to use for the text.</param>
        public static bool CreateSvgFileWithText(
            string? filePath,
            int size,
            SKColor? backColor = null,
            SKColor? foreColor = null,
            string txt = "",
            Font? font = null)
        {
            if (string.IsNullOrEmpty(filePath))
                return false;

            using var stream = File.Create(filePath);
            WriteSvgStreamWithText(stream, size, backColor, foreColor, txt, font);
            return true;
        }

        /// <summary>
        /// Draws an icon with the specified background and foreground colors,
        /// and an optional text to display on the icon, on the provided canvas.
        /// </summary>
        /// <param name="canvas">The canvas on which to draw the icon.</param>
        /// <param name="size">The size of the icon.</param>
        /// <param name="backColor">The background color of the icon.</param>
        /// <param name="foreColor">The foreground color of the icon.</param>
        /// <param name="font">An optional font to use for the text.</param>
        /// <param name="txt">An optional text to display on the icon.</param>
        public static void DrawIconTextOnCanvas(
            SKCanvas canvas,
            int size,
            SKColor? backColor = null,
            SKColor? foreColor = null,
            string txt = "",
            Font? font = null)
        {
            canvas.Clear(SKColors.Transparent);

            float padding = size * 0.1f;

            var rect = new SKRect(
                padding,
                padding,
                size - padding,
                size - padding);

            float radius = size * 0.15f;

            using var paint = new SKPaint
            {
                Color = backColor ?? DefaultColors.GetWindowBackColor(true),
                IsAntialias = true
            };

            canvas.DrawRoundRect(rect, radius, radius, paint);

            paint.Color = DefaultColors.BorderColor.GetColor(true);
            paint.IsStroke = true;
            canvas.DrawRoundRect(rect, radius, radius, paint);

            string text = txt;

            using var textPaint = new SKPaint
            {
                Color = foreColor ?? DefaultColors.GetWindowForeColor(true),
                IsAntialias = true,
            };

            var family = font?.FontFamily ?? Font.Default.AsBold.FontFamily;
            using var skiaFont = new SKFont(family.SkiaTypeface, size * 0.55f);

            SKRect bounds = new();
            skiaFont.MeasureText(text, out bounds);

            float x = rect.MidX - bounds.MidX;
            float y = rect.MidY - bounds.MidY;

            canvas.DrawText(text, x, y, SKTextAlign.Left, skiaFont, textPaint);
        }

        /// <summary>
        /// Gets the stream for the default icon.
        /// </summary>
        /// <returns>The stream for the default icon, or <c>null</c> if the icon cannot be loaded.</returns>
        public static Stream? GetDefaultIconStream()
        {
            var stream = ResourceLoader.StreamFromUrlOrDefault(UrlDefault);
            return stream;
        }

        [Conditional("DEBUG")]
        internal static void ExportIconImages()
        {
        }

        [Conditional("DEBUG")]
        internal static void SampleExport()
        {
            CreateIconWithText(null, null, "ui").ExportImagesToFiles(null, null, "ui");
            CreateIconWithText(null, null, "ai").ExportImagesToFiles(null, null, "ai");

            CreateSvg("{DOCUMENTS}/maui-scheduler-icon.svg", "sc");
            CreateSvg("{DOCUMENTS}/maui-debugger-cs-icon.svg", "c#");
            CreateSvg("{DOCUMENTS}/maui-debugger-py-icon.svg", "py");
            CreateSvg("{DOCUMENTS}/maui-ai-icon.svg", "ai");
            CreateSvg("{DOCUMENTS}/maui-ui-icon.svg", "ui");
        }

        [Conditional("DEBUG")]
        internal static void CreateSvg(string filePath, string txt)
        {
            var backColor = Color.FromRgb(81,43,212);
            var replaced = PathUtils.PathVariables.Replace(filePath);
            CreateSvgFileWithText(replaced, 512, backColor: backColor, foreColor: null, txt, font: null);
        }

        private static string GetImageUrl(string name) => string.Format(ResTemplate, name);        
    }
}