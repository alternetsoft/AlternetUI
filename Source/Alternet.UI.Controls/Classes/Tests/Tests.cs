using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;

using Alternet.UI;
using Alternet.Drawing;

using SkiaSharp;

namespace Alternet.UI.Tests
{
    /// <summary>
    /// Contains different test methods. This is for internal use only.
    /// </summary>
    internal static class Tests
    {
        internal static string LoremIpsumVerySmall = "I see a sky with clouds.";

        internal static string LoremIpsum = LoremIpsumSmall +
StringUtils.DoubleNewLine +
"The map she carried was drawn entirely in nonsense, but somehow it felt correct. " +
"It pulsed faintly in her hands, humming with ink made from stolen dreams and marmalade." +
StringUtils.DoubleNewLine +
"“Left is usually right,” said the rabbit-shaped shadow, bowing courteously. " +
"“Unless, of course, you're upside-down.”" +
StringUtils.DoubleNewLine +
"And so, with a smile too wide for logic, she stepped forward—into a world where clocks " +
"melted politely and hats outgrew heads.";

        /// <summary>
        /// A sample text used for testing purposes.
        /// It is a whimsical and imaginative passage that describes a girl tiptoeing across checkerboard
        /// moss beneath a sky stitched with teacup clouds. The text is intended to be used in various
        /// test scenarios, such as displaying messages, tooltips,
        /// or other UI elements that require sample content.
        /// </summary>
        internal static string LoremIpsumSmall =
            "Beneath a sky stitched with teacup clouds, the girl tiptoed across checkerboard moss. " +
            "Each step made a peculiar sound—like libraries whispering to mushrooms. " +
            "Trees bent inward to eavesdrop, their leaves rustling riddles only crickets could decipher.";

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestWindowWithMessageAndButton()
        {
            WindowWithMessageAndButton.ShowDialog("This is title", LoremIpsum,
                (d) =>
                {
                }, WindowWithMessageAndButton.DialogFlags.None);
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestInvalidControlParent()
        {
            GenericControl genericControl = new();
            Control control = new();
            control.Parent = genericControl;
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestCursors()
        {
            App.LogNameValue("GetCursorBaseSize", MswUtils.GetCursorBaseSize());
            App.LogNameValue("Path to arrow cursor", MswUtils.GetCursorPath(CursorType.Arrow));
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestDpiAwareness()
        {
            MswUtils.LogCurrentAwareness();
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestWindowFrameMetrics()
        {
            Window.FrameMetrics.Log();
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestIcon()
        {
            var icon = KnownIcons.Default;

            if (icon is null)
                return;

            foreach (var image in icon.Images)
            {
                App.Log($"Default icon image: {image.Size}");
            }

            App.LogNameValue("EffectiveSystemIconSize", IconSet.EffectiveSystemIconSize);
            App.LogNameValue("EffectiveSystemSmallIconSize", IconSet.EffectiveSmallSystemIconSize);

            var descending = icon.GetImageSizes(sortDescending: true);
            var ascending = icon.GetImageSizes(sortDescending: false);

            LogUtils.LogAsSection("Descending sizes", descending);
            LogUtils.LogAsSection("Ascending sizes", ascending);
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestSvgImageSet()
        {
            var svgImage = KnownColorSvgImages.ImgError;
            var imageSet1 = svgImage.ToSvgImageSet(16);
            var image32 = imageSet1.GetExactImage(32);

            var imageSet2 = svgImage.ToSvgImageSet(16);
            var image64 = imageSet2.GetExactImage(64);

            LogUtilsActions.LogImage(image32);
            LogUtilsActions.LogImage(image64);
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestDataUrl()
        {
            var dataUrl = ResourceLoader.DataUrlFromResource(KnownIcons.UrlDefault);
            var stream = ResourceLoader.StreamFromUrlOrDefault(dataUrl);

            if (stream != null)
            {
                using var iconStream = new IconStream(stream, disposeImages: true);
                var combinedBitmap = SkiaUtils.CombineIconsVertically(iconStream.Bitmaps, null);
                LogUtilsActions.LogImage((Image)combinedBitmap);
            }
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestIconLoading()
        {
            using var stream = KnownIcons.GetDefaultIconStream();
            if (stream == null)
            {
                App.Log("Failed to load default icon stream.");
                return;
            }
            try
            {
                using var iconStream = new IconStream(stream, disposeImages: true);

                foreach (var entry in iconStream.Entries)
                {
                    entry.Log();
                    if (entry.Image == null)
                    {
                        App.Log("Failed to load image for entry.");
                    }
                    else
                    {
                        LogUtilsActions.LogImage((Image)entry.Image);
                    }
                }

                var combinedBitmap = SkiaUtils.CombineIconsVertically(iconStream.Bitmaps, null);
                LogUtilsActions.LogImage((Image)combinedBitmap);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred while loading default icon: {ex.Message}");
            }
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestRichToolTipImage()
        {
            TemplateControls.RichToolTipTemplate template = new();
            RichToolTipParams data = new();
            data.Icon = MessageBoxIcon.Information;
            data.Text = "This is tooltip text";
            data.Title = "This is title";
            var image = RichToolTip.CreateToolTipImage(template, data, SystemSettings.AppearanceIsDark);
            LogUtilsActions.LogImage(image);
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestLogHoveredControl()
        {
            StaticControlEvents.HoveredChanged -= LogHoveredControl;
            StaticControlEvents.HoveredChanged += LogHoveredControl;

            void LogHoveredControl(object? sender, EventArgs e)
            {
                var prefix = "Hovered control: ";
                App.DebugLogReplace(
                    $"{prefix}{AbstractControl.HoveredControl?.GetType().Name ?? "null"}", prefix);
            }
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestTransformPoint()
        {
            TransformMatrix matrix = TransformMatrix.CreateTranslation(-50, 0);
            PointD point = new(50, 25);
            var transformedPoint = matrix.TransformPoint(point);
            App.Log($"Point transformed: {point} -> {transformedPoint}");
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        [Browsable(false)]
        internal static void DoTestVariant2()
        {
            Random rnd = new();
            bool useRandom = false;

            int fn()
            {
                if(useRandom)
                    return rnd.Next();
                return 5;
            }

            int rowCount = 50000;
            int colCount = 1000;

            App.Log($"=== Test arrays [{rowCount}, {colCount}]");

            int[,] intArray = new int[rowCount, colCount];
            object[,] objArray = new object[rowCount, colCount];
            PlessVariant[,] variantArray = new PlessVariant[rowCount, colCount];

            var watch = new System.Diagnostics.Stopwatch();

            App.Log("=== Beg SetAsInt");
            watch.Start();
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < colCount; j++)
                {
                    int num = fn();
                    intArray[i, j] = num;
                }
            }

            watch.Stop();
            App.Log($"Execution Time: {watch.ElapsedMilliseconds} ms");
            App.Log("=== End");

            App.Log("=== Beg PlessVariant");
            watch.Reset();
            watch.Start();
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < colCount; j++)
                {
                    int num = fn();
                    variantArray[i, j] = num;
                }
            }

            watch.Stop();
            App.Log($"Execution Time: {watch.ElapsedMilliseconds} ms");
            App.Log("=== End");

            App.Log("=== Beg SetAsObject Std");
            watch.Reset();
            watch.Start();
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < colCount; j++)
                {
                    int num = fn();
                    objArray[i, j] = num;
                }
            }

            watch.Stop();
            App.Log($"Execution Time: {watch.ElapsedMilliseconds} ms");
            App.Log("=== End");
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        [Browsable(false)]
        internal static void DoTestVariant1()
        {
            byte a1 = 15;
            bool a2 = true;
            char a3 = 'a';
            sbyte a4 = 5;
            short a5 = -15;
            ushort a6 = 25;
            int a7 = -30;
            uint a8 = 868;
            long a9 = -3000;
            ulong a10 = 55552;
            float a11 = 5.2f;
            double a12 = 5555.15d;
            decimal a13 = decimal.MaxValue;
            DateTime a14 = DateTime.Now;
            string a15 = "BassBassBass";

            PlessVariant v1 = a1;
            PlessVariant v2 = a2;
            PlessVariant v3 = a3;
            PlessVariant v4 = a4;
            PlessVariant v5 = a5;
            PlessVariant v6 = a6;
            PlessVariant v7 = a7;
            PlessVariant v8 = a8;
            PlessVariant v9 = a9;
            PlessVariant v10 = a10;
            PlessVariant v11 = a11;
            PlessVariant v12 = a12;
            PlessVariant v13 = a13;
            PlessVariant v14 = a14;
            PlessVariant v15 = a15;

            void test(object o, PlessVariant v)
            {
                App.Log(o.GetType().ToString() + " " + o.ToString() + " " + v.ToString());
            }

            test(a1, v1);
            test(a2, v2);
            test(a3, v3);
            test(a4, v4);
            test(a5, v5);
            test(a6, v6);
            test(a7, v7);
            test(a8, v8);
            test(a9, v9);
            test(a10, v10);
            test(a11, v11);
            test(a12, v12);
            test(a13, v13);
            test(a14, v14);
            test(a15, v15);
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        [Browsable(false)]
        internal static void DoTestParseTextWithIndexAccel()
        {
            var s1 = "Text1 with underline [2]";
            var s2 = "Text2 with underline [-5]";

            var split1 = StringUtils.ParseTextWithIndexAccel(s1, 2, FontStyle.Bold);
            var split2 = StringUtils.ParseTextWithIndexAccel(s2, -5, FontStyle.Bold);

            LogUtilsActions.LogTextAndFontStyle(split1);
            LogUtilsActions.LogTextAndFontStyle(split2);
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        [Browsable(false)]
        internal static void DoTestEnumArray()
        {
            EnumArray<VisualControlState, int> data = new();

            data[VisualControlState.Disabled] = 5;

            var result = data[VisualControlState.Disabled];

            App.Log($"EnumArray: 5 => {result}");
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestExceptionInBackgroundTask()
        {
            App.AddBackgroundAction(() =>
            {
                throw new Exception("This is test exception in background task");
            });
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestException()
        {
            BaseObject.Post(() =>
            {
                throw new Exception("This is test exception");
            });
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        internal static void DoTestMultipleExceptions()
        {
            for (int i = 0; i < 5; i++)
            {
                int index = i;
                BaseObject.Post(() =>
                {
                    throw new Exception($"This is test exception: {index}");
                });
            }
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        [Browsable(false)]
        internal static void DoTestBitArray64()
        {
            BitArray64 value = new();
            value[1] = true;
            value[3] = true;
            value[63] = true;

            App.Log(value);
        }

        /// <summary>
        /// Test method for the internal purposes.
        /// </summary>
        [Conditional("DEBUG")]
        [Browsable(true)]
        internal static void DoTestLogListBoxItemWithChilds()
        {
            TreeViewItem item = new("This is log item with children");
            item.Add(new("Child 1"));
            item.Add(new("Child 2"));
            item.Add(new("Child 3"));

            App.AddLogItem(item);
        }
    }
}
