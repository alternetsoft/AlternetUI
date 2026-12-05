using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;

using SkiaSharp;

namespace Alternet.UI
{
    /// <summary>
    /// Contains static methods related to drawing.
    /// </summary>
    public static partial class DrawingUtils
    {
        /// <summary>
        /// Gets or sets the threshold for determining whether an image should be scaled.
        /// When scale factor is greater than this threshold, the image will be scaled. The default value is 1.5f.
        /// This property is used to determine whether to scale images when the scale factor is greater than 1.0f.
        /// It is used in <see cref="CoerceImageScaleFactor"/>.
        /// </summary>
        public static float ImageScaleTreshold { get; set; } = 1.5f;

        /// <summary>
        /// Gets or sets a function that can override the default behavior of coercing the image scale factor.
        /// It is used in <see cref="CoerceImageScaleFactor"/>.
        /// </summary>
        public static Func<float, float>? CoerceImageScaleFactorOverride { get; set; }

        /// <summary>
        /// Constant used to indicate the alpha value conventionally defined as the complete
        /// transparency.
        /// </summary>
        public const byte AlphaChannelTransparent = 0;

        /// <summary>
        /// Constant used for default threshold separating transparent pixels from opaque for a
        /// few functions dealing with alpha and fully opaque.
        /// </summary>
        public const byte AlphaChannelThreshold = 0x80;

        /// <summary>
        /// Constant used to indicate the alpha value conventionally defined as the complete opacity.
        /// </summary>
        public const byte AlphaChannelOpaque = 0xff;

        /// <summary>
        /// Gets or sets space characters used to split strings when they are word wrapped.
        /// </summary>
        public static char[] SpaceCharsUsedToSplit = new char[] { ' ', '\u00A0' };

        /// <summary>
        /// Fills array with alpha component data with the specified alpha value.
        /// </summary>
        /// <param name="alpha">Array of alpha components.</param>
        /// <param name="fill">Value to fill.</param>
        public static unsafe void FillAlphaData(byte[] alpha, byte fill)
        {
            fixed (byte* alphaPtr = alpha)
            {
                BaseMemory.Fill((IntPtr)alphaPtr, fill, alpha.Length);
            }
        }

        /// <summary>
        /// Gets the maximum size of the specified strings when drawn with the specified font on the specified graphics context.
        /// </summary>
        /// <param name="dc">The graphics context used to measure the text.</param>
        /// <param name="font">The font used to measure the text.</param>
        /// <param name="strings">The strings to measure.</param>
        /// <returns>The maximum size of the specified strings.</returns>
        public static SizeD GetMaxStringSize(Graphics dc, Font font, params string[] strings)
        {
            SizeD maxSize = SizeD.Empty;
            foreach (var str in strings)
            {
                var size = dc.MeasureText(str, font);
                if (size.Width > maxSize.Width)
                    maxSize.Width = size.Width;
                if (size.Height > maxSize.Height)
                    maxSize.Height = size.Height;
            }

            return maxSize;
        }

        /// <summary>
        /// Renders a background image onto a new bitmap using the specified layout and client rectangle.
        /// </summary>
        /// <remarks>The behavior of the rendering depends on the specified <paramref name="layout"/>:
        /// <list type="bullet">
        /// <item> <term><see cref="ImageLayout.None"/></term> <description>The image
        /// is drawn at the top-left corner of the output bitmap without scaling.</description> </item>
        /// <item> <term><see cref="ImageLayout.Center"/></term> <description>The image is centered within
        /// the output bitmap without
        /// scaling.</description> </item>
        /// <item> <term><see cref="ImageLayout.Stretch"/></term> <description>The image
        /// is stretched to fill the entire output bitmap, potentially distorting its
        /// aspect ratio.</description>
        /// </item>
        /// <item> <term><see cref="ImageLayout.Zoom"/></term> <description>The image
        /// is scaled to fit within
        /// the output bitmap while preserving its aspect ratio. The image is centered,
        /// and any excess space is left
        /// blank.</description> </item>
        /// <item> <term><see cref="ImageLayout.Tile"/></term> <description>The image is
        /// tiled across the output bitmap, repeating as necessary to fill the area.</description> </item>
        /// </list></remarks>
        /// <param name="backgroundImage">The image to be rendered as the background.
        /// Cannot be <see langword="null"/>.</param>
        /// <param name="layout">The layout style to use when rendering the image.
        /// Supported values are <see cref="ImageLayout.None"/>,  <see
        /// cref="ImageLayout.Center"/>, <see cref="ImageLayout.Stretch"/>, <see cref="ImageLayout.Zoom"/>,
        /// and <see cref="ImageLayout.Tile"/>.</param>
        /// <param name="clientRect">The rectangle that defines the dimensions of the output bitmap.</param>
        /// <param name="scaleFactor">The scale factor to apply when rendering the image.</param>
        /// <returns>A new <see cref="Bitmap"/> containing the rendered background image.
        /// The dimensions of the bitmap match the specified <paramref name="clientRect"/>.</returns>
        public static Bitmap? RenderBackgroundImage(
            Image? backgroundImage,
            ImageLayout layout,
            RectD clientRect,
            float scaleFactor)
        {
            if (backgroundImage == null)
                return null;

            var sizeI = clientRect.Size.PixelFromDip(scaleFactor);

            var result = new Bitmap(sizeI.Width, sizeI.Height);
            using var g = Graphics.FromImage(result);

            switch (layout)
            {
                case ImageLayout.None:
                    g.DrawImage(backgroundImage, PointD.Empty);
                    break;

                case ImageLayout.Center:
                    var cx = (clientRect.Width - backgroundImage.Width) / 2;
                    var cy = (clientRect.Height - backgroundImage.Height) / 2;
                    g.DrawImage(backgroundImage, new PointD(cx, cy));
                    break;

                case ImageLayout.Stretch:
                    g.DrawImage(backgroundImage, clientRect);
                    break;

                case ImageLayout.Zoom:
                    float imageAspect = (float)backgroundImage.Width / backgroundImage.Height;
                    float rectAspect = (float)clientRect.Width / clientRect.Height;

                    RectD zoomRect;
                    if (imageAspect > rectAspect)
                    {
                        var width = clientRect.Width;
                        var height = (int)(width / imageAspect);
                        var y = (clientRect.Height - height) / 2;
                        zoomRect = new RectD(0, y, width, height);
                    }
                    else
                    {
                        var height = clientRect.Height;
                        var width = (int)(height * imageAspect);
                        var x = (clientRect.Width - width) / 2;
                        zoomRect = new RectD(x, 0, width, height);
                    }

                    g.DrawImage(backgroundImage, zoomRect);
                    break;

                case ImageLayout.Tile:
                    var sizeDip = backgroundImage.SizeDip(scaleFactor);
                    var tileWidth = sizeDip.Width;
                    var tileHeight = sizeDip.Height;

                    for (float y = 0; y < clientRect.Height; y += tileHeight)
                    {
                        for (float x = 0; x < clientRect.Width; x += tileWidth)
                        {
                            g.DrawImage(backgroundImage, new PointD(x, y));
                        }
                    }

                    break;
            }

            return result;
        }

        /// <summary>
        /// Creates <see cref="SKBitmap"/> with the specifies size.
        /// </summary>
        /// <param name="width">Image width.</param>
        /// <param name="height">Image height.</param>
        /// <param name="hasAlpha">Whether image has alpha component.</param>
        /// <returns></returns>
        public static SKBitmap CreateSkiaBitmapForImage(int width, int height, bool hasAlpha)
        {
            var count = width * height;
            if (count == 0)
                return new SKBitmap();

            var result = new SKBitmap(width, height, isOpaque: !hasAlpha);

            return result;
        }

        /// <summary>
        /// Fills array of <see cref="SKColor"/> with the specified color.
        /// </summary>
        /// <param name="pixels">Array of pixels.</param>
        /// <param name="fill">Color to fill.</param>
        public static unsafe void FillPixels(SKColor[] pixels, SKColor fill)
        {
            var length = pixels.Length;

            fixed (SKColor* rgbPtr = pixels)
            {
                var ptr = rgbPtr;

                for (int i = 0; i < length; i++)
                {
                    *ptr = fill;
                    ptr++;
                }
            }
        }

