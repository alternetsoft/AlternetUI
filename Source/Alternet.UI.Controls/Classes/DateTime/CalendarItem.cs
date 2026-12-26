using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text;

using Alternet.UI.Localization;

using Microsoft.Data.Sqlite;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a calendar item that can be displayed in a calendar or scheduler control.
    /// </summary>
    public partial class CalendarItem : SchedulerDocumentItem, IEquatable<CalendarItem>
    {
        private RepeatPatternRuleOwnerStruct ruleContainer = new();
        private RepeatPatternRule rule;
        private CalendarAlarmInfo alarmInfo;
        private string? title;
        private string? description;
        private object? location;
        private CalendarItemCategory category;
        private CalendarItemStatus status;
        private object? userData;
        private string? userName;
        private bool visible = true;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItem"/> class.
        /// </summary>
        public CalendarItem()
        {
            Initialize();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItem"/> class with the specified title.
        /// </summary>
        /// <param name="title">The title of the calendar item.</param>
        public CalendarItem(string title)
            : this()
        {
            this.title = title;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItem"/> class
        /// with the specified unique id.
        /// </summary>
        /// <param name="uniqueId">The unique identifier for the new instance.</param>
        public CalendarItem(ObjectUniqueId uniqueId)
            : base(uniqueId)
        {
            Initialize();
        }

        /// <summary>
        /// Gets a value indicating whether the calendar item has a repeat pattern rule applied.
        /// </summary>
        public bool IsRepeated => Rule.Kind != ScheduleRepeatPattern.Once;

        /// <summary>
        /// Gets the <see cref="CalendarAlarmInfo"/> associated with this calendar item.
        /// </summary>
        public virtual CalendarAlarmInfo AlarmInfo
        {
            get
            {
                return alarmInfo;
            }

            set
            {
                if (DoInsideTransaction(() => alarmInfo.Assign(value)))
                {
                    RaisePropertyChanged(nameof(AlarmInfo));
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the calendar item has a description.
        /// </summary>
        [Browsable(false)]
        public bool HasDescription => Description is null || Description.Length == 0;

        /// <summary>
        /// Gets or sets a value indicating whether it is an all-day event.
        /// This is calculated based on the <see cref="Duration"/> property
        /// and can be set to coerce the duration to an all-day duration.
        /// </summary>
        public virtual bool IsAllDay
        {
            get => rule.IsAllDay;
            set
            {
                if (IsAllDay == value)
                    return;
                DoInsideTransaction(() =>
                {
                    rule.IsAllDay = value;
                    RaisePropertyChanged(nameof(IsAllDay));
                });
            }
        }

        /// <summary>
        /// Gets or sets the end time of the calendar item.
        /// </summary>
        public virtual TimeOnly EndTime
        {
            get => rule.EndTime;
            set
            {
                DoInsideTransaction(() =>
                {
                    rule.EndTime = value;
                    RaisePropertyChanged(nameof(EndTime));
                });
            }
        }

        /// <summary>
        /// Gets or sets the start time of the calendar item.
        /// </summary>
        public virtual TimeOnly StartTime
        {
            get => rule.StartTime;
            set
            {
                DoInsideTransaction(() =>
                {
                    rule.StartTime = value;
                    RaisePropertyChanged(nameof(StartTime));
                });
            }
        }

        /// <summary>
        /// Gets or sets the duration of the calendar item.
        /// </summary>
        public virtual TimeSpan Duration
        {
            get => rule.Duration;

            set
            {
                DoInsideTransaction(() =>
                {
                    rule.Duration = value;
                    RaisePropertyChanged(nameof(Duration));
                });
            }
        }

        /// <summary>
        /// Gets or sets the repeat pattern rule associated with this calendar item.
        /// When set, the rule is assigned to the existing <see cref="RepeatPatternRule"/> instance.
        /// </summary>
        public virtual RepeatPatternRule Rule
        {
            get => rule;

            set
            {
                DoInsideTransaction(() => rule.Assign(value));
            }
        }

        /// <summary>
        /// Gets or sets the title of the calendar item.
        /// </summary>
        public virtual string? Text
        {
            get => title;
            set
            {
                this.SetProperty(ref title, value, nameof(Text));
            }
        }

        /// <summary>
        /// Gets or sets the description of the calendar item.
        /// </summary>
        public virtual string? Description
        {
            get => description;
            set
            {
                this.SetProperty(ref description, value, nameof(Description));
            }
        }

        /// <summary>
        /// Gets or sets the location property of the calendar item.
        /// </summary>
        public virtual object? Location
        {
            get => location;
            set
            {
                this.SetProperty(ref location, value, nameof(Location));
            }
        }

        /// <summary>
        /// Gets or sets the category property of the calendar item.
        /// </summary>
        public virtual CalendarItemCategory Category
        {
            get => category;
            set
            {
                this.SetPropertyCore(ref category, value ?? KnownCalendarItemMarkers.CategoryNone, nameof(Category));
            }
        }

        /// <summary>
        /// Gets or sets the status property of the calendar item.
        /// </summary>
        public virtual CalendarItemStatus Status
        {
            get => status;
            set
            {
                this.SetPropertyCore(ref status, value ?? KnownCalendarItemMarkers.StatusUnknown, nameof(Status));
            }
        }

        /// <summary>
        /// Gets or sets the user data of the calendar item.
        /// </summary>
        public virtual object? UserData
        {
            get => userData;
            set
            {
                this.SetProperty(ref userData, value, nameof(UserData));
            }
        }

        /// <summary>
        /// Creates a new instance of <see cref="CalendarItemInstance"/> for the specified start date.
        /// </summary>
        /// <param name="startDate">The start date for the instance.</param>
        /// <returns>A new instance of <see cref="CalendarItemInstance"/>.</returns>
        public virtual CalendarItemInstance CreateInstance(DateOnly startDate)
        {
            return new CalendarItemInstance(this, startDate);
        }

        /// <summary>
        /// Gets the instances of the calendar item based on its repeat pattern
        /// rule within the specified date range.
        /// </summary>
        /// <param name="minDate">The minimum date to consider.</param>
        /// <param name="maxDate">The maximum date to consider.</param>
        /// <returns>An enumerable of <see cref="CalendarItemInstance"/> objects.</returns>
        public IEnumerable<CalendarItemInstance> GetInstances(DateOnly minDate, DateOnly maxDate)
        {
            return GetInstances(new PatternRuleGetDatesParams(minDate, maxDate));
        }

        /// <summary>
        /// Gets the instances of the calendar item based on its repeat pattern
        /// rule which occurs within the current year.
        /// </summary>
        /// <returns>An enumerable of <see cref="CalendarItemInstance"/> objects.</returns>
        public IEnumerable<CalendarItemInstance> GetThisYearInstances()
        {
            return GetInstances(PatternRuleGetDatesParams.ThisYear);
        }

        /// <summary>
        /// Gets the instances of the calendar item based on its repeat pattern
        /// rule which occurs this month. 
        /// </summary>
        /// <returns>An enumerable of <see cref="CalendarItemInstance"/> objects.</returns>
        public IEnumerable<CalendarItemInstance> GetThisMonthInstances()
        {
            return GetInstances(PatternRuleGetDatesParams.ThisMonth);
        }

        /// <summary>
        /// Gets the instances of the calendar item based on its repeat pattern
        /// rule which occurs today.
        /// </summary>
        /// <returns>An enumerable of <see cref="CalendarItemInstance"/> objects.</returns>
        public IEnumerable<CalendarItemInstance> GetTodayInstances()
        {
            return GetInstances(DateUtils.Today);
        }

        /// <summary>
        /// Gets the instances of the calendar item based on its repeat pattern
        /// rule which occurs on the specified date.
        /// </summary>
        /// <param name="date">The date to consider.</param>
        /// <returns>An enumerable of <see cref="CalendarItemInstance"/> objects.</returns>
        public IEnumerable<CalendarItemInstance> GetInstances(DateOnly date)
        {
            return GetInstances(new PatternRuleGetDatesParams(date));
        }

        /// <summary>
        /// Gets the instances of the calendar item based on its repeat pattern
        /// rule within the specified date range.
        /// </summary>
        /// <param name="prm">The parameters for getting the dates.</param>
        /// <returns>An enumerable of <see cref="CalendarItemInstance"/> objects.</returns>
        public virtual IEnumerable<CalendarItemInstance> GetInstances(PatternRuleGetDatesParams prm)
        {
            var dates = Rule.GetStartDates(prm);

            foreach (var date in dates.Dates)
            {
                yield return CreateInstance(date);
            }
        }

        /// <summary>
        /// Gets or sets the user name of the calendar item.
        /// </summary>
        public virtual string? UserName
        {
            get => userName;
            set
            {
                this.SetProperty(ref userName, value, nameof(UserName));
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the calendar item is visible.
        /// </summary>
        public virtual bool Visible
        {
            get => visible;
            set
            {
                this.SetProperty(ref visible, value, nameof(Visible));
            }
        }

        /// <summary>
        /// Loads the state of this instance from the specified <see cref="ISerializableObjectContext"/>.
        /// </summary>
        /// <param name="context">The context containing the property bag
        /// and optional prefix for property names.</param>
        /// <returns><c>true</c> if the state was successfully loaded; otherwise, <c>false</c>.</returns>
        public override bool LoadFrom(ISerializableObjectContext? context)
        {
            if (context == null)
                return false;

            var propertyBag = context.PropertyBag;

            if (propertyBag == null)
                return false;

            var prefix = context.Prefix;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            return DoInsideTransaction(() =>
            {
                Reset();

                if (propertyBag.TryGetStringProperty(prefix + nameof(Text), out var textString))
                    Text = textString;
                if (propertyBag.TryGetStringProperty(prefix + nameof(Description), out var descriptionString))
                    Description = descriptionString;
                if (propertyBag.TryGetStringProperty(prefix + nameof(Location), out var locationString))
                    Location = locationString;
                if (propertyBag.TryGetBoolProperty(prefix + nameof(Visible), out var visibleBool))
                    Visible = visibleBool;
                if (propertyBag.TryGetStringProperty(prefix + nameof(UserName), out var userNameString))
                    UserName = userNameString;
                if (propertyBag.TryGetStringProperty(prefix + nameof(Status), out var statusString))
                    Status = KnownCalendarItemMarkers.FindStatus(statusString);
                if (propertyBag.TryGetStringProperty(prefix + nameof(Category), out var categoryString))
                    Category = KnownCalendarItemMarkers.FindCategory(categoryString);

                Rule.LoadFrom(new SerializableObjectContext(propertyBag, prefix + nameof(Rule)));
                AlarmInfo.LoadFrom(new SerializableObjectContext(propertyBag, prefix + nameof(AlarmInfo)));

                return true;
            });
        }

        /// <summary>
        /// Gets an array of <see cref="InstanceFieldDescriptor"/> objects that describe the fields of this object.
        /// </summary>
        public static InstanceFieldDescriptor[] Descriptors = new InstanceFieldDescriptor[]
        {
            InstanceFieldDescriptor.Create<CalendarItem, ObjectUniqueId>(
                nameof(UniqueId),
                getValue: (s) => s.UniqueId
            ),
            InstanceFieldDescriptor.Create<CalendarItem, ObjectUniqueId>(
                nameof(ChangeToken),
                getValue: (s) => s.ChangeToken
            ),
            InstanceFieldDescriptor.Create<CalendarItem, string>(
                nameof(Text),
                getValue: (s) => s.Text ?? string.Empty,
                setValue: (s, value) => s.Text = value
            ),
            InstanceFieldDescriptor.Create<CalendarItem, string>(
                nameof(Description),
                getValue: (s) => s.Description ?? string.Empty,
                setValue: (s, value) => s.Description = value
            ),
            InstanceFieldDescriptor.Create<CalendarItem, string>(
                nameof(Location),
                getValue: (s) => s.Location?.ToString() ?? string.Empty,
                setValue: (s, value) => s.Location = value
            ),
            InstanceFieldDescriptor.Create<CalendarItem, string>(
                nameof(Status),
                getValue: (s) => s.Status.Name ?? string.Empty,
                setValue: (s, value) => s.Status = KnownCalendarItemMarkers.FindStatus(value)
            ),
            InstanceFieldDescriptor.Create<CalendarItem, string>(
                nameof(Category),
                getValue: (s) => s.Category.Name ?? string.Empty,
                setValue: (s, value) => s.Category = KnownCalendarItemMarkers.FindCategory(value)
            ),
            InstanceFieldDescriptor.Create<CalendarItem, bool>(
                nameof(Visible),
                getValue: (s) => s.Visible,
                setValue: (s, value) => s.Visible = value
            ),
            InstanceFieldDescriptor.Create<CalendarItem, string>(
                nameof(UserName),
                getValue: (s) => s.UserName ?? string.Empty,
                setValue: (s, value) => s.UserName = value
            ),
            InstanceFieldDescriptor.Create<CalendarItem, RepeatPatternRule>(
                nameof(Rule),
                getValue: (s) => s.Rule,
                setValue: (s, value) => s.Rule = value!
            ),
            InstanceFieldDescriptor.Create<CalendarItem, CalendarAlarmInfo>(
                nameof(AlarmInfo),
                getValue: (s) => s.AlarmInfo,
                setValue: (s, value) => s.AlarmInfo = value!
            ),
         };

        /// <inheritdoc/>
        public override IEnumerable<InstanceFieldDescriptor>? GetFieldDescriptors(FieldDescriptorContext context)
        {
            return Descriptors;
        }

        /// <summary>
        /// Saves the current state of this instance to the specified SQLite database and table name.
        /// </summary>
        /// <param name="connection">The SQLite connection.</param>
        /// <param name="tableName">The name of the table.</param>
        public virtual void SaveToDatabase(SqliteConnection connection, string tableName)
        {
            throw new NotImplementedException("SaveToDatabase method is not implemented.");
        }

        /// <summary>
        /// Saves the current state of this instance
        /// to the specified <see cref="SerializableObjectContext"/>.
        /// </summary>
        /// <param name="context">The context to which the state will be saved.</param>
        public override bool SaveTo(ISerializableObjectContext? context)
        {
            if (context == null)
                return false;

            var propertyBag = context.PropertyBag;
            var prefix = context.Prefix;

            if (propertyBag == null)
                return false;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            propertyBag.SetUniqueIdProperty(prefix + nameof(UniqueId), UniqueId);
            propertyBag.SetUniqueIdProperty(prefix + nameof(ChangeToken), ChangeToken);
            propertyBag.SetStringProperty(prefix + nameof(Text), Text ?? string.Empty);
            propertyBag.SetStringProperty(prefix + nameof(Description), Description ?? string.Empty);
            propertyBag.SetStringProperty(prefix + nameof(Location), Location?.ToString() ?? string.Empty);
            propertyBag.SetStringProperty(prefix + nameof(Status), Status.Name ?? string.Empty);
            propertyBag.SetStringProperty(prefix + nameof(Category), Category.Name ?? string.Empty);
            propertyBag.SetBoolProperty(prefix + nameof(Visible), Visible);
            propertyBag.SetStringProperty(prefix + nameof(UserName), UserName ?? string.Empty);

            Rule.SaveTo(new SerializableObjectContext(propertyBag, prefix + nameof(Rule)));
            AlarmInfo.SaveTo(new SerializableObjectContext(propertyBag, prefix + nameof(AlarmInfo)));

            return true;
        }

        /// <summary>
        /// Creates a deep copy of the current instance.
        /// </summary>
        /// <returns>A new instance that is a deep copy of the current instance.</returns>
        public virtual CalendarItem Clone()
        {
            var clone = Activator.CreateInstance(GetType()) as CalendarItem;
            clone ??= new CalendarItem();
            clone.Assign(this);
            return clone;
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current instance of <see cref="CalendarItem"/>.
        /// </summary>
        /// <param name="obj">The object to compare with the current instance.</param>
        /// <returns><c>true</c> if the specified object is equal to the current instance;
        /// otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not CalendarItem other)
            {
                return false;
            }

            return Equals(other);
        }

        /// <inheritdoc/>
        public bool Equals(CalendarItem? other)
        {
            if (other == null)
            {
                return false;
            }

            return Text == other.Text &&
                   Description == other.Description &&
                   Location?.ToString() == other.Location?.ToString() &&
                   Category == other.Category &&
                   Status == other.Status &&
                   UserName == other.UserName &&
                   Visible == other.Visible &&
                   Equals(UserData, other.UserData) &&
                   AlarmInfo.Equals(other.AlarmInfo) &&
                   Rule.Equals(other.Rule);
        }

        /// <summary>
        /// Resets the current instance to its default state which was set when the instance was created.
        /// </summary>
        public virtual void Reset()
        {
            Assign(null);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return UniqueId.GetHashCode();
        }

        /// <summary>
        /// Assigns the values from another instance to the current instance.
        /// </summary>
        /// <param name="other">The instance from which to copy values.</param>
        public virtual void Assign(object? other)
        {
            Assign(other as CalendarItem);
        }

        /// <summary>
        /// Assigns the values from another <see cref="CalendarItem"/> instance to the current instance.
        /// </summary>
        /// <param name="other">The instance from which to copy values.</param>
        public virtual void Assign(CalendarItem? other)
        {
            if (other == null)
            {
                DoInsideTransaction(() =>
                {
                    Category = KnownCalendarItemMarkers.CategoryNone;
                    Status = KnownCalendarItemMarkers.StatusBusy;
                    Text = null;
                    Description = null;
                    Location = null;
                    UserData = null;
                    UserName = null;
                    Visible = true;
                    Rule.Reset();
                    AlarmInfo.Reset();
                });

                return;
            }

            if (Equals(other))
                return;

            DoInsideTransaction(() =>
            {
                Text = other.Text;
                Description = other.Description;
                Location = other.Location;
                Category = other.Category;
                Status = other.Status;
                UserData = other.UserData;
                UserName = other.UserName;
                Visible = other.Visible;
                Rule = other.Rule;
                AlarmInfo = other.AlarmInfo;
            });
        }

        /// <summary>
        /// Called when a property of the <see cref="RepeatPatternRule"/> associated
        /// with this calendar item changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnRuleTransactionEnded(object? sender, EventArgs e)
        {
            RenewChangeToken();
            EndTransaction();
        }

        /// <summary>
        /// Called when a property of the <see cref="CalendarAlarmInfo"/> associated with this calendar item changes.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">A <see cref="EventArgs"/> that contains the event data.</param>
        protected virtual void OnAlarmInfoTransactionEnded(object? sender, EventArgs e)
        {
            RenewChangeToken();
            EndTransaction();
        }

        /// <summary>
        /// Creates a new instance of <see cref="RepeatPatternRule"/>. This method can be overridden
        /// in derived classes to provide a custom implementation of <see cref="RepeatPatternRule"/>.
        /// </summary>
        /// <returns>A new instance of <see cref="RepeatPatternRule"/>.</returns>
        protected virtual RepeatPatternRule CreateRule(IRepeatPatternRuleOwner owner)
        {
            return new RepeatPatternRule(owner);
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(string? propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
            Document?.Items.RaiseItemPropertyChanged(this, propertyName);
        }

        /// <inheritdoc/>
        public override bool CanChangeProperty(string propertyName)
        {
            var canChange = base.CanChangeProperty(propertyName);

            if (canChange && Document != null)
            {
                canChange = Document.Items.CanChangeItemProperty(this, propertyName);
            }

            return canChange;
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return Text ?? base.ToString() ?? CommonStrings.Default.UntitledItemText;
        }

        /// <inheritdoc/>
        protected override void OnPropertyChanging(string? propertyName)
        {
            base.OnPropertyChanging(propertyName);
            Document?.Items.RaiseItemPropertyChanging(this, propertyName);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItem"/> class
        /// </summary>
        [MemberNotNull(nameof(rule)), MemberNotNull(nameof(alarmInfo))]
        [MemberNotNull(nameof(category)), MemberNotNull(nameof(status))]
        protected virtual void Initialize()
        {
            category = KnownCalendarItemMarkers.CategoryNone;
            status = KnownCalendarItemMarkers.StatusUnknown;
            rule = CreateRule(ruleContainer);
            alarmInfo = CreateAlarmInfo();
            rule.TransactionStarted += OnRuleTransactionStarted;
            rule.TransactionEnded += OnRuleTransactionEnded;
            alarmInfo.TransactionStarted += OnAlarmInfoTransactionStarted;
            alarmInfo.TransactionEnded += OnAlarmInfoTransactionEnded;
        }

        /// <summary>
        /// Called when a transaction is started on the <see cref="CalendarAlarmInfo"/>
        /// associated with this calendar item.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        protected virtual void OnAlarmInfoTransactionStarted(object? sender, EventArgs e)
        {
            StartTransaction();
        }

        /// <summary>
        /// Called when a transaction is started on the <see cref="RepeatPatternRule"/>
        /// associated with this calendar item.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        protected virtual void OnRuleTransactionStarted(object? sender, EventArgs e)
        {
            StartTransaction();
        }

        /// <inheritdoc/>
        protected override void OnTransactionStarted()
        {
            base.OnTransactionStarted();
            Document?.Items.RaiseItemTransactionStarted(this);
        }

        /// <inheritdoc/>
        protected override void OnTransactionEnded()
        {
            base.OnTransactionEnded();
            Document?.Items.RaiseItemTransactionEnded(this);
        }

        /// <summary>
        /// Creates a new instance of <see cref="CalendarAlarmInfo"/>. This method can be overridden
        /// in derived classes to provide a custom implementation of <see cref="CalendarAlarmInfo"/>.
        /// </summary>
        /// <returns>A new instance of <see cref="CalendarAlarmInfo"/>.</returns>
        protected virtual CalendarAlarmInfo CreateAlarmInfo()
        {
            return new CalendarAlarmInfo();
        }
    }

    /// <summary>
    /// Represents the start dates for a <see cref="CalendarItem"/> based on its repeat pattern rule.
    /// </summary>
    public struct CalendarItemStartDates
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItemStartDates"/> struct
        /// with the specified calendar item and a collection of start dates.
        /// </summary>
        /// <param name="startDates">The collection of start dates.</param>
        /// <param name="calendarItem">The calendar item.</param>
        public CalendarItemStartDates(CalendarItem calendarItem, DateOnly[] startDates)
        {
            StartDates = startDates;
            Item = calendarItem;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItemStartDates"/>
        /// struct with an empty collection of start dates.
        /// </summary>
        /// <param name="calendarItem">The calendar item.</param>
        public CalendarItemStartDates(CalendarItem calendarItem)
        {
            StartDates = Array.Empty<DateOnly>();
            Item = calendarItem;
        }

        /// <summary>
        /// Gets the collection of start dates that match the repeat pattern within the specified range.
        /// </summary>
        public DateOnly[] StartDates { get; set; }

        /// <summary>
        /// Gets the calendar item associated with the start dates.
        /// </summary>
        public CalendarItem Item { get; set; }
    }

    /// <summary>
    /// Represents a single instance of a <see cref="CalendarItem"/> with its corresponding start date.
    /// </summary>
    public readonly struct CalendarItemInstance : IEquatable<CalendarItemInstance>
    {
        private readonly ObjectUniqueId changeToken;
        private readonly int hashCode;

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItemInstance"/> struct
        /// with the specified calendar item and start date.
        /// </summary>
        /// <param name="item">The calendar item.</param>
        /// <param name="startDate">The start date of the calendar item instance.</param>
        public CalendarItemInstance(CalendarItem item, DateOnly startDate)
        {
            Item = item;
            StartDate = startDate;
            changeToken = Item.ChangeToken;
            hashCode = HashCode.Combine(Item.GetHashCode(), StartDate.GetHashCode());
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CalendarItemInstance"/> struct
        /// with the specified calendar item and start date.
        /// </summary>
        /// <param name="item">The calendar item.</param>
        /// <param name="startDate">The start date of the calendar item instance.</param>
        public CalendarItemInstance(CalendarItem item, DateTime startDate)
            : this(item, DateOnly.FromDateTime(startDate))
        {
        }

        /// <summary>
        /// Gets the title of the calendar item instance.
        /// </summary>
        public string? Title
        {
            get
            {
                return Item.Text;
            }
        }

        /// <summary>
        /// Gets the description of the calendar item instance.
        /// </summary>
        public string? Description
        {
            get
            {
                return Item.Description;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the calendar item instance is still valid,
        /// which means the change token has not been renewed.
        /// </summary>
        public bool IsValid => changeToken == Item.ChangeToken;

        /// <summary>
        /// Gets the duration of the calendar item instance, which
        /// is the same as the duration of the associated <see cref="CalendarItem"/>.
        /// </summary>
        public TimeSpan Duration => Item.Duration;

        /// <summary>
        /// Gets the calendar item associated with this instance.
        /// </summary>
        public CalendarItem Item { get; }

        /// <summary>
        /// Gets the start date of the calendar item instance.
        /// </summary>
        public DateOnly StartDate { get; }

        /// <summary>
        /// Gets a value indicating whether the calendar item instance is an all-day event.
        /// </summary>
        public bool IsAllDay => Item.IsAllDay;

        /// <summary>
        /// Gets a value indicating whether the calendar item instance is repeated
        /// based on its repeat pattern rule.
        /// </summary>
        public bool IsRepeated => Item.IsRepeated;

        /// <summary>
        /// Gets the start date and time of the calendar item instance.
        /// </summary>
        public DateTime Start => StartDate.ToDateTime(Item.StartTime);

        /// <summary>
        /// Gets the end date and time of the calendar item instance.
        /// </summary>
        public DateTime End => Start + Item.Duration;

        /// <summary>
        /// Gets the start time of the calendar item instance.
        /// </summary>
        public TimeOnly StartTime => Item.StartTime;

        /// <summary>
        /// Gets the end time of the calendar item instance.
        /// </summary>
        public TimeOnly EndTime => Item.EndTime;

        /// <summary>
        /// Gets the end date of the calendar item instance.
        /// </summary>
        public DateOnly EndDate => DateOnly.FromDateTime(End);

        /// <summary>
        /// Determines whether two <see cref="CalendarItemInstance"/> instances are equal.
        /// </summary>
        /// <param name="left"> The first <see cref="CalendarItemInstance"/> to compare. </param>
        /// <param name="right"> The second <see cref="CalendarItemInstance"/> to compare. </param>
        /// <returns> <c>true</c> if the instances are equal; otherwise, <c>false</c>. </returns>
        public static bool operator ==(CalendarItemInstance left, CalendarItemInstance right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines whether two <see cref="CalendarItemInstance"/> instances are not equal.
        /// </summary>
        /// <param name="left"> The first <see cref="CalendarItemInstance"/> to compare. </param>
        /// <param name="right"> The second <see cref="CalendarItemInstance"/> to compare. </param>
        /// <returns> <c>true</c> if the instances are not equal; otherwise, <c>false</c>. </returns>
        public static bool operator !=(CalendarItemInstance left, CalendarItemInstance right)
        {
            return !left.Equals(right);
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return hashCode;
        }

        /// <inheritdoc/>
        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            if (obj is not CalendarItemInstance other)
            {
                return false;
            }

            return Equals(other);
        }

        /// <inheritdoc/>
        public bool Equals(CalendarItemInstance other)
        {
            return Item == other.Item && StartDate == other.StartDate;
        }

        /// <summary>
        /// Returns a string that represents the current <see cref="CalendarItemInstance"/>.
        /// </summary>
        /// <returns>A string that represents the current <see cref="CalendarItemInstance"/>.</returns>
        public override string ToString()
        {
            return $"{Item.Text} ({Start} - {End})";
        }
    }
}
