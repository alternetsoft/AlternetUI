using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

using Alternet.Drawing;
using Alternet.Maui.Extensions;

using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;

using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

#if ANDROID
using WindowSoftInputModeAdjust
    = Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific.WindowSoftInputModeAdjust;
#endif

/*
    Do not change namespace of the MauiUtils as it is used in App static constructor and other places
    in order to determine device platform and get other MAUI related settings.
*/

namespace Alternet.UI
{
    /// <summary>
    /// Contains static methods and properties related to MAUI platform.
    /// </summary>
    public static partial class MauiUtils
    {
        /// <summary>
        /// Gets or sets color used as an overlay fill color when context menu is shown.
        /// This value is used when dark color mode is enabled.
        /// In order to make overlay transparent, set <see cref="Alternet.Drawing.Color.Transparent"/>
        /// to this property.
        /// </summary>
        public static Alternet.Drawing.Color ContextMenuUnderlayColorDark = new(5, 0, 0, 0);

        /// <summary>
        /// Gets or sets color used as an overlay fill color when context menu is shown.
        /// This value is used when light color mode is enabled.
        /// In order to make overlay transparent, set <see cref="Alternet.Drawing.Color.Transparent"/>
        /// to this property.
        /// </summary>
        public static Alternet.Drawing.Color ContextMenuUnderlayColorLight = new(5, 255, 255, 255);

        /// <summary>
        /// Override value for testing or other purposes. If set, this value will be returned by
        /// <see cref="IsTabletMode"/> property.
        /// </summary>
        public static bool? IsTabletModeOverride;

        private static Alternet.UI.GenericDeviceType? deviceType;
        private static PlatformApplication? platformApplication;

        /// <summary>
        /// Gets whether device is in tablet mode.
        /// </summary>
        public static bool IsTabletMode
        {
            get
            {
                if (IsTabletModeOverride.HasValue)
                    return IsTabletModeOverride.Value;

                return DeviceInfo.Current.Idiom == DeviceIdiom.Tablet;
            }
        }

        /// <summary>
        /// Gets the first window in the current application's window collection.
        /// </summary>
        /// <returns>The first <see cref="Microsoft.Maui.Controls.Window"/>
        /// instance in the application's window collection, or
        /// <see langword="null"/> if the application has no windows or is not running.</returns>
        public static Microsoft.Maui.Controls.Window? FirstWindow
        {
            get
            {
                var windows = Application.Current?.Windows;
                if (windows is null || windows.Count == 0)
                    return null;
                return windows[0];
            }
        }

        /// <summary>
        /// Gets collection of all windows in the application. This is safe property
        /// and it returns an empty collection if application is not yet created.
        /// </summary>
        public static IEnumerable<Microsoft.Maui.Controls.Window> Windows
        {
            get
            {
                if (Microsoft.Maui.Controls.Application.Current is not null)
                {
                    foreach (var window in Microsoft.Maui.Controls.Application.Current.Windows)
                    {
                        yield return window;
                    }
                }
            }
        }

        /// <summary>
        /// Gets collection of <see cref="Alternet.UI.Control"/>
        /// added to pages of the application inside <see cref="Alternet.UI.ControlView"/>
        /// elements.
        /// </summary>
        public static IEnumerable<Alternet.UI.AbstractControl> Controls
        {
            get
            {
                foreach (var view in ControlViews)
                {
                    if (view.Control is not null)
                        yield return view.Control;
                }
            }
        }

        /// <summary>
        /// Gets collection of <see cref="Alternet.UI.ControlView"/> elements
        /// added to pages of the application.
        /// </summary>
        public static IEnumerable<Alternet.UI.ControlView> ControlViews
        {
            get
            {
                foreach (var page in Pages)
                {
                    var elements = GetChildren<Alternet.UI.ControlView>(page, true);

                    foreach (var element in elements)
                        yield return element;
                }
            }
        }

        /// <summary>
        /// Gets collection of all pages in the application. If application is not yet created,
        /// returns an empty collection. Uses <see cref="Windows"/>,
        /// <see cref="Microsoft.Maui.Controls.Window.Page"/>,
        /// <see cref="INavigation.ModalStack"/>, <see cref="INavigation.NavigationStack"/>
        /// in order to get the result.
        /// </summary>
        public static IEnumerable<Page> Pages
        {
            get
            {
                foreach (var window in Windows)
                {
                    var page = window.Page;
                    if (page is not null)
                    {
                        var navigation = page.Navigation;

                        foreach (var subpage in navigation.NavigationStack)
                        {
                            yield return subpage;
                        }

                        foreach (var subpage in navigation.ModalStack)
                        {
                            yield return subpage;
                        }

                        yield return page;
                    }
                }
            }
        }

        /// <summary>
        /// Gets whether current application theme is dark.
        /// </summary>
        public static bool IsDarkTheme
        {
            get
            {
                var currentTheme = Microsoft.Maui.Controls.Application.Current?.RequestedTheme;
                if (currentTheme == AppTheme.Dark)
                    return true;
                return false;
            }
        }

        /// <summary>
        /// Gets <see cref="PlatformApplication"/>.
        /// </summary>
        public static PlatformApplication PlatformApplication
        {
            get
            {
#if ANDROID
                platformApplication ??= (Android.App.Application)Android.App.Application.Context;
#elif IOS || MACCATALYST
                platformApplication ??= UIKit.UIApplication.SharedApplication.Delegate;
#elif WINDOWS
                platformApplication ??= Microsoft.UI.Xaml.Application.Current;
#endif
                return platformApplication;
            }
        }

        /// <summary>
        /// Sets the layout flags and bounds of the specified bindable object to occupy the entire area of its parent
        /// <see cref="AbsoluteLayout"/>.
        /// </summary>
        /// <remarks>This method configures the object to fill its parent <see cref="AbsoluteLayout"/> by setting its
        /// layout flags to <see cref="AbsoluteLayoutFlags.All"/> and its bounds to cover the full area.
        /// Use this method when you want
        /// the child to automatically size and position itself to fill the parent container.</remarks>
        /// <param name="obj">The bindable object whose layout flags and bounds are to be set. Cannot be null.</param>
        public static void FillAbsoluteLayout(BindableObject obj)
        {
            AbsoluteLayout.SetLayoutFlags(obj, AbsoluteLayoutFlags.All);
            AbsoluteLayout.SetLayoutBounds(obj, new Rect(0, 0, 1, 1));
        }

        /// <summary>
        /// Sets the layout bounds and flags for a child element within an AbsoluteLayout.
        /// </summary>
        /// <remarks>This method is a convenience for setting both the layout bounds and layout flags of a
        /// child element in an AbsoluteLayout. It is equivalent to calling AbsoluteLayout.SetLayoutFlags and
        /// AbsoluteLayout.SetLayoutBounds separately.</remarks>
        /// <param name="obj">The child element whose layout bounds and flags are to be set. Cannot be null.</param>
        /// <param name="bounds">The rectangle that defines the position and
        /// size of the child element within the AbsoluteLayout, in
        /// device-independent units.</param>
        /// <param name="flags">The layout flags that specify how the bounds are interpreted.
        /// The default is AbsoluteLayoutFlags.None.</param>
        public static void SetChildBoundsAbsoluteLayout(
            BindableObject obj,
            Rect bounds,
            AbsoluteLayoutFlags flags = AbsoluteLayoutFlags.None)
        {
            AbsoluteLayout.SetLayoutFlags(obj, flags);
            AbsoluteLayout.SetLayoutBounds(obj, bounds);
        }