        /// <summary>
        /// Creates array of <see cref="SKColor"/> with the specified size and optionally
        /// fills it with the color.
        /// </summary>
        /// <param name="width">Image width.</param>
        /// <param name="height">Image height.</param>
        /// <param name="fill">Color to fill.</param>
        /// <returns></returns>
        public static SKColor[] CreatePixels(int width, int height, SKColor? fill = null)
        {
            var size = width * height;
            SKColor[] result = new SKColor[size];
            if (fill is null)
                return result;
            FillPixels(result, fill.Value);
            return result;
        }

        /// <summary>
        /// Converts array of <see cref="SKColor"/> into array of <see cref="RGBValue"/>
        /// and array of alpha components.
        /// </summary>
        /// <param name="data">Source array with pixel data.</param>
        /// <param name="rgb">Destination array of <see cref="RGBValue"/>.</param>
        /// <param name="alpha">Destination array of <see cref="byte"/> with alpha components.</param>
        public static void SeparateAlphaData(
            SKColor[] data,
            out RGBValue[] rgb,
            out byte[] alpha)
        {
            rgb = GetRGBValues(data);
            alpha = GetAlphaValues(data);
        }

        /// <summary>
        /// Creates array of <see cref="RGBValue"/> with the specified size and optionally
        /// fills it with the color.
        /// </summary>
        /// <param name="width">Image width.</param>
        /// <param name="height">Image height.</param>
        /// <param name="fill">Color to fill.</param>
        /// <returns></returns>
        public static RGBValue[] CreateRgbData(int width, int height, RGBValue? fill = null)
        {
            var size = width * height;
            RGBValue[] result = new RGBValue[size];
            if (fill is null)
                return result;
            FillRgbData(result, fill.Value);
            return result;
        }

        /// <summary>
        /// Creates array of <see cref="RGBValue"/> with the specified size and copies
        /// pixel data from the <paramref name="source"/> pointer.
        /// </summary>
        /// <param name="width">Image width.</param>
        /// <param name="height">Image height.</param>
        /// <param name="source">Pointer to the pixel data (array of <see cref="RGBValue"/>).</param>
        /// <returns></returns>
        public static unsafe RGBValue[] CreateRgbDataFromPtr(int width, int height, IntPtr source)
        {
            var size = width * height;
            RGBValue[] result = new RGBValue[size];

            if (source != default)
            {
                fixed (RGBValue* resultPtr = result)
                {
                    BaseMemory.Move((IntPtr)resultPtr, source, size * 3);
                }
            }

            return result;
        }

        /// <summary>
        /// Gets the brush to use for drawing, based on the provided brush and color.
        /// If the brush is not null, it is returned. If the brush is null and the color is visible,
        /// a solid brush is created from the color and returned.
        /// If both the brush is null and the color is not visible, null is returned.
        /// </summary>
        /// <param name="brush">The brush to use.</param>
        /// <param name="color">The color to use if the brush is null.</param>
        /// <returns>The brush to use for drawing.</returns>
        public static Brush? GetBrush(Brush? brush, Color? color)
        {
            Brush? result = brush ?? (Color.IsVisible(color) ? color?.AsBrush : null);
            return result;
        }

        /// <summary>
        /// Calculates the effective size of an SVG image based on the provided scale factor and base SVG size.
        /// If <paramref name="baseSize"/> is not provided, a default size of 16x16 is used.
        /// </summary>
        /// <param name="scaleFactor">The scale factor to apply.</param>
        /// <param name="baseSize">The optional base size of the SVG image.</param>
        /// <returns>The effective size of the SVG image.</returns>
        public static SizeI EffectiveSvgSize(float scaleFactor, SizeI? baseSize = null)
        {
            var baseSizeValue = baseSize ?? new SizeI(16, 16);
            var coercedScaleFactor = DrawingUtils.CoerceImageScaleFactor(scaleFactor);
            return new SizeI(
                (int)(baseSizeValue.Width * coercedScaleFactor),
                (int)(baseSizeValue.Height * coercedScaleFactor));
        }

        /// <summary>
        /// Calculates the effective size of an SVG image based
        /// on the provided scale factor, base SVG size, and relative size.
        /// </summary>
        /// <param name="scaleFactor">The scale factor to apply.</param>
        /// <param name="baseSize">The optional base size of the SVG image.</param>
        /// <param name="relativeSize">The optional relative size to apply.</param>
        /// <returns>The effective size of the SVG image.</returns>
        public static SizeI EffectiveSvgSize(float scaleFactor, SizeI? baseSize, RelativeSize? relativeSize)
        {
            var baseSizeValue = baseSize ?? new SizeI(16, 16);

            if (relativeSize is not null)
            {
                var result = relativeSize.Value.GetSizeI(baseSizeValue);
                return EffectiveSvgSize(scaleFactor, result);
            }

            return EffectiveSvgSize(scaleFactor, baseSizeValue);
        }

        /// <summary>
        /// Coerces the image scale factor based on the specified threshold. If the scale factor is less
        /// than or equal to the threshold, it returns 1.0f. If the scale factor is greater than the threshold
        /// but less than 2.0, it returns 2.0f. Otherwise, it returns the original scale factor.
        /// </summary>
        /// <param name="scaleFactor">The scale factor to coerce.</param>
        /// <returns>The coerced scale factor.</returns>
        /// <remarks>
        /// Use <see cref="CoerceImageScaleFactorOverride"/> to override the default behavior of this method.
        /// </remarks>
        public static float CoerceImageScaleFactor(float scaleFactor)
        {
            if (CoerceImageScaleFactorOverride is not null)
                return CoerceImageScaleFactorOverride(scaleFactor);

            if (scaleFactor <= ImageScaleTreshold)
                return 1.0f;

            if (scaleFactor < 2.0)
                return 2.0f;

            return scaleFactor;
        }

        /// <summary>
        /// Creates array of alpha components with the specified size and copies
        /// alpha component data from the <paramref name="source"/> pointer.
        /// </summary>
        /// <param name="width">Image width.</param>
        /// <param name="height">Image height.</param>
        /// <param name="source">Pointer to the alpha component data (array of bytes).</param>
        /// <returns></returns>
        public static unsafe byte[] CreateAlphaDataFromPtr(int width, int height, IntPtr source)
        {
            var size = width * height;
            byte[] result = new byte[size];

            if (source != default)
            {
                fixed (byte* resultPtr = result)
                {
                    BaseMemory.Move((IntPtr)resultPtr, source, size);
                }
            }

            return result;
        }

        /// <summary>
        /// Creates array of alpha components with the specified size and optionally fills
        /// it with the given value.
        /// </summary>
        /// <param name="width">Image width.</param>
        /// <param name="height">Image height.</param>
        /// <param name="fill">Value to fill.</param>
        /// <returns></returns>
        public static byte[] CreateAlphaData(int width, int height, byte? fill = null)
        {
            var size = width * height;
            byte[] result = new byte[size];
            if (fill is null)
                return result;
            FillAlphaData(result, fill.Value);
            return result;
        }

