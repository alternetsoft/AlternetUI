using Alternet.UI;

namespace Alternet.Drawing
{
    /// <summary>
    /// Encapsulates text layout information (such as alignment and orientation),
    /// display manipulations (such as ellipsis insertion) and other formatting options.
    /// </summary>
    public partial class TextFormat : ImmutableWithRecord<TextFormat.Record>
    {
        /// <summary>
        /// Gets default horizontal alignment of the text;
        /// </summary>
        public const TextHorizontalAlignment DefaultHorizontalAlignment = TextHorizontalAlignment.Left;

        /// <summary>
        /// Gets default vertical alignment of the text;
        /// </summary>
        public const TextVerticalAlignment DefaultVerticalAlignment = TextVerticalAlignment.Top;

        /// <summary>
        /// Gets default trimming style of the text;
        /// </summary>
        public const TextTrimming DefaultTrimming = TextTrimming.Pixel;

        /// <summary>
        /// Gets default wrapping style of the text;
        /// </summary>
        public const TextWrapping DefaultWrapping = TextWrapping.Character;

        private static readonly TextFormat.Record defaultRecord = new();

        /// <summary>
        /// Gets default text format.
        /// </summary>
        public static TextFormat.Record DefaultRecord => defaultRecord;

        /// <summary>
        /// Gets or sets horizontal alignment of the text.
        /// Default is <see cref="TextHorizontalAlignment.Left"/>.
        /// </summary>
        /// <value>
        /// A <see cref="TextHorizontalAlignment"/> enumeration that specifies the
        /// horizontal alignment of the string.
        /// </value>
        public virtual TextHorizontalAlignment HorizontalAlignment
        {
            get
            {
                return record.HorizontalAlignment;
            }

            set
            {
                SetProperty(ref record.HorizontalAlignment, value, nameof(HorizontalAlignment));
            }
        }

