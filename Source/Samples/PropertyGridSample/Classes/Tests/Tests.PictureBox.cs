using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alternet.UI;
using Alternet.Base.Collections;
using Alternet.Drawing;
using System.Diagnostics;
using System.ComponentModel;
using System.IO;
using SkiaSharp;

namespace PropertyGridSample
{
    public partial class ControlsPreviewPanel
    {
        public static TemplateControls.BoldText<Label> CreateTemplateWithBoldText()
        {
            var controlTemplate = TemplateUtils.CreateTemplateWithBoldText(
                "This text has ",
                "bold",
                " fragment",
                new FontAndColor(
                    new(Color.Red),
                    new(Color.LightGoldenrodYellow),
                    Control.DefaultFont.Scaled(1.5f)));

            return controlTemplate;
        }

        void InitTestsPictureBox()
        {
            AddControlAction<PictureBox>("Set Icon as Image", (c) =>
            {
                c.SetIconAsImage(KnownIcons.Default);
            });

            AddControlAction<PictureBox>(
                "Set MessageBoxIcon.Error",
                TestPictureBoxSetMessageBoxIconError);
            AddControlAction<PictureBox>("Set image from template", TestPictureBoxSetImageFromTemplate);

            AddControlAction<PictureBox>("Set image to bold text part", TestPictureBoxSetImageFromTemplateBoldText);

            AddControlAction<PictureBox>("Load ErrorPngICCP", TestPictureBoxErrorPngICCP);

            AddControlAction<PictureBox>("Set border and parent background", TestPictureBoxSetBorderAndParentBack);

            AddControlAction<PictureBox>("Set image from tooltip", TestPictureBoxSetImageFromToolTip);

            AddControlAction<PictureBox>("Set svg image", TestPictureBoxSetSvgImage);

            AddControlAction<PictureBox>("Set svg for normal and hovered states", (c) =>
            {
                c.SvgImage = KnownSvgImages.ImgDismiss;
                c.HoveredSvgImage = KnownSvgImages.ImgDismissCircleFilled;
                c.RefreshOnStateChanged = true;
            });
        }

        void TestPictureBoxSetSvgImage(PictureBox control)
        {
            control.SvgSize = 64;
            control.SvgImage = KnownColorSvgImages.ImgWarning;
        }

        void TestPictureBoxSetBorderAndParentBack(PictureBox control)
        {
            control.BorderWidth = 3;
            control.UniformBorderCornerRadius = 10;
            control.UniformBorderRadiusIsPercent = true;
            control.HasBorder = true;

            var parent = control.Parent;
            if (parent == null)
                return;
            parent.UserPaint = true;
            parent.Paint -= ParentPaint;
            parent.Paint += ParentPaint;
            parent.Refresh();

            void ParentPaint(object? sender, PaintEventArgs e)
            {
                e.Graphics.FillRectangle(Color.SandyBrown.AsBrush, e.ClipRectangle);
                FancyBackgroundDrawer.DrawFancyBackground(e.Graphics, e.ClipRectangle);
            }
        }

        void TestPictureBoxErrorPngICCP(PictureBox control)
        {
            var resFolder = "Resources.Tests.ErrorPngICCP.";
            var resPrefix = AssemblyUtils.GetImageUrlInAssembly(GetType().Assembly, resFolder);
            var url = $"{resPrefix}Pencil.png";

            using var stream = ResourceLoader.StreamFromUrl(url);
            var image = new ImageSet(stream);

            control.ImageSet = image;
        }

        void TestPictureBoxSetImageFromToolTip(PictureBox control)
        {
            RichToolTipParams prm = new();
            prm.Title = "Tooltip title";
            prm.Text = DemoUtils.LoremIpsumVerySmall;
            prm.Image = ObjectInit.DefaultImageSet;
            control.SetImageFrom(prm);
        }

        void TestPictureBoxSetImageFromTemplateBoldText(PictureBox control)
        {
            var template = CreateTemplateWithBoldText();
            control.SetImageFrom(template);
        }

        void TestPictureBoxSetImageFromTemplate(PictureBox control)
        {
            var template = new TemplateControls.RichToolTipTemplate();

            template.BackgroundColor = RichToolTip.DefaultToolTipBackgroundColor;
            template.ForegroundColor = RichToolTip.DefaultToolTipForegroundColor;

            template.TitleLabel.Text = "This is title";
            template.TitleLabel.ParentForeColor = false;
            template.TitleLabel.ParentFont = false;
            template.TitleLabel.Font = template.RealFont.Scaled(1.5f);
            template.TitleLabel.ForegroundColor = RichToolTip.DefaultToolTipTitleForegroundColor;

            template.MessageLabel.Text = "This is message text";

            var sizeInPixels
            = GraphicsFactory.PixelFromDip(RichToolTip.DefaultMinImageSize, control.ScaleFactor);

            template.PictureBox.SetIcon(MessageBoxIcon.Warning, sizeInPixels);

            control.SetImageFrom(template);
        }

        void TestPictureBoxSetMessageBoxIconError(PictureBox control)
        {
            control.SetIcon(MessageBoxIcon.Error, 64);
        }
    }
}