        /// <summary>
        /// Converts array of <see cref="SKColor"/> to array of <see cref="RGBValue"/>.
        /// </summary>
        /// <param name="data">Array with pixel data.</param>
        /// <returns></returns>
        public static unsafe RGBValue[] GetRGBValues(SKColor[] data)
        {
            var length = data.Length;

            var result = new RGBValue[length];

            fixed (SKColor* dataPtr = data)
            {
                var ptr = dataPtr;

                fixed (RGBValue* resultPtr = result)
                {
                    var aPtr = resultPtr;

                    for (int i = 0; i < length; i++)
                    {
                        *aPtr = *ptr;
                        ptr++;
                        aPtr++;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Copies pixel data from <paramref name="source"/> to <paramref name="data"/>.
        /// </summary>
        /// <param name="data">Destination array of <see cref="SKColor"/>.</param>
        /// <param name="source">Pointer to pixel data.</param>
        public static unsafe void SetRgbValuesFromPtr(SKColor[] data, RGBValue* source)
        {
            var length = data.Length;

            fixed (SKColor* dataPtr = data)
            {
                var ptr = dataPtr;

                for (int i = 0; i < length; i++)
                {
                    byte alpha = (*ptr).Alpha;
                    var rgb = *source;
                    *ptr = new SKColor(rgb.R, rgb.G, rgb.B, alpha);
                    ptr++;
                    source++;
                }
            }
        }

        /// <summary>
        /// Fills alpha component of the colors with the specified value.
        /// </summary>
        /// <param name="data">Array of pixels.</param>
        /// <param name="alpha">Value to fill.</param>
        public static unsafe void FillAlphaData(SKColor[] data, byte alpha)
        {
            var length = data.Length;

            fixed (SKColor* dataPtr = data)
            {
                var ptr = dataPtr;

                for (int i = 0; i < length; i++)
                {
                    SKColor color = *ptr;
                    *ptr = new SKColor(color.Red, color.Green, color.Blue, alpha);
                    ptr++;
                }
            }
        }

        /// <summary>
        /// Copies alpha components from <paramref name="source"/> to <paramref name="data"/>.
        /// </summary>
        /// <param name="data">Destination array of <see cref="SKColor"/>.</param>
        /// <param name="source">Pointer to alpha components.</param>
        public static unsafe void SetAlphaValuesFromPtr(SKColor[] data, byte* source)
        {
            var length = data.Length;

            fixed (SKColor* dataPtr = data)
            {
                var ptr = dataPtr;

                for (int i = 0; i < length; i++)
                {
                    SKColor color = (*ptr).WithAlpha(*source);
                    *ptr = color;
                    ptr++;
                    source++;
                }
            }
        }

        /// <summary>
        /// Creates array of alpha components from the array of <see cref="SKColor"/>.
        /// </summary>
        /// <param name="data">Array of pixel data.</param>
        /// <returns></returns>
        public static unsafe byte[] GetAlphaValues(SKColor[] data)
        {
            var length = data.Length;

            var alpha = new byte[length];

            fixed (SKColor* dataPtr = data)
            {
                var ptr = dataPtr;

                fixed (byte* alphaPtr = alpha)
                {
                    var aPtr = alphaPtr;

                    for (int i = 0; i < length; i++)
                    {
                        *aPtr = (*ptr).Alpha;
                        ptr++;
                        aPtr++;
                    }
                }
            }

            return alpha;
        }

        /// <summary>
        /// Fills array with <see cref="RGBValue"/> with the specified color.
        /// </summary>
        /// <param name="rgb">Array of pixels.</param>
        /// <param name="fill">Color to fill.</param>
        public static unsafe void FillRgbData(RGBValue[] rgb, RGBValue fill)
        {
            var length = rgb.Length;

            fixed (RGBValue* rgbPtr = rgb)
            {
                var ptr = rgbPtr;

                for (int i = 0; i < length; i++)
                {
                    *ptr = fill;
                    ptr++;
                }
            }
        }

        /// <summary>
        /// Creates <see cref="Image"/> with the size specified by <paramref name="sizeAndDrawFunc"/>
        /// and with pixels filled with <paramref name="drawAction"/>
        /// (or <paramref name="sizeAndDrawFunc"/> if it is null).
        /// </summary>
        /// <param name="scaleFactor">Scale factor to use when draw action is called.</param>
        /// <param name="sizeAndDrawFunc">Function which calculates drawable element. Called with measure
        /// <see cref="Graphics"/> which can measure text size.</param>
        /// <param name="drawAction">Action which draws an element. If Null,
        /// <paramref name="sizeAndDrawFunc"/>
        /// is used for drawing with <see cref="Graphics"/> created on the <see cref="Bitmap"/>.
        /// <paramref name="sizeAndDrawFunc"/>Optional. </param>
        /// <returns></returns>
        public static Image ImageFromAction(
            Coord scaleFactor,
            Func<Graphics, SizeD> sizeAndDrawFunc,
            Action<Graphics>? drawAction = null)
        {
            drawAction ??= (graphics) =>
            {
                sizeAndDrawFunc(graphics);
            };

            var measureCanvas = SkiaUtils.CreateMeasureCanvas(scaleFactor);
            var size = sizeAndDrawFunc(measureCanvas);
            var canvas = SkiaUtils.CreateBitmapCanvas(size, scaleFactor);

            drawAction(canvas);

            var image = (Image)canvas.Bitmap!;
            return image;
        }

        /// <summary>
        /// Creates image from the specified text with html bold tags.
        /// </summary>
        /// <param name="text">String with html bold tags to draw.</param>
        /// <param name="font"><see cref="Font"/> that defines the font of the string.</param>
        /// <param name="scaleFactor">Scale factor.</param>
        /// <param name="foreColor">Foreground color of the text.</param>
        /// <param name="backColor">Background color of the text. Optional. Default is Null.
        /// If Null, background is transparent.</param>
        /// <returns></returns>
        public static Image ImageFromTextWithBoldTag(
            string text,
            Coord scaleFactor,
            Font font,
            Color foreColor,
            Color? backColor = null)
        {
            return ImageFromAction(
                scaleFactor,
                (canvas) =>
                {
                    return canvas.DrawTextWithBoldTags(
                        text,
                        PointD.Empty,
                        font,
                        foreColor,
                        backColor);
                });
        }

        /// <summary>
        /// Creates image from the specified array of <see cref="TextAndFontStyle"/>.
        /// </summary>
        /// <param name="text">Array of strings with font styles.</param>
        /// <param name="font"><see cref="Font"/> that defines the font of the string.</param>
        /// <param name="scaleFactor">Scale factor.</param>
        /// <param name="foreColor">Foreground color of the text.</param>
        /// <param name="backColor">Background color of the text. Optional. Default is Null.
        /// If Null, background is transparent.</param>
        /// <returns></returns>
        /// <returns></returns>
        public static Image ImageFromTextWithFontStyle(
            TextAndFontStyle[] text,
            Coord scaleFactor,
            Font font,
            Color foreColor,
            Color? backColor = null)
        {
            return ImageFromAction(
                scaleFactor,
                (canvas) =>
                {
                    return canvas.DrawTextWithFontStyle(
                        text,
                        PointD.Empty,
                        font,
                        foreColor,
                        backColor);
                });
        }

        /// <summary>
        /// Creates debug image from the specified array of <see cref="TextAndFontStyle"/>.
        /// </summary>
        /// <param name="text">Array of strings with font styles.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Image DebugImageFromTextWithFontStyle(TextAndFontStyle[] text)
        {
            return ImageFromTextWithFontStyle(
                        text,
                        Display.MaxScaleFactor,
                        Control.DefaultFont,
                        Color.Black,
                        Color.White);
        }

        /// <summary>
        /// Sets background of the control's parents to Red, Green, Blue and
        /// Yellow colors.
        /// </summary>
        /// <param name="control">Specifies the control which parent's background
        /// is changed</param>
        public static void SetDebugBackgroundToParents(AbstractControl? control)
        {
            static AbstractControl? SetParentBackground(AbstractControl? control, Brush brush)
            {
                if (control == null)
                    return null;
                AbstractControl? parent = control?.Parent;
                if (parent != null)
                    parent.Background = brush;
                return parent;
            }

            control = SetParentBackground(control, Brushes.Red);
            control = SetParentBackground(control, Brushes.Green);
            control = SetParentBackground(control, Brushes.Blue);
            SetParentBackground(control, Brushes.Yellow);
        }

        /// <inheritdoc cref="IControlPainterHandler.GetCheckBoxSize"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SizeD GetCheckBoxSize(
            AbstractControl control,
            CheckState checkState,
            VisualControlState controlState)
        {
            return ControlPaint.Handler.GetCheckBoxSize(control, checkState, controlState);
        }

        /// <inheritdoc cref="IControlPainterHandler.DrawCheckBox"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawCheckBox(
            this Graphics canvas,
            AbstractControl control,
            RectD rect,
            CheckState checkState,
            VisualControlState controlState,
            Color? color = null)
        {
            ControlPaint.Handler.DrawCheckBox(
                control,
                canvas,
                rect,
                checkState,
                controlState,
                color);
        }

        /// <inheritdoc cref="IControlPainterHandler.DrawPushButton"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawPushButton(
            this Graphics canvas,
            AbstractControl control,
            RectD rect,
            VisualControlState controlState)
        {
            ControlPaint.Handler.DrawPushButton(
                control,
                canvas,
                rect,
                controlState);
        }

        /// <summary>
        /// Draw push button using the specified parameters.
        /// </summary>
        /// <param name="sender">The container control where drawing is performed.</param>
        /// <param name="e">The paint arguments including canvas and bounding rectangle.</param>
        /// <param name="controlState">The state of the push button.</param>
        public static void DrawPushButton(
            object? sender,
            PaintEventArgs e,
            VisualControlState controlState)
        {
            if (sender is not AbstractControl control)
            {
                return;
            }

            DrawPushButton(
                        e.Graphics,
                        control,
                        e.ClientRectangle,
                        controlState);
        }

        /// <summary>
        /// Draw push button in the <see cref="VisualControlState.Normal"/> state
        /// using the specified parameters.
        /// </summary>
        /// <param name="sender">The container control where drawing is performed.</param>
        /// <param name="e">The paint arguments including canvas and bounding rectangle.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawPushButtonNormal(object? sender, PaintEventArgs e)
        {
            DrawPushButton(sender, e, VisualControlState.Normal);
        }

        /// <summary>
        /// Draw push button in the <see cref="VisualControlState.Hovered"/> state
        /// using the specified parameters.
        /// </summary>
        /// <param name="sender">The container control where drawing is performed.</param>
        /// <param name="e">The paint arguments including canvas and bounding rectangle.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawPushButtonHovered(object? sender, PaintEventArgs e)
        {
            DrawPushButton(sender, e, VisualControlState.Hovered);
        }

        /// <summary>
        /// Draw push button in the <see cref="VisualControlState.Pressed"/> state
        /// using the specified parameters.
        /// </summary>
        /// <param name="sender">The container control where drawing is performed.</param>
        /// <param name="e">The paint arguments including canvas and bounding rectangle.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawPushButtonPressed(object? sender, PaintEventArgs e)
        {
            DrawPushButton(sender, e, VisualControlState.Pressed);
        }

        /// <summary>
        /// Draw push button in the <see cref="VisualControlState.Disabled"/> state
        /// using the specified parameters.
        /// </summary>
        /// <param name="sender">The container control where drawing is performed.</param>
        /// <param name="e">The paint arguments including canvas and bounding rectangle.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawPushButtonDisabled(object? sender, PaintEventArgs e)
        {
            DrawPushButton(sender, e, VisualControlState.Disabled);
        }

        /// <summary>
        /// Draw push button in the <see cref="VisualControlState.Focused"/> state
        /// using the specified parameters.
        /// </summary>
        /// <param name="sender">The container control where drawing is performed.</param>
        /// <param name="e">The paint arguments including canvas and bounding rectangle.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawPushButtonFocused(object? sender, PaintEventArgs e)
        {
            DrawPushButton(sender, e, VisualControlState.Focused);
        }

        /// <inheritdoc cref="IControlPainterHandler.DrawRadioButton"/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawRadioButton(
            this Graphics canvas,
            AbstractControl control,
            RectD rect,
            bool isChecked,
            VisualControlState controlState,
            Color? color = null)
        {
            ControlPaint.Handler.DrawRadioButton(
                control,
                canvas,
                rect,
                isChecked,
                controlState,
                color);
        }