        /// <summary>
        /// Gets or sets the vertical alignment of the text.
        /// </summary>
        /// <value>
        /// A <see cref="TextVerticalAlignment"/> enumeration that represents the vertical alignment.
        /// Default is <see cref="TextVerticalAlignment.Top"/>.
        /// </value>
        public virtual TextVerticalAlignment VerticalAlignment
        {
            get
            {
                return record.VerticalAlignment;
            }

            set
            {
                SetProperty(ref record.VerticalAlignment, value, nameof(VerticalAlignment));
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="TextTrimming"/> enumeration value for this object.
        /// Default is <see cref="TextTrimming.None"/>.
        /// </summary>
        /// <value>
        /// A <see cref="TextTrimming"/> enumeration that indicates how text
        /// is trimmed when it exceeds the edges of the layout rectangle.
        /// </value>
        public virtual TextTrimming Trimming
        {
            get
            {
                return record.Trimming;
            }

            set
            {
                SetProperty(ref record.Trimming, value, nameof(Trimming));
            }
        }

        /// <summary>
        /// Gets or sets distance between lines of the text. Default is 0.
        /// </summary>
        public virtual Coord Distance
        {
            get
            {
                return record.Distance;
            }

            set
            {
                SetProperty(ref record.Distance, value, nameof(Distance));
            }
        }

        /// <summary>
        /// Gets or sets the top padding of the text.
        /// </summary>
        public Coord PaddingTop
        {
            get => Padding.Top;
            set => Padding = Padding.WithTop(value);
        }

        /// <summary>
        /// Gets or sets the bottom padding of the text.
        /// </summary>
        public Coord PaddingBottom
        {
            get => Padding.Bottom;
            set => Padding = Padding.WithBottom(value);
        }

        /// <summary>
        /// Gets or sets the right padding of the text.
        /// </summary>
        public Coord PaddingRight
        {
            get => Padding.Right;
            set => Padding = Padding.WithRight(value);
        }

        /// <summary>
        /// Gets or sets the left padding of the text.
        /// </summary>
        public Coord PaddingLeft
        {
            get => Padding.Left;
            set => Padding = Padding.WithLeft(value);
        }

        /// <summary>
        /// Gets or sets the background color of the text.
        /// Default is <see langword="null"/> and background is not painted.
        /// This property is used only for text rendering and does not affect background color of the block if 
        /// drawing rectangle is specified.
        /// </summary>
        public virtual ThemedColor? TextBackColor
        {
            get => record.TextBackColor;
            set => SetProperty(ref record.TextBackColor, value, nameof(TextBackColor));
        }

        /// <summary>
        /// Gets or sets whether to replace whitespaces in the text with a single space character.
        /// This property is used only for text rendering and does not affect text value.
        /// When multiline text is drawn, this property is ignored and whitespaces are not replaced.
        /// </summary>
        public virtual bool ReplaceWhitespaces
        {
            get => record.ReplaceWhitespaces;
            set => SetProperty(ref record.ReplaceWhitespaces, value, nameof(ReplaceWhitespaces));
        }

        /// <summary>
        /// Gets or sets whether to replace control characters in the text with a single space character.
        /// This property is used only for text rendering and does not affect text value.
        /// </summary>
        public virtual bool ReplaceControlChars
        {
            get => record.ReplaceControlChars;
            set => SetProperty(ref record.ReplaceControlChars, value, nameof(ReplaceControlChars));
        }

        /// <summary>
        /// Gets or sets padding of the text.
        /// </summary>
        public virtual Thickness Padding
        {
            get
            {
                return record.Padding;
            }

            set
            {
                SetProperty(ref record.Padding, value, nameof(Padding));
            }
        }

        /// <summary>
        /// Gets or sets suggested height of the text.
        /// </summary>
        public Coord? SuggestedWidth
        {
            get
            {
                return record.SuggestedWidth;
            }

            set
            {
                SetProperty(ref record.SuggestedWidth, value, nameof(SuggestedWidth));
            }
        }

        /// <summary>
        /// Gets or sets suggested width of the text.
        /// </summary>
        public Coord? SuggestedHeight
        {
            get
            {
                return record.SuggestedHeight;
            }

            set
            {
                SetProperty(ref record.SuggestedHeight, value, nameof(SuggestedHeight));
            }
        }

        /// <summary>
        /// Gets or sets maximal height of the text.
        /// </summary>
        public Coord? MaxWidth
        {
            get
            {
                return record.MaxWidth;
            }

            set
            {
                SetProperty(ref record.MaxWidth, value, nameof(MaxWidth));
            }
        }

        /// <summary>
        /// Gets or sets maximal width of the text.
        /// </summary>
        public Coord? MaxHeight
        {
            get
            {
                return record.MaxHeight;
            }

            set
            {
                SetProperty(ref record.MaxHeight, value, nameof(MaxHeight));
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="TextWrapping"/> enumeration value for this object.
        /// Default is <see cref="TextWrapping.Character"/>.
        /// </summary>
        /// <value>
        /// A <see cref="TextWrapping"/> enumeration that indicates how text is
        /// wrapped when it exceeds the edges
        /// of the layout rectangle.
        /// </value>
        public virtual TextWrapping Wrapping
        {
            get
            {
                return record.Wrapping;
            }

            set
            {
                SetProperty(ref record.Wrapping, value, nameof(Wrapping));
            }
        }

        /// <summary>
        /// Creates a copy of default object.
        /// </summary>
        /// <returns></returns>
        public static TextFormat Default() => new();

        /// <summary>
        /// Sets horizontal alignment specified in the
        /// <paramref name="horizontalAlignment"/> parameter.
        /// </summary>
        /// <param name="horizontalAlignment">New horizontal text alignment.</param>
        /// <returns></returns>
        public TextFormat Alignment(TextHorizontalAlignment horizontalAlignment)
        {
            HorizontalAlignment = horizontalAlignment;
            return this;
        }

        /// <summary>
        /// Sets vertical alignment specified in the <paramref name="verticalAlignment"/> parameter.
        /// </summary>
        /// <param name="verticalAlignment">New vertical text alignment.</param>
        /// <returns></returns>
        public TextFormat Alignment(TextVerticalAlignment verticalAlignment)
        {
            VerticalAlignment = verticalAlignment;
            return this;
        }

        /// <summary>
        /// Creates new text format which is a clone of this object but with new horizontal
        /// alignment specified in the <paramref name="horizontalAlignment"/>.
        /// </summary>
        /// <param name="horizontalAlignment">Horizontal text alignment property
        /// of the created text format.</param>
        /// <returns></returns>
        public virtual TextFormat WithAlignment(TextHorizontalAlignment horizontalAlignment)
        {
            var result = Clone();
            result.HorizontalAlignment = horizontalAlignment;
            return result;
        }

        /// <summary>
        /// Creates new text format which is a clone of this object but with new suggested width
        /// specified in the <paramref name="suggestedWidth"/>.
        /// </summary>
        /// <param name="suggestedWidth">Suggested text width property
        /// of the created text format.</param>
        /// <returns></returns>
        public virtual TextFormat WithSuggestedWidth(Coord suggestedWidth)
        {
            var result = Clone();
            result.SuggestedWidth = suggestedWidth;
            return result;
        }

        /// <summary>
        /// Sets suggested width.
        /// </summary>
        /// <param name="suggestedWidth">New suggested text width.</param>
        /// <returns></returns>
        public virtual TextFormat SuggestWidth(Coord suggestedWidth)
        {
            SuggestedWidth = suggestedWidth;
            return this;
        }

        /// <summary>
        /// Sets maximal width.
        /// </summary>
        /// <param name="maxWidth">New maximal text width.</param>
        /// <returns></returns>
        public virtual TextFormat MaximalWidth(Coord maxWidth)
        {
            MaxWidth = maxWidth;
            return this;
        }

        /// <summary>
        /// Creates new text format which is a clone of this object but with new maximal width
        /// specified in the <paramref name="maxWidth"/>.
        /// </summary>
        /// <param name="maxWidth">Maximal text width property of the created text format.</param>
        /// <returns></returns>
        public virtual TextFormat WithMaxWidth(Coord maxWidth)
        {
            var result = Clone();
            result.MaxWidth = maxWidth;
            return result;
        }

        /// <summary>
        /// Creates clone of this object.
        /// </summary>
        /// <returns></returns>
        public virtual TextFormat Clone()
        {
            TextFormat result = new();
            result.Assign(this);
            return result;
        }

        private static TextFormat CreateImmutable()
        {
            TextFormat result = new();
            result.SetImmutable();
            return result;
        }

        /// <summary>
        /// Defines a record that contains text format properties.
        /// It is used internally in the <see cref="TextFormat"/> class to store its properties.
        /// </summary>
        public struct Record
        {
            /// <inheritdoc cref="TextFormat.SuggestedWidth"/>
            public Coord? SuggestedWidth;

            /// <inheritdoc cref="TextFormat.SuggestedHeight"/>
            public Coord? SuggestedHeight;

            /// <inheritdoc cref="TextFormat.MaxWidth"/>
            public Coord? MaxWidth;

            /// <inheritdoc cref="TextFormat.MaxHeight"/>
            public Coord? MaxHeight;

            /// <inheritdoc cref="TextFormat.HorizontalAlignment"/>
            public TextHorizontalAlignment HorizontalAlignment = DefaultHorizontalAlignment;

            /// <inheritdoc cref="TextFormat.VerticalAlignment"/>
            public TextVerticalAlignment VerticalAlignment = DefaultVerticalAlignment;

            /// <inheritdoc cref="TextFormat.Trimming"/>
            public TextTrimming Trimming = DefaultTrimming;

            /// <inheritdoc cref="TextFormat.Wrapping"/>
            public TextWrapping Wrapping = DefaultWrapping;

            /// <inheritdoc cref="TextFormat.Distance"/>
            public Coord Distance;

            /// <inheritdoc cref="TextFormat.Padding"/>
            public Thickness Padding;

            /// <inheritdoc cref="TextFormat.TextBackColor"/>
            public ThemedColor? TextBackColor;

            /// <inheritdoc cref="TextFormat.ReplaceWhitespaces"/>
            public bool ReplaceWhitespaces;

            /// <inheritdoc cref="TextFormat.ReplaceControlChars"/>
            public bool ReplaceControlChars;

            /// <summary>
            /// Initializes a new instance of the <see cref="Record"/> struct.
            /// </summary>
            public Record()
            {
            }
        }
    }
}