using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Alternet.UI;

using SkiaSharp;

namespace Alternet.Drawing
{
    /// <summary>
    /// Represents a delegate that defines a method for retrieving a bitmap representation of an SVG image.
    /// </summary>
    /// <typeparam name="TResult">The type of the result returned by the delegate.</typeparam>
    /// <param name="svg">The SVG image.</param>
    /// <param name="width">The width of the bitmap.</param>
    /// <param name="height">The height of the bitmap.</param>
    /// <param name="isDark">Indicates whether the bitmap is for a dark theme.</param>
    /// <returns>The bitmap representation of the SVG image.</returns>
    public delegate TResult SvgToBitmapDelegate<TResult>(SvgImage svg, int width, int height, bool isDark);

    /// <summary>
    /// Represents a delegate that defines a method for retrieving a bitmap representation
    /// of an SVG image with an optional color override.
    /// </summary>
    /// <typeparam name="TResult">The type of the result returned by the delegate.</typeparam>
    /// <param name="svg">The SVG image.</param>
    /// <param name="width">The width of the bitmap.</param>
    /// <param name="height">The height of the bitmap.</param>
    /// <param name="color">The optional color override.</param>
    /// <returns>The bitmap representation of the SVG image.</returns>
    public delegate TResult SvgToBitmapWithColorDelegate<TResult>(
                SvgImage svg,
                int width,
                int height,
                Color? color = null);

    /// <summary>
    /// Implements methods and properties to work with toolbar svg images.
    /// These are rectangular images with small size. This class allows
    /// to speed up loading and getting of different states (and sizes) of the
    /// same image.
    /// </summary>
    public partial class SvgImage : NullImageSource
    {
        /// <summary>
        /// Gets or sets the XML content for an SVG that was loaded with an error.
        /// </summary>
        public static string? XmlForSvgLoadedWithError;

        private readonly bool throwException;

        private string? url;
        private string? svg;
        private Data?[] data = new Data?[17];
        private bool wasLoaded;
        private Exception? loadingError;
        private Color?[]? colorOverridesLight;
        private Color?[]? colorOverridesDark;
        private Svg.Skia.SKSvg? svgProvider;

