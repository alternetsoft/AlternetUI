using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Alternet.UI.Localization
{
    /// <summary>
    /// Defines localizations for common strings.
    /// </summary>
    public partial class CommonStrings
    {
        /// <summary>
        /// Current localizations for common strings.
        /// </summary>
        public static CommonStrings Default { get; set; } = new();

        public string CollectionIsEmpty { get; set; } = "The collection is empty.";

        public string NewItemText { get; set; } = "New Item";

        public string UntitledItemText { get; set; } = "Untitled Item";

        public string PlaySound { get; set; } = "Play sound";

        public string DefaultSound { get; set; } = "Default Sound";

        public string NoValue { get; set; } = "no value";

        public string ButtonOk { get; set; } = "Ok";

        public string ButtonSelect { get; set; } = "Select";

        public string ButtonAll { get; set; } = "All";

        public string ButtonNone { get; set; } = "None";

        public string ButtonWeekends { get; set; } = "Weekends";

        public string ButtonWeekdays { get; set; } = "Weekdays";

        public string MoveToBottomPanel { get; set; } = "Move to Bottom Panel";

        public string MoveToRightPanel { get; set; } = "Move to Right Panel";

        public string TransparentColorDisplayName { get; set; } = "Transparent";

        public string EmptyColorDisplayName { get; set; } = "Empty";

        public string DefaultFontDisplayName { get; set; } = "Default";

        public string DefaultMonoFontDisplayName { get; set; } = "Default Monospace";

        public string ButtonFirst { get; set; } = "First";

        public string ButtonPrevious { get; set; } = "Previous";

        public string ButtonNext { get; set; } = "Next";

        public string ButtonLast { get; set; } = "Last";

        public string ButtonFilter { get; set; } = "Filter";

        public string ButtonQuit { get; set; } = "Quit";

        public string ButtonContinue { get; set; } = "Continue";

        public string ButtonThrow { get; set; } = "Throw";

        public string ButtonDetails { get; set; } = "Details";

        public string ButtonCancel { get; set; } = "Cancel";

        public string ButtonReset { get; set; } = "Reset";

        public string ButtonFind { get; set; } = "Find";

        public string ButtonFindNext { get; set; } = "Find Next";

        public string ButtonSelectWeekdays { get; set; } = "Select weekdays";

        public string ButtonSelectWeekends { get; set; } = "Select weekends";

        public string ButtonOptions { get; set; } = "Options";

        public string ButtonFindPrevious { get; set; } = "Find Previous";

        public string ButtonReplace { get; set; } = "Replace";

        public string ButtonReplaceAll { get; set; } = "Replace All";

        public string ButtonPrint { get; set; } = "Print";

        public string ButtonApply { get; set; } = "Apply";

        public string ButtonAdd { get; set; } = "Add";

        public string ButtonBack { get; set; } = "Back";

        public string ButtonNew { get; set; } = "New";

        public string ButtonOpen { get; set; } = "Open";

        public string ButtonSave { get; set; } = "Save";

        public string ButtonExit { get; set; } = "Exit";

        public string ButtonForward { get; set; } = "Forward";

        public string ButtonGo { get; set; } = "Go";

        public string ButtonZoomIn { get; set; } = "Zoom In";

        public string ButtonZoomOut { get; set; } = "Zoom Out";

        public string ButtonAddChild { get; set; } = "Add Child";

        public string ButtonRemove { get; set; } = "Remove";

        public string ButtonRemoveAll { get; set; } = "Remove All";

        public string ButtonClear { get; set; } = "Clear";

        public string ButtonClearAll { get; set; } = "Clear All";

        public string ButtonSelectAll { get; set; } = "Select All";

        public string ButtonClose { get; set; } = "Close";

        public string ButtonSaveAndClose { get; set; } = "Save and Close";

        public string ButtonMinimize { get; set; } = "Minimize";

        public string ButtonMaximize { get; set; } = "Maximize";

        public string ButtonCopy { get; set; } = "Copy";

        public string ButtonPassword { get; set; } = "Password";

        public string ButtonPaste { get; set; } = "Paste";

        public string ButtonCut { get; set; } = "Cut";

        public string ButtonUndo { get; set; } = "Undo";

        public string ButtonRedo { get; set; } = "Redo";

        public string ButtonBold { get; set; } = "Bold";

        public string ButtonSearch { get; set; } = "Search";

        public string ButtonItalic { get; set; } = "Italic";

        public string ButtonUnderline { get; set; } = "Underline";

        public string ButtonYes { get; set; } = "Yes";

        public string ButtonNo { get; set; } = "No";

        public string ButtonAbort { get; set; } = "Abort";

        public string ButtonSnooze { get; set; } = "Snooze";

        public string ButtonRetry { get; set; } = "Retry";

        public string ButtonIgnore { get; set; } = "Ignore";

        public string ButtonMoreActions { get; set; } = "More Actions";

        public string ButtonHelp { get; set; } = "Help";

        // ========================

        public string ToolBarPreviousTabToolTip { get; set; } = "Previous Tab";

        public string ToolBarNextTabToolTip { get; set; } = "Next Tab";

        // ========================

        public string WindowTitleExceptionDetails { get; set; } = "Exception Details";

        public string WindowTitleSearchAndReplace { get; set; } = "Search and Replace";

        public string WindowTitleSearch { get; set; } = "Search";

        public string WindowTitleReplace { get; set; } = "Replace";

        public string WindowTitleCollectionEditor { get; set; } = "Collection Editor";

        public string WindowTitleExcludedDatesEditor { get; set; } = "Excluded Dates Editor";

        public string WindowTitleSchedulerDocumentBrowser { get; set; } = "Scheduler Document Browser";

        public string WindowTitleGoToLine { get; set; } = "Go To Line";

        public string WindowTitleInput { get; set; } = "Input";

        public string WindowTitleProperties { get; set; } = "Properties";

        public string WindowTitleInfo { get; set; } = "Info";

        public string WindowTitleApplicationAlert { get; set; } = "Application Says";

        public string WindowTitleSelectCategory { get; set; } = "Select Category";

        public string WindowTitleSelectStatus { get; set; } = "Select Status";

        public string WindowTitleSelectColor { get; set; } = "Select Color";

        public string WindowTitleSelectSoundFile { get; set; } = "Select Sound File";

        public string WindowTitleEnterPinCode { get; set; } = "Enter PIN Code";

        public string WindowTitleCalculator { get; set; } = "Calculator";

        public string WindowTitleSelectValue { get; set; } = "Select Value";

        public string WindowTitleSelectValues { get; set; } = "Select Values";

        public string WindowTitleSelectYear { get; set; } = "Select Year";

        public string WindowTitleRemindMeIn { get; set; } = "Remind me in…";

        public string WindowTitleSelectItem { get; set; } = "Select Item";

        public string WindowTitleSelectAction { get; set; } = "Select Action";

        public string WindowTitleSelectItems { get; set; } = "Select Items";

        public string WindowTitleSelectFontName { get; set; } = "Select Font Name";

        public string WindowTitleSelectFontSize { get; set; } = "Select Font Size";

        public string WindowTitleSelectDate { get; set; } = "Select Date";

        // ========================

        public string NotebookTabTitleBrowser { get; set; } = "Browser";

        public string NotebookTabTitleEvents { get; set; } = "Events";

        public string NotebookTabTitleOutput { get; set; } = "Output";

        public string NotebookTabTitleActivity { get; set; } = "Activity";

        public string NotebookTabTitleActions { get; set; } = "Actions";

        // ========================

        public string ListEditDefaultItemTitle { get; set; } = "Item";

        // ========================

        public string SearchFor { get; set; } = "Search for";

        public string ReplaceWith { get; set; } = "Replace with";

        public string FindOptionWrap { get; set; } = "Wrap around";

        public string FindOptionHiddenText { get; set; } = "Search hidden text";

        public string FindOptionPromptOnReplace { get; set; } = "Prompt on replace";

        public string FindOptionMatchCase { get; set; } = "Match case";

        public string FindOptionUseRegularExpressions { get; set; } = "Regular expressions";

        public string FindOptionMatchWholeWord { get; set; } = "Match whole word";

        public string FindOptionHighlight { get; set; } = "Highlight";

        public string FindOptionSelectionOnly { get; set; } = "Selection Only";

        public string FindOptionBackwards { get; set; } = "Backwards";

        public string FindScopeCurrentDocument { get; set; } = "Current Document";

        public string FindScopeAllOpenDocuments { get; set; } = "All Open Documents";

        public string FindScopeCurrentProject { get; set; } = "Current Project";

        public string FindScopeSelectionOnly { get; set; } = "Selection Only";

        public string ToggleToSwitchBetweenFindReplace { get; set; } =
            "Toggle to switch between find and replace modes";

        // ========================

        public string AddTitle { get; set; } = "Add title";

        public string AddCategory { get; set; } = "Add category";

        public string AddStatus { get; set; } = "Add status";

        public string AddDescription { get; set; } = "Add description";

        public string AddLocation { get; set; } = "Add location";

        public string LineNumber { get; set; } = "Line Number";

        public string LoadingPleaseWait { get; set; } = "Please wait...";

        public string ToolbarSeeMore { get; set; } = "See more";

        public string NoPreviewAvailable { get; set; } = "No preview available.";

        public string SelectFileToPreview { get; set; } = "Select a file to preview.";

        public string SelectItemToPreview { get; set; } = "Select an item to preview.";

        public string Starts { get; set; } = "Starts";

        public string Ends { get; set; } = "Ends";

        // ========================

        public string FileListBoxColumnName { get; set; } = "Name";

        public string FileListBoxColumnDateModified { get; set; } = "Date modified";

        public string FileListBoxColumnSize { get; set; } = "Size";

        // ========================

        public string EnterValue { get; set; } = "Enter value";

        public string DoubleClick { get; set; } = "Double click";

        // ========================

        public string TimePeriodNone { get; set; } = "None";

        public string TimePeriodUnitYear { get; set; } = "year";

        public string TimePeriodUnitMonth { get; set; } = "month";

        public string TimePeriodUnitWeek { get; set; } = "week";

        public string TimePeriodUnitDay { get; set; } = "day";

        public string TimePeriodUnitHour { get; set; } = "hour";

        public string TimePeriodUnitMinute { get; set; } = "minute";

        public string TimePeriodUnitSecond { get; set; } = "second";

        public string TimePeriodUnitMillisecond { get; set; } = "millisecond";

        public string TimePeriodUnitYears { get; set; } = "years";

        public string TimePeriodUnitMonths { get; set; } = "months";

        public string TimePeriodUnitWeeks { get; set; } = "weeks";

        public string TimePeriodUnitDays { get; set; } = "days";

        public string TimePeriodUnitHours { get; set; } = "hours";

        public string TimePeriodUnitMinutes { get; set; } = "minutes";

        public string TimePeriodUnitSeconds { get; set; } = "seconds";

        public string TimePeriodUnitMilliseconds { get; set; } = "milliseconds";

        // ========================

        public string RelativeWeekdayFirst { get; set; } = "First";

        public string RelativeWeekdaySecond { get; set; } = "Second";

        public string RelativeWeekdayThird { get; set; } = "Third";

        public string RelativeWeekdayFourth { get; set; } = "Fourth";

        public string RelativeWeekdayLast { get; set; } = "Last";

        public string ExtendedDayOfWeekDay { get; set; } = "Day";

        public string ExtendedDayOfWeekWeekday { get; set; } = "Weekday";

        public string ExtendedDayOfWeekWeekend { get; set; } = "Weekend";

        // ========================

        public string TimePeriodUnitYearShort { get; set; } = "y";

        public string TimePeriodUnitMonthShort { get; set; } = "m";

        public string TimePeriodUnitWeekShort { get; set; } = "w";

        public string TimePeriodUnitDayShort { get; set; } = "d";

        public string TimePeriodUnitHourShort { get; set; } = "h";

        public string TimePeriodUnitMinuteShort { get; set; } = "min";

        public string TimePeriodUnitSecondShort { get; set; } = "sec";

        public string TimePeriodUnitMillisecondShort { get; set; } = "ms";

        // ========================

        public string ScheduleRepeatPatternOnce { get; set; } = "Once";

        public string ScheduleRepeatPatternDaily { get; set; } = "Daily";

        public string ScheduleRepeatPatternWeekly { get; set; } = "Weekly";

        public string ScheduleRepeatPatternMonthly { get; set; } = "Monthly";

        public string ScheduleRepeatPatternYearly { get; set; } = "Yearly";

        // ========================

        public string DateRepeatPatternPrefixLabelEvery { get; set; } = "Every";

        public string DailyRepeatPatternRuleKindEveryDay { get; set; } = "Every day";

        public string DailyRepeatPatternRuleKindEvenDays { get; set; } = "On even days";

        public string DailyRepeatPatternRuleKindOddDays { get; set; } = "On odd days";

        public string DailyRepeatPatternRuleKindWeekdays { get; set; } = "On weekdays";

        public string DailyRepeatPatternRuleKindWeekends { get; set; } = "On weekends";

        // ========================

        public string DayOfWeekAndMonthSeparator { get; set; } = "of";

        public string OnThePrefix { get; set; } = "On the";

        public string OnPrefix { get; set; } = "On";

        public string UntilDatePrefix { get; set; } = "Until";

        public string OnDayPrefix { get; set; } = "On day";

        public string Never { get; set; } = "Never";

        public string After { get; set; } = "After";

        public string Occurrence { get; set; } = "occurrence";

        public string Occurrences { get; set; } = "occurrences";

        public string Repeat { get; set; } = "Repeat";

        public string SeriesPattern { get; set; } = "Series Pattern";

        public string SeriesRange { get; set; } = "Series Range";

        public string Today { get; set; } = "Today";

        public string GoToMonth { get; set; } = "Go to Month";

        public string GoToYear { get; set; } = "Go to Year";

        public string GoToDate { get; set; } = "Go to Date";

        public string GoToToday { get; set; } = "Go to Today";

        public string AllDay { get; set; } = "All Day";

        public string FullDayDuration { get; set; } = "Full Day Duration";

        // ========================

        public string CalendarItemCategoryAnniversary { get; set; } = "Anniversary";

        public string CalendarItemCategoryBirthday { get; set; } = "Birthday";

        public string CalendarItemCategoryBusiness { get; set; } = "Business";

        public string CalendarItemCategoryImportant { get; set; } = "Important";

        public string CalendarItemCategoryMustAttend { get; set; } = "Must Attend";

        public string CalendarItemCategoryNeedPreparation { get; set; } = "Need Preparation";

        public string CalendarItemCategoryNone { get; set; } = "None";

        public string CalendarItemCategoryOther { get; set; } = "Other";

        public string CalendarItemCategoryPersonal { get; set; } = "Personal";

        public string CalendarItemCategoryPhoneCall { get; set; } = "Phone Call";

        public string CalendarItemCategoryTravelRequired { get; set; } = "Travel Required";

        public string CalendarItemCategoryVacation { get; set; } = "Vacation";

        // ========================

        public string CalendarItemStatusAbsent { get; set; } = "Absent";

        public string CalendarItemStatusBusy { get; set; } = "Busy";

        public string CalendarItemStatusFree { get; set; } = "Free";

        public string CalendarItemStatusTentative { get; set; } = "Tentative";

        public string CalendarItemStatusUnknown { get; set; } = "Unknown";

        public string CalendarItemStatusWorkingElsewhere { get; set; } = "Working Elsewhere";

        public string CalendarItemStatusOutOfOffice { get; set; } = "Out of Office";

        // ========================

        public string CalendarItemLabelTimeZone { get; set; } = "Time Zone";

        public string CalendarItemLabelExcludeDates { get; set; } = "Exclude Dates";

        public string CalendarItemLabelDetails { get; set; } = "Details";

        public string CalendarItemLabelReminder { get; set; } = "Reminder";

        public string CalendarItemLabelMoreOptions { get; set; } = "More Options";

        public string CalendarItemLabelTitle { get; set; } = "Title";

        public string CalendarItemLabelDescription { get; set; } = "Description";

        public string CalendarItemLabelLocation { get; set; } = "Location";

        public string CalendarItemLabelCategory { get; set; } = "Category";

        public string CalendarItemLabelStatus { get; set; } = "Show as";

        // ========================

        public string CalendarItemLabelDontRemindMe { get; set; } = "Don't remind me";

        public string CalendarItemLabelAtTimeOfEvent { get; set; } = "At time of event";

        public string CalendarItemAlarmTimePeriodFormat { get; set; } = "{0} before";

        public string CalendarItemIntervalHeaderDate { get; set; } = "Date";

        public string CalendarItemIntervalHeaderTime { get; set; } = "Time";

        public string CalendarItemIntervalHeaderDateTime { get; set; } = "Date and Time";

        public string SelectLocalTimeZone { get; set; } = "Select Local Time Zone";

        // ========================

        public string SetCurrentTime { get; set; } = "Set Current Time";
        public string RoundToMinute { get; set; } = "Round to Minute";
        public string RoundToMinutes { get; set; } = "Round to {0} Minutes";
    }
}