        /// <summary>
        /// Gets the absolute position of a <see cref="VisualElement"/> relative to its ancestors.
        /// </summary>
        /// <param name="visualElement">The <see cref="VisualElement"/> to
        /// calculate the position for.</param>
        /// <returns>A <see cref="PointD"/> representing the absolute position.</returns>
        public static PointD GetAbsolutePosition(VisualElement visualElement)
        {
            var ancestors = AllParents(visualElement);

            var x = visualElement.X;
            var y = visualElement.Y;

            foreach (var item in ancestors)
            {
                if (item is VisualElement visualItem)
                {
                    x += visualItem.X;
                    y += visualItem.Y;
                }
                else
                    if (item is Microsoft.Maui.Controls.Window window)
                    {
                        x += window.X;
                        y += window.Y;
                    }
            }

            return new((Coord)x, (Coord)y);
        }

        /// <summary>
        /// Converts an <see cref="Alternet.Drawing.Color"/> to
        /// a <see cref="Microsoft.Maui.Graphics.Color"/>.
        /// </summary>
        /// <param name="color">The <see cref="Alternet.Drawing.Color"/> to convert.</param>
        /// <returns>A <see cref="Microsoft.Maui.Graphics.Color"/> representation
        /// of the input color.</returns>
        public static Microsoft.Maui.Graphics.Color Convert(Alternet.Drawing.Color color)
        {
            return Microsoft.Maui.Graphics.Color.FromUint(color.AsUInt());
        }

        /// <summary>
        /// Enumerates all parent elements of the specified <see cref="VisualElement"/>.
        /// </summary>
        /// <param name="element">The <see cref="VisualElement"/> to retrieve parents for.</param>
        /// <returns>An enumerable collection of parent <see cref="VisualElement"/> instances.</returns>
        public static IEnumerable<Element> AllParents(Element? element)
        {
            element = element?.Parent;

            while (element != null)
            {
                if (element is Microsoft.Maui.Controls.Window)
                {
                    yield break;
                }

                yield return element;
                element = element.Parent;
            }
        }

        /// <summary>
        /// Debug related method. Do not use directly.
        /// </summary>
        public static void AddAllViewsToParent(Layout parent)
        {
            var types = Alternet.UI.AssemblyUtils.GetTypeDescendants(typeof(View));

            foreach (var type in types)
            {
                if (type == typeof(WebView) || type == typeof(VerticalStackLayout)
                    || type == typeof(GroupableItemsView))
                    continue;

                View? instance;

                try
                {
                    if (!Alternet.UI.AssemblyUtils.HasConstructorNoParams(type))
                        continue;
                    instance = (View?)Activator.CreateInstance(type);
                }
                catch (Exception)
                {
                    instance = null;
                }

                if (instance is null)
                    continue;

                try
                {
                    parent.Children.Add(instance);
                    var nativeType = instance.Handler?.PlatformView?.GetType().FullName;
                    Alternet.UI.LogUtils.LogToFile($"{instance.GetType().FullName} uses {nativeType}");
                    parent.Children.Remove(instance);
                }
                catch (Exception)
                {
                }
            }
        }

        /// <summary>
        /// Checks whether device platform is Android.
        /// </summary>
        /// <returns></returns>
        public static bool IsAndroid() => DeviceInfo.Current.Platform == DevicePlatform.Android;

        /// <summary>
        /// Checks whether device platform is iOS.
        /// </summary>
        /// <returns></returns>
        public static bool IsIOS() => DeviceInfo.Current.Platform == DevicePlatform.iOS;

        /// <summary>
        /// Checks whether device platform is macOS.
        /// </summary>
        /// <returns></returns>
        public static bool IsMacOS() => DeviceInfo.Current.Platform == DevicePlatform.macOS;

        /// <summary>
        /// Checks whether device platform is MacCatalyst.
        /// </summary>
        /// <returns></returns>
        public static bool IsMacCatalyst()
        {
            return DeviceInfo.Current.Platform == DevicePlatform.MacCatalyst;
        }

        /// <summary>
        /// Sets soft input mode for the window.
        /// </summary>
        /// <param name="window">Window to apply the setting.</param>
        /// <param name="isResize">Whether to resize the window when soft keyboard is shown.</param>
        public static void SetWindowSoftInputModeAdjust(
            Microsoft.Maui.Controls.Window? window,
            bool isResize = true)
        {
            if (window is null)
                return;

#if ANDROID
            WindowSoftInputModeAdjust value = isResize
                ? WindowSoftInputModeAdjust.Resize : WindowSoftInputModeAdjust.Pan;
            Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific
                .Application.SetWindowSoftInputModeAdjust(window, value);
#elif IOS || MACCATALYST
#elif WINDOWS
#endif
        }

        /// <summary>
        /// Gets device the app is running on, such as a desktop computer or a tablet.
        /// </summary>
        /// <returns></returns>
        public static Alternet.UI.GenericDeviceType GetDeviceType()
        {
            deviceType ??= Fn();
            return deviceType.Value;

            Alternet.UI.GenericDeviceType Fn()
            {
                var idiom = DeviceInfo.Current.Idiom;

                if (idiom == DeviceIdiom.Desktop)
                    return Alternet.UI.GenericDeviceType.Desktop;
                if (idiom == DeviceIdiom.Phone)
                    return Alternet.UI.GenericDeviceType.Phone;
                if (idiom == DeviceIdiom.Tablet)
                    return Alternet.UI.GenericDeviceType.Tablet;
                if (idiom == DeviceIdiom.TV)
                    return Alternet.UI.GenericDeviceType.TV;
                if (idiom == DeviceIdiom.Watch)
                    return Alternet.UI.GenericDeviceType.Watch;

                return Alternet.UI.GenericDeviceType.Unknown;
            }
        }

        /// <summary>
        /// Converts <see cref="SKTouchEventArgs"/> to <see cref="TouchEventArgs"/>.
        /// </summary>
        /// <param name="e">Value to convert.</param>
        /// <param name="control">Control where touch event occurred.</param>
        /// <param name="pixelToDip">Whether to convert pixel values to device-independent pixels.</param>
        /// <returns>Converted <see cref="TouchEventArgs"/> instance.</returns>
        public static Alternet.UI.TouchEventArgs Convert(
            SKTouchEventArgs e,
            Alternet.UI.AbstractControl? control,
            bool pixelToDip)
        {
            Alternet.UI.TouchEventArgs result = new();

            result.Id = e.Id;
            result.ActionType = (Alternet.UI.TouchAction)e.ActionType;
            result.DeviceType = (Alternet.UI.TouchDeviceType)e.DeviceType;

            if (pixelToDip)
            {
                result.Location = GraphicsFactory.PixelToDip(((PointD)e.Location).ToPoint());
            }
            else
            {
                result.Location = e.Location;
            }

            result.InContact = e.InContact;
            result.WheelDelta = e.WheelDelta;
            result.Pressure = e.Pressure;
            result.MouseButton = e.MouseButton.ToAlternet();
            return result;
        }

        /// <summary>
        /// Converts an <see cref="Drawing.Image"/> to an <see cref="SKBitmapImageSource"/>.
        /// </summary>
        /// <param name="image">The image to convert.</param>
        /// <returns>An <see cref="SKBitmapImageSource"/> if the image is not null;
        /// otherwise, null.</returns>
        public static SKBitmapImageSource? ImageSourceFromImage(Drawing.Image? image)
        {
            if (image is not null)
            {
                var skiaImg = (SKBitmap)image;
                var imageSource = new SKBitmapImageSource();
                imageSource.Bitmap = skiaImg;
                return imageSource;
            }

            return null;
        }

        /// <summary>
        /// Sets the image for a <see cref="Button"/> using the specified SVG image and size.
        /// </summary>
        /// <param name="button">The button to set the image for.</param>
        /// <param name="svg">The SVG image to use.</param>
        /// <param name="size">The size of the image.</param>
        /// <param name="disabled">Whether to use the disabled image.</param>
        /// <param name="color">The color to apply to the image.</param>
        public static void SetButtonImage(
            Microsoft.Maui.Controls.Button button,
            Drawing.SvgImage? svg,
            int size,
            bool disabled = false,
            Alternet.Drawing.Color? color = null)
        {
            if (svg is null)
            {
                button.RemoveBinding(Microsoft.Maui.Controls.Button.ImageSourceProperty);
                return;
            }

            var images = LightDarkImageSourceFromSvg(svg, size, isDisabled: disabled, color: color);

            if (images is not null)
            {
                button.SetAppTheme<ImageSource>(
                    Microsoft.Maui.Controls.Button.ImageSourceProperty,
                    images.Value.Light,
                    images.Value.Dark);
            }
        }

