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

namespace PropertyGridSample
{
    public partial class Tests
    {
        void InitTestsToolBar()
        {
            AddControlAction<ToolBar>("Init with LinkLabel controls", (c) =>
            {
                c.RemoveAndDisposeChildren();
                c.AddLinkLabel("Open", () => { App.Log("Open clicked"); });
                c.AddLinkLabel("Dismiss All", () => { App.Log("Dismiss All clicked"); }, false);
                c.AddLinkLabel("Save", () => { App.Log("Save clicked"); });
            });

            AddControlAction<ToolBar>("Add Icon item", (c) =>
            {
                c.AddIcon(KnownIcons.Default);
            });

            AddControlAction<ToolBar>("Add Snooze button", (c) =>
            {
                c.AddTextBtn<SnoozeSpeedButton>();
            });

            PropertyGridUtils.AddSimpleAction<ToolBar>(
                "Configure as ContextMenu",
                () => {
                    var control = Owner.GetSelectedControl<ToolBar>();
                    if (control is null)
                        return;
                    control.ConfigureAsContextMenu();
                    (control.Children[0] as SpeedButton)?.SetLabelImageAsMenuArrow();
                });

            PropertyGridUtils.AddSimpleAction<ToolBarSet>(
                "Add Sticky Grouped Buttons",
                TestStickyGroupedButtons);

            PropertyGridUtils.AddSimpleAction<ToolBar>("Test Visible", TestGenericToolBarVisible);
            PropertyGridUtils.AddSimpleAction<ToolBar>("Test Enabled", TestGenericToolBarEnabled);

            PropertyGridUtils.AddSimpleAction<ToolBar>(
                "Test Delete (Without Dispose)",
                ()=> { TestGenericToolBarDelete(); });

            PropertyGridUtils.AddSimpleAction<ToolBar>(
                "Test Delete (With Dispose)",
                () => { TestGenericToolBarDelete(true); });

            AddControlAction<ToolBar>("Test Dispose 1st item", (c) =>
            {
                var child = c.GetToolControlAt(0);

                if (child is not null)
                {
                    child.Disposed += (s, e) =>
                    {
                        App.Log($"ToolBar item '{c.GetType()}' disposed");
                    };

                    child.Dispose();
                }
            });


            PropertyGridUtils.AddSimpleAction<ToolBar>("Test Sticky", TestGenericToolBarSticky);
            PropertyGridUtils.AddSimpleAction<ToolBar>(
                "Test Foreground Color",
                TestGenericToolBarForegroundColor);
            PropertyGridUtils.AddSimpleAction<ToolBar>(
                "Test Background Color",
                TestGenericToolBarBackgroundColor);
            PropertyGridUtils.AddSimpleAction<ToolBar>("Test Font", TestGenericToolBarFont);
            PropertyGridUtils.AddSimpleAction<ToolBar>("Test Background", TestGenericToolBarBackground);
            PropertyGridUtils.AddSimpleAction<ToolBar>(
                "Reset Background",
                TestGenericToolBarResetBackground);
            PropertyGridUtils.AddSimpleAction<ToolBar>("Clear", TestGenericToolBarClear);
            PropertyGridUtils.AddSimpleAction<ToolBar>("Add OK button", TestGenericToolBarAddOk);
            PropertyGridUtils.AddSimpleAction<ToolBar>("Add Cancel button", TestGenericToolBarAddCancel);
            PropertyGridUtils.AddSimpleAction<ToolBar>("ReInit", TestGenericToolBarReInit);
        }

        void TestGenericToolBarFont()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            control.Font = AbstractControl.DefaultFont.Scaled(2);
        }

        void TestGenericToolBarForegroundColor()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            control.ForegroundColor = ThemedColors.Red;
        }

        void TestGenericToolBarBackgroundColor()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            control.Background = null;
            control.BackgroundColor = ThemedColors.Green;
        }

        void TestGenericToolBarBackground()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            control.Background = Color.RebeccaPurple.AsBrush;
            control.BackgroundColor = null;
        }

        void TestGenericToolBarClear()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            control.DeleteAll();
        }

        void TestGenericToolBarAddOk()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            control.AddSpeedBtn(KnownButton.OK);
        }

        void TestGenericToolBarAddCancel()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            control.AddSpeedBtn(KnownButton.Cancel);
        }

        void TestGenericToolBarReInit()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            control.DeleteAll(false);
            ObjectInit.InitGenericToolBar(control);
        }


        void TestGenericToolBarResetBackground()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            control.Background = null;
            control.BackgroundColor = null;
        }

        void TestStickyGroupedButtons()
        {
            var control = Owner.GetSelectedControl<ToolBarSet>();
            if (control is null)
                return;
            var toolBar = control[0];

            var item1Id = toolBar.AddStickyBtn(null, KnownSvgImages.ImgBold);
            var item1 = toolBar.FindTool(item1Id);
            item1!.StickySpreadMode = CheckedSpreadMode.SingleInGroup;
            item1.StickyToggleOnClick = true;
            item1.Name = "item1";
            item1.GroupIndex = 53;
            item1.ToolTip = "Member of sticky group";
            item1.Sticky = true;

            var item2Id = toolBar.AddStickyBtn(null, KnownSvgImages.ImgUnderline);
            var item2 = toolBar.FindTool(item2Id);
            item2!.StickySpreadMode = CheckedSpreadMode.SingleInGroup;
            item2.StickyToggleOnClick = true;
            item2.ToolTip = "Member of sticky group";
            item2.GroupIndex = 53;
            item2.Name = "item2";

            var item3Id = toolBar.AddStickyBtn(null, KnownSvgImages.ImgItalic);
            var item3 = toolBar.FindTool(item3Id);
            item3!.ToolTip = "Not member of group";
            item3.StickyToggleOnClick = true;
            item3.Name = "item3";
        }

        void TestGenericToolBarVisible()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            var childId = control.GetToolId(1);
            var value = control.GetToolVisible(childId);
            value = !value;
            control.SetToolVisible(childId, value);
        }

        void TestGenericToolBarEnabled()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            var childId = control.GetToolId(1);
            var enabled = control.GetToolEnabled(childId);
            enabled = !enabled;
            control.SetToolEnabled(childId, enabled);
        }

        void TestGenericToolBarSticky()
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;
            var childId = control.GetToolId(1);
            var value = control.GetToolSticky(childId);
            value = !value;
            control.SetToolSticky(childId, value);
        }

        void TestGenericToolBarDelete(bool dispose = false)
        {
            var control = Owner.GetSelectedControl<ToolBar>();
            if (control is null)
                return;

            var countBefore = control.ChildCount;

            var childId = control.GetToolId(0);
            var child = control.GetToolControl(childId);

            if (child is not null && dispose)
            {
                child.Disposed += (s, e) =>
                {
                    App.Log($"ToolBar item '{control.GetType()}' disposed");
                };
            }

            control.DeleteTool(childId, dispose);

            App.Log($"ToolBar.Delete 1st item. Count before: {countBefore} after {control.ChildCount}");
        }
    }
}