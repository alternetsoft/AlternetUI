using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Alternet.UI;
using Alternet.Drawing;

namespace ControlsSample
{
    public class DateTimeOther : Panel
    {
        private readonly ScrollablePanel panel = new()
        {
        };

        private readonly PopupCalendar popupCalendar = new();

        public DateTimeOther()
        {
            var propGrid = panel.ScrolledControl;
            propGrid.Layout = LayoutStyle.Vertical;

            propGrid.Padding = 10;
            propGrid.MinChildMargin = 5;

            DoInsideLayout(() =>
            {
                propGrid.Add<BoldLabel>("DateTimePicker");
                propGrid.Add<DateTimePicker>((c) =>
                {
                    c.Kind = DateTimePickerKind.DateTime;
                });
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("MonthPicker");
                propGrid.Add<MonthPicker>();
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("YearPicker");
                propGrid.Add<YearPicker>();
                propGrid.Add<SeparatorLine>();

                var horizontalPanel = propGrid.Add<HorizontalTransparentPanel>(p =>
                {
                    p.MinChildMargin = 5;
                    p.Add<BoldLabel>("PopupCalendar").WithAlignment(VerticalAlignment.Center);

                    var showPopupItem = p.Add<XButton>("Show");
                    showPopupItem.ClickAction = ShowPopupCalendar;

                    void ShowPopupCalendar()
                    {
                        popupCalendar.ShowPopup(showPopupItem);
                    }
                });

                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("DayOfWeekPicker");
                propGrid.Add<DayOfWeekPicker>();
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("DateTimeIntervalPicker");
                propGrid.Add<DateTimeIntervalPicker>();
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("RelativeWeekdayOfMonthPicker");
                propGrid.Add<RelativeWeekdayOfMonthPicker>();
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("MonthAndDayPicker");
                propGrid.Add<MonthAndDayPicker>();
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("RelativeWeekdayPicker");
                propGrid.Add<RelativeWeekdayPicker>();
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("XCalendar.MonthPickerPanel");
                propGrid.Add<XCalendar.MonthPickerPanel>((c) =>
                {
                });
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("SpeedDateButton");
                propGrid.Add<SpeedDateButton>();
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("MonthSpeedButton");
                propGrid.Add<MonthSpeedButton>();
                propGrid.Add<SeparatorLine>();

                propGrid.Add<BoldLabel>("XCalendar.CalendarHeader");
                propGrid.Add<XCalendar.CalendarHeader>(c =>
                {
                    c.ForceBorder = true;
                });

                /*
                propGrid.Add<HorizontalLine>();

                propGrid.Add<BoldLabel>("RepeatPatternPicker");
                propGrid.Add<RepeatPatternPicker>();
                */
                propGrid.Add<SeparatorLine>();
            });

            popupCalendar.AfterHide += PopupListBox_AfterHide;

            panel.Parent = this;
        }

        private void PopupListBox_AfterHide(object? sender, EventArgs e)
        {
            var resultItem = popupCalendar.MainControl.Value;
            App.Log($"AfterHide PopupResult: {popupCalendar.PopupResult}, Value: {resultItem}");
        }
    }
}

