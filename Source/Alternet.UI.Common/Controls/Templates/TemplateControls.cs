using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Contains useful template controls declarations.
    /// </summary>
    public static class TemplateControls
    {
        /// <summary>
        /// Sample template control with text which has a middle part with bold font.
        /// </summary>
        public class RichToolTipTemplate : TemplateControl, IRichToolTipTemplate
        {
            private readonly HiddenGenericBorder labels = new();

            private readonly Label titleLabel = new();
            private readonly Label messageLabel = new();
            private readonly PictureBox pictureBox = new();

            /// <summary>
            /// Initializes a new instance of the <see cref="RichToolTipTemplate"/> class.
            /// </summary>
            public RichToolTipTemplate()
            {
                DoInsideLayout(() =>
                {
                    Layout = LayoutStyle.Horizontal;

                    VerticalAlignment = VerticalAlignment.Top;
                    HorizontalAlignment = HorizontalAlignment.Left;

                    pictureBox.VerticalAlignment = VerticalAlignment.Top;
                    pictureBox.Margin = RichToolTip.DefaultImageMargin;
                    pictureBox.Parent = this;
                    pictureBox.CenterVert = true;
                    pictureBox.CenterHorz = true;

                    labels.Layout = LayoutStyle.Vertical;
                    labels.HorizontalAlignment = HorizontalAlignment.Fill;
                    labels.VerticalAlignment = VerticalAlignment.Fill;
                    labels.Parent = this;

                    titleLabel.WordWrap = true;
                    titleLabel.Margin = RichToolTip.DefaultTitleMargin;
                    titleLabel.Parent = labels;
                    titleLabel.MaxTextWidth = 500;

                    titleLabel.VisibleChanged += (s, e) =>
                    {
                        UpdateImageSize();
                    };

                    titleLabel.SizeChanged += (s, e) =>
                    {
                        UpdateImageSize();
                    };

                    messageLabel.Margin = RichToolTip.DefaultMessageMargin;
                    messageLabel.WordWrap = true;
                    messageLabel.Parent = labels;
                    messageLabel.MaxTextWidth = 500;

                    SetChildrenUseParentBackColor(true, true);
                    SetChildrenUseParentForeColor(true, true);
                    SetChildrenUseParentFont(true, true);
                });
            }

            /// <summary>
            /// Gets control which contains title.
            /// </summary>
            public Label TitleLabel => titleLabel;

            /// <summary>
            /// Gets control which contains message.
            /// </summary>
            public Label MessageLabel => messageLabel;

            /// <summary>
            /// Gets control which contains image.
            /// </summary>
            public PictureBox PictureBox => pictureBox;

            TemplateControl IRichToolTipTemplate.RootControl => this;

            /// <summary>
            /// Updates the image size based on the title label height.
            /// </summary>
            protected virtual void UpdateImageSize()
            {
                if (titleLabel.Visible)
                    pictureBox.MinHeight = titleLabel.Height;
                else
                    pictureBox.MinHeight = null;
            }
        }

        /// <summary>
        /// Represents a text element that displays a bolded middle section with optional prefix and suffix, and can
        /// include a border.
        /// </summary>
        public class BoldText : BoldText<Label>
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="BoldText"/> class.
            /// </summary>
            /// <param name="prefix">First part of the text.</param>
            /// <param name="boldText">Middle part of the text with bold attribute.</param>
            /// <param name="suffix">Last part of the text.</param>
            /// <param name="hasBorder">Whether to draw default border around the text.</param>
            public BoldText(string prefix, string boldText, string suffix, bool hasBorder)
                : base(prefix, boldText, suffix, hasBorder)
            {
            }
        }

        /// <summary>
        /// Sample template control with text which has a middle part with bold font.
        /// </summary>
        public class BoldText<TLabel> : TemplateControl
            where TLabel : AbstractControl, new()
        {
            private readonly TLabel prefixLabel = new()
            {
                VerticalAlignment = VerticalAlignment.Center,
            };

            private readonly TLabel suffixLabel = new()
            {
                VerticalAlignment = VerticalAlignment.Center,
            };

            private readonly TLabel boldLabel = new()
            {
                VerticalAlignment = VerticalAlignment.Center,
                IsBold = true,
            };

            /// <summary>
            /// Initializes a new instance of the <see cref="BoldText{T}"/> class.
            /// </summary>
            /// <param name="prefix">First part of the text.</param>
            /// <param name="boldText">Middle part of the text with bold attribute.</param>
            /// <param name="suffix">Last part of the text.</param>
            /// <param name="hasBorder">Whether to draw default border around the text.</param>
            public BoldText(string prefix, string boldText, string suffix, bool hasBorder)
            {
                Layout = LayoutStyle.Horizontal;
                HasBorder = hasBorder;

                prefixLabel.Text = prefix;
                boldLabel.Text = boldText;
                suffixLabel.Text = suffix;

                DoInsideLayout(() =>
                {
                    prefixLabel.Parent = this;
                    boldLabel.Parent = this;
                    suffixLabel.Parent = this;

                    SetChildrenUseParentBackColor(true, true);
                    SetChildrenUseParentForeColor(true, true);
                    SetChildrenUseParentFont(true, true);
                });
            }

            /// <summary>
            /// Gets control which contains first part of the text.
            /// </summary>
            public AbstractControl PrefixLabel => prefixLabel;

            /// <summary>
            /// Gets control which contains last part of the text.
            /// </summary>
            public AbstractControl SuffixLabel => suffixLabel;

            /// <summary>
            /// Gets control which contains middle part of the text.
            /// </summary>
            public AbstractControl BoldLabel => boldLabel;
        }
    }
}