        internal SvgImage()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SvgImage"/> class.
        /// </summary>
        /// <param name="urlOrData">Image url or data.</param>
        /// <param name="kind">Image data kind.</param>
        /// <param name="throwException">Indicates whether to throw an
        /// exception if loading fails.</param>
        protected SvgImage(
            string urlOrData,
            SvgImageDataKind kind = SvgImageDataKind.Url,
            bool throwException = true)
        {
            this.throwException = throwException;

            switch (kind)
            {
                case SvgImageDataKind.PreloadUrl:
                    url = urlOrData;
                    LoadImage();
                    break;
                case SvgImageDataKind.Url:
                    url = urlOrData;
                    break;
                case SvgImageDataKind.Data:
                    wasLoaded = true;
                    svg = urlOrData;
                    break;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SvgImage"/> class.
        /// </summary>
        /// <param name="stream">Stream with image data.</param>
        /// <param name="throwException">Indicates whether to throw an
        /// exception if loading fails.</param>
        protected SvgImage(Stream stream, bool throwException = true)
        {
            this.throwException = throwException;
            wasLoaded = true;

            if (!throwException)
            {
                if (stream is null)
                {
                    loadingError = new ArgumentNullException(nameof(stream));
                    svg = GetXmlForSvgLoadedWithError();
                    return;
                }
            }

            try
            {
                using var reader = new StreamReader(stream);
                svg = reader.ReadToEnd();
            }
            catch (Exception e)
            {
                loadingError = e;
                svg = GetXmlForSvgLoadedWithError();
                if (throwException)
                    ExceptionUtils.Rethrow(loadingError);
            }
        }

        /// <summary>
        /// Gets the <see cref="Svg.Skia.SKSvg"/> instance which is used as the SVG provider.
        /// </summary>
        [Browsable(false)]
        public virtual Svg.Skia.SKSvg SvgProvider
        {
            get
            {
                if (svgProvider is null)
                {
                    LoadImage();

                    svgProvider = new Svg.Skia.SKSvg();
                    var data = svg ?? GetXmlForSvgLoadedWithError();
                    svgProvider.FromSvg(data);
                }

                return svgProvider;
            }
        }

        /// <summary>
        /// Gets <see cref="SKPicture"/> representation of the SVG image.
        /// </summary>
        [Browsable(false)]
        public virtual SKPicture AsPicture
        {
            get
            {
                return SvgProvider.Picture ?? SkiaUtils.EmptyPicture;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the image was loaded.
        /// </summary>
        public virtual bool WasLoaded => wasLoaded;

        /// <summary>
        /// Gets the SVG XML content.
        /// </summary>
        public virtual string? Xml
        {
            get
            {
                LoadImage();
                return svg;
            }
        }

        /// <summary>
        /// Gets the exception that occurred during the loading process.
        /// </summary>
        public virtual Exception? LoadingError
        {
            get
            {
                return loadingError;
            }

            internal set
            {
                loadingError = value;
            }
        }

        /// <summary>
        /// Gets whether image has single color.
        /// </summary>
        public virtual bool IsMono => NumOfColors == SvgImageNumOfColors.One;

        /// <summary>
        /// Gets number of colors in svg, passed in the constructor.
        /// </summary>
        public virtual SvgImageNumOfColors NumOfColors => SvgImageNumOfColors.Uknown;

        /// <summary>
        /// Gets image url.
        /// </summary>
        public virtual string? Url
        {
            get
            {
                return url;
            }
        }

        /// <summary>
        /// Gets the XML content for an SVG that was loaded with an error.
        /// </summary>
        /// <returns>The XML content for an SVG that was loaded with an error.</returns>
        public static string GetXmlForSvgLoadedWithError()
        {
            const string s =
                "<svg xmlns='http://www.w3.org/2000/svg' version='1.1' width='24' height='24'></svg>";

            try
            {
                return XmlForSvgLoadedWithError ?? KnownSvgImages.ImgEyeOn.Xml ?? s;
            }
            catch
            {
                return s;
            }
        }

        /// <summary>
        /// Gets svg image as <see cref="Image"/> with default toolbar image size.
        /// This function caches the result, so subsequent calls with the same size will be faster.
        /// </summary>
        public virtual Image AsImage()
        {
            var result = AsImage(ToolBarUtils.GetDefaultImageSize().Width);
            return result;
        }

        /// <summary>
        /// Gets svg image as <see cref="Image"/>.
        /// This function caches the result, so subsequent calls with the same size will be faster.
        /// </summary>
        /// <param name="size">Image size</param>
        /// <returns></returns>
        public virtual Image AsImage(int size)
        {
            var result = AsImageSet(size).AsImage();
            return result;
        }

        /// <summary>
        /// Gets image with the specified size and <see cref="KnownSvgColor.Normal"/> color.
        /// This function caches the result, so subsequent calls with the same size will be faster.
        /// </summary>
        /// <param name="size">Image size in pixels.</param>
        /// <param name="isDark">Whether color theme is dark.</param>
        /// <returns></returns>
        public virtual Image AsNormalImage(int size, bool isDark)
        {
            return AsImageSet(size, KnownSvgColor.Normal, isDark).AsImage();
        }

        /// <summary>
        /// Gets svg image as <see cref="Image"/> with the specified size, color and color theme.
        /// </summary>
        /// <param name="size">Image size in pixels.</param>
        /// <param name="color">Color of the image.</param>
        /// <param name="isDark">Whether color theme is dark.</param>
        /// <returns></returns>
        public virtual Image AsNormalImage(int size, Color? color, bool? isDark)
        {
            if (color is not null)
                return ImageWithColor(size, color);
            if (isDark is not null)
                return AsNormalImage(size, isDark.Value);
            return AsNormalImage(size, App.IsDark);
        }

        /// <summary>
        /// Gets svg image as <see cref="Image"/> in the disabled state
        /// with the specified size, color and color theme.
        /// </summary>
        /// <param name="size">Image size in pixels.</param>
        /// <param name="color">Color of the image.</param>
        /// <param name="isDark">Whether color theme is dark.</param>
        /// <returns></returns>
        public virtual Image AsDisabledImage(int size, Color? color, bool? isDark)
        {
            if (color is not null)
                return ImageWithColor(size, color).ToGrayScaleCached();
            if (isDark is not null)
                return AsDisabledImage(size, isDark.Value);
            return AsDisabledImage(size, App.IsDark);
        }

        /// <summary>
        /// Gets the normal image representation for a control using it's scale factor and
        /// color theme settings.
        /// This function caches the result, so subsequent calls with the same size and color theme will be faster.
        /// </summary>
        public virtual Image AsNormalImage(AbstractControl control)
        {
            var size = ToolBarUtils.GetDefaultImageSize(control).Width;
            return AsNormalImage(size, control.IsDarkBackground);
        }

        /// <summary>
        /// Gets image with the specified size and <see cref="KnownSvgColor.Disabled"/> color.
        /// </summary>
        /// <param name="size">Image size in pixels.</param>
        /// <param name="isDark">Whether color theme is dark.</param>
        /// <returns></returns>
        public virtual Image AsDisabledImage(int size, bool isDark)
        {
            if (IsMono)
                return AsImageSet(size, KnownSvgColor.Disabled, isDark).AsImage();
            else
                return AsNormalImage(size, isDark).ToGrayScaleCached();
        }

        /// <summary>
        /// Tries to get svg image as image with pixel data.
        /// </summary>
        /// <typeparam name="T">Type of the image.
        /// Supported types: <see cref="ImageSet"/>, <see cref="Image"/></typeparam>
        /// <param name="size">Image size in pixels.</param>
        /// <param name="isDark">Whether color theme is dark.</param>
        /// <param name="knownColor">Known svg color.</param>
        /// <param name="result">Image with pixel data.</param>
        public virtual bool TryGetImage<T>(
            int size,
            KnownSvgColor knownColor,
            bool isDark,
            ref object? result)
        {
            var image = AsImageSet(size, knownColor, isDark);

            if (typeof(T) == typeof(ImageSet))
            {
                result = image;
                return true;
            }

            if (typeof(T) == typeof(Image))
            {
                result = image?.AsImage();
                return true;
            }

            result = null;
            return false;
        }

        /// <summary>
        /// Creates a raster image representation of the SVG at the specified size and color scheme.
        /// </summary>
        /// <param name="size">The width and height, in pixels, of the resulting image.
        /// Must be a positive integer.</param>
        /// <param name="knownColor">The base color to apply to the SVG when rendering the image.</param>
        /// <param name="isDark">A value indicating whether to use the dark color variant.
        /// Set to <see langword="true"/> for dark mode;
        /// otherwise, <see langword="false"/>.</param>
        /// <returns>An <see cref="Image"/> containing the rendered SVG,
        /// or <see langword="null"/> if the image could not be
        /// created.</returns>
        public virtual Image AsImage(int size, KnownSvgColor knownColor, bool isDark)
        {
            var result = AsImageSet(size, knownColor, isDark).AsImage();
            return result;
        }

        /// <summary>
        /// Gets mono svg image as <see cref="Image"/> filled using the specified color.
        /// Svg images with two or more colors are returned as is.
        /// </summary>
        /// <param name="size">Svg image size.</param>
        /// <param name="color">Svg image color.</param>
        /// <returns></returns>
        public virtual Image ImageWithColor(int size, Color? color)
        {
            if (color is null)
                return AsImage(size);
            var imageSet = ImageSetWithColor(size, color);
            return imageSet.AsImage();
        }

        /// <summary>
        /// Gets real color value for the specified known svg color.
        /// Uses <see cref="SvgColors.GetSvgColor(KnownSvgColor, bool)"/> and color overrides
        /// specified with <see cref="SetColorOverride(KnownSvgColor, bool, Color?)"/>.
        /// </summary>
        /// <param name="knownColor">Known svg color</param>
        /// <param name="isDark">Whether color theme is dark.</param>
        /// <returns></returns>
        public virtual Color GetSvgColor(KnownSvgColor knownColor, bool isDark)
        {
            Color? result = null;

            if (isDark)
            {
                if (colorOverridesDark is not null)
                    result = colorOverridesDark[(int)knownColor];
            }
            else
            {
                if (colorOverridesLight is not null)
                    result = colorOverridesLight[(int)knownColor];
            }

            if (result is null)
                return SvgColors.GetSvgColor(knownColor, isDark);
            return result;
        }

        /// <summary>
        /// Clones this object.
        /// </summary>
        /// <returns></returns>
        public virtual SvgImage Clone()
        {
            SvgImage result = (SvgImage)Activator.CreateInstance(GetType())!;

            result.url = url;
            result.svg = svg;
            result.wasLoaded = wasLoaded;

            if (colorOverridesLight is not null)
                result.colorOverridesLight = (Color?[]?)colorOverridesLight.Clone();
            if (colorOverridesDark is not null)
                result.colorOverridesDark = (Color?[]?)colorOverridesDark.Clone();

            return result;
        }

        /// <summary>
        /// Sets color overrides used instead of default known svg colors.
        /// Override is used only for this svg image.
        /// </summary>
        /// <param name="knownColor">Known svg color</param>
        /// <param name="value">Override color value.</param>
        /// <param name="isDark">Whether override is set for dark or light color theme.</param>
        public virtual void SetColorOverride(
            KnownSvgColor knownColor,
            bool isDark,
            Color? value)
        {
            if (isDark)
            {
                colorOverridesDark ??= new Color?[(int)KnownSvgColor.MaxValue + 1];
                colorOverridesDark[(int)knownColor] = value;
            }
            else
            {
                colorOverridesLight ??= new Color?[(int)KnownSvgColor.MaxValue + 1];
                colorOverridesLight[(int)knownColor] = value;
            }
        }

        /// <summary>
        /// Sets an override for the specified SVG color with the provided value.
        /// </summary>
        /// <remarks>If the <paramref name="value"/> is a <see cref="ThemedColor"/>,
        /// the method applies
        /// the override for both light and dark themes using the specified color.
        /// Otherwise, the override is applied
        /// separately for light and dark themes with the same color value.</remarks>
        /// <param name="knownColor">The predefined SVG color to override.</param>
        /// <param name="value">The new color value to apply as the override.
        /// If <see langword="null"/>, the override is removed.</param>
        public virtual void SetColorOverride(KnownSvgColor knownColor, Color? value)
        {
            SetColorOverride(knownColor, true, value);
            SetColorOverride(knownColor, false, value);
        }

        /// <summary>
        /// Sets color overrides used instead of default known svg colors.
        /// Override is used only for this svg image.
        /// </summary>
        /// <param name="knownColor">Known svg color</param>
        /// <param name="value">Override color value.</param>
        public virtual void SetColorOverride(KnownSvgColor knownColor, ThemedColor? value)
        {
            SetColorOverride(knownColor, true, value?.Dark);
            SetColorOverride(knownColor, false, value?.Light);
        }

        /// <summary>
        /// Loads image if it was not yet loaded from the url or stream
        /// specified in the constructor.
        /// </summary>
        public virtual void LoadImage()
        {
            if (svg is null && url is not null && !wasLoaded)
            {
                wasLoaded = true;
                try
                {
                    using var stream = ResourceLoader.StreamFromUrl(url);
                    using var reader = new StreamReader(stream);
                    svg = reader.ReadToEnd();
                }
                catch (Exception e)
                {
                    loadingError = e;
                    svg = GetXmlForSvgLoadedWithError();
                    if (throwException)
                        ExceptionUtils.Rethrow(loadingError);
                }
            }
        }

        /// <summary>
        /// Resets the cached images by clearing the internal data storage.
        /// </summary>
        /// <remarks>This method initializes the cache to its default state, removing any previously
        /// stored data. It can be used to free up memory or prepare the cache for reuse.</remarks>
        public virtual void ResetCachedImages()
        {
            App.Invoke(() =>
            {
                for (int i = 0; i < data.Length; i++)
                    data[i] = null;
            });
        }

        /// <summary>
        /// Creates an image representation of the current object, optionally specifying the desired image size and
        /// associated control context.
        /// </summary>
        /// <param name="size">The width and height, in pixels, of the resulting image.
        /// If null, the default image size for the specified control is used.</param>
        /// <param name="control">The control context used to determine the default
        /// image size if <paramref name="size"/> is null. Can be
        /// null.</param>
        /// <param name="color">The color to apply to the image, if applicable. Can be null.</param>
        /// <returns>An <see cref="Image"/> instance representing the object at the specified size.</returns>
        public virtual Image ToImageWithDefaultSize(int? size = null, AbstractControl? control = null, Color? color = null)
        {
            size ??= ToolBarUtils.GetDefaultImageSize(control).Width;
            var image = ImageWithColor(size.Value, color);
            return image;
        }

        /// <summary>
        /// Creates an image using the specified SVG color and theme,
        /// with an optional size and control context. If no
        /// size is provided, the default image size for the specified control is used.
        /// </summary>
        /// <param name="knownColor">The known SVG color to apply to the image.</param>
        /// <param name="isDark">A value indicating whether to use the dark theme variant of the image.
        /// Set to <see langword="true"/> for
        /// dark theme; otherwise, <see langword="false"/>.</param>
        /// <param name="size">The desired width and height, in pixels, of the resulting image.
        /// If <see langword="null"/>, the default
        /// image size for the specified control is used.</param>
        /// <param name="control">The control context used to determine the default image size
        /// if <paramref name="size"/> is not specified.
        /// Can be <see langword="null"/>.</param>
        /// <returns>An <see cref="Image"/> instance created with the specified parameters,
        /// or <see langword="null"/> if the
        /// image could not be created.</returns>
        public virtual Image ToImageWithDefaultSize(
            KnownSvgColor knownColor,
            bool isDark,
            int? size = null,
            AbstractControl? control = null)
        {
            size ??= ToolBarUtils.GetDefaultImageSize(control).Width;
            var image = AsImage(size.Value, knownColor, isDark);
            return image;
        }

        /// <summary>
        /// Resizes the internal data structure to the specified max image size.
        /// This is called automatically when image with the specified size is requested.
        /// </summary>
        /// <param name="size">The new size of the data structure.
        /// Must be a non-negative value and less than or equal to <see
        /// cref="short.MaxValue"/>.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown
        /// if <paramref name="size"/> is less than 0 or greater
        /// than <see cref="short.MaxValue"/>.</exception>
        public virtual void Resize(int size)
        {
            if (size > short.MaxValue || size < 0)
                throw new ArgumentOutOfRangeException(nameof(size));

            if (data.Length <= size)
                Array.Resize(ref data, size + 1);
        }

        /// <inheritdoc/>
        protected override ImageSourceKind GetImageSourceKind()
        {
            return ImageSourceKind.SvgImage;
        }

        /// <inheritdoc/>
        protected override bool GetImageSourceIsEmpty()
        {
            return false;
        }

        /// <inheritdoc/>
        protected override SvgImage? GetImageSourceSvgImage()
        {
            return this;
        }

        /// <inheritdoc/>
        protected override void DisposeManaged()
        {
            SafeDispose(ref svgProvider);
            base.DisposeManaged();
        }

        internal class Data
        {
            public ImageSet? OriginalImageSet;
            public ImageSet?[] KnownColorImageSetLight;
            public ImageSet?[] KnownColorImageSetDark;
            public Dictionary<Color, ImageSet>? ColoredImageSet;

            public SvgImageSet? OriginalSvgImageSet;
            public SvgImageSet?[] KnownColorSvgImageSetLight;
            public SvgImageSet?[] KnownColorSvgImageSetDark;
            public Dictionary<Color, SvgImageSet>? ColoredSvgImageSet;

            public Data()
            {
                KnownColorImageSetLight = new ImageSet?[(int)KnownSvgColor.MaxValue + 1];
                KnownColorImageSetDark = new ImageSet?[(int)KnownSvgColor.MaxValue + 1];
                KnownColorSvgImageSetLight = new SvgImageSet?[(int)KnownSvgColor.MaxValue + 1];
                KnownColorSvgImageSetDark = new SvgImageSet?[(int)KnownSvgColor.MaxValue + 1];
            }

            public void SetKnownColorSvgImageSet(bool isDark, KnownSvgColor knownColor, SvgImageSet? imageSet)
            {
                if (isDark)
                    KnownColorSvgImageSetDark[(int)knownColor] = imageSet;
                else
                    KnownColorSvgImageSetLight[(int)knownColor] = imageSet;
            }

            public SvgImageSet? GetKnownColorSvgImageSet(bool isDark, KnownSvgColor knownColor)
            {
                if (isDark)
                    return KnownColorSvgImageSetDark[(int)knownColor];
                else
                    return KnownColorSvgImageSetLight[(int)knownColor];
            }

            public void SetKnownColorImageSet(bool isDark, KnownSvgColor knownColor, ImageSet? imageSet)
            {
                if (isDark)
                    KnownColorImageSetDark[(int)knownColor] = imageSet;
                else
                    KnownColorImageSetLight[(int)knownColor] = imageSet;
            }

            public ImageSet? GetKnownColorImageSet(bool isDark, KnownSvgColor knownColor)
            {
                if (isDark)
                    return KnownColorImageSetDark[(int)knownColor];
                else
                    return KnownColorImageSetLight[(int)knownColor];
            }
        }
    }
}