        /// <summary>
        /// Sets the colors of the navigation bar for the specified <see cref="NavigationPage"/>.
        /// </summary>
        /// <param name="page">The navigation page to set the colors for.</param>
        public static void SetNavigationPageBarColors(NavigationPage page)
        {
            var isDark = Alternet.UI.App.IsDark;

            page.BarBackgroundColor = Alternet.Drawing.DefaultColors.WindowBackColor.GetColor(isDark).ToMaui();
            page.BarTextColor = Alternet.Drawing.DefaultColors.WindowForeColor.GetColor(isDark).ToMaui();
        }

        /// <summary>
        /// Sets the image for a <see cref="ImageButton"/> using the specified SVG image and size.
        /// </summary>
        /// <param name="button">The button to set the image for.</param>
        /// <param name="svg">The SVG image to use.</param>
        /// <param name="size">The size of the image.</param>
        /// <param name="color">The color to apply to the image.</param>
        public static void SetButtonImage(
            ImageButton button,
            Drawing.SvgImage? svg,
            int size,
            Alternet.Drawing.Color? color = null)
        {
            if (svg is null)
            {
                button.RemoveBinding(Microsoft.Maui.Controls.ImageButton.SourceProperty);
                return;
            }

            Alternet.UI.App.Invoke(() =>
            {
                var images = Alternet.UI.MauiUtils.LightDarkImageSourceFromSvg(
                    svg,
                    size,
                    isDisabled: false,
                    color: color);

                if (images is not null)
                {
                    button.SetAppTheme<ImageSource>(
                        Microsoft.Maui.Controls.ImageButton.SourceProperty,
                        images.Value.Light,
                        images.Value.Dark);
                }
            });
        }

        /// <summary>
        /// Creates <see cref="ImageSource"/> from the specified <see cref="SvgImage"/>.
        /// </summary>
        /// <param name="svgImage">Svg image.</param>
        /// <param name="sizeInPixels">Image size in pixels.</param>
        /// <param name="isDark">Whether background is dark.</param>
        /// <param name="isDisabled">Whether to use disabled or normal color for the single
        /// color SVG images.</param>
        /// <param name="color">Color of the image. Optional</param>
        /// <returns></returns>
        public static SKBitmapImageSource? ImageSourceFromSvg(
            SvgImage? svgImage,
            int sizeInPixels,
            bool isDark,
            bool isDisabled = false,
            Alternet.Drawing.Color? color = null)
        {
            Drawing.Image? img;

            if (isDisabled)
                img = svgImage?.AsDisabledImage(sizeInPixels, color, isDark);
            else
                img = svgImage?.AsNormalImage(sizeInPixels, color, isDark);
            return ImageSourceFromImage(img);
        }


        /// <summary>
        /// Creates <see cref="ImageSource"/> with disabled images
        /// from the specified <see cref="SvgImage"/>.
        /// </summary>
        /// <param name="svgImage">The SVG image to convert.</param>
        /// <param name="sizeInPixels">The size of the image in pixels.</param>
        /// <returns>A tuple containing the light and
        /// dark <see cref="SKBitmapImageSource"/> with disabled images.</returns>
        /// <param name="isDisabled">Whether to use disabled or normal color for the single
        /// color SVG images.</param>
        /// <param name="color">Color of the image. Optional</param>
        public static (SKBitmapImageSource Light, SKBitmapImageSource Dark)? LightDarkImageSourceFromSvg(
            SvgImage? svgImage,
            int sizeInPixels,
            bool isDisabled = false,
            Alternet.Drawing.Color? color = null)
        {
            if (svgImage is null)
                return null;

            var darkImage = ImageSourceFromSvg(
                svgImage,
                sizeInPixels,
                isDark: true,
                isDisabled,
                color);
            var lightImage = ImageSourceFromSvg(
                svgImage,
                sizeInPixels,
                isDark: false,
                isDisabled,
                color);

            if (darkImage is null || lightImage is null)
                return null;

            return (lightImage, darkImage);
        }

        /// <summary>
        /// Gets the root view of the specified page.
        /// </summary>
        /// <param name="page">The page to get the root view from.</param>
        /// <returns>The root view of the page, or null if not found.</returns>
        public static View? GetRootView(Page? page)
        {
            if (page is null)
                return null;
            if (page is ContentPage contentPage)
            {
                View? rootView = contentPage.Content;
                return rootView;
            }
            if (page is NavigationPage navPage)
            {
                Page currentPage = navPage.CurrentPage;
                View? rootView = GetRootView(currentPage);
                return rootView;
            }

            if (page is Shell shell)
            {
                Page currentPage = shell.CurrentPage;
                View? rootView = GetRootView(currentPage);
                return rootView;
            }

            return null;
        }

        /// <summary>
        /// Gets the root view of the first window in the application.
        /// </summary>
        /// <returns>The root view of the first window, or null if no windows are available.</returns>
        public static View? GetRootView()
        {
            var firstWindow = MauiUtils.FirstWindow;
            var page = firstWindow?.Page;
            View? rootView = GetRootView(page);
            return rootView;
        }

        /// <summary>
        /// Gets device platform.
        /// </summary>
        /// <returns></returns>
        public static DevicePlatform GetDevicePlatform()
        {
            var result = DeviceInfo.Current.Platform;
            return result;
        }

        /// <summary>
        /// Debug related method. Do not use directly.
        /// </summary>
        public static void EnumViewsToLog(Layout parent)
        {
            foreach (var item in parent.Children)
            {
                var nativeType = item.Handler?.PlatformView?.GetType().Name;

                Alternet.UI.LogUtils.LogToFile($"{item.GetType().Name} uses {nativeType}");
            }
        }

        /// <summary>
        /// Gets collection of <see cref="View"/> elements
        /// added to pages of the application.
        /// </summary>
        public static IEnumerable<T> GetAllChildren<T>()
        {
            foreach (var page in Pages)
            {
                var elements = GetChildren<T>(page, true);

                foreach (var element in elements)
                    yield return element;
            }
        }

        /// <summary>
        /// Gets the current page of the first window in the application.
        /// </summary>
        /// <returns>The current page of the first window, or null if no
        /// windows are available.</returns>
        public static Page? GetFirstWindowPage()
        {
            var windows = Application.Current?.Windows;

            if (windows is null || windows.Count == 0)
                return null;

            return windows[0].Page;
        }

        /// <summary>
        /// Searches for the closest parent of type <typeparamref name="T"/> in the view hierarchy.
        /// </summary>
        /// <typeparam name="T">The type of the parent view to find.</typeparam>
        /// <param name="view">The view whose parent is to be found.</param>
        /// <returns>The closest parent of type <typeparamref name="T"/>, or null if
        /// none is found.</returns>
        public static T? GetSpecialParent<T>(Element? view)
            where T : Element
        {
            var parent = view?.Parent;
            while (parent is not null && parent is not T)
            {
                parent = parent.Parent;
            }

            var page = parent as T;

            return page;
        }

        /// <summary>
        /// Retrieves the highest-level parent <c>AbsoluteLayout</c> that
        /// contains the specified element.
        /// </summary>
        /// <param name="view">The element whose topmost <c>AbsoluteLayout</c> parent
        /// is to be found.</param>
        /// <returns>The topmost <c>AbsoluteLayout</c>, or null if none is found.</returns>
        public static AbsoluteLayout? GetTopAbsoluteLayout(Element? view)
        {
            if (view is Alternet.Maui.AppContainer appContainer)
                return appContainer.AbsoluteLayout;

            return GetTopSpecialParent<AbsoluteLayout>(view);
        }

