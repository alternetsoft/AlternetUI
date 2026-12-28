using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

using Alternet.UI.Extensions;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a composite repeat pattern rule that combines daily, weekly, monthly, yearly
    /// and other repeat pattern rules.
    /// </summary>
    public partial class RepeatPatternRule : OwnedRepeatPatternRule,
        IEquatable<RepeatPatternRule>, IPropertyBagSerialize, IRepeatPatternRuleOwner
    {
        private readonly DailyRepeatPatternRule dailyRule;
        private readonly WeeklyRepeatPatternRule weeklyRule;
        private readonly MonthlyRepeatPatternRule monthlyRule;
        private readonly YearlyRepeatPatternRule yearlyRule;
        private readonly OnceRepeatPatternRule onceRule;

        private ScheduleRepeatPattern kind = ScheduleRepeatPattern.Once;
        private DateSelectionManager? excludedDates;

        /// <summary>
        /// Initializes a new instance of the <see cref="RepeatPatternRule"/> class.
        /// </summary>
        public RepeatPatternRule(IRepeatPatternRuleOwner? owner = null)
            : base(owner)
        {
            dailyRule = CreateDailyRule();
            weeklyRule = CreateWeeklyRule();
            monthlyRule = CreateMonthlyRule();
            yearlyRule = CreateYearlyRule();
            onceRule = CreateOnceRule();

            Assign(null);

            dailyRule.TransactionEnded += OnChildRulePropertyChanged;
            weeklyRule.TransactionEnded += OnChildRulePropertyChanged;
            monthlyRule.TransactionEnded += OnChildRulePropertyChanged;
            yearlyRule.TransactionEnded += OnChildRulePropertyChanged;
            onceRule.TransactionEnded += OnChildRulePropertyChanged;
        }

        /// <summary>
        /// Gets a value indicating whether the repeat pattern rule is used.
        /// (i.e., not set to <see cref="ScheduleRepeatPattern.Once"/>).
        /// </summary>
        public bool IsRepeated => Kind != ScheduleRepeatPattern.Once;

        /// <summary>
        /// Gets or sets the kind of repeat pattern represented by this composite rule.
        /// </summary>
        public virtual ScheduleRepeatPattern Kind
        {
            get => kind;
            set
            {
                SetProperty(ref kind, value, nameof(Kind));
            }
        }

        /// <summary>
        /// Gets the <see cref="DailyRepeatPatternRule"/> instance for daily recurrence settings.
        /// </summary>
        public DailyRepeatPatternRule Daily => dailyRule;

        /// <summary>
        /// Gets the <see cref="WeeklyRepeatPatternRule"/> instance for weekly recurrence settings. 
        /// </summary>
        public WeeklyRepeatPatternRule Weekly => weeklyRule;

        /// <summary>
        /// Gets the <see cref="MonthlyRepeatPatternRule"/> instance for monthly recurrence settings.
        /// </summary>
        public MonthlyRepeatPatternRule Monthly => monthlyRule;

        /// <summary>
        /// Gets the <see cref="YearlyRepeatPatternRule"/> instance for yearly recurrence settings.
        /// </summary>
        public YearlyRepeatPatternRule Yearly => yearlyRule;

        /// <summary>
        /// Gets the <see cref="OnceRepeatPatternRule"/> instance for one-time event settings.
        /// </summary>
        public OnceRepeatPatternRule Once => onceRule;

        /// <summary>
        /// Gets the list of excluded dates in the repeat pattern rule.
        /// </summary>
        public virtual IEnumerable<DateOnly> ExcludedDates
        {
            get
            {
                if (excludedDates != null)
                {
                    try
                    {
                        var result = excludedDates.SelectedDates.ToArray();
                        return result;
                    }
                    catch (Exception ex)
                    {
                        BaseObject.Nop(ex);
                        return [];
                    }
                }

                return Array.Empty<DateOnly>();
            }

            set
            {
                try
                {
                    DoInsideTransaction(() =>
                    {
                        if (value == null || !value.Any())
                        {
                            ClearExcludedDates();
                            return;
                        }

                        if (excludedDates != null)
                        {
                            excludedDates.Clear();
                        }
                        else
                        {
                            excludedDates = new DateSelectionManager();
                        }

                        excludedDates.SelectRange(value);
                    });
                }
                finally
                {
                    RaisePropertyChanged(nameof(ExcludedDates));
                }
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

            var prefix = context.Prefix;
            var propertyBag = context.PropertyBag;

            if (propertyBag == null)
                return false;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            return DoInsideTransaction<bool>(() =>
            {
                Reset();

                if (propertyBag.TryGetEnumProperty(prefix + nameof(Kind), out ScheduleRepeatPattern parsedKind))
                {
                    Kind = parsedKind;
                }

                if (propertyBag.TryGetTimeZoneProperty(prefix + nameof(TimeZone), out var timeZone))
                {
                    TimeZone = timeZone;
                }

                if (propertyBag.TryGetDateProperty(prefix + nameof(ValidFromDate), out var validFromDate))
                {
                    ValidFromDate = validFromDate;
                }

                if (propertyBag.TryGetDateProperty(prefix + nameof(ValidToDate), out var validToDate))
                {
                    ValidToDate = validToDate;
                }

                if (propertyBag.TryGetTimeProperty(prefix + nameof(StartTime), out var startTime))
                {
                    StartTime = startTime;
                }

                if (propertyBag.TryGetIntProperty(prefix + nameof(OccurrenceCount), out var occurrenceCount))
                {
                    OccurrenceCount = occurrenceCount;
                }

                if (propertyBag.TryGetTimeSpanProperty(prefix + nameof(Duration), out var duration))
                {
                    Duration = duration;
                }

                if (propertyBag.TryGetEnumProperty(
                    prefix + nameof(EndCondition),
                    out RepeatPatternEndCondition endCondition))
                {
                    EndCondition = endCondition;
                }

                if (propertyBag.HasProperty(prefix + nameof(ExcludedDates)))
                {
                    excludedDates = new DateSelectionManager();

                    excludedDates.LoadFrom(
                                new SerializableObjectContext(
                                    propertyBag,
                                    prefix + nameof(ExcludedDates)));
                }

                switch (Kind)
                {
                    case ScheduleRepeatPattern.Once:
                        return onceRule.LoadFrom(
                            new SerializableObjectContext(
                                propertyBag,
                                prefix + nameof(onceRule)));
                    case ScheduleRepeatPattern.Daily:
                        return Daily.LoadFrom(
                            new SerializableObjectContext(
                                propertyBag,
                                prefix + nameof(Daily)));
                    case ScheduleRepeatPattern.Weekly:
                        return Weekly.LoadFrom(
                            new SerializableObjectContext(
                                propertyBag,
                                prefix + nameof(Weekly)));
                    case ScheduleRepeatPattern.Monthly:
                        return Monthly.LoadFrom(
                            new SerializableObjectContext(
                                propertyBag,
                                prefix + nameof(Monthly)));
                    case ScheduleRepeatPattern.Yearly:
                        return Yearly.LoadFrom(
                            new SerializableObjectContext(
                                propertyBag,
                                prefix + nameof(Yearly)));
                }

                return true;
            });
        }

        /// <summary>
        /// Gets an array of <see cref="InstanceFieldDescriptor"/> objects that describe the fields of this object.
        /// </summary>
        public static InstanceFieldDescriptor[] Descriptors = new InstanceFieldDescriptor[]
        {
            InstanceFieldDescriptor.Create<RepeatPatternRule, string>(
                nameof(TimeZone),
                getValue: (s) => DateUtils.GetIanaTimeZoneId(s.TimeZone) ?? string.Empty,
                setValue: (s, value) => s.TimeZone = DateUtils.FromIanaTimeZoneId(value)
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, string>(
                nameof(Kind),
                getValue: (s) => s.Kind.ToString(),
                setValue: (s, value) => s.Kind = value is null ? ScheduleRepeatPattern.Once : Enum.Parse<ScheduleRepeatPattern>(value)
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, string>(
                nameof(EndCondition),
                getValue: (s) => s.EndCondition.ToString(),
                setValue: (s, value) => s.EndCondition = value is null ? RepeatPatternEndCondition.OnDate : Enum.Parse<RepeatPatternEndCondition>(value)
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, TimeOnly>(
                nameof(StartTime),
                getValue: (s) => s.StartTime,
                setValue: (s, value) => s.StartTime = value
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, TimeSpan>(
                nameof(Duration),
                getValue: (s) => s.Duration,
                setValue: (s, value) => s.Duration = value
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, DateOnly>(
                nameof(ValidFromDate),
                getValue: (s) => s.ValidFromDate,
                setValue: (s, value) => s.ValidFromDate = value
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, DateOnly>(
                nameof(ValidToDate),
                getValue: (s) => s.ValidToDate,
                setValue: (s, value) => s.ValidToDate = value
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, int>(
                nameof(OccurrenceCount),
                getValue: (s) => s.OccurrenceCount,
                setValue: (s, value) => s.OccurrenceCount = value
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, OnceRepeatPatternRule>(
                nameof(Once),
                getValue: (s) => s.Once,
                isSerialized: (s) => s.Kind == ScheduleRepeatPattern.Once
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, DailyRepeatPatternRule>(
                nameof(Daily),
                getValue: (s) => s.Daily,
                isSerialized: (s) => s.Kind == ScheduleRepeatPattern.Daily
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, WeeklyRepeatPatternRule>(
                nameof(Weekly),
                getValue: (s) => s.Weekly,
                isSerialized: (s) => s.Kind == ScheduleRepeatPattern.Weekly
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, MonthlyRepeatPatternRule>(
                nameof(Monthly),
                getValue: (s) => s.Monthly,
                isSerialized: (s) => s.Kind == ScheduleRepeatPattern.Monthly
            ),
            InstanceFieldDescriptor.Create<RepeatPatternRule, YearlyRepeatPatternRule>(
                nameof(Yearly),
                getValue: (s) => s.Yearly,
                isSerialized: (s) => s.Kind == ScheduleRepeatPattern.Yearly
            ),
         };

        /// <inheritdoc/>
        public override IEnumerable<InstanceFieldDescriptor>? GetFieldDescriptors(FieldDescriptorContext context)
        {
            return Descriptors;
        }

        /// <summary>
        /// Saves the current state of this instance
        /// to the specified <see cref="IPropertyBag"/>.
        /// </summary>
        /// <param name="context">The context to which the state will be saved.</param>
        public override bool SaveTo(ISerializableObjectContext? context)
        {
            if (context == null)
                return false;

            var prefix = context.Prefix;
            var propertyBag = context.PropertyBag;

            if (propertyBag == null)
                return false;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            propertyBag.SetStringProperty(prefix + nameof(Kind), Kind.ToString());
            propertyBag.SetTimeZoneProperty(prefix + nameof(TimeZone), TimeZone);
            propertyBag.SetTimeProperty(prefix + nameof(StartTime), StartTime);
            propertyBag.SetTimeSpanProperty(prefix + nameof(Duration), Duration);
            propertyBag.SetIntProperty(prefix + nameof(OccurrenceCount), OccurrenceCount);
            propertyBag.SetStringProperty(prefix + nameof(EndCondition), EndCondition.ToString());
            propertyBag.SetDateProperty(prefix + nameof(ValidFromDate), ValidFromDate);
            propertyBag.SetDateProperty(prefix + nameof(ValidToDate), ValidToDate);

            if (HasExcludedDates())
            {
                excludedDates?.SaveTo(new SerializableObjectContext(propertyBag, prefix + nameof(ExcludedDates)));
            }

            switch (Kind)
            {
                case ScheduleRepeatPattern.Once:
                    Once.SaveTo(new SerializableObjectContext(propertyBag, prefix + nameof(Once)));
                    break;
                case ScheduleRepeatPattern.Daily:
                    Daily.SaveTo(new SerializableObjectContext(propertyBag, prefix + nameof(Daily)));
                    break;
                case ScheduleRepeatPattern.Weekly:
                    Weekly.SaveTo(new SerializableObjectContext(propertyBag, prefix + nameof(Weekly)));
                    break;
                case ScheduleRepeatPattern.Monthly:
                    Monthly.SaveTo(new SerializableObjectContext(propertyBag, prefix + nameof(Monthly)));
                    break;
                case ScheduleRepeatPattern.Yearly:
                    Yearly.SaveTo(new SerializableObjectContext(propertyBag, prefix + nameof(Yearly)));
                    break;
            }

            return true;
        }

        /// <summary>
        /// Creates a deep copy of the current instance.
        /// </summary>
        /// <returns>A new instance that is a deep copy of the current instance.</returns>
        public virtual RepeatPatternRule Clone()
        {
            var clone = new RepeatPatternRule();
            clone.Assign(this);
            return clone;
        }

        /// <summary>
        /// Determines whether the specified object is equal
        /// to the current instance of <see cref="RepeatPatternRule"/>.
        /// </summary>
        /// <param name="obj">The object to compare with the current instance.</param>
        /// <returns><c>true</c> if the specified object is equal to the current instance;
        /// otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not RepeatPatternRule other)
            {
                return false;
            }

            return Equals(other);
        }

        /// <inheritdoc/>
        public bool Equals(RepeatPatternRule? other)
        {
            if (other == null)
            {
                return false;
            }

            return Kind == other.Kind &&
                   TimeZone?.Id == other.TimeZone?.Id &&
                   ValidFromDate == other.ValidFromDate &&
                   StartTime == other.StartTime &&
                   Duration == other.Duration &&
                   ValidToDate == other.ValidToDate &&
                   OccurrenceCount == other.OccurrenceCount &&
                   EndCondition == other.EndCondition &&
                   Once.Equals(other.Once) &&
                   Daily.Equals(other.Daily) &&
                   Weekly.Equals(other.Weekly) &&
                   Monthly.Equals(other.Monthly) &&
                   Yearly.Equals(other.Yearly) &&
                   ExcludedDates.SequenceEqual(other.ExcludedDates);
        }

        /// <summary>
        /// Assigns the values from another instance to the current instance.
        /// </summary>
        /// <param name="other">The instance from which to copy values.</param>
        /// <returns><c>true</c> if the values were successfully assigned; otherwise, <c>false</c>.
        /// When assigned value equals the current instance, the method returns <c>false</c>.</returns>
        public override bool Assign(object? other)
        {
            if (other == null)
            {
                DoInsideTransaction(() =>
                {
                    Kind = ScheduleRepeatPattern.Once;
                    var today = DateUtils.Today;
                    TimeZone = null;
                    ValidFromDate = today;
                    ValidToDate = ValidFromDate;
                    Once.StartDate = today;
                    StartTime = DateUtils.Midnight;
                    Duration = TimeSpan.FromDays(1);
                    OccurrenceCount = 1;
                    EndCondition = RepeatPatternEndCondition.OnDate;
                    Daily.Assign(null);
                    Weekly.Assign(null);
                    Monthly.Assign(null);
                    Yearly.Assign(null);
                    Once.Assign(null);
                    ClearExcludedDates();
                });

                return true;
            }

            if (other is RepeatPatternRule otherRule)
            {
                if (Equals(other))
                    return false;

                DoInsideTransaction(() =>
                {
                    ValidFromDate = otherRule.ValidFromDate;
                    TimeZone = otherRule.TimeZone;
                    StartTime = otherRule.StartTime;
                    Duration = otherRule.Duration;
                    ValidToDate = otherRule.ValidToDate;
                    OccurrenceCount = otherRule.OccurrenceCount;
                    EndCondition = otherRule.EndCondition;

                    Once.Assign(otherRule.Once);
                    Daily.Assign(otherRule.Daily);
                    Weekly.Assign(otherRule.Weekly);
                    Monthly.Assign(otherRule.Monthly);
                    Yearly.Assign(otherRule.Yearly);

                    ExcludedDates = otherRule.ExcludedDates;

                    Kind = otherRule.Kind;
                });

                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the currently selected repeat pattern rule based on the <see cref="Kind"/> property.
        /// </summary>
        /// <returns>The currently selected <see cref="OwnedRepeatPatternRule"/> instance,
        /// or <c>null</c> if no rule is selected.</returns>
        public virtual OwnedRepeatPatternRule? GetSelectedRule()
        {
            switch (Kind)
            {
                case ScheduleRepeatPattern.Once:
                    return onceRule;
                case ScheduleRepeatPattern.Daily:
                    return dailyRule;
                case ScheduleRepeatPattern.Weekly:
                    return weeklyRule;
                case ScheduleRepeatPattern.Monthly:
                    return monthlyRule;
                case ScheduleRepeatPattern.Yearly:
                    return yearlyRule;
                default:
                    return null;
            }
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return UniqueId.GetHashCode();
        }

        /// <summary>
        /// Determines whether the specified date is excluded from the repeat pattern.
        /// </summary>
        /// <param name="date">The date to check.</param>
        /// <returns><c>true</c> if the date is excluded; otherwise, <c>false</c>.</returns>
        public virtual bool IsDateExcluded(DateOnly date)
        {
            return excludedDates != null && excludedDates.IsSelected(date);
        }

        /// <summary>
        /// Clears all excluded dates from the repeat pattern.
        /// </summary>
        public virtual void ClearExcludedDates()
        {
            if (excludedDates != null)
            {
                DoInsideTransaction(() =>
                {
                    excludedDates.Clear();
                    RaisePropertyChanged(nameof(ExcludedDates));
                });
            }
        }

        /// <summary>
        /// Determines whether there are any excluded dates in the repeat pattern.
        /// </summary>
        /// <returns><c>true</c> if there are any excluded dates; otherwise, <c>false</c>.</returns>
        public virtual bool HasExcludedDates()
        {
            return excludedDates != null && excludedDates.HasAnySelected();
        }

        /// <summary>
        /// Adds a date to the list of excluded dates in the repeat pattern.
        /// </summary>
        /// <param name="date">The date to add to the list of excluded dates.</param>
        /// <returns><c>true</c> if the exclusion state of the date was changed;
        /// otherwise, <c>false</c>.</returns>
        public virtual bool AddExcludedDate(DateOnly date)
        {
            bool result = false;

            DoInsideTransaction(() =>
            {
                excludedDates ??= new DateSelectionManager();
                result = excludedDates.Select(date);

                if (result)
                {
                    RaisePropertyChanged(nameof(ExcludedDates));
                }
            });

            return result;
        }

        /// <summary>
        /// Removes a date from the list of excluded dates in the repeat pattern.
        /// </summary>
        /// <param name="date">The date to remove from the list of excluded dates.</param>
        /// <returns><c>true</c> if the exclusion state of the date was changed;
        /// otherwise, <c>false</c>.</returns>
        public virtual bool RemoveExcludedDate(DateOnly date)
        {
            if (excludedDates != null)
            {
                bool result = false;

                DoInsideTransaction(() =>
                {
                    result = excludedDates.Select(date, false);

                    if (result)
                    {
                        RaisePropertyChanged(nameof(ExcludedDates));
                    }
                });

                return result;
            }

            return false;
        }

        /// <inheritdoc/>
        public override PatternRuleGetDatesResult GetStartDates(PatternRuleGetDatesParams prm)
        {
            var rule = GetSelectedRule();

            if (rule == null)
            {
                return new PatternRuleGetDatesResult(WithoutExcludedDates(Internal()));
            }

            IEnumerable<DateOnly> WithoutExcludedDates(IEnumerable<DateOnly> dates)
            {
                if (HasExcludedDates())
                {
                    return Internal();
                }
                else
                {
                    return dates;
                }

                IEnumerable<DateOnly> Internal()
                {
                    foreach (var date in dates)
                    {
                        if (!IsDateExcluded(date))
                        {
                            yield return date;
                        }
                    }
                }
            }

            IEnumerable<DateOnly> Internal()
            {
                var minDate = prm.MinDate;
                var maxDate = prm.MaxDate;
                var startDate = ValidFromDate;
                var endDate = ValidToDate;

                DateUtils.Sort(ref minDate, ref maxDate);
                DateUtils.Sort(ref startDate, ref endDate);

                if (minDate > endDate || maxDate < startDate)
                {
                    yield break;
                }

                if (minDate > startDate)
                {
                    startDate = minDate;
                }

                if (maxDate < endDate)
                {
                    endDate = maxDate;
                }

                while (startDate <= endDate)
                {
                    yield return startDate;
                    startDate = startDate.AddDays(1);
                }
            }

            var result = rule.GetStartDates(prm);

            return new(WithoutExcludedDates(result.Dates));
        }

        /// <summary>
        /// Called when a property of any child rule changes, allowing the composite rule to respond accordingly.
        /// </summary>
        /// <param name="sender">The child rule that raised the event.</param>
        /// <param name="e">The event data.</param>
        protected virtual void OnChildRulePropertyChanged(object? sender, EventArgs e)
        {
            StartTransaction();
            EndTransaction();
        }

        /// <inheritdoc/>
        protected override bool UseGuidForUniqueId => true;

        /// <inheritdoc/>
        protected override void OnOccurrenceCountChanged()
        {
            base.OnOccurrenceCountChanged();
        }

        /// <summary>
        /// Creates a new instance of the <see cref="YearlyRepeatPatternRule"/> class.
        /// </summary>
        /// <returns>A new instance of the <see cref="YearlyRepeatPatternRule"/> class.</returns>
        protected virtual YearlyRepeatPatternRule CreateYearlyRule()
        {
            return new YearlyRepeatPatternRule(this);
        }

        /// <summary>
        /// Creates a new instance of the <see cref="OnceRepeatPatternRule"/> class.
        /// </summary>
        /// <returns>A new instance of the <see cref="OnceRepeatPatternRule"/> class.</returns>
        protected virtual OnceRepeatPatternRule CreateOnceRule()
        {
            return new OnceRepeatPatternRule(this);
        }

        /// <summary>
        /// Creates a new instance of the <see cref="MonthlyRepeatPatternRule"/> class.
        /// </summary>
        /// <returns>A new instance of the <see cref="MonthlyRepeatPatternRule"/> class.</returns>
        protected virtual MonthlyRepeatPatternRule CreateMonthlyRule()
        {
            return new MonthlyRepeatPatternRule(this);
        }

        /// <summary>
        /// Creates a new instance of the <see cref="WeeklyRepeatPatternRule"/> class.
        /// </summary>
        /// <returns>A new instance of the <see cref="WeeklyRepeatPatternRule"/> class.</returns>
        protected virtual WeeklyRepeatPatternRule CreateWeeklyRule()
        {
            return new WeeklyRepeatPatternRule(this);
        }

        /// <summary>
        /// Creates a new instance of the <see cref="DailyRepeatPatternRule"/> class.
        /// </summary>
        /// <returns>A new instance of the <see cref="DailyRepeatPatternRule"/> class.</returns>
        protected virtual DailyRepeatPatternRule CreateDailyRule()
        {
            return new DailyRepeatPatternRule(this);
        }
    }
}