        /// <summary>
        /// Calculates the uniform corner radius for a given border configuration.
        /// </summary>
        /// <remarks>If <paramref name="prm"/> specifies an override for border corner
        /// settings, the
        /// corner radius is calculated based on the rectangle dimensions and
        /// the provided corner radius values.
        /// Otherwise, the corner radius is determined by the associated border's settings.</remarks>
        /// <param name="prm">A reference to a <see cref="DrawBorderParams"/> structure
        /// that specifies the border settings, rectangle
        /// dimensions, and corner radius parameters.</param>
        /// <returns>A <see cref="Coord"/> representing the uniform corner radius,
        /// or <see langword="null"/> if no corner radius
        /// is applicable.</returns>
        public static Coord? GetCornerRadius(ref DrawBorderParams prm)
        {
            Coord? radius;

            if (prm.Border is null || prm.OverrideBorderCornerSettings)
            {
                radius = BorderSettings.GetUniformCornerRadius(
                                prm.Rect,
                                prm.CornerRadius,
                                prm.CornerRadiusIsPercent);
            }
            else
            {
                radius = prm.Border?.GetUniformCornerRadius(prm.Rect);
            }

            if(radius <= 0)
                return null;

            return radius;
        }

        /// <summary>
        /// Fills a rectangle with a specified brush and optionally draws a border around it.
        /// </summary>
        /// <remarks>This method performs the following actions based on the provided parameters:
        /// <list type="bullet">
        /// <item>If a brush is specified, the rectangle is filled using the brush.</item>
        /// <item>If a border is specified and <see cref="DrawBorderParams.HasBorder"/>
        /// is <see langword="true"/>,  the border is drawn around the rectangle.</item>
        /// <item>If both a brush and a border are specified, the method
        /// ensures the border and fill are rendered appropriately, including support
        /// for rounded corners if the border specifies a corner radius.</item>
        /// </list>
        /// If neither a brush nor a valid border is provided, the method
        /// performs no action.</remarks>
        /// <param name="canvas">The <see cref="Graphics"/> where to draw.</param>
        /// <param name="prm">A reference to a <see cref="DrawBorderParams"/> structure
        /// that contains the parameters for the
        /// operation, including the rectangle to fill, the brush to use,
        /// the border settings, and the canvas.</param>
        public static void FillBorderRectangle(this Graphics canvas, ref DrawBorderParams prm)
        {
            var isDark = prm.IsDark;
            var brush = prm.Brush;
            var borderPen = prm.GetEffectiveBorderPen(isDark);
            var hasBorder = borderPen is not null;
            var hasBrush = brush is not null;
            var backgroundIsRectangle = prm.BackgroundIsRectangle;

            if (!hasBrush && !hasBorder)
                return;

            var radius = GetCornerRadius(ref prm);
            var rect = prm.Rect;

            var shape = prm.Border?.ShapeBackground;

            if (shape is not null)
            {
                shape.Bounds = rect;
                shape.Draw(prm.Control!, canvas);
            }

            if (radius is null)
            {
                DrawRectangleBorder(ref prm);
            }
            else
            {
                DrawRoundRectangleBorder();
            }

            if (prm.InnerBorderVisible)
            {
                DrawInnerBorder(ref prm);
            }

            void DrawInnerBorder(ref DrawBorderParams prm)
            {
                var margin = prm.InnerBorderMargin;
                var deflatedRect = rect.DeflatedWithPadding(margin);

                foreach (var innerBorder in prm.InnerBorders)
                {
                    DrawBorderParams innerParams = new(
                        deflatedRect,
                        null,
                        innerBorder,
                        hasBorder: true,
                        control: prm.Control);
                    FillBorderRectangle(canvas, ref innerParams);
                    deflatedRect = deflatedRect.DeflatedWithPadding(margin);
                }
            }

            void DrawRectangleBorder(ref DrawBorderParams prm)
            {
                if (hasBrush)
                {
                    canvas.FillRectangle(brush!, rect);
                }

                if (hasBorder)
                {
                    DrawBorder(canvas, ref prm);
                }
            }

            void DrawRoundRectangleBorder()
            {
                var inflatedRect = rect.InflatedBy(-1, -1);

                if (hasBrush)
                {
                    if (borderPen is null)
                    {
                        if (backgroundIsRectangle)
                        {
                            canvas.FillRectangle(brush!, rect);
                        }
                        else
                        {
                            canvas.FillRoundedRectangle(brush!, inflatedRect, radius.Value);
                        }
                    }
                    else
                    {
                        if (backgroundIsRectangle)
                        {
                            canvas.FillRectangle(brush!, rect);
                            canvas.DrawRoundedRectangle(borderPen, inflatedRect, radius.Value);
                        }
                        else
                        {
                            canvas.RoundedRectangle(borderPen, brush!, inflatedRect, radius.Value);
                        }
                    }
                }
                else
                {
                    if (borderPen is not null)
                    {
                        canvas.DrawRoundedRectangle(borderPen, inflatedRect, radius.Value);
                    }
                    else
                    {
                        BaseObject.Nop();
                    }
                }
            }
        }

