using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a monthly repeat pattern rule.
    /// </summary>
    public partial class MonthlyRepeatPatternRule : OwnedRepeatPatternRule, IPropertyBagSerialize
    {
        private int dayOfMonth = 1;
        private int intervalMonths = 1;
        private RepeatKind kind = RepeatKind.DayOfMonth;
        private ExtendedDayOfWeek dayOfWeek = ExtendedDayOfWeek.Day;
        private RelativeWeekday dayOfWeekIndex = RelativeWeekday.First;

        /// <summary>
        /// Initializes a new instance of the <see cref="MonthlyRepeatPatternRule"/> class with the specified owner.
        /// </summary>
        /// <param name="owner">The owner <see cref="IRepeatPatternRuleOwner"/> of this rule.</param>
        public MonthlyRepeatPatternRule(IRepeatPatternRuleOwner owner) : base(owner)
        {
        }

        /// <summary>
        /// Gets or sets the kind of monthly repeat pattern.
        /// </summary>
        public enum RepeatKind
        {
            /// <summary>
            /// Repeat on a fixed day of the month (e.g., 15th of every month).
            /// </summary>
            DayOfMonth,

            /// <summary>
            /// Repeat on a relative weekday occurrence (e.g., First Monday of every month).
            /// </summary>
            RelativeWeekday,
        }

        /// <summary>
        /// Gets or sets the kind of daily repeat pattern.
        /// </summary>
        public virtual RepeatKind Kind
        {
            get => kind;
            set
            {
                SetProperty(ref kind, value, nameof(Kind));
            }
        }

        /// <summary>
        /// Gets or sets the day of the month for recurrence.
        /// Example: 26 means "Day 26 of every month".
        /// </summary>
        public virtual int DayOfMonth
        {
            get => dayOfMonth;
            set
            {
                if (value < 1)
                    value = 1;
                if (value > 31)
                    value = 31;
                SetProperty(ref dayOfMonth, value, nameof(DayOfMonth));
            }
        }

        /// <summary>
        /// Gets or sets the interval in months between occurrences.
        /// Example: 1 means "every month", 2 means "every 2 months".
        /// </summary>
        public virtual int IntervalMonths
        {
            get => intervalMonths;
            set
            {
                if (value < 1)
                    value = 1;
                SetProperty(ref intervalMonths, value, nameof(IntervalMonths));
            }
        }

        /// <summary>
        /// Gets or sets the day of week for recurrence.
        /// Example: Sunday, Monday, etc.
        /// Used when recurrence is based on a weekday occurrence.
        /// </summary>
        public virtual ExtendedDayOfWeek DayOfWeek
        {
            get => dayOfWeek;
            set
            {
                SetProperty(ref dayOfWeek, value, nameof(DayOfWeek));
            }
        }

        /// <summary>
        /// Gets or sets the occurrence index within the month
        /// (e.g., First, Second, Third, Last).
        /// Used when recurrence is based on a weekday occurrence.
        /// </summary>
        public virtual RelativeWeekday DayOfWeekIndex
        {
            get => dayOfWeekIndex;
            set
            {
                SetProperty(ref dayOfWeekIndex, value, nameof(DayOfWeekIndex));
            }
        }

        /// <summary>
        /// Loads the state of this instance from the specified <see cref="ISerializableObjectContext"/>.
        /// </summary>
        /// <param name="context">The context from which to load the state.</param>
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

                if (propertyBag.TryGetIntProperty(prefix + nameof(DayOfMonth), out var dayOfMonth))
                {
                    DayOfMonth = dayOfMonth;
                }

                if (propertyBag.TryGetIntProperty(prefix + nameof(IntervalMonths), out var intervalMonths))
                {
                    IntervalMonths = intervalMonths;
                }

                if (propertyBag.TryGetStringProperty(prefix + nameof(Kind), out var kindString) &&
                    Enum.TryParse(kindString, out RepeatKind kind))
                {
                    Kind = kind;
                }

                if (propertyBag.TryGetStringProperty(prefix + nameof(DayOfWeek), out var dayOfWeekString) &&
                    Enum.TryParse(dayOfWeekString, out ExtendedDayOfWeek dayOfWeek))
                {
                    DayOfWeek = dayOfWeek;
                }

                if (propertyBag.TryGetStringProperty(prefix + nameof(DayOfWeekIndex), out var dayOfWeekIndexString) &&
                    Enum.TryParse(dayOfWeekIndexString, out RelativeWeekday dayOfWeekIndex))
                {
                    DayOfWeekIndex = dayOfWeekIndex;
                }

                return true;
            });
        }

        /// <summary>
        /// Gets an array of <see cref="InstanceFieldDescriptor"/> objects that describe the fields of this object.
        /// </summary>
        public static InstanceFieldDescriptor[] Descriptors = new InstanceFieldDescriptor[]
        {
            InstanceFieldDescriptor.Create<MonthlyRepeatPatternRule, string>(
                nameof(Kind),
                getValue: (s) => s.Kind.ToString(),
                setValue: (s, value) => s.Kind = EnumUtils.ParseOrDefault(value, RepeatKind.DayOfMonth)
            ),
            InstanceFieldDescriptor.Create<MonthlyRepeatPatternRule, int>(
                nameof(DayOfMonth),
                getValue: (s) => s.DayOfMonth,
                setValue: (s, value) => s.DayOfMonth = value
            ),
            InstanceFieldDescriptor.Create<MonthlyRepeatPatternRule, int>(
                nameof(IntervalMonths),
                getValue: (s) => s.IntervalMonths,
                setValue: (s, value) => s.IntervalMonths = value
            ),
            InstanceFieldDescriptor.Create<MonthlyRepeatPatternRule, string>(
                nameof(DayOfWeek),
                getValue: (s) => s.DayOfWeek.ToString(),
                setValue: (s, value) => s.DayOfWeek = EnumUtils.ParseOrDefault(value, ExtendedDayOfWeek.Day)
            ),
            InstanceFieldDescriptor.Create<MonthlyRepeatPatternRule, string>(
                nameof(DayOfWeekIndex),
                getValue: (s) => s.DayOfWeekIndex.ToString(),
                setValue: (s, value) => s.DayOfWeekIndex = EnumUtils.ParseOrDefault(value, RelativeWeekday.First)
            )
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

            var propertyBag = context.PropertyBag;
            var prefix = context.Prefix;

            if (propertyBag == null)
                return false;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            propertyBag.SetIntProperty(prefix + nameof(DayOfMonth), DayOfMonth);
            propertyBag.SetIntProperty(prefix + nameof(IntervalMonths), IntervalMonths);
            propertyBag.SetStringProperty(prefix + nameof(Kind), Kind.ToString());
            propertyBag.SetStringProperty(prefix + nameof(DayOfWeek), DayOfWeek.ToString());
            propertyBag.SetStringProperty(prefix + nameof(DayOfWeekIndex), DayOfWeekIndex.ToString());

            return true;
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current
        /// instance of <see cref="MonthlyRepeatPatternRule"/>.
        /// </summary>
        /// <param name="obj">The object to compare with the current instance.</param>
        /// <returns><c>true</c> if the specified object is equal to the current instance;
        /// otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not MonthlyRepeatPatternRule other)
            {
                return false;
            }

            return IntervalMonths == other.IntervalMonths &&
                   DayOfWeek == other.DayOfWeek &&
                   DayOfMonth == other.DayOfMonth &&
                   DayOfWeekIndex == other.DayOfWeekIndex &&
                   Kind == other.Kind;
        }

        /// <summary>
        /// Assigns the values from another <see cref="BaseRepeatPatternRule"/> instance to the current instance.
        /// </summary>
        /// <param name="other">The instance from which to copy values. If <c>null</c>, default values are assigned.
        /// If the instance is not of type <see cref="MonthlyRepeatPatternRule"/>, no values are copied.</param>
        /// <returns><c>true</c> if the values were successfully assigned; otherwise, <c>false</c>.</returns>
        public override bool Assign(object? other)
        {
            if (other == null)
            {
                DoInsideTransaction(() =>
                {
                    IntervalMonths = 1;
                    DayOfWeek = ExtendedDayOfWeek.Day;
                    DayOfMonth = 1;
                    DayOfWeekIndex = RelativeWeekday.First;
                    Kind = RepeatKind.DayOfMonth;
                });

                return true;
            }

            if (other is MonthlyRepeatPatternRule otherRule)
            {
                if (Equals(other))
                    return false;

                DoInsideTransaction(() =>
                {
                    IntervalMonths = otherRule.IntervalMonths;
                    DayOfWeek = otherRule.DayOfWeek;
                    DayOfMonth = otherRule.DayOfMonth;
                    DayOfWeekIndex = otherRule.DayOfWeekIndex;
                    Kind = otherRule.Kind;
                });

                return true;
            }

            return false;
        }

        /// <inheritdoc/>
        public override PatternRuleGetDatesResult GetStartDates(PatternRuleGetDatesParams prm)
        {
            return GetSeriesDates(prm, GetDatesUnfiltered);
        }

        /// <summary>
        /// Gets the date for the specified year based on the yearly repeat pattern.
        /// </summary>
        /// <param name="year">The year for which to get the date.</param>
        /// <param name="month">The month for which to get the date.</param>
        /// <returns>The calculated date, or <c>null</c> if the date is invalid.</returns>
        public virtual DateOnly[]? GetSeriesDates(int year, CalendarMonth month)
        {
            if (Kind == RepeatKind.DayOfMonth)
            {
                if (DayOfMonth < 1 || DayOfMonth > DateUtils.GetDaysInMonth(year, month))
                    return null;
                return [new DateOnly(year, (int)month, DayOfMonth)];
            }
            else if (Kind == RepeatKind.RelativeWeekday)
            {
                var relativeWeekday = new RelativeWeekdayOfMonth(DayOfWeekIndex, DayOfWeek, month);
                return relativeWeekday.GetDates(year);
            }

            return null;
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            var s = (IntervalMonths, DayOfWeek, DayOfMonth, DayOfWeekIndex, Kind, ValidFromDate, ValidToDate, OccurrenceCount);
            return s.GetHashCode();
        }

        /// <summary>
        /// Gets the occurrences of the repeat pattern within the specified range and up to the maximum date, 
        /// without applying any end condition or occurrence count filtering.
        /// </summary>
        /// <returns>An enumerable collection of unfiltered dates within the specified range.</returns>
        protected virtual PatternRuleGetDatesResult GetDatesUnfiltered(PatternRuleGetDatesParams prm)
        {
            return new(Internal());

            IEnumerable<DateOnly> Internal()
            {
                var start = new DateOnly(prm.MinDate.Year, prm.MinDate.Month, 1);
                var end = prm.MaxDate;

                for (var date = start; date <= end; date = date.AddMonths(IntervalMonths))
                {
                    DateOnly[]? occurrenceDates = GetSeriesDates(date.Year, (CalendarMonth)date.Month);

                    if (occurrenceDates is null)
                        continue;

                    foreach (var d in occurrenceDates)
                    {
                        if (d < prm.MinDate)
                            continue;
                        if (d > prm.MaxDate)
                            break;
                        yield return d;
                    }
                }
            }
        }
    }
}
