using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a card panel item. This is individual page of the <see cref="CardPanel"/>.
    /// </summary>
    public class CardPanelItem: CardPanelItem<AbstractControl>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CardPanelItem"/> class.
        /// </summary>
        /// <param name="title">The title of the card panel item.</param>
        /// <param name="control">The control of the card panel item.</param>
        public CardPanelItem(string? title, AbstractControl control)
            : base(title, control)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CardPanelItem"/> class.
        /// </summary>
        /// <param name="title">The title of the card panel item.</param>
        /// <param name="action">The function to create the control.</param>
        public CardPanelItem(string? title, Func<AbstractControl> action)
            : base(title, action)
        {
        }

        /// <inheritdoc/>
        public override AbstractControl CreateErrorCard(Exception e)
        {
            return CreateRichToolTipError(e);
        }
    }

    /// <summary>
    /// Represents a card panel item. This is individual page of the <see cref="CardPanel"/>.
    /// It contains a child control and a title.
    /// </summary>
    public abstract class CardPanelItem<TControl> : BaseControlItem
        where TControl : AbstractControl, new()
    {
        /// <summary>
        /// Gets or sets default value for the <see cref="SuppressException"/>. It is used
        /// if <see cref="SuppressException"/> is Null.
        /// </summary>
        public static bool DefaultSuppressException = true;

        private readonly Func<TControl>? action;
        private TControl? control;

        /// <summary>
        /// Initializes a new instance of the <see cref="CardPanelItem{TControl}"/> class.
        /// </summary>
        /// <param name="title">The title of the card panel item.</param>
        /// <param name="control">The control of the card panel item.</param>
        public CardPanelItem(string? title, TControl control)
        {
            Title = title;
            this.control = control;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CardPanelItem{TControl}"/> class.
        /// </summary>
        /// <param name="title">The title of the card panel item.</param>
        /// <param name="action">The function to create the control.</param>
        public CardPanelItem(string? title, Func<TControl> action)
        {
            Title = title;
            this.action = action;
        }

        /// <summary>
        /// Gets page title.
        /// </summary>
        public string? Title
        {
            get;
        }

        /// <summary>
        /// Gets whether child control was created.
        /// </summary>
        [Browsable(false)]
        public bool ControlCreated => control != null;

        /// <summary>
        /// Gets or sets whether to suppress exception when card is created.
        /// In case when exception is suppressed, a card with error is created and shown
        /// instead of the card. Default is Null and
        /// <see cref="DefaultSuppressException"/> is used.
        /// </summary>
        public bool? SuppressException { get; set; }

        /// <summary>
        /// Child control.
        /// </summary>
        [Browsable(false)]
        public TControl Control
        {
            get
            {
                var oldControl = control;

                try
                {
                    control ??= action?.Invoke() ?? new TControl();
                }
                catch (Exception e)
                {
                    if (SuppressException ?? DefaultSuppressException)
                    {
                        LogUtils.LogException(e);

                        control = CreateErrorCard(e);

                    }
                    else
                        throw;
                }

                if (oldControl != control)
                    RaisePropertyChanged(nameof(Control));

                return control;
            }
        }

        /// <summary>
        /// Creates card with the error to show instead of not loaded card.
        /// </summary>
        /// <param name="e">Exception.</param>
        /// <returns></returns>
        public abstract TControl CreateErrorCard(Exception e);

        /// <summary>
        /// Creates card with the error to show instead of not loaded card.
        /// </summary>
        /// <param name="e">Exception.</param>
        /// <returns></returns>
        public static RichToolTip CreateRichToolTipError(Exception e)
        {
            RichToolTip tooltip = new();
            tooltip.Visible = true;
            tooltip.ShowToolTipWithError(null, e, 0);
            return tooltip;
        }
    }
}