        /// <summary>
        /// Retrieves the nearest parent <see cref="AbsoluteLayout"/>
        /// that contains the specified view.
        /// </summary>
        /// <param name="view">The view whose parent <see cref="AbsoluteLayout"/>
        /// is to be found.</param>
        /// <returns>The closest parent <see cref="AbsoluteLayout"/>,
        /// or <c>null</c> if none is found.</returns>
        public static AbsoluteLayout? GetParentAbsoluteLayout(Element? view)
        {
            return GetSpecialParent<AbsoluteLayout>(view);
        }

        /// <summary>
        /// Determines whether any parent of the specified element uses an absolute layout.
        /// </summary>
        /// <param name="view">The element for which to check the parent hierarchy. Can be null.</param>
        /// <returns>true if an absolute layout is found in the parent chain
        /// of the specified element; otherwise, false.</returns>
        public static bool HasAbsoluteLayoutInParents(Element? view)
        {
            return GetParentAbsoluteLayout(view) is not null;
        }

        /// <summary>
        /// Searches for the highest-level parent of type
        /// <typeparamref name="T"/> in the element hierarchy.
        /// </summary>
        /// <typeparam name="T">The type of the parent element to find.</typeparam>
        /// <param name="view">The element whose topmost parent is to be found.</param>
        /// <returns>The topmost parent of type <typeparamref name="T"/>,
        /// or null if none is found.</returns>
        public static T? GetTopSpecialParent<T>(Element? view)
            where T : Element
        {
            T? result = null;

            foreach (var parent in AllParents(view))
            {
                if (parent is T typedParent)
                    result = typedParent;
            }

            if (result is null)
            {
                if (view is T typedView)
                    result = typedView;
            }

            return result;
        }

        /// <summary>
        /// Gets main page from the first window of the application.
        /// </summary>
        /// <returns></returns>
        public static Page? GetMainPageFromApplication()
        {
            var app = Microsoft.Maui.Controls.Application.Current;
            if (app is null)
                return null;
            var windows = app.Windows;
            if (windows.Count == 0)
                return null;
            var result = windows[0].Page;
            return result;
        }

        /// <summary>
        /// Retrieves the root child element of the specified <see cref="Page"/>.
        /// </summary>
        /// <remarks>This method supports <see cref="ContentPage"/>,
        /// <see cref="NavigationPage"/>, and
        /// <see cref="Shell"/>. For <see cref="ContentPage"/>, it returns
        /// the <see cref="ContentPage.Content"/>. For
        /// <see cref="NavigationPage"/>, it returns the content of the root page
        /// if the root page is a <see cref="ContentPage"/>. For <see cref="Shell"/>,
        /// it returns the content of the current page if the current
        /// page is a <see cref="ContentPage"/>.</remarks>
        /// <param name="page">The <see cref="Page"/> from which to retrieve the
        /// root child element.</param>
        /// <returns>A <see cref="VisualElement"/> representing the root child of
        /// the specified <see cref="Page"/>,  or
        /// <see langword="null"/> if the page does not have a root child or is not
        /// a supported type.</returns>
        public static VisualElement? GetRootChild(Page page)
        {
            if (page is ContentPage contentPage)
                return contentPage.Content;

            if (page is NavigationPage navPage)
                return navPage.RootPage is ContentPage navRoot ? navRoot.Content : null;

            if (page is Shell)
                return Shell.Current.CurrentPage is ContentPage shellPage ? shellPage.Content : null;

            return null;
        }

        /// <summary>
        /// Gets the first <see cref="AbsoluteLayout"/> child from a
        /// <see cref="Page"/> using <see cref="IVisualTreeElement"/>.
        /// </summary>
        /// <param name="page">The target page.</param>
        /// <returns>The <see cref="AbsoluteLayout"/> child if found, otherwise null.</returns>
        public static AbsoluteLayout? GetAbsoluteLayoutChild(Page page)
        {
            if (page is IVisualTreeElement visualTreeElement)
            {
                foreach (var child in visualTreeElement.GetVisualChildren())
                {
                    if (child is AbsoluteLayout absoluteLayout)
                        return absoluteLayout;
                }
            }

            return GetRootChild(page) as AbsoluteLayout;
        }

        /// <summary>
        /// Retrieves the <see cref="Page"/> associated with the specified object instance.
        /// </summary>
        /// <remarks>This method attempts to resolve the associated <see cref="Page"/> based
        /// on the type of the provided <paramref name="instance"/>. If the instance is a
        /// <see cref="View"/>, the method uses utility logic to locate the parent page.
        /// If the instance is a <see cref="UI.Control"/>, it attempts to find
        /// the parent page of the control. If no association can be determined, the main page
        /// of the application  is returned as a fallback.</remarks>
        /// <param name="instance">The object for which to retrieve the associated
        /// <see cref="Page"/>. This can be a <see cref="Page"/>,
        /// <see cref="View"/>, or <see cref="UI.Control"/>.
        /// If <paramref name="instance"/> is <c>null</c>, the method
        /// attempts to retrieve the main page from the application.</param>
        /// <returns>The <see cref="Page"/> associated with the specified object instance,
        /// or the main page of the application if no associated page is found.
        /// Returns <c>null</c> if no page can be determined.</returns>
        public static Page? GetObjectPage(object? instance)
        {
            Page? page = null;

            if (instance is Page asPage)
            {
                page = asPage;
            }
            else
                if (instance is View asView)
                {
                    page = UI.MauiUtils.GetPage(asView);
                }
                else
                    if (instance is UI.Control asControl)
                    {
                        page = GetParentPage(asControl);
                    }

            return page ?? GetMainPageFromApplication();
        }

        /// <summary>
        /// Retrieves the <see cref="AbsoluteLayout"/> associated with
        /// the specified object instance.
        /// </summary>
        /// <remarks>
        /// This method determines the <see cref="AbsoluteLayout"/> based
        /// on the type of the provided instance:
        /// <list type="bullet">
        /// <item>
        /// If the instance is a <see cref="Page"/>, the method attempts
        /// to retrieve the root child as an <see cref="AbsoluteLayout"/>.
        /// </item>
        /// <item>
        /// If the instance is a <see cref="View"/>, the method attempts to
        /// retrieve the top-level <see cref="AbsoluteLayout"/>.
        /// </item>
        /// <item>
        /// If the instance is a <see cref="UI.Control"/>, the method retrieves the
        /// container associated with the control and attempts to retrieve the top-level
        /// <see cref="AbsoluteLayout"/> from the container.
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="instance">The object instance for which to retrieve
        /// the <see cref="AbsoluteLayout"/>. This can be a
        /// <see cref="Page"/>, <see cref="View"/>, or <see cref="UI.Control"/>.</param>
        /// <returns>The <see cref="AbsoluteLayout"/> associated with the specified object
        /// instance, or <see langword="null"/>
        /// if no <see cref="AbsoluteLayout"/> is found.</returns>
        public static AbsoluteLayout? GetObjectAbsoluteLayout(object? instance)
        {
            AbsoluteLayout? result = null;

            if (instance is AbsoluteLayout asLayout)
                return asLayout;

            if (instance is Page asPage)
            {
                result = GetAbsoluteLayoutChild(asPage);
            }
            else
                if (instance is View asView)
                {
                    result = GetTopAbsoluteLayout(asView);
                }
                else
                    if (instance is UI.Control asControl)
                    {
                        var container = ControlView.GetContainer(asControl);
                        result = GetTopAbsoluteLayout(container);
                    }

            return result;
        }

