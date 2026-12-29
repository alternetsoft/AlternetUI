using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a weekly repeat pattern rule.
    /// </summary>
    public partial class WeeklyRepeatPatternRule : OwnedRepeatPatternRule, IPropertyBagSerialize
    {
        private int intervalWeeks = 1;
        private DaysOfWeek days;

        /// <summary>
        /// Initializes a new instance of the <see cref="WeeklyRepeatPatternRule"/> class with the specified owner.
        /// </summary>
        /// <param name="owner">The owner <see cref="IRepeatPatternRuleOwner"/> of this rule.</param>
        public WeeklyRepeatPatternRule(IRepeatPatternRuleOwner owner) : base(owner)
        {
        }

        /// <summary>
        /// Gets or sets the number of weeks between occurrences.
        /// </summary>
        public virtual int IntervalWeeks
        {
            get => intervalWeeks;
            set
            {
                if (value < 1)
                    value = 1;
                SetProperty(ref intervalWeeks, value, nameof(IntervalWeeks));
            }
        }

        /// <summary>
        /// Gets or sets the days of the week on which the event occurs.
        /// </summary>
        public virtual DaysOfWeek WeekDays
        {
            get => days;
            set
            {
                SetProperty(ref days, value, nameof(WeekDays));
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
            var prefix = context.Prefix;

            if (propertyBag == null)
                return false;

            if (prefix is not null)
                prefix += ".";
            else
                prefix = "";

            return DoInsideTransaction(() =>
            {
                Reset();

                if (propertyBag.TryGetIntProperty(prefix + nameof(IntervalWeeks), out var intervalWeeks))
                {
                    IntervalWeeks = intervalWeeks;
                }

                if (propertyBag.TryGetStringProperty(prefix + nameof(WeekDays), out var weekDaysString))
                {
                    if (Enum.TryParse<DaysOfWeek>(weekDaysString, out var weekDays))
                        WeekDays = weekDays;
                }

                return true;
            });
        }

        /// <summary>
        /// Gets an array of <see cref="InstanceFieldDescriptor"/> objects that describe the fields of this object.
        /// </summary>
        public static InstanceFieldDescriptor[] Descriptors = new InstanceFieldDescriptor[]
        {
            InstanceFieldDescriptor.Create<WeeklyRepeatPatternRule, int>(
                nameof(IntervalWeeks),
                getValue: (s) => s.IntervalWeeks,
                setValue: (s, value) => s.IntervalWeeks = value
            ),
            InstanceFieldDescriptor.Create<WeeklyRepeatPatternRule, string>(
                nameof(WeekDays),
                getValue: (s) => s.WeekDays.ToString(),
                setValue: (s, value) => s.WeekDays = EnumUtils.ParseOrDefault(value, DaysOfWeek.None)
            )
        };

        /// <inheritdoc/>
        public override IEnumerable<InstanceFieldDescriptor>? GetFieldDescriptors(FieldDescriptorContext context)
        {
            return Descriptors;
        }

        /// <summary>
        /// Saves the current state of this instance
        /// to the specified <see cref="ISerializableObjectContext"/>.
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

            propertyBag.SetIntProperty(prefix + nameof(IntervalWeeks), IntervalWeeks);
            propertyBag.SetStringProperty(prefix + nameof(WeekDays), WeekDays.ToString());

            return true;
        }

        /// <summary>
        /// Determines whether the specified object is equal to the
        /// current instance of <see cref="WeeklyRepeatPatternRule"/>.
        /// </summary>
        /// <param name="obj">The object to compare with the current instance.</param>
        /// <returns><c>true</c> if the specified object is equal to the current instance;
        /// otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not WeeklyRepeatPatternRule other)
            {
                return false;
            }

            return IntervalWeeks == other.IntervalWeeks &&
                   WeekDays == other.WeekDays;
        }

        /// <summary>
        /// Assigns the values from another instance to the current instance.
        /// </summary>
        /// <param name="other">The instance from which to copy values. If <c>null</c>, default values are assigned.
        /// If the instance is not of type <see cref="WeeklyRepeatPatternRule"/>, no values are copied.</param>
        /// <returns><c>true</c> if the values were successfully assigned; otherwise, <c>false</c>.</returns>
        public override bool Assign(object? other)
        {
            if (other == null)
            {
                DoInsideTransaction(() =>
                {
                    IntervalWeeks = 1;
                    WeekDays = DaysOfWeek.None;
                });

                return true;
            }

            if (other is WeeklyRepeatPatternRule otherRule)
            {
                if (Equals(other))
                    return false;

                DoInsideTransaction(() =>
                {
                    IntervalWeeks = otherRule.IntervalWeeks;
                    WeekDays = otherRule.WeekDays;
                });

                return true;
            }

            return false;
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return (IntervalWeeks, WeekDays, ValidFromDate, ValidToDate, OccurrenceCount).GetHashCode();
        }

        /// <inheritdoc/>
        public override PatternRuleGetDatesResult GetStartDates(PatternRuleGetDatesParams prm)
        {
            return GetSeriesDates(prm, GetDatesUnfiltered);
        }

        /// <summary>
        /// Determines whether the specified date is included in the repeat pattern based on the defined days of the week.
        /// </summary>
        /// <param name="date">The date to check.</param>
        /// <returns><c>true</c> if the date is included in the repeat pattern; otherwise, <c>false</c>.</returns>
        protected virtual bool IsDateInWeekDays(DateOnly date)
        {
            return WeekDays.HasDay(date.DayOfWeek);
        }

        /// <summary>
        /// Gets the occurrences of the repeat pattern within the specified range and up to the maximum date, 
        /// without applying any end condition or occurrence count filtering.
        /// </summary>
        /// <param name="prm">The parameters specifying the date range and maximum date.</param>
        /// <returns>An enumerable collection of unfiltered dates within the specified range.</returns>
        protected virtual PatternRuleGetDatesResult GetDatesUnfiltered(PatternRuleGetDatesParams prm)
        {
            return new(Internal());

            IEnumerable<DateOnly> Internal()
            {
                int startWeek = IWeekFormatProvider.EffectiveWeekOfYear(prm.MinDate, prm.WeekFormat);
                var startDate = IWeekFormatProvider.GetStartOfWeek(prm.MinDate.Year, startWeek, prm.WeekFormat);
                var maxDate = prm.MaxDate;

                while (startDate <= maxDate)
                {
                    for (int i = 0; i < 7; i++)
                    {
                        var weekDate = startDate.AddDays(i);

                        if (weekDate < prm.MinDate)
                            continue;
                        if (weekDate > maxDate)
                            break;

                        if (IsDateInWeekDays(weekDate))
                        {
                            yield return weekDate;
                        }
                    }

                    startDate = startDate.AddDays(7 * IntervalWeeks);
                }
            }
        }
    }
}