        /// <summary>
        /// Fills rectangle background and draws its border using the specified border settings.
        /// </summary>
        /// <param name="dc"><see cref="Graphics"/> where to draw.</param>
        /// <param name="rect">Rectangle.</param>
        /// <param name="brush">Brush to fill the rectangle.</param>
        /// <param name="border">Border settings.</param>
        /// <param name="hasBorder">Whether border is painted.</param>
        /// <param name="control">Control in which border is painted. Optional.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void FillBorderRectangle(
            this Graphics dc,
            RectD rect,
            Brush? brush,
            BorderSettings? border,
            bool hasBorder = true,
            AbstractControl? control = null)
        {
            var prm = new DrawBorderParams(rect, brush, border, hasBorder, control);
            FillBorderRectangle(dc, ref prm);
        }

        /// <summary>
        /// Draws a border around the specified rectangular area using the provided parameters.
        /// </summary>
        /// <remarks>This method first invokes any custom border painting logic
        /// defined in the <see cref="DrawBorderParams.Border"/> object. If the border's
        /// <see
        /// cref="BorderSettings.DrawDefaultBorder"/> property is set to <see langword="true"/>,
        /// the method proceeds to draw a default border using the specified colors and dimensions.
        /// <para> The method supports both rounded and non-rounded borders, depending on the
        /// corner radius determined by the <see cref="DrawBorderParams"/>. If a corner radius
        /// is specified, a rounded rectangle is drawn; otherwise,
        /// individual border sides are rendered based on their respective colors and widths.</para>
        /// </remarks>
        /// <param name="dc">The <see cref="Graphics"/> object used to render the border.</param>
        /// <param name="prm">A reference to a <see cref="DrawBorderParams"/> structure
        /// that specifies the border properties, the
        /// rectangle to draw around, and other rendering details.</param>
        public static void DrawBorder(this Graphics dc, ref DrawBorderParams prm)
        {
            var border = prm.Border;

            if (border is null)
                return;

            border.InvokePaint(dc, prm.Rect);

            if (!border.DrawDefaultBorder)
                return;

            var shape = prm.Border?.ShapeForeground;

            if (shape is not null)
            {
                shape.Bounds = prm.Rect;
                shape.Draw(prm.Control!, dc);
                return;
            }

            var radius = GetCornerRadius(ref prm);
            var defaultColor = DefaultColors.BorderColor;

            var isDark = prm.Control?.IsDarkBackground ?? SystemSettings.AppearanceIsDark;

            if (radius != null)
            {
                dc.DrawRoundedRectangle(
                    border.Top.GetPen(defaultColor, isDark),
                    prm.Rect.InflatedBy(-1, -1),
                    radius.Value);
                return;
            }

            var topColor = border.Top.Color ?? defaultColor;
            var bottomColor = border.Bottom.Color ?? defaultColor;
            var leftColor = border.Left.Color ?? defaultColor;
            var rightColor = border.Right.Color ?? defaultColor;

            if (border.Top.Width > 0 && border.ColorIsOk(topColor))
            {
                dc.FillRectangle(topColor.GetColor(isDark).AsBrush, border.GetTopRectangle(prm.Rect));
            }

            if (border.Bottom.Width > 0 && border.ColorIsOk(bottomColor))
            {
                dc.FillRectangle(bottomColor.GetColor(isDark).AsBrush, border.GetBottomRectangle(prm.Rect));
            }

            if (border.Left.Width > 0 && border.ColorIsOk(leftColor))
            {
                dc.FillRectangle(leftColor.GetColor(isDark).AsBrush, border.GetLeftRectangle(prm.Rect));
            }

            if (border.Right.Width > 0 && border.ColorIsOk(rightColor))
            {
                dc.FillRectangle(rightColor.GetColor(isDark).AsBrush, border.GetRightRectangle(prm.Rect));
            }
        }

        /// <summary>
        /// Draws a dotted line on the specified graphics context, alternating between two colors.
        /// </summary>
        /// <remarks>This method supports drawing horizontal or vertical dotted lines only.
        /// The line alternates between <paramref name="color1"/> and
        /// <paramref name="color2"/> (or transparency if <paramref name="color2"/> is
        /// <see cref="Color.Empty"/>). The size of the dots is determined by the
        /// <paramref name="size"/> parameter.</remarks>
        /// <param name="dc">The <see cref="Graphics"/> object used to draw the line.</param>
        /// <param name="x1">The starting x-coordinate of the line.</param>
        /// <param name="y1">The starting y-coordinate of the line.</param>
        /// <param name="x2">The ending x-coordinate of the line.</param>
        /// <param name="y2">The ending y-coordinate of the line.</param>
        /// <param name="color1">The primary color used for the dots in the line.</param>
        /// <param name="color2">The secondary color used for the dots in the line.
        /// If set to <see cref="Color.Empty"/>, the line will
        /// alternate between the primary color and transparency.</param>
        /// <param name="size">The size of each dot in pixels. Defaults to 1.
        /// Larger values result in thicker dots.</param>
        public static void DrawDotLine(
            Graphics dc,
            Coord x1,
            Coord y1,
            Coord x2,
            Coord y2,
            Color color1,
            Color color2,
            int size = 1)
        {
            var pxSize = size;

            bool isTransparent = color2 == Color.Empty;
            if (x1 == x2)
            {
                if (pxSize > 1)
                {
                    int oldStart = 0;
                    Color oldColor = Color.Empty;
                    Color color;

                    for (int i = 0; i < y2 - y1; i++)
                    {
                        if ((i + y1) % (size * 2) < size)
                            color = color1;
                        else
                            color = color2;

                        if (i != 0 && color != oldColor)
                        {
                            if (oldColor != Color.Empty)
                            {
                                dc.DrawVertLine(
                                    oldColor.AsBrush,
                                    (x1, oldStart + y1),
                                    i - oldStart,
                                    1);
                            }

                            oldStart = i;
                            oldColor = color;
                        }
                    }

                    if (oldColor != Color.Empty && oldStart + y1 < y2)
                    {
                        dc.DrawVertLine(
                            oldColor.AsBrush,
                            (x1, oldStart + y1),
                            y2 - oldStart - y1,
                            1);
                    }
                }
                else
                {
                    for (int i = 0; i < y2 - y1; i++)
                    {
                        if ((i + y1) % (size * 2) < size)
                            dc.DrawHorzLine(color1.AsBrush, (x1, i + y1), 1, 1);
                        else
                            if (!isTransparent)
                            dc.DrawHorzLine(color2.AsBrush, (x1, i + y1), 1, 1);
                    }
                }
            }
            else
            if (y1 == y2)
            {
                if (pxSize > 1)
                {
                    int oldStart = 0;
                    Color oldColor = Color.Empty;
                    Color color;

                    for (int i = 0; i < x2 - x1; i++)
                    {
                        if ((i + y1) % (size * 2) < size)
                            color = color1;
                        else
                            color = color2;

                        if (i != 0 && color != oldColor)
                        {
                            if (oldColor != Color.Empty)
                            {
                                dc.DrawHorzLine(
                                    oldColor.AsBrush,
                                    (oldStart + x1, y1),
                                    i - oldStart,
                                    1);
                            }

                            oldStart = i;
                            oldColor = color;
                        }
                    }

                    if (oldColor != Color.Empty && oldStart + y1 < y2)
                    {
                        dc.DrawHorzLine(
                            oldColor.AsBrush,
                            (oldStart + x1, y1),
                            x2 - x1 - oldStart,
                            1);
                    }
                }
                else
                {
                    for (int i = 0; i < x2 - x1; i++)
                    {
                        if ((i + y1) % (size * 2) < size)
                            dc.DrawHorzLine(color1.AsBrush, (i + x1, y1), 1, 1);
                        else
                            if (!isTransparent)
                            dc.DrawHorzLine(color2.AsBrush, (i + x1, y1), 1, 1);
                    }
                }
            }
        }