        /// <summary>
        /// Disables focus-related interactions for the menu bar on supported platforms.
        /// </summary>
        /// <remarks>This method modifies the behavior of the menu bar to suppress
        /// focus-related interactions, ensuring that the menu bar does not receive
        /// focus during user interaction. It is applicable
        /// to specific platforms, such as Windows and MacCatalyst.</remarks>
        public static void SuppressMenuBarFocus()
        {
            Microsoft.Maui.Handlers.MenuBarHandler.Mapper
                .AppendToMapping("GetPlatformMenuBar", (handler, view) =>
            {
#if WINDOWS
                var nativeMenuBar = handler.PlatformView;
                nativeMenuBar.IsTabStop = false;
                nativeMenuBar.AllowFocusOnInteraction = false;
                nativeMenuBar.AllowFocusWhenDisabled = false;
                nativeMenuBar.GettingFocus += (s, e) =>
                {
                };
#endif

#if MACCATALYST
                var nativeMenuBar = handler.PlatformView;
#endif
            });
        }

        /// <summary>
        /// Attaches a handler to the long tap gesture event of the specified view,
        /// invoking the provided action when a
        /// long tap occurs.
        /// </summary>
        /// <remarks>If the specified view is a ContentView, the method attempts to attach the handler to
        /// its content. Only views of type ControlView (or ContentView containing a ControlView) support long tap
        /// gesture events.</remarks>
        /// <param name="view">The view to which the long tap gesture handler will be attached.
        /// Must be a ControlView or a ContentView
        /// containing a ControlView to support long tap events.</param>
        /// <param name="action">The action to invoke when a long tap gesture
        /// is detected on the view. Cannot be null.</param>
        /// <returns>true if the long tap gesture handler was successfully attached; otherwise, false.</returns>
        public static bool BindLongTap(View? view, Action action)
        {
            view = GetControlView(view);

            if (view is Alternet.UI.ControlView controlView)
            {
                controlView.Control?.CanLongTap = true;
                controlView.Control?.LongTap -= OnLongTap;
                controlView.Control?.LongTap += OnLongTap;
                return true;
            }

            void OnLongTap(object? s, Alternet.UI.LongTapEventArgs e) => action();

            return false;
        }

        /// <summary>
        /// Gets the innermost <see cref="ControlView"/> from the specified view.
        /// </summary>
        /// <param name="view">The view to search for the innermost <see cref="ControlView"/>.</param>
        /// <returns>The innermost <see cref="ControlView"/> if found; otherwise, null.</returns>
        public static ControlView? GetControlView(View? view)
        {
            while (view is ContentView contentView)
                view = contentView.Content;
            if (view is Alternet.UI.ControlView controlView)
                return controlView;
            return null;
        }

        /// <summary>
        /// Brings the specified window to the foreground, making it the active window.
        /// </summary>
        /// <param name="window">The window to bring to the foreground.</param>
        /// <returns>True if the window was successfully brought to the foreground; otherwise, false.</returns>
        public static bool BrintToFront(Microsoft.Maui.Controls.Window? window)
        {
#if WINDOWS
            return MauiWindowsUtils.BrintToFront(window);
#else
            return false;
#endif
        }

        /// <summary>
        /// Gets the background color of the control associated with the specified view, if available.
        /// </summary>
        /// <param name="view">The view to retrieve the background color from.</param>
        /// <returns>The background color of the control associated with the specified view,
        /// if available; otherwise, null.</returns>
        public static Alternet.Drawing.Color? GetControlViewBackColor(View? view)
        {
            view = GetControlView(view);

            if (view is Alternet.UI.ControlView controlView)
            {
                var c = controlView.Control;

                if (c is null)
                    return null;

                return c.RealBackgroundColor.GetColor(c.IsDarkBackground);
            }

            return null;
        }

        /// <summary>
        /// Hides context menus in the specified <see cref="ControlView"/>, if any are present.
        /// </summary>
        /// <param name="controlView">The <see cref="ControlView"/> to hide context menus in.</param>
        public static void HideContextMenusInControlView(Alternet.UI.ControlView? controlView)
        {
            if (controlView is null)
                return;

            var c = controlView.Control;

            if (c is null)
                return;

            if (c.HasChildren)
            {
                foreach (var child in c.Children)
                {
                    if (child is Alternet.UI.InnerPopupToolBar)
                        child.Visible = false;
                }
            }
        }

        /// <summary>
        /// Converts rectangle specified in client coordinates to coordinates in one of the indirect parent views.
        /// </summary>
        /// <param name="rect">The rectangle to convert.</param>
        /// <param name="control">The control which client coordinates are used.</param>
        /// <param name="indirectParent">The indirect parent view of the control.</param>
        /// <returns></returns>
        public static RectD GetAbsoluteRectInParent(RectD rect, AbstractControl? control, VisualElement indirectParent)
        {
            var pos = GetAbsolutePositionInParent(rect.Location, control, indirectParent);
            rect.Location = pos;
            return rect;
        }

        /// <summary>
        /// Converts client coordinates to coordinates in one of the indirect parent views.
        /// </summary>
        /// <param name="position">The point in client coordinates.</param>
        /// <param name="control">The control.</param>
        /// <param name="indirectParent">The indirect parent view of the control.</param>
        /// <returns></returns>
        public static PointD GetAbsolutePositionInParent(
            PointD position,
            AbstractControl? control,
            VisualElement indirectParent)
        {
            PointD absolutePos = PointD.Empty;
            PointD containerPos;

            ControlView? container = null;

            while (control is not null)
            {
                container = ControlView.GetContainer(control);

                if (container is null)
                {
                    absolutePos += control.Location;
                    control = control.Parent;
                }
                else
                {
                    break;
                }
            }

            if (container is null)
            {
                containerPos = PointD.MinValue;
            }
            else
            {
                containerPos = MauiUtils.GetAbsolutePositionInParent(container, indirectParent);
            }

            var x = absolutePos.X + position.X + containerPos.X;
            var y = absolutePos.Y + position.Y + containerPos.Y;

            return (x, y);
        }

        /// <summary>
        /// Calculates the absolute position of a <see cref="VisualElement"/> relative
        /// to an indirect parent <see cref="VisualElement"/>.
        /// </summary>
        /// <param name="visualElement">The visual element for which to calculate the absolute position.</param>
        /// <param name="indirectParent">The indirect parent visual element.</param>
        /// <returns>The absolute position of the visual element relative to the indirect parent.</returns>
        /// <exception cref="ArgumentException"></exception>
        public static PointD GetAbsolutePositionInParent(
            VisualElement visualElement,
            VisualElement indirectParent)
        {
            double x = 0;
            double y = 0;

            Element? current = visualElement;

            while (current != null && current != indirectParent)
            {
                if (current is VisualElement view)
                {
                    x += view.X;
                    y += view.Y;
                }

                current = current.Parent;
            }

            if (current == null)
                throw new ArgumentException("The parent is not an ancestor of the element.");

            return new PointD(x, y);
        }

        /// <summary>
        /// Hides popup windows with context menus in the specified view.
        /// </summary>
        /// <param name="view">The view for which to hide the context menu.</param>
        public static bool HideContextMenus(View? view)
        {
            var result = false;

            var absLayout = GetTopAbsoluteLayout(view);

            if (absLayout is not null)
            {
                var child = GetChildViewOfType<Alternet.Maui.InnerPopupToolBarContainerView>(absLayout);
                if (child is not null)
                {
                    if (child.IsVisible)
                    {
                        HidePopups(child.Control);
                        child.IsVisible = false;
                        result = true;
                    }
                }
            }

            bool HidePopups(AbstractControl? container)
            {
                var result = false;

                var children = container?.Children.ToArray() ?? [];

                foreach (var c in children)
                {
                    if (c is Alternet.UI.InnerPopupToolBar)
                    {
                        if (c.Visible)
                        {
                            c.Visible = false;
                            result = true;
                        }
                    }
                }

                return result;
            }

            var controlView = GetControlView(view);

            if (controlView is not null)
            {
                var c = controlView.Control;
                result = HidePopups(c);
            }

            return result;
        }

