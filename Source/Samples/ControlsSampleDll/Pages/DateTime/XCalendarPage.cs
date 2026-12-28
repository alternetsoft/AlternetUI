using System;
using System.Linq;

using Alternet.UI;
using Alternet.Drawing;
using System.Collections.Generic;
using Alternet.UI.Extensions;
using System.IO;

namespace ControlsSample
{
    [IsCsLocalized(true)]
    public partial class XCalendarPage : Panel
    {
        private readonly XCalendar calendar = new();
        private readonly TabControl tabControl = new();
        private readonly Splitter splitter = new();
        private readonly ScrollableRepeatPatternPicker patternPickerContainer;
        private readonly RepeatPatternPicker patternPicker;
        private bool highlightDates;
        private string? patternJson;
        private string? patternXml;
        private string? calendarItemsJson;
        private string? calendarItemsXml;
        private SchedulerDocument? schedulerDocument = null;


        static XCalendarPage()
        {
        }

        public XCalendarPage()
        {
            patternPickerContainer = new ScrollableRepeatPatternPicker();
            patternPicker = patternPickerContainer.ScrolledControl;
            patternPicker.Value.IsAllDay = true;
            patternPicker.ShowPanelBorders = false;
            patternPicker.Value.Kind = ScheduleRepeatPattern.Daily;
            patternPicker.ShowCollapseButtons = false;

            Padding = 5;

            splitter.Dock = DockStyle.Right;

            Layout = LayoutStyle.Dock;
            calendar.Dock = DockStyle.Fill;

            tabControl.Dock = DockStyle.Right;
            tabControl.Width = 400;

            calendar.DayDoubleClick += (s, e) =>
            {
                App.Log("Day double-clicked: " + e.Cell.Text);
            };

            calendar.DayHeaderDoubleClick += (s, e) =>
            {
                App.Log("Day header double-clicked: " + e.DayOfWeek);
            };

            calendar.DayClick += (s, e) =>
            {
                App.Log("Day clicked: " + e.Cell.Text);
            };

            calendar.DayHeaderClick += (s, e) =>
            {
                App.Log("Day header clicked: " + e.DayOfWeek);
            };

            calendar.PageChanged += (s, e) =>
            {
                UpdateHighlightedDates();
                App.Log("Page changed");
            };

            calendar.ValueChanged += (s, e) =>
            {
                App.Log("Value changed: " + calendar.Value);
            };

            calendar.HeaderYearClick += (s, e) =>
            {
                App.Log("Year clicked");
            };

            calendar.HeaderMonthClick += (s, e) =>
            {
                App.Log("Month clicked");
            };

            calendar.HasBorder = true;

            calendar.HorizontalAlignment = HorizontalAlignment.Center;
            calendar.VerticalAlignment = VerticalAlignment.Center;

            calendar.MinDate = DateTime.Now.AddDays(-10).ToDateOnly();
            calendar.UseMinDate = false;

            calendar.MaxDate = DateTime.Now.AddDays(60).ToDateOnly();
            calendar.UseMaxDate = false;

            calendar.ContextMenu.Add("Reset repeat pattern rule", () =>
            {
                patternPicker.Value.Reset();
            });

            var loadCalendarItemsMenuItem = calendar.ContextMenu.Add("Load scheduler document from json", () =>
            {
                if (calendarItemsJson != null)
                {
                    App.Log("Loading scheduler document from json");

                    var source = new SchedulerDocument();
                    source.AsJsonString = calendarItemsJson;
                    WindowWithMessageAndButton.ShowDialog("Scheduler Document JSON", source.AsJsonString);

                    if (calendarItemsJson == source.AsJsonString)
                    {
                        App.Log("Scheduler document loaded successfully from json");
                    }
                }
                else
                {
                    App.Log("No scheduler document saved in json");
                }
            });

            loadCalendarItemsMenuItem.Enabled = false;

            var loadCalendarItemsMenuItemXml = calendar.ContextMenu.Add("Load scheduler document from xml", () =>
            {
                if (calendarItemsXml != null)
                {
                    App.Log("Loading scheduler document from xml");

                    var source = new SchedulerDocument();
                    source.AsXmlString = calendarItemsXml;
                    WindowWithMessageAndButton.ShowDialog("Scheduler Document XML", source.AsXmlString);

                    if (calendarItemsXml == source.AsXmlString)
                    {
                        App.Log("Scheduler document loaded successfully from xml");
                    }
                }
                else
                {
                    App.Log("No scheduler document saved in xml");
                }
            });

            loadCalendarItemsMenuItemXml.Enabled = false;

            calendar.ContextMenu.Add("Save scheduler document as xml", () =>
            {
                var source = new SchedulerDocument();
                SampleCalendarItems.LoadSampleData(source);

                PatternRuleGetDatesParams prm = new(DateTime.Now);

                var result = source.GetItemsByDate(prm);

                result = source.GetItemsByDate(new(DateTime.Now, DateTime.Now.AddMonths(1)));

                var s = source.AsXmlString;
                calendarItemsXml = s;
                loadCalendarItemsMenuItemXml.Enabled = true;
                WindowWithMessageAndButton.ShowDialog("Scheduler Document XML", s);
            });

            calendar.ContextMenu.Add("Save scheduler document to sqlite", () =>
            {
                var source = new SchedulerDocument();
                SampleCalendarItems.LoadSampleData(source);
                var pt = Path.Combine(PathUtils.GetDocumentsPath(), "SchedulerDocument.sqlite");
                App.Log("Saving scheduler document to SQLite database: " + pt);
                var result = source.SaveToFile(pt, SerializableSaveFormat.Sqlite);
                App.Log("Scheduler document saved to SQLite database: " + result);
            });

            calendar.ContextMenu.Add("Save scheduler document as json", () =>
            {
                var source = new SchedulerDocument();
                SampleCalendarItems.LoadSampleData(source);
                var s = source.AsJsonString;
                calendarItemsJson = s;
                loadCalendarItemsMenuItem.Enabled = true;
                WindowWithMessageAndButton.ShowDialog("Scheduler Document JSON", s);
            });

            var loadPatternFromJsonMenuItem = calendar.ContextMenu.Add("Load pattern from json", () =>
            {
                if (patternJson != null)
                {
                    App.Log("Loading pattern from json");
                    patternPicker.Value.AsJsonString = patternJson;
                }
                else
                {
                    App.Log("No pattern saved in json");
                }
            });

            loadPatternFromJsonMenuItem.Enabled = false;

            calendar.ContextMenu.Add("Save pattern as json", () =>
            {
                patternJson = patternPicker.Value.AsJsonString;
                App.Log(patternJson);
                loadPatternFromJsonMenuItem.Enabled = true;
            });

            calendar.ContextMenu.Add("Save pattern as xml", () =>
            {
                patternXml = patternPicker.Value.AsXmlString;
                App.Log(patternXml);
            });

            calendar.ContextMenu.Add("Show Scheduler Document Browser", () =>
            {
                if (schedulerDocument == null)
                {
                    schedulerDocument = new();
                    SampleCalendarItems.LoadSampleData(schedulerDocument);
                }

                WindowSchedulerDocumentBrowser.ShowDocumentBrowser(schedulerDocument);
            });

            DoInsideLayout(Fn);

            void Fn()
            {
                calendar.Parent = this;
                splitter.Parent = this;
                tabControl.Parent = this;

                calendar.SetScrollBarVisible(isVert: false, isVisible: true);

                // Options Panel

                var panel = new ScrollablePanelSettings();
                panel.Margin = 5;
                panel.Title = GenericStrings.Options;

                var p = panel.ScrolledControl;

                ControlUtils.AddContextMenuItemsForThemeSelection(p, panel);

                p.Add<BoldLabel>("Options");

                p.AddInput("Show Holidays", calendar, nameof(calendar.ShowHolidays));
                p.AddInput("Show Header Border", calendar, nameof(calendar.ShowHeaderBorder));
                p.AddInput("Show Month DropDown", calendar, nameof(calendar.ShowMonthDropDown));
                p.AddInput("Show Year DropDown", calendar, nameof(calendar.ShowYearDropDown));
                p.AddInput("No Month Change", calendar, nameof(calendar.NoMonthChange));
                p.AddInput("No Year Change", calendar, nameof(calendar.NoYearChange));
                p.AddInput("Show Surround Weeks", calendar, nameof(calendar.ShowSurroundWeeks));
                p.AddInput("Enabled", calendar, nameof(calendar.Enabled));
                p.AddInput("Is Bold", calendar, nameof(calendar.IsBold));

                var valueItem = p.AddInput("Value", calendar, nameof(calendar.Value));

                valueItem.WithEditor<DatePicker>(c =>
                {
                    calendar.ValueChanged += (s, e) =>
                    {
                        c.AsDateOnly = calendar.Value;
                    };
                });

                var dayNamesKindItem = p.AddInput("Day Names Kind:", calendar, nameof(calendar.DayNamesKind));
                dayNamesKindItem.WithEditor<EnumPickerAndButton>(c =>
                {
                });

                var firstDayOfWeekItem = p.AddInput("First Day Of Week:", calendar, nameof(calendar.FirstDayOfWeek));

                // Range Settings

                p.AddSeparatorLine();
                p.Add<BoldLabel>("Range Settings");

                var minDateItem = p.AddInput("MinDate:", calendar, nameof(calendar.MinDate));
                var maxDateItem = p.AddInput("MaxDate:", calendar, nameof(calendar.MaxDate));
                var useMinDateItem = p.AddInput("Use MinDate", calendar, nameof(calendar.UseMinDate));
                var useMaxDateItem = p.AddInput("Use MaxDate", calendar, nameof(calendar.UseMaxDate));

                void RangeAnyDate()
                {
                    useMinDateItem.Value = false;
                    useMaxDateItem.Value = false;
                }

                void RangeTomorrow()
                {
                    RangeAnyDate();
                    maxDateItem.Value = DateTime.Today.AddDays(1).ToDateOnly();
                    useMaxDateItem.Value = true;
                }

                void RangeYesterday()
                {
                    RangeAnyDate();
                    minDateItem.Value = DateTime.Today.AddDays(-1).ToDateOnly();
                    useMinDateItem.Value = true;
                }

                void RangeYesterdayTomorrow()
                {
                    RangeAnyDate();
                    maxDateItem.Value = DateTime.Today.AddDays(1).ToDateOnly();
                    minDateItem.Value = DateTime.Today.AddDays(-1).ToDateOnly();
                    useMinDateItem.Value = true;
                    useMaxDateItem.Value = true;
                }

                // Actions

                p.AddSeparatorLine();
                p.Add<BoldLabel>("Actions");

                p.AddLinkLabel("Today", calendar.SelectToday);
                p.AddLinkLabel($"{GenericStrings.Allow} {GenericStrings.AnyDate}", RangeAnyDate);
                p.AddLinkLabel($"{GenericStrings.Allow} <= {GenericStrings.Tomorrow}", RangeTomorrow);
                p.AddLinkLabel($"{GenericStrings.Allow} >= {GenericStrings.Yesterday}", RangeYesterday);
                p.AddLinkLabel(
                    $"{GenericStrings.Allow} {GenericStrings.Yesterday}..{GenericStrings.Tomorrow}", RangeYesterdayTomorrow);

                // Day Border

                p.AddSeparatorLine();
                p.Add<BoldLabel>("Selected Day Attributes");

                p.AddLinkLabel("Clear All Days Attributes", () => calendar.ClearAttrAll());
                p.AddLinkLabel("Reset All Days Attributes", () => calendar.ResetAttrAll());

                p.AddLinkLabel("Clear All Days Borders", () => calendar.ClearDayBorders());

                p.AddLinkLabel("Rectangle Border", () => ToggleBorder(() => new BorderSettings(ThemedColors.Red)));

                p.AddLinkLabel("Round Rectangle Border", () =>
                {
                    ToggleBorder(() =>
                    {
                        var border = new BorderSettings(ThemedColors.Green);
                        border.RoundCorners();
                        return border;
                    });
                });

                p.AddLinkLabel("Circle Border", () =>
                {
                    ToggleBorder(() =>
                    {
                        var border = new BorderSettings();
                        var shapeDrawable = new ShapeDrawable();
                        shapeDrawable.Pen = ThemedColors.Blue.GetColor(this).AsPen;
                        shapeDrawable.ShapeType = DrawingShapeType.Circle;
                        border.ShapeForeground = shapeDrawable;
                        return border;
                    });
                });

                p.AddLinkLabel("Bottom Line Border", () =>
                {
                    ToggleBorder(() =>
                    {
                        var border = BorderSettings.BottomLineBorder.WithColor(ThemedColors.Blue);
                        return border;
                    });
                });

                p.AddLinkLabel("Blue Foreground", () =>
                {
                    ToggleColor(() => ThemedColors.Blue);
                });

                p.AddLinkLabel("Red Background", () =>
                {
                    ToggleBackColor(() => ThemedColors.Red);
                });

                p.AddLinkLabel("Toggle Bold", () =>
                {
                    ToggleBold();
                });

                // Color Theme

                p.AddSeparatorLine();
                p.Add<BoldLabel>("Color Theme");

                p.AddLinkLabel("Light Theme", () => calendar.SetColorThemeToLight());
                p.AddLinkLabel("Auto Theme", () => calendar.SetColorThemeToAuto());
                p.AddLinkLabel("Dark Theme", () => calendar.SetColorThemeToDark());

                // Other

                void ToggleBold()
                {
                    var attr = calendar.GetOrCreateAttr(calendar.Value.Day);

                    if (attr.FontStyle != null)
                    {
                        attr.FontStyle = null;
                    }
                    else
                    {
                        attr.FontStyle = FontStyle.Bold;
                    }
                }

                void ToggleColor(Func<ThemedColor> getColor)
                {
                    var attr = calendar.GetOrCreateAttr(calendar.Value.Day);

                    if (attr.TextColor != null)
                    {
                        attr.TextColor = null;
                    }
                    else
                    {
                        attr.TextColor = getColor();
                    }
                }

                void ToggleBackColor(Func<ThemedColor> getColor)
                {
                    var attr = calendar.GetOrCreateAttr(calendar.Value.Day);

                    if (attr.BackgroundColor != null)
                    {
                        attr.BackgroundColor = null;
                    }
                    else
                    {
                        attr.BackgroundColor = getColor();
                    }
                }

                void ToggleBorder(Func<BorderSettings> createBorder)
                {
                    var attr = calendar.GetOrCreateAttr(calendar.Value.Day);

                    if (attr.Border != null)
                    {
                        attr.Border = null;
                    }
                    else
                    {
                        attr.Border = createBorder();
                    }
                }

                tabControl.Add(panel);

                // Excluded dates

                p.AddSeparatorLine();

                p.AddLabel("Excluded Dates in Highlight");

                p.AddLinkLabel("Exclude selected date", () =>
                {
                    patternPicker.Value.AddExcludedDate(calendar.Value);
                    UpdateHighlightedDates();
                });

                p.AddLinkLabel("Remove selected date from excluded", () =>
                {
                    patternPicker.Value.RemoveExcludedDate(calendar.Value);
                    UpdateHighlightedDates();
                });

                p.AddLinkLabel("Clear excluded dates", () =>
                {
                    patternPicker.Value.ClearExcludedDates();
                    UpdateHighlightedDates();
                });

                // Repeat Pattern Panel

                var patternSettings = new PanelSettings();
                patternSettings.SetMinChildMarginLeftRight();
                patternSettings.AddInput("Highlight dates", this, nameof(XCalendarPage.HighlightDates));

                patternPicker.Children.Prepend(patternSettings);

                patternPicker.Value.ValidFromDate = DateUtils.GetFirstDateOfMonth(DateTime.Today.ToDateOnly());
                patternPicker.Value.ValidToDate = DateUtils.GetLastDateOfMonth(DateTime.Today.ToDateOnly());

                patternPickerContainer.Margin = 5;
                patternPickerContainer.Title = "Highlight";

                ControlUtils.AddContextMenuItemsForThemeSelection(patternPicker, patternPickerContainer);

                tabControl.Add(patternPickerContainer);

                patternPickerContainer.ValueChanged += (s, e) =>
                {
                    App.Log($"RepeatPatternPicker: ValueChanged");
                    UpdateHighlightedDates();
                };

                p.SizeChanged += (s, e) =>
                {
                    Post(() =>
                    {
                        p.MinWidth = Math.Max(p.MinWidth ?? 0, p.Width);
                    });
                };
            }

            calendar.QueryHoliday += (s, e) =>
            {
                if (DateUtils.USAHolidayHelper.IsKnownHoliday(e.Date))
                {
                    e.IsHoliday = true;
                }
            };

            calendar.QueryDayAttributes += (s, e) =>
            {
                if (e.Cell.Date.Day == 5)
                {
                    e.DateAttr = calendar.DateAttributes.Blue;
                }
            };

            UpdateHighlightedDates();
        }

        public bool HighlightDates
        {
            get => highlightDates;
            set
            {
                if (highlightDates == value)
                    return;
                highlightDates = value;
                UpdateHighlightedDates();
            }
        }

        private void UpdateHighlightedDates()
        {
            calendar.ResetAttrAll(InvalidateMethod.None);

            if (HighlightDates)
            {
                calendar.MarkWithRule(patternPicker.Value, calendar.DateAttributes.Green, InvalidateMethod.None);
            }
            else
            {
            }

            calendar.Invalidate();
        }
    }
}