        /// <summary>
        /// Draws a rounded rectangle on the specified graphics surface
        /// using the given dimensions and corner radii.
        /// </summary>
        /// <remarks>The method calculates the corner radius as half the smaller of
        /// <paramref name="cornerWidth"/> and <paramref name="cornerHeight"/>.
        /// The rectangle is defined by the coordinates
        /// specified by <paramref name="left"/>, <paramref name="top"/>, <paramref name="right"/>,
        /// and <paramref name="bottom"/>.</remarks>
        /// <param name="dc">The <see cref="Graphics"/> object on which the rounded rectangle
        /// will be drawn. Cannot be <see langword="null"/>.</param>
        /// <param name="pen">The <see cref="Pen"/> used to outline the rounded rectangle.
        /// Cannot be <see langword="null"/>.</param>
        /// <param name="left">The x-coordinate of the left edge of the rectangle.</param>
        /// <param name="top">The y-coordinate of the top edge of the rectangle.</param>
        /// <param name="right">The x-coordinate of the right edge of the rectangle.</param>
        /// <param name="bottom">The y-coordinate of the bottom edge of the rectangle.</param>
        /// <param name="cornerWidth">The width of the ellipse used to define the horizontal
        /// curvature of the corners. Must be non-negative.</param>
        /// <param name="cornerHeight">The height of the ellipse used to define
        /// the vertical curvature of the corners. Must be non-negative.</param>
        public static void DrawRoundRectangleLTRB(
            Graphics dc,
            Pen pen,
            Coord left,
            Coord top,
            Coord right,
            Coord bottom,
            Coord cornerWidth,
            Coord cornerHeight)
        {
            var radius = Math.Min(cornerWidth, cornerHeight) / 2;
            var r = RectD.FromLTRB(left, top, right, bottom);
            dc.DrawRoundedRectangle(pen, r, radius);
        }

        /// <summary>
        /// Fills a rounded rectangle defined by its left, top, right, and bottom coordinates.
        /// </summary>
        /// <remarks>The method calculates the corner radius as half the smaller of
        /// <paramref name="cornerWidth"/> and <paramref name="cornerHeight"/>.
        /// The resulting rounded rectangle is filled using
        /// the specified brush.</remarks>
        /// <param name="dc">The <see cref="Graphics"/> object used to draw
        /// the filled rounded rectangle.</param>
        /// <param name="brush">The <see cref="Brush"/> used to fill the rounded rectangle.</param>
        /// <param name="left">The x-coordinate of the left edge of the rectangle.</param>
        /// <param name="top">The y-coordinate of the top edge of the rectangle.</param>
        /// <param name="right">The x-coordinate of the right edge of the rectangle.</param>
        /// <param name="bottom">The y-coordinate of the bottom edge of the rectangle.</param>
        /// <param name="cornerWidth">The width of the rectangle's corner rounding.
        /// Must be non-negative.</param>
        /// <param name="cornerHeight">The height of the rectangle's corner rounding.
        /// Must be non-negative.</param>
        public static void FillRoundRectangleLTRB(
            Graphics dc,
            Brush brush,
            Coord left,
            Coord top,
            Coord right,
            Coord bottom,
            Coord cornerWidth,
            Coord cornerHeight)
        {
            var radius = Math.Min(cornerWidth, cornerHeight) / 2;
            var r = RectD.FromLTRB(left, top, right, bottom);
            dc.FillRoundedRectangle(brush, r, radius);
        }