        /// <summary>
        /// Displays a popup window aligned to the specified view, if supported.
        /// </summary>
        /// <param name="popupWindow">The popup window to display.</param>
        /// <param name="view">The view to which the popup window should be aligned.</param>
        /// <param name="align">The alignment of the popup window relative to the view.</param>
        /// <returns>True if the popup window was successfully displayed; otherwise, false.</returns>
        public static bool ShowPopupWindow(
            BasePopupWindow popupWindow,
            View? view,
            HVDropDownAlignment? align = null)
        {
            return Internal();

            bool Internal()
            {
                popupWindow.ResetColors();

                align ??= HVDropDownAlignment.Center;

                var controlView = GetControlView(view);

                var absLayout = GetTopAbsoluteLayout(view);

                if (absLayout is not null)
                {
                    var cc = ControlView.IsDark ? ContextMenuUnderlayColorDark : ContextMenuUnderlayColorLight;
                    var child = new Alternet.Maui.PopupWindowContainerView();

                    child.IsVisible = false;
                    child.BackgroundColor = cc.ToMaui();

                    var panel = new Alternet.UI.Panel();
                    panel.IgnoreLayout = true;
                    panel.Layout = LayoutStyle.None;
                    panel.VisualStatesOverride = VisualControlStates.None;

                    child.Control = panel;

                    child.Control.DebugIdentifier = "OverlayPanelForPopupWindow";
                    child.Control.ParentBackColor = false;
                    child.Control.BackColor = cc;

                    FillAbsoluteLayout(child);

                    child.ZIndex = int.MaxValue;

                    absLayout.Children.Add(child);

                    panel.Size = new SizeD(absLayout.Width, absLayout.Height);

                    void ClosePopup()
                    {
                        child.Dispatcher.Dispatch(() =>
                        {
                            child.IsVisible = false;
                            popupWindow.Parent = null;
                            panel.Children.Clear();
                            absLayout.Children.Remove(child);
                            child.Control = null;
                            panel.Dispose();
                        });
                    }

                    popupWindow.AfterHide += OnAfterHide;

                    void OnAfterHide(object? s, EventArgs e)
                    {
                        popupWindow.AfterHide -= OnAfterHide;
                        ClosePopup();
                    }

                    child.Control.MouseDown += OnMouseDown;

                    void OnMouseDown(object? s, EventArgs e)
                    {
                        child.Control.MouseDown -= OnMouseDown;
                        ClosePopup();
                    }

                    ShowPopup(controlView ?? child, child, align.Value);

                    child.IsVisible = true;

                    child.Dispatcher.Dispatch(() =>
                    {
                        child.Invalidate();
                    });

                    return true;
                }

                if (controlView is not null)
                {
                    return ShowPopup(controlView, null, align.Value);
                }
                else
                {
                    return false;
                }

                bool ShowPopup(ControlView? controlView, ControlView? containerView, HVDropDownAlignment popupWindowPosition)
                {
                    if (controlView is null)
                        return false;

                    containerView ??= controlView;

                    var selfContained = controlView == containerView;

                    var c = controlView?.Control;

                    if (c is null)
                        return false;

                    var container = containerView?.Control ?? c;

                    if (popupWindowPosition.IsPositionUsed && !selfContained && absLayout is not null)
                    {
                        var pos = GetAbsolutePositionInParent(controlView!, absLayout);
                        popupWindowPosition = popupWindowPosition.Position.OffsetBy(pos);
                    }

                    popupWindow.ShowInsideControlAligned(container: container, align: popupWindowPosition);
                    return true;
                }
            }
        }

        /// <summary>
        /// Displays the context menu for the specified view, if supported.
        /// </summary>
        /// <remarks>If the specified view is a ContentView, the method attempts to display the context
        /// menu for its content. Only views that are or contain a ControlView support displaying a context
        /// menu.</remarks>
        /// <param name="align">The alignment of the context menu inside the container.</param>
        /// <param name="view">The view for which to display the context menu. This can be a ContentView,
        /// ControlView, or another supported view type.</param>
        /// <param name="menu">The context menu to display.
        /// If null, the method will attempt to use the context menu
        /// associated with the view.</param>
        /// <returns>true if the context menu was successfully shown
        /// for the specified view; otherwise, false.</returns>
        /// <param name="options">Options for showing the context menu.</param>
        public static bool ShowContextMenu(
            Alternet.UI.ContextMenu? menu,
            View? view,
            HVDropDownAlignment? align = null,
            ContextMenuDisplayOptions? options = null)
        {
            return Internal();

            bool Internal()
            {
                if (menu is null)
                    return false;

                align ??= HVDropDownAlignment.Center;

                var controlView = GetControlView(view);

                var absLayout = GetTopAbsoluteLayout(view);

                if (absLayout is not null)
                {
                    var child = GetChildViewOfType<Alternet.Maui.InnerPopupToolBarContainerView>(absLayout);

                    var cc = ControlView.IsDark ? ContextMenuUnderlayColorDark : ContextMenuUnderlayColorLight;

                    if (child is null)
                    {
                        child = new Alternet.Maui.InnerPopupToolBarContainerView();
                        child.IsVisible = false;
                        child.BackgroundColor = cc.ToMaui();

                        var panel = new Alternet.UI.Panel();
                        panel.IgnoreLayout = true;
                        panel.VisualStatesOverride = VisualControlStates.None;

                        child.Control = panel;

                        child.Control.DebugIdentifier = "OverlayPanelForInnerPopupToolBar";
                        child.Control.ParentBackColor = false;
                        child.Control.BackColor = cc;

                        FillAbsoluteLayout(child);

                        child.ZIndex = int.MaxValue;

                        absLayout.Children.Add(child);

                        panel.Size = new SizeD(absLayout.Width, absLayout.Height);

                        void ClosePopup()
                        {
                            child.IsVisible = false;
                        }

                        child.Control.MouseUp += (s, e) =>
                        {
                            ClosePopup();
                        };

                        child.Control.MouseDown += (s, e) =>
                        {
                            ClosePopup();
                        };

                        child.Control.AfterHide += (s, e) =>
                        {
                            ClosePopup();
                        };

                        ContextMenu? GetAttachedContextMenu(AbstractControl popupControl)
                        {
                            if (popupControl is not Alternet.UI.InnerPopupToolBar toolBar)
                                return null;

                            var dataContext = toolBar.Content.DataContext;

                            return dataContext as ContextMenu;
                        }

                        int? GetLevel(AbstractControl popupControl)
                        {
                            var contextMenu = GetAttachedContextMenu(popupControl);

                            if (contextMenu is not null)
                            {
                                var menuSource = contextMenu.MenuSource;

                                if (menuSource is not null)
                                {
                                    var logicalLevel = menuSource.LogicalLevel;
                                    return logicalLevel;
                                }
                                else
                                {
                                }
                            }
                            else
                            {
                            }

                            return null;
                        }

                        child.Control.ChildVisibleChanged += (s, e) =>
                        {
                            var senderLevel = GetLevel(e.Value) ?? 0;

                            var childrenCopy = e.Value.Parent?.Children.ToArray() ?? [];

                            foreach (var control in childrenCopy)
                            {
                                if (control == e.Value)
                                    continue;

                                var level = GetLevel(control) ?? 0;

                                if (level >= senderLevel)
                                {
                                    if (control is Alternet.UI.InnerPopupToolBar toolBar)
                                    {
                                        toolBar.CloseWhenIdle(ModalResult.Canceled);
                                    }
                                }
                            }

                            var firstChild = child.Control?.FirstChild;
                            if (firstChild is not null && firstChild.IsVisible == false)
                                ClosePopup();
                        };
                    }
                    else
                    {
                        if (child.Control?.HasChildren == false)
                        {
                            try
                            {
                                absLayout.BatchBegin();

                                absLayout.Children.Remove(child);

                                child.BackgroundColor = cc.ToMaui();

                                if (child.Control is not null)
                                {
                                    child.Control.ParentBackColor = false;
                                    child.Control.BackColor = cc;
                                }

                                absLayout.Children.Add(child);
                            }
                            finally
                            {
                                absLayout.BatchCommit();
                            }
                        }
                    }

                    var hostControl = menu.EnsureHasInnerPopupToolBarHost();
                    hostControl.Title = menu.ItemsTitle;
                    hostControl.HideOnEscape = true;
                    hostControl.VisualStatesOverride = VisualControlStates.None;
                    hostControl.ParentBackColor = false;
                    hostControl.ParentForeColor = false;
                    hostControl.Content.AutoUpdateColors = true;
                    hostControl.Content.AssignDefaultColors();
                    hostControl.BackgroundColor = hostControl.Content.RealBackgroundColor;
                    hostControl.ForegroundColor = hostControl.Content.RealForegroundColor;

                    ShowMenu(controlView ?? child, child, align.Value);

                    child.IsVisible = true;

                    if (child.Control is not null)
                    {
                    }

                    return true;
                }

                if (controlView is not null)
                {
                    return ShowMenu(controlView, null, align.Value);
                }
                else
                {
                    return false;
                }

                bool ShowMenu(ControlView? controlView, ControlView? containerView, HVDropDownAlignment contextMenuPosition)
                {
                    if (controlView is null)
                        return false;

                    containerView ??= controlView;

                    var selfContained = controlView == containerView;

                    var c = controlView?.Control;

                    if (c is null)
                        return false;

                    menu ??= c.ContextMenuStrip;

                    if (menu is null)
                        return false;

                    var container = containerView?.Control ?? c;

                    if (contextMenuPosition.IsPositionUsed && !selfContained && absLayout is not null)
                    {
                        var pos = GetAbsolutePositionInParent(controlView!, absLayout);
                        contextMenuPosition = contextMenuPosition.Position.OffsetBy(pos);
                    }

                    menu.ShowInsideControlAligned(container: container, source: c, contextMenuPosition);
                    return true;
                }
            }
        }

