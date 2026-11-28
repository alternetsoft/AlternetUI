using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alternet.UI;

namespace ControlsSample
{
    public class TextMemoPage : Panel
    {
        private readonly PanelMultilineTextBox memoPanel = new();
        private readonly Timer timer = new(100);

        public TextMemoPage()
        {
            var textLabel = memoPanel.ToolBar.AddTextCore();
            textLabel.HorizontalAlignment = HorizontalAlignment.Right;

            memoPanel.TextBox.KeyDown += TextBox_KeyDown;
            memoPanel.TextBox.TextUrl += OnMultiLineTextBoxTextUrl;

            var multilineDemoText = DemoUtils.LoremIpsum;

            memoPanel.TextBox.CurrentPositionChanged += TextBox_CurrentPositionChanged;

            PerformLayout();

            timer.TickAction = () =>
            {
                if (Visible)
                {
                    Post(() =>
                    {
                        memoPanel.TextBox.IdleAction();
                        memoPanel.ButtonUndo.Enabled = memoPanel.TextBox.CanUndo;
                        memoPanel.ButtonRedo.Enabled = memoPanel.TextBox.CanRedo;

                        var currentPos = memoPanel.TextBox.CurrentPosition;
                        if (currentPos is not null)
                        {
                            textLabel.Text = $"Ln: {currentPos.Value.Y + 1}, Ch: {currentPos.Value.X + 1}";
                        }
                        else
                        {
                            textLabel.Text = string.Empty;
                        }
                    });
                }
            };

            memoPanel.Parent = this;
            memoPanel.TextBox.Text = multilineDemoText;
            memoPanel.TextBox.SetInsertionPoint(0);

            timer.StartRepeated();
        }

        protected override void DisposeManaged()
        {
            timer.Stop();
            base.DisposeManaged();
        }

        private void TextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            static void Test()
            {
            }

            if (KnownShortcuts.RunTest.Run(e, Test))
                return;
        }

        private void TextBox_CurrentPositionChanged(object? sender, EventArgs e)
        {
            if (!TextInputPage.LogPosition)
                return;

            var currentPos = memoPanel.TextBox.CurrentPosition;
            if (currentPos is null)
                return;
            var name = memoPanel.TextBox.Name ?? memoPanel.TextBox.GetType().Name;
            var prefix = $"{name}.CurrentPos:";
            App.LogReplace($"{prefix} {currentPos.Value + 1}", prefix);
        }

        public static void OnMultiLineTextBoxTextUrl(object? sender, UrlEventArgs e)
        {
            App.Log("TextBox: Url clicked =>" + e.Url);
            var modifiers = AllPlatformDefaults.PlatformCurrent.TextBoxUrlClickModifiers;
            if (e.Modifiers != modifiers)
            {
                var modifiersText = ModifierKeysConverter.ToString(modifiers, true);
                App.Log($"Use {modifiersText}+Click to open in the default browser: " + e.Url);
            }
        }

        internal class TextMemoPageProperties : BaseOwnedObject<TextMemoPage>
        {
            public TextMemoPageProperties(TextMemoPage owner) : base(owner)
            {
            }

            [Browsable(false)]
            public TextBox Control => Owner.memoPanel.TextBox;

            public TextBoxTextWrap WordWrap
            {
                get => Control.TextWrap;
                set => Control.TextWrap = value;
            }

            public bool ReadOnly
            {
                get => Control.ReadOnly;
                set => Control.ReadOnly = value;
            }
        }
    }
}