using System;
using System.Collections.Generic;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Represents a daily repeat pattern rule.
    /// </summary>
    public partial class DailyRepeatPatternRule : OwnedRepeatPatternRule, IPropertyBagSerialize
    {
        private int intervalDays = 2;
        private RepeatKind kind = RepeatKind.EveryDay;

        /// <summary>
        /// Initializes a new instance of the <see cref="DailyRepeatPatternRule"/> class with the specified owner.
        /// </summary>
        /// <param name="owner">The owner <see cref="IRepeatPatternRuleOwner"/> of this rule.</param>
        public DailyRepeatPatternRule(IRepeatPatternRuleOwner owner) : base(owner)
        {
        }

        /// <summary>
        /// Represents the kind of daily repeat pattern.
        /// </summary>
        public enum RepeatKind
        {
            /// <summary>
            /// Repeat every day (default behavior).
            /// </summary>
            EveryDay,

            /// <summary>
            /// Repeat only on even days of the month (2, 4, 6, ...).
            /// </summary>
            EvenDays,

            /// <summary>
            /// Repeat only on odd days of the month (1, 3, 5, ...).
            /// </summary>
            OddDays,

            /// <summary>
            /// Repeat every N days (uses <see cref="IntervalDays"/>).
            /// </summary>
            IntervalDays,

            /// <summary>
            /// Repeat only on weekdays (Mon–Fri).
            /// </summary>
            Weekdays,

            /// <summary>
            /// Repeat only on weekends (Sat–Sun).
            /// </summary>
            Weekends,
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
        /// Gets or sets the number of days between occurrences.
        /// Example: 1 means "every day", 2 means "every 2 days".
        /// </summary>
        public virtual int IntervalDays
        {
            get => intervalDays;
            set
            {
                if (value < 1)
                    value = 1;
                SetProperty(ref intervalDays, value, nameof(IntervalDays));
            }
        }

        /// <summary>
        /// Loads the state of this instance from the specified <see cref="ISerializableObjectContext"/>.
        /// </summary>
        /// <param name="context">The context containing the property bag and optional
        /// prefix for property names.</param>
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

            return DoInsideTransaction(() =>
            {
                Reset();

                if (propertyBag.TryGetIntProperty(prefix + nameof(IntervalDays), out var intervalDays))
                {
                    IntervalDays = intervalDays;
                }

                if (propertyBag.TryGetStringProperty(prefix + nameof(Kind), out var kindString) &&
                    Enum.TryParse(kindString, out RepeatKind kind))
                {
                    Kind = kind;
                }

                return true;
            });
        }

        /// <summary>
        /// Gets an array of <see cref="InstanceFieldDescriptor"/> objects that describe the fields of this object.
        /// </summary>
        public static InstanceFieldDescriptor[] Descriptors = new InstanceFieldDescriptor[]
        {
            InstanceFieldDescriptor.Create<DailyRepeatPatternRule, string>(
                nameof(Kind),
                getValue: (s) => s.Kind.ToString(),
                setValue: (s, value) => s.Kind = EnumUtils.ParseOrDefault(value, RepeatKind.EveryDay)
            ),
            InstanceFieldDescriptor.Create<DailyRepeatPatternRule, int>(
                nameof(IntervalDays),
                getValue: (s) => s.IntervalDays,
                setValue: (s, value) => s.IntervalDays = value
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

            propertyBag.SetIntProperty(prefix + nameof(IntervalDays), IntervalDays);
            propertyBag.SetStringProperty(prefix + nameof(Kind), Kind.ToString());

            return true;
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current
        /// instance of <see cref="DailyRepeatPatternRule"/>.
        /// </summary>
        /// <param name="obj">The object to compare with the current instance.</param>
        /// <returns><c>true</c> if the specified object is equal to the current instance;
        /// otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not DailyRepeatPatternRule other)
            {
                return false;
            }

            return IntervalDays == other.IntervalDays &&
                   Kind == other.Kind;
        }

        /// <inheritdoc/>
        public override PatternRuleGetDatesResult GetStartDates(PatternRuleGetDatesParams prm)
        {
            return GetStartDates(prm, IsDateInPattern, GetNextDate);
        }

        /// <summary>
        /// Determines whether the specified date is part of the repeat pattern.
        /// </summary>
        /// <param name="date">The date to check.</param>
        /// <returns><c>true</c> if the specified date is part of the repeat pattern;
        /// otherwise, <c>false</c>.</returns>
        protected virtual bool IsDateInPattern(DateOnly date)
        {
            switch (Kind)
            {
                case RepeatKind.EveryDay:
                    return true;
                case RepeatKind.EvenDays:
                    return date.Day % 2 == 0;
                case RepeatKind.OddDays:
                    return date.Day % 2 != 0;
                case RepeatKind.IntervalDays:
                    return true;
                case RepeatKind.Weekdays:
                    return date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday;
                case RepeatKind.Weekends:
                    return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Gets the next date in the repeat pattern after the specified date.
        /// </summary>
        /// <param name="date">The date to get the next occurrence for.</param>
        /// <returns>The next date in the repeat pattern after the specified date.</returns>
        protected virtual DateOnly GetNextDate(DateOnly date)
        {
            if (Kind == RepeatKind.IntervalDays)
                return date.AddDays(IntervalDays);
            return date.AddDays(1);
        }

        /// <summary>
        /// Assigns the values from another instance to the current instance.
        /// </summary>
        /// <param name="other">The instance from which to copy values. If <c>null</c>, default values are assigned.
        /// If the instance is not of type <see cref="DailyRepeatPatternRule"/>, no values are copied.</param>
        /// <returns><c>true</c> if the values were successfully assigned; otherwise, <c>false</c>.</returns>
        public override bool Assign(object? other)
        {
            if (other == null)
            {
                DoInsideTransaction(() =>
                {
                    IntervalDays = 1;
                    Kind = RepeatKind.EveryDay;
                });

                return true;
            }

            if (other is DailyRepeatPatternRule otherRule)
            {
                if (Equals(other))
                    return false;
                DoInsideTransaction(() =>
                {
                    IntervalDays = otherRule.IntervalDays;
                    Kind = otherRule.Kind;
                });

                return true;
            }

            return false;
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return (IntervalDays, Kind, ValidFromDate, ValidToDate, OccurrenceCount).GetHashCode();
        }
    }
}