        /// <summary>
        /// Gets the <see cref="ControlView"/> associated with the nearest parent <see cref="AbsoluteLayout"/>.
        /// </summary>
        /// <param name="view">The view to search for the associated <see cref="ControlView"/>.</param>
        /// <returns>The associated <see cref="ControlView"/> if found; otherwise, null.</returns>
        public static ControlView? GetControlViewViaAbsoluteLayout(View? view)
        {
            var layout = GetParentAbsoluteLayout(view);
            if (layout is null) return null;

            var controlView = GetChildViewOfType<ControlView>(layout);
            if (controlView is null)
                return null;
            return controlView;
        }

        /// <summary>
        /// Searches the visual tree of the specified parent view
        /// and returns the first child view of the specified type, if found.
        /// </summary>
        /// <remarks>The search is performed recursively through the visual tree, including nested layouts
        /// and content views. Only the first matching child view is returned. If no child of the specified type is
        /// found, the method returns null.</remarks>
        /// <typeparam name="T">The type of view to search for. Must be a subclass of View.</typeparam>
        /// <param name="parent">The root view whose visual tree will be searched for a child of type T.</param>
        /// <returns>An instance of type T if a matching child view is found; otherwise, null.</returns>
        public static T? GetChildViewOfType<T>(IView parent) where T : View
        {
            if (parent is T found)
                return found;

            if (parent is Layout layout)
            {
                foreach (var child in layout.Children)
                {
                    var result = GetChildViewOfType<T>(child);
                    if (result != null)
                        return result;
                }
            }
            else if (parent is ContentView contentView && contentView.Content != null)
            {
                var result = GetChildViewOfType<T>(contentView.Content);
                if (result != null)
                    return result;
            }
            // Optionally handle other controls with a single child here (e.g., ScrollView)
            else if (parent is ScrollView scrollView && scrollView.Content != null)
            {
                var result = GetChildViewOfType<T>(scrollView.Content);
                if (result != null)
                    return result;
            }

            return null;
        }

        /// <summary>
        /// Creates a grid layout with a toolbar at the top and content below it.
        /// </summary>
        /// <remarks>The toolbar is placed in a row with automatic height, while the content occupies the
        /// remaining available space. Both views are added as direct children of the returned grid.</remarks>
        /// <param name="toolBar">The view to display as the toolbar in the first row of the grid. Cannot be null.</param>
        /// <param name="content">The view to display as the main content
        /// in the second row of the grid. Cannot be null.</param>
        /// <returns>A Grid containing the specified toolbar in the first row and the content in the second row.</returns>
        public static Microsoft.Maui.Controls.Grid CreateGridWithToolBarAndContent(View toolBar, View content)
        {
            var mainGrid = new Microsoft.Maui.Controls.Grid
            {
                RowDefinitions =
                {
                    new Microsoft.Maui.Controls.RowDefinition
                    {
                        Height = Microsoft.Maui.GridLength.Auto,
                    },
                    new Microsoft.Maui.Controls.RowDefinition
                    {
                        Height = new Microsoft.Maui.GridLength(1, Microsoft.Maui.GridUnitType.Star),
                    },
                }
            };

            Microsoft.Maui.Controls.Grid.SetRow(toolBar, 0);
            Microsoft.Maui.Controls.Grid.SetRow(content, 1);

            mainGrid.Children.Add(toolBar);
            mainGrid.Children.Add(content);
            return mainGrid;
        }

        /// <summary>
        /// Sets the context menu for the specified view.
        /// If the view is a <see cref="ControlView"/>, its context menu is assigned directly.
        /// Otherwise, the <see cref="ContextMenuStrip"/> is converted to
        /// <see cref="MenuFlyout"/> and assigned to the view.
        /// </summary>
        /// <param name="view">The <see cref="View"/> to set the context menu for.</param>
        /// <param name="menu">The <see cref="ContextMenu"/> to set as the context menu.</param>
        /// <returns>A <see cref="MenuFlyout"/> representing the context menu.</returns>
        public static MenuFlyout? SetContextMenu(View? view, ContextMenuStrip menu)
        {
            view = GetControlView(view);

            if (view is Alternet.UI.ControlView controlView)
            {
                controlView.Control?.ContextMenuStrip = menu;
                return null;
            }

            var flyoutMenu = menu.ToMenuFlyout();
            FlyoutBase.SetContextFlyout(view, flyoutMenu);
            return flyoutMenu;
        }

        /// <summary>
        /// Attempts to set focus on the specified object within a predefined timeout period.
        /// </summary>
        /// <remarks>This method retrieves the associated view of the specified object
        /// and attempts to set focus on it. If the object does not have an associated
        /// view or the view is not of type <see cref="ControlView"/>, the method
        /// does nothing.</remarks>
        /// <param name="instance">The object to set focus on.
        /// Can be <see langword="null"/>. If <see langword="null"/>, no action is taken.</param>
        public static ControlView? TrySetFocusWithTimeout(object? instance)
        {
            var container = MauiUtils.GetObjectView(instance) as ControlView;
            container?.SetFocusIfPossible();
            container?.TrySetFocusWithTimeout();
            return container;
        }

        /// <summary>
        /// Retrieves the <see cref="View"/> associated with the specified object, if available.
        /// </summary>
        /// <remarks>If the <paramref name="instance"/> is a <see cref="View"/>,
        /// it is returned directly.
        /// If the <paramref name="instance"/> is a <see cref="UI.Control"/>,
        /// the method attempts to retrieve the container <see cref="View"/> using
        /// <see cref="ControlView.GetContainer(AbstractControl)"/>.</remarks>
        /// <param name="instance">The object to retrieve the associated
        /// <see cref="View"/> from.  This can be a <see cref="View"/> or
        /// a <see cref="UI.Control"/>.</param>
        /// <returns>The <see cref="View"/> associated with the specified object,
        /// or <see langword="null"/> if no association exists.</returns>
        public static View? GetObjectView(object? instance)
        {
            if (instance is View asView)
                return asView;

            if (instance is UI.Control asControl)
            {
                var container = ControlView.GetContainer(asControl);
                return container;
            }

            return null;
        }