        /// <summary>
        /// Draws border in the specified rectangle of the drawing context.
        /// </summary>
        /// <param name="control">Control in which drawing is performed.</param>
        /// <param name="dc">Drawing context.</param>
        /// <param name="rect">Rectangle.</param>
        /// <param name="border">Border settings.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawBorder(
            AbstractControl? control,
            Graphics dc,
            RectD rect,
            BorderSettings? border)
        {
            var prm = new DrawBorderParams(rect, null, border, hasBorder: true, control);
            DrawBorder(dc, ref prm);
        }

        /// <summary>
        /// Calculates distance between two points.
        /// </summary>
        /// <param name="p1">First point.</param>
        /// <param name="p2">Second point.</param>
        /// <returns>Distance between point <paramref name="p1"/>
        /// and point <paramref name="p2"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Coord GetDistance(PointD p1, PointD p2)
        {
            return MathUtils.GetDistance(p1.X, p1.Y, p2.X, p2.Y);
        }

        /// <summary>
        /// Compares distance between two points and specified value.
        /// </summary>
        /// <param name="p1">First point.</param>
        /// <param name="p2">Second point.</param>
        /// <param name="value">Value to compare distance with.</param>
        /// <returns><c>true</c> if distance between two points is less
        /// than <paramref name="value"/>; <c>false</c> otherwise.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool DistanceIsLess(PointD p1, PointD p2, Coord value)
        {
            return (MathF.Pow(p2.X - p1.X, 2) + MathF.Pow(p2.Y - p1.Y, 2)) < MathF.Pow(value, 2);
        }

        /// <summary>
        /// Gets squared distance between two points.
        /// </summary>
        /// <param name="p1">First point.</param>
        /// <param name="p2">Second point.</param>
        /// <returns></returns>
        public static Coord GetDistanceSquared(PointD p1, PointD p2) =>
            ((Coord)(p1.X - p2.X) * (Coord)(p1.X - p2.X))
            + ((Coord)(p1.Y - p2.Y) * (Coord)(p1.Y - p2.Y));

        /// <summary>
        /// Gets whether point is inside the circle.
        /// </summary>
        /// <param name="p">Point to test.</param>
        /// <param name="center">Circle center.</param>
        /// <param name="radius">Circle radius.</param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsPointInCircle(PointD p, PointD center, Coord radius)
        {
            return GetDistanceSquared(p, center) <= radius * radius;
        }

        /// <summary>
        /// Gets point on circle.
        /// </summary>
        /// <param name="center">Circle center.</param>
        /// <param name="radius">Circle radius.</param>
        /// <param name="angle">Angle.</param>
        /// <returns></returns>
        public static PointD GetPointOnCircle(PointD center, Coord radius, Coord angle)
        {
            return new(
                center.X + (radius * MathF.Cos(angle * MathUtils.DegToRadF)),
                center.Y + (radius * MathF.Sin(angle * MathUtils.DegToRadF)));
        }

        /// <summary>
        /// Gets rectangle of the top border edge with the specified width.
        /// </summary>
        /// <param name="rect">Border rectangle.</param>
        /// <param name="width">Border side width.</param>
        public static RectD GetTopLineRect(this RectD rect, Coord width)
        {
            var point = rect.TopLeft;
            var size = new SizeD(rect.Width, width);
            return new RectD(point, size);
        }

        /// <summary>
        /// Gets rectangle of the horizontal center line of the rectangle.
        /// </summary>
        /// <param name="rect">Rectangle.</param>
        /// <returns></returns>
        public static RectD GetCenterLineHorz(this RectD rect)
        {
            var size = new SizeD(rect.Width, 1);
            var point = new PointD(rect.Left, (int)rect.Center.Y);
            return new RectD(point, size);
        }

        /// <summary>
        /// Gets rectangle of the vertical center line of the rectangle.
        /// </summary>
        /// <param name="rect">Rectangle.</param>
        /// <returns></returns>
        public static RectD GetCenterLineVert(this RectD rect)
        {
            var size = new SizeD(1, rect.Height);
            var point = new PointD((int)rect.Center.X, rect.Top);
            return new RectD(point, size);
        }

        /// <summary>
        /// Gets rectangle of the bottom border edge with the specified width.
        /// </summary>
        /// <param name="rect">Border rectangle.</param>
        /// <param name="width">Border side width.</param>
        public static RectD GetBottomLineRect(this RectD rect, Coord width)
        {
            var point = new PointD(rect.Left, rect.Bottom - width);
            var size = new SizeD(rect.Width, width);
            return new RectD(point, size);
        }

        /// <summary>
        /// Draws horizontal line using <see cref="Graphics.FillRectangle(Brush,RectD)"/>.
        /// </summary>
        /// <param name="dc">Drawing context.</param>
        /// <param name="brush">Brush to draw line.</param>
        /// <param name="point">Starting point.</param>
        /// <param name="length">Line length.</param>
        /// <param name="width">Line width.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawHorzLine(
            this Graphics dc,
            Brush brush,
            PointD point,
            Coord length,
            Coord width)
        {
            var rect = new RectD(point, new SizeD(length, width));
            dc.FillRectangle(brush, rect);
        }

        /// <summary>
        /// Draws either a vertical or horizontal line based on the specified orientation.
        /// </summary>
        /// <param name="dc">The graphics context.</param>
        /// <param name="brush">The brush to draw the line.</param>
        /// <param name="point">The starting point of the line.</param>
        /// <param name="length">The length of the line.</param>
        /// <param name="width">The width of the line.</param>
        /// <param name="isVert">If true, draws a vertical line; otherwise, draws a horizontal line.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawOrientedLine(
            this Graphics dc,
            Brush brush,
            PointD point,
            Coord length,
            Coord width,
            bool isVert)
        {
            if (isVert)
            {
                DrawVertLine(dc, brush, point, length, width);
            }
            else
            {
                DrawHorzLine(dc, brush, point, length, width);
            }
        }

        /// <summary>
        /// Generates an array of points representing a wave pattern within the specified rectangular area.
        /// </summary>
        /// <remarks>The method ensures that the wave pattern fits within the bounds of the specified
        /// rectangle. The horizontal spacing and vertical offsets of the wave are determined by internal scaling
        /// factors.</remarks>
        /// <param name="rect">The rectangular area within which the wave pattern is generated.</param>
        /// <returns>An array of <see cref="PointD"/> objects representing the points of the wave pattern. The wave spans the
        /// horizontal range of the rectangle and alternates vertically to create the pattern.</returns>
        public static PointD[] GetPointsForDrawWave(RectI rect)
        {
            int minSize = 4;
            int offset = 6;

            int left = rect.Left - (rect.Left % offset);
            int i = rect.Right % offset;
            int right = (i != 0) ? rect.Right + (offset - i) : rect.Right;

            int scale = 2;
            int size = (right - left) / scale;

            offset = 3;

            if (size < minSize)
                size = minSize;
            else
            {
                i = (int)((size - minSize) / offset);
                if ((size - minSize) % offset != 0)
                    i++;
                size = minSize + (i * offset);
            }

            PointD[] pts = new PointD[size];
            for (int index = 0; index < size; index++)
            {
                pts[index].X = left + (index * scale);
                pts[index].Y = rect.Bottom - 1;
                switch (index % 3)
                {
                    case 0:
                        {
                            pts[index].Y -= scale;
                            break;
                        }

                    case 2:
                        {
                            pts[index].Y += scale;
                            break;
                        }
                }
            }

            return pts;
        }

        /// <summary>
        /// Draws vertical line using <see cref="Graphics.FillRectangle(Brush,RectD)"/>.
        /// </summary>
        /// <param name="dc">Drawing context.</param>
        /// <param name="brush">Brush to draw line.</param>
        /// <param name="point">Starting point.</param>
        /// <param name="length">Line length.</param>
        /// <param name="width">Line width.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void DrawVertLine(
            this Graphics dc,
            Brush brush,
            PointD point,
            Coord length,
            Coord width)
        {
            var rect = new RectD(point, new SizeD(width, length));
            dc.FillRectangle(brush, rect);
        }

        /// <summary>
        /// Draws inner and outer border with the specified colors.
        /// </summary>
        /// <param name="canvas"><see cref="Graphics"/> where drawing is performed.</param>
        /// <param name="rect"><see cref="RectD"/> where drawing is performed.</param>
        /// <param name="innerColor">Inner border color.</param>
        /// <param name="outerColor">Outer border color.</param>
        /// <returns>
        /// Value of the <paramref name="rect"/> parameter deflated by number of the painted
        /// borders (0, 1 or 2).
        /// </returns>
        /// <remarks>
        /// If border color is <see cref="Color.Empty"/> it is not painted.
        /// </remarks>
        public static RectD DrawDoubleBorder(
            this Graphics canvas,
            RectD rect,
            Color innerColor,
            Color outerColor)
        {
            var result = rect;
            var hasOuterBorder = outerColor != Color.Empty;
            var hasInnerBorder = innerColor != Color.Empty;
            if (hasOuterBorder)
            {
                DrawingUtils.DrawBorderWithBrush(canvas, outerColor.AsBrush, result);
                result.Deflate();
            }

            if (hasInnerBorder)
            {
                DrawingUtils.DrawBorderWithBrush(canvas, innerColor.AsBrush, result);
                result.Deflate();
            }

            return result;
        }

        /// <summary>
        /// Draws rectangle border using the specified brush and
        /// <see cref="Graphics.FillRectangle(Brush,RectD)"/>. This method doesn't fill background,
        /// it only draws border.
        /// </summary>
        /// <param name="dc">Drawing context.</param>
        /// <param name="brush">Brush to draw border.</param>
        /// <param name="rect">Border rectangle.</param>
        /// <param name="borderWidth">Border width.</param>
        public static void DrawBorderWithBrush(
            this Graphics dc,
            Brush brush,
            RectD rect,
            Coord borderWidth = 1)
        {
            dc.FillRectangle(brush, GetTopLineRect(rect, borderWidth));
            dc.FillRectangle(brush, GetBottomLineRect(rect, borderWidth));
            dc.FillRectangle(brush, GetLeftLineRect(rect, borderWidth));
            dc.FillRectangle(brush, GetRightLineRect(rect, borderWidth));
        }

        /// <summary>
        /// Draws rectangle border using the specified brush and
        /// <see cref="Graphics.FillRectangle(Brush,RectD)"/>. This method doesn't fill background,
        /// it only draws border.
        /// </summary>
        /// <param name="dc">Drawing context.</param>
        /// <param name="brush">Brush to draw border.</param>
        /// <param name="rect">Border rectangle.</param>
        /// <param name="borderWidth">Border width.</param>
        public static void DrawBorderWithBrush(
            this Graphics dc,
            Brush brush,
            RectD rect,
            Thickness borderWidth)
        {
            if (borderWidth.Top > 0)
                dc.FillRectangle(brush, GetTopLineRect(rect, borderWidth.Top));
            if (borderWidth.Bottom > 0)
                dc.FillRectangle(brush, GetBottomLineRect(rect, borderWidth.Bottom));
            if (borderWidth.Left > 0)
                dc.FillRectangle(brush, GetLeftLineRect(rect, borderWidth.Left));
            if (borderWidth.Right > 0)
                dc.FillRectangle(brush, GetRightLineRect(rect, borderWidth.Right));
        }

        /// <summary>
        /// Draws rectangles border using <see cref="Graphics.FillRectangle(Brush,RectD)"/>.
        /// </summary>
        /// <param name="dc">Drawing context.</param>
        /// <param name="brush">Brush to draw border.</param>
        /// <param name="rectangles">Border rectangles.</param>
        /// <param name="borders">Border width.</param>
        public static void DrawBordersWithBrush(
            this Graphics dc,
            Brush brush,
            RectD[] rectangles,
            Thickness[]? borders = null)
        {
            for (int i = 0; i < rectangles.Length; i++)
            {
                DrawBorderWithBrush(dc, brush, rectangles[i], borders?[i] ?? 1);
            }
        }

        /// <summary>
        /// Gets rectangle of the left border edge with the specified width.
        /// </summary>
        /// <param name="rect">Border rectangle.</param>
        /// <param name="width">Border side width.</param>
        public static RectD GetLeftLineRect(this RectD rect, Coord width)
        {
            var point = rect.TopLeft;
            var size = new SizeD(width, rect.Height);
            return new RectD(point, size);
        }

        /// <summary>
        /// Gets rectangle of the right border edge with the specified width.
        /// </summary>
        /// <param name="rect">Border rectangle.</param>
        /// <param name="width">Border side width.</param>
        public static RectD GetRightLineRect(this RectD rect, Coord width)
        {
            var point = new PointD(rect.Right - width, rect.Top);
            var size = new SizeD(width, rect.Height);
            return new RectD(point, size);
        }

        /// <summary>
        /// Wraps the specified text to fit within the given width constraints,
        /// taking into account word wrapping settings and font metrics.
        /// </summary>
        /// <param name="s">The text to be wrapped.</param>
        /// <param name="wordWrap">Indicates whether word wrapping is enabled.</param>
        /// <param name="paddedRectWidth">The width of the padded rectangle.</param>
        /// <param name="minTextWidth">The minimum text width.</param>
        /// <param name="maxTextWidth">The maximum text width.</param>
        /// <param name="labelFont">The font used for the label.</param>
        /// <param name="dc">The graphics context used for measuring and drawing text.</param>
        /// <returns>The wrapped text.</returns>
        public static string GetWrappedText(
            string s,
            bool wordWrap,
            float paddedRectWidth,
            float? minTextWidth,
            float? maxTextWidth,
            Font labelFont,
            Graphics dc)
        {
            if (!wordWrap)
                return s;

            var mw = paddedRectWidth;

            if (minTextWidth is not null)
                mw = Math.Max(minTextWidth.Value, mw);

            if (maxTextWidth is not null)
                mw = Math.Min(maxTextWidth.Value, mw);

            var result = DrawingUtils.WrapTextToMultipleLines(
                s,
                mw,
                labelFont,
                dc);
            return result;
        }

        /// <summary>
        /// Performs word wrapping of the text.
        /// </summary>
        /// <param name="text">Text to wrap.</param>
        /// <param name="maxWidth">Width of the text in device-independent units.</param>
        /// <param name="font">Text font.</param>
        /// <param name="canvas">Drawing context.</param>
        /// <returns>The wrapped text.</returns>
        public static string WrapTextToMultipleLines(
            string text,
            Coord maxWidth,
            Font font,
            Graphics canvas)
        {
            var list = WrapTextToList(text, maxWidth, font, canvas);
            StringBuilder result = new(text.Length);
            bool firstLine = true;
            foreach (var s in list)
            {
                if (!firstLine)
                    result.AppendLine();
                result.Append(s);
                firstLine = false;
            }

            return result.ToString();
        }

        /// <summary>
        /// Calculates total size of the text strings.
        /// </summary>
        /// <param name="text">Collection of the strings.</param>
        /// <param name="font">Font.</param>
        /// <param name="canvas">Drawing context.</param>
        /// <returns></returns>
        /// <param name="lineDistance">Distance between lines of text. Optional. Default is 0.</param>
        public static SizeD MeasureText(
            IEnumerable text,
            Font font,
            Graphics canvas,
            Coord lineDistance = 0)
        {
            Coord width = 0;
            Coord height = 0;

            foreach (var s in text)
            {
                var size = canvas.GetTextExtent(s.ToString(), font);
                width = Math.Max(width, size.Width);
                height += size.Height + lineDistance;
            }

            return (width, height);
        }

        /// <summary>
        /// Performs word wrapping of the multiple text lines which can contain
        /// new line characters.
        /// </summary>
        /// <param name="text">Text to wrap.</param>
        /// <param name="maxWidth">Max width of the text in device-independent units.</param>
        /// <param name="font">Text font.</param>
        /// <param name="canvas">Graphics context.</param>
        /// <returns></returns>
        public static IEnumerable<string> WrapTextToList(
            string text,
            Coord maxWidth,
            Font font,
            Graphics canvas)
        {
            var splitText = StringUtils.Split(text, removeEmptyLines: false);

            if (maxWidth <= 0)
            {
                foreach (var s in splitText)
                {
                    yield return s;
                }
            }

            foreach (var s in splitText)
            {
                var wrappedLine = WrapTextLineToList(s, maxWidth, font, canvas);
                foreach (var ws in wrappedLine)
                {
                    yield return ws;
                }
            }
        }

        /// <summary>
        /// Draws the specified text at the bottom-left corner of the given bounds,
        /// with a highlighted background and border.
        /// </summary>
        /// <remarks>The text is drawn with a light yellow background, a dark gray border, and black
        /// foreground color. Padding is applied around the text to ensure proper spacing within
        /// the highlighted area.</remarks>
        /// <param name="graphics">The <see cref="Drawing.Graphics"/> instance used to draw
        /// the text and shapes.</param>
        /// <param name="text">The text to be displayed at the corner of the bounds.</param>
        /// <param name="bounds">The rectangular area that defines the position for the text.
        /// The text will be drawn near the bottom-left corner of this rectangle.</param>
        public static void DrawDebugTextAtCorner(
            Drawing.Graphics graphics,
            string text,
            Drawing.RectD bounds)
        {
            var font = UI.Control.DefaultFont;
            var foreColor = Drawing.Color.Black;
            var backColor = Drawing.Color.LightYellow;
            var borderColor = Drawing.Color.DarkGray;

            var textSize = graphics.MeasureText(text, font);

            var padding = 4;
            var rect = Drawing.RectD.FromLTRB(
                bounds.Left + padding,
                bounds.BottomLeft.Y - textSize.Height - padding,
                bounds.Left + textSize.Width + (2 * padding),
                bounds.BottomLeft.Y - padding);

            graphics.FillRectangle(backColor.AsBrush, rect);
            graphics.DrawRectangle(borderColor.AsPen, rect);
            graphics.DrawText(text, font, foreColor.AsBrush, rect);
        }

        /// <summary>
        /// Performs word wrapping of the single text line which doesn't contain new line characters.
        /// </summary>
        /// <param name="text">Text to wrap.</param>
        /// <param name="maxWidth">Max width of the text in device-independent units.</param>
        /// <param name="font">Text font.</param>
        /// <param name="canvas">Graphics context.</param>
        /// <param name="splitOptions">The string split options.</param>
        /// <returns></returns>
        public static IEnumerable<string> WrapTextLineToList(
            string text,
            Coord maxWidth,
            Font font,
            Graphics canvas,
            StringSplitOptions splitOptions = StringSplitOptions.None)
        {
            if (text is null || text.Length == 0)
            {
                yield return string.Empty;
                yield break;
            }

            var words = text.Split(SpaceCharsUsedToSplit, splitOptions);
            var line = string.Empty;

            foreach (var word in words)
            {
                var lineAndWord = line + (line.Length > 0 ? '\u00A0' : string.Empty) + word;

                var measureResult = GetWidth(lineAndWord);

                if (measureResult > maxWidth)
                {
                    if (line.Length == 0)
                    {
                        yield return word;
                        continue;
                    }

                    yield return line;
                    line = word;
                }
                else
                {
                    line = lineAndWord;
                }
            }

            if (line.Length > 0)
                yield return line;

            Coord GetWidth(string s)
            {
                return canvas.MeasureText(s, font).Ceiling().Width;
            }
        }

        /// <summary>
        /// Renders content on a Linux Cairo surface for the specified control
        /// using the provided drawing action. This method is intended to be used
        /// in the paint event of a control to perform custom SkiaSharp rendering.
        /// </summary>
        /// <remarks>This method is intended for use in Linux environments where GTK 3
        /// and Cairo are available. It uses the control's native graphics context to create
        /// a Cairo surface and an SkiaSharp canvas for rendering.
        /// The provided <paramref name="action"/> is invoked to perform the actual drawing on
        /// the <see cref="SKCanvas"/>. <para> Ensure that the <paramref name="control"/>
        /// is properly initialized
        /// and has a valid GTK surface before calling this method. </para></remarks>
        /// <param name="control">The control whose surface will be used for rendering.
        /// Must be a created over a valid GTK3 native control.</param>
        /// <param name="action">An action that performs drawing operations
        /// on the <see cref="SKCanvas"/> associated with the surface.</param>
        /// <returns><see langword="true"/> if the operation was successful
        /// and the content was rendered; otherwise,
        /// <see langword="false"/>. Returns <see langword="false"/> if the application
        /// is not running on Linux or if the control's surface is invalid.</returns>
        public static bool DrawOnLinuxCairoSurface(Control control, Action<SKCanvas> action)
        {
            if (!App.IsLinuxOS)
                return false;

            IntPtr gtkWidgetPtr = control.Handler.GetHandle();
            if (gtkWidgetPtr == IntPtr.Zero)
                return false;

            var widget = new Gtk.Widget(gtkWidgetPtr);

            int width = widget.AllocatedWidth;
            int height = widget.AllocatedHeight;

            var cairoPtr = control.Handler.NativeGraphicsContext;
            using var cairoContext = new Cairo.Context(cairoPtr, false);

            var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using var bitmap = new SKBitmap(info);
            using var surface = SKSurface.Create(bitmap.Info, bitmap.GetPixels(), bitmap.RowBytes);

            var canvas = surface.Canvas;

            action(canvas);

            var data = bitmap.Bytes;
            using var imageSurface = new Cairo.ImageSurface(
                data,
                Cairo.Format.Argb32,
                width,
                height,
                bitmap.RowBytes);

            cairoContext.SetSourceSurface(imageSurface, 0, 0);
            cairoContext.Paint();
            return true;
        }
    }
}