        /// <summary>
        /// Finds a view of the specified type inside a container.
        /// </summary>
        /// <typeparam name="T">The type of view to find.</typeparam>
        /// <param name="element">The container to search in.</param>
        /// <returns>The first matching view if found, otherwise null.</returns>
        public static T? FindViewInContainer<T>(VisualElement element)
            where T : VisualElement
        {
            if (element is IVisualTreeElement visualTreeElement)
            {
                foreach (var child in visualTreeElement.GetVisualChildren())
                {
                    if (child is T foundView)
                        return foundView;
                }
            }

            return null;
        }

        /// <summary>
        /// Hides all child views of the specified type within the given container.
        /// </summary>
        /// <remarks>This method iterates through the visual children of the specified
        /// container and sets the <see cref="VisualElement.IsVisible"/> property
        /// to <see langword="false"/> for all child elements of the
        /// specified type <typeparamref name="T"/>.</remarks>
        /// <typeparam name="T">The type of child views to hide.
        /// Must derive from <see cref="VisualElement"/>.</typeparam>
        /// <param name="element">The container element whose child views
        /// will be evaluated. Must implement <see cref="IVisualTreeElement"/>.</param>
        /// <param name="noHide">The type of view which will not be hidden.</param>
        public static void HideViewsInContainer<T>(VisualElement? element, Type? noHide = null)
            where T : VisualElement
        {
            if (element is IVisualTreeElement visualTreeElement)
            {
                foreach (var child in visualTreeElement.GetVisualChildren())
                {
                    if (child is T foundView)
                    {
                        if (child.GetType() == noHide)
                            continue;
                        foundView.IsVisible = false;
                    }
                }
            }
        }

        /// <summary>
        /// Gets parent <see cref="Microsoft.Maui.Controls.Page"/> for the specified control.
        /// If control is not attached to the parent, this function returns main page.
        /// </summary>
        /// <param name="control">Control for which to get the parent page.</param>
        /// <returns>The parent page of the specified control, or the main page
        /// if the control is not attached to a parent.</returns>
        public static Microsoft.Maui.Controls.Page? GetParentPage(AbstractControl? control)
        {
            if (control is null)
                return GetMainPageFromApplication();
            else
            {
                var container = ControlView.GetContainer(control);
                var page = MauiUtils.GetPage(container);
                return page ?? GetMainPageFromApplication();
            }
        }

        /// <summary>
        /// Gets the page that contains the specified view.
        /// </summary>
        /// <param name="view">The view to find the containing page for.</param>
        /// <returns>The page that contains the specified view, or the first
        /// window's current page if no containing page is found.</returns>
        public static Page? GetPage(VisualElement? view)
        {
            var parent = view?.Parent;
            while (parent is not null && parent is not Page)
            {
                parent = parent.Parent;
            }

            var page = parent as Page;

            if (page is not null)
                return page;

            page = GetFirstWindowPage();
            return page;
        }

        /// <summary>
        /// Gets collection of the child elements in the specified container.
        /// </summary>
        /// <typeparam name="T">Type of the child element.</typeparam>
        /// <param name="container">Elements container.</param>
        /// <param name="recursive">Whether to get elements recursively.</param>
        /// <returns></returns>
        public static IEnumerable<T> GetChildren<T>(object? container, bool recursive)
        {
            if (container is IElementController controller)
            {
                foreach (var element in controller.LogicalChildren)
                {
                    if (element is T result)
                        yield return result;
                    if (recursive)
                    {
                        var elements = GetChildren<T>(element, true);

                        foreach (var item in elements)
                            yield return item;
                    }
                }
            }
        }

        /// <summary>
        /// Binds the specified panel to keyboard visibility changes.
        /// Height and visibility of the panel is adjusted based on keyboard state.
        /// When the keyboard is shown, the panel's height is set to the keyboard height and made visible.
        /// When the keyboard is hidden, the panel is made invisible.
        /// </summary>
        /// <param name="behindKeyboardPanel">The panel to adjust based on keyboard visibility.</param>
        public static IKeyboardVisibilityService? BindToKeyboardVisibility(View behindKeyboardPanel)
        {
            bool testKeyboard = Alternet.UI.DebugUtils.IsDebugDefinedAndAttached && false;

            if (!testKeyboard)
            {
                if (!Alternet.UI.App.IsTabletOrPhoneDevice)
                    return null;
            }

            var visibilityService = Alternet.UI.Keyboard.Handler.VisibilityService;
            if (visibilityService != null)
            {
                if (visibilityService.IsVisible)
                {
                    behindKeyboardPanel.MinimumHeightRequest = visibilityService.Height;
                    behindKeyboardPanel.IsVisible = true;
                }

                visibilityService.KeyboardVisibleChanged += (s, e) =>
                {
                    if (e.IsVisible)
                    {
                        Alternet.UI.App.LogIf($"Keyboard shown, height: {e.Height}", testKeyboard);
                    }
                    else
                    {
                        Alternet.UI.App.LogIf("Keyboard hidden", testKeyboard);
                    }

                    e.UpdateKeyboardPanel(behindKeyboardPanel);
                };
            }

            return visibilityService;
        }

        /// <summary>
        /// Binds the specified action to keyboard visibility changes.
        /// </summary>
        /// <param name="action">The action to invoke when keyboard visibility changes.</param>
        /// <returns></returns>
        public static IKeyboardVisibilityService? BindToKeyboardVisibility(Action<KeyboardVisibleChangedEventArgs> action)
        {
            bool testKeyboard = Alternet.UI.DebugUtils.IsDebugDefinedAndAttached
                && Alternet.UI.App.IsWindowsOS && true;
            bool logKeyboard = Alternet.UI.DebugUtils.IsDebugDefinedAndAttached && false;

            if (!testKeyboard)
            {
                if (!Alternet.UI.App.IsTabletOrPhoneDevice)
                    return null;
            }

            var visibilityService = Alternet.UI.Keyboard.Handler.VisibilityService;
            if (visibilityService != null)
            {
                if (visibilityService.IsVisible)
                {
                    action(new KeyboardVisibleChangedEventArgs(true, visibilityService.Height));
                }

                visibilityService.KeyboardVisibleChanged += (s, e) =>
                {
                    if (e.IsVisible)
                    {
                        Alternet.UI.App.LogIf($"Keyboard shown, height: {e.Height}", logKeyboard);
                    }
                    else
                    {
                        Alternet.UI.App.LogIf("Keyboard hidden", logKeyboard);
                    }

                    action(e);
                };
            }

            return visibilityService;
        }

        /// <summary>
        /// Checks whether the specified view is fully visible within its parent.
        /// </summary>
        /// <param name="view">The view to check for visibility.</param>
        /// <returns>True if the view is fully visible within its parent; otherwise, false.</returns>
        public static bool IsFullyVisibleInParent(IView view)
        {
            if (view == null || view.Parent is not IView parent)
                return false;

            // Get view bounds relative to its parent
            var viewBounds = view.Frame;
            var parentBounds = parent.Frame;

            // For immediate parent, view.Frame is relative to parent
            bool fullyInside =
                viewBounds.X >= 0 &&
                viewBounds.Y >= 0 &&
                (viewBounds.X + viewBounds.Width) <= parentBounds.Width &&
                (viewBounds.Y + viewBounds.Height) <= parentBounds.Height;

            return fullyInside;
        }

        /// <summary>
        /// Closes the application.
        /// </summary>
        public static bool CloseApplication()
        {
            /*  This did not work properly on all platforms:
                - Environment.Exit(0);
                - Microsoft.Maui.Controls.Application.Current?.Quit();
            */

            try
            {
                var windows = Application.Current?.Windows;

                if (windows is null || windows.Count == 0)
                    return false;

                var window = windows[0];
                Application.Current?.CloseWindow(window);
                return true;
            }
            catch
            {
                return false;
            }
#if ANDROID
#elif IOS || MACCATALYST
#elif WINDOWS
#endif
        }

        /// <summary>
        /// Provides additional options for displaying context menus.
        /// </summary>
        public struct ContextMenuDisplayOptions
        {
        }
    }
}