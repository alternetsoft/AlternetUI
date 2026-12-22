using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Represents information about a calendar alarm, including its advance time,
    /// enabled state, sound settings, and snooze time.
    /// </summary>
    public partial class CalendarAlarmInfo : SerializableObject, IEquatable<CalendarAlarmInfo>
    {
        /// <summary>
        /// Gets or sets the default advance time for alarms.
        /// </summary>
        public static TimeSpan DefaultAlarmAdvance = TimeSpan.FromMinutes(5);

        /// <summary>
        /// Gets or sets the default value indicating whether the alarm should play a sound.
        /// </summary>
        public static bool DefaultPlaySound = false;

        /// <summary>
        /// Gets or sets the default sound path for alarms.
        /// </summary>
        public static string DefaultSoundPath = string.Empty;

        private TimeSpan advance = DefaultAlarmAdvance;
        private bool enabled = true;
        private bool playSound = DefaultPlaySound;
        private DateTime snoozeTime = DateTime.MinValue;
        private string? soundPath = DefaultSoundPath;

        static CalendarAlarmInfo()
        {
        }

        /// <summary>
        /// Gets or sets an advance time.
        /// </summary>
        [PropertyBag]
        public virtual TimeSpan Advance
        {
            get
            {
                return advance;
            }

            set
            {
                SetProperty(ref advance, value, nameof(Advance));
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the alarm is active.
        /// </summary>
        [PropertyBag]
        public virtual bool Enabled
        {
            get
            {
                return enabled;
            }

            set
            {
                SetProperty(ref enabled, value, nameof(Enabled));
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the alarm have to play some sound.
        /// </summary>
        [PropertyBag]
        public virtual bool PlaySound
        {
            get
            {
                return playSound;
            }

            set
            {
                SetProperty(ref playSound, value, nameof(PlaySound));
            }
        }

        /// <summary>
        /// Gets or sets an <c>CalendarAlarmInfo</c> snooze interval.
        /// </summary>
        [PropertyBag]
        public virtual DateTime SnoozeTime
        {
            get
            {
                return snoozeTime;
            }

            set
            {
                SetProperty(ref snoozeTime, value, nameof(SnoozeTime));
            }
        }

        /// <summary>
        /// Gets or sets a path and file name of sound file to play.
        /// </summary>
        [PropertyBag]
        public virtual string? SoundPath
        {
            get
            {
                return soundPath;
            }

            set
            {
                SetProperty(ref soundPath, value, nameof(SoundPath));
            }
        }

        /// <summary>
        /// Determines whether the specified object is equal
        /// to the current instance of <see cref="CalendarAlarmInfo"/>.
        /// </summary>
        /// <param name="obj">The object to compare with the current instance.</param>
        /// <returns><c>true</c> if the specified object is equal to the current instance;
        /// otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not CalendarAlarmInfo other)
            {
                return false;
            }

            return Equals(other);
        }

        /// <inheritdoc/>
        public bool Equals(CalendarAlarmInfo? other)
        {
            if (other == null)
            {
                return false;
            }

            return Advance == other.Advance &&
                   SnoozeTime == other.SnoozeTime &&
                   Enabled == other.Enabled &&
                   PlaySound == other.PlaySound &&
                   SoundPath == other.SoundPath;
        }

        /// <summary>
        /// Saves the current state of this instance
        /// to the specified <see cref="ISerializableObjectContext"/>.
        /// </summary>
        public override bool SaveTo(ISerializableObjectContext? context)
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

            propertyBag.SetBoolProperty(prefix + nameof(Enabled), Enabled);
            propertyBag.SetBoolProperty(prefix + nameof(PlaySound), PlaySound);
            propertyBag.SetStringProperty(prefix + nameof(SoundPath), SoundPath ?? string.Empty);
            propertyBag.SetDateTimeProperty(prefix + nameof(SnoozeTime), SnoozeTime);
            propertyBag.SetTimeSpanProperty(prefix + nameof(Advance), Advance);
            return true;
        }

        /// <summary>
        /// Gets an array of <see cref="InstanceFieldDescriptor"/> objects that describe the fields of this object.
        /// </summary>
        public static InstanceFieldDescriptor[] Descriptors = new InstanceFieldDescriptor[]
        {
            new (
                nameof(Enabled),
                typeof(bool),
                getValue: (s) => ((CalendarAlarmInfo)s).Enabled,
                setValue: (s, value) => ((CalendarAlarmInfo)s).Enabled = (bool?)value ?? true
            ),
            new (
                nameof(PlaySound),
                typeof(bool),
                getValue: (s) => ((CalendarAlarmInfo)s).PlaySound,
                setValue: (s, value) => ((CalendarAlarmInfo)s).PlaySound = (bool?)value ?? DefaultPlaySound
            ),
            new (
                nameof(SoundPath),
                typeof(string),
                getValue: (s) => ((CalendarAlarmInfo)s).SoundPath,
                setValue: (s, value) => ((CalendarAlarmInfo)s).SoundPath = (string?)value ?? DefaultSoundPath
            ),
            new (
                nameof(SnoozeTime),
                typeof(DateTime),
                getValue: (s) => ((CalendarAlarmInfo)s).SnoozeTime,
                setValue: (s, value) => ((CalendarAlarmInfo)s).SnoozeTime = (DateTime?)value ?? DateTime.MinValue
            ),
            new (
                nameof(Advance),
                typeof(TimeSpan),
                getValue: (s) => ((CalendarAlarmInfo)s).Advance,
                setValue: (s, value) => ((CalendarAlarmInfo)s).Advance = (TimeSpan?)value ?? DefaultAlarmAdvance
            ),
        };

        /// <inheritdoc/>
        public override IEnumerable<InstanceFieldDescriptor> GetFieldDescriptors(FieldDescriptorContext context)
        {
            return Descriptors;
        }

        /// <summary>
        /// Loads the state of this instance from the specified <see cref="ISerializableObjectContext"/>.
        /// </summary>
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

                if (propertyBag.TryGetStringProperty(prefix + nameof(SoundPath), out var textString))
                    SoundPath = textString;
                if (propertyBag.TryGetBoolProperty(prefix + nameof(Enabled), out var enabledValue))
                    Enabled = enabledValue;
                if (propertyBag.TryGetBoolProperty(prefix + nameof(PlaySound), out var playSoundValue))
                    PlaySound = playSoundValue;
                if (propertyBag.TryGetDateTimeProperty(prefix + nameof(SnoozeTime), out var snoozeTimeValue))
                    SnoozeTime = snoozeTimeValue;
                if (propertyBag.TryGetTimeSpanProperty(prefix + nameof(Advance), out var advanceValue))
                    Advance = advanceValue;

                return true;
            });
        }

        /// <summary>
        /// Copies the contents from another <c>CalendarAlarmInfo</c> object.
        /// </summary>
        /// <param name="source">Specifies <c>CalendarAlarmInfo</c> to assign.</param>
        public virtual bool Assign(CalendarAlarmInfo? source)
        {
            if (Immutable)
                return false;

            if (source == null)
            {
                Reset();
                return true;
            }

            if (Equals(source))
                return false;

            DoInsideTransaction(() =>
            {
                Advance = source.Advance;
                SnoozeTime = source.SnoozeTime;
                Enabled = source.Enabled;
                PlaySound = source.PlaySound;
                SoundPath = source.SoundPath;
            });

            return true;
        }

        /// <summary>
        /// Resets the properties of the <c>CalendarAlarmInfo</c> object to their default values.
        /// </summary>
        public virtual void Reset()
        {
            DoInsideTransaction(() =>
            {
                ResetAdvance();
                ResetEnabled();
                ResetPlaySound();
                ResetSnoozeTime();
                ResetSoundPath();
            });
        }

        /// <summary>
        /// Creates a new object that is a copy of the current object.
        /// </summary>
        /// <returns>A new instance of <c>CalendarAlarmInfo</c> that is the memberwise
        /// clone of the current <c>CalendarAlarmInfo</c> object.</returns>
        public virtual CalendarAlarmInfo Clone()
        {
            var result = Activator.CreateInstance(GetType()) as CalendarAlarmInfo;
            result ??= new CalendarAlarmInfo();
            result.Assign(this);
            return result;
        }

        /// <summary>
        /// Resets <c>Advance</c> property to the default value.
        /// </summary>
        public virtual void ResetAdvance()
        {
            Advance = DefaultAlarmAdvance;
        }

        /// <summary>
        /// Resets <c>Enabled</c> property to the default value.
        /// </summary>
        public virtual void ResetEnabled()
        {
            Enabled = true;
        }

        /// <summary>
        /// Resets <c>PlaySound</c> property to the default value.
        /// </summary>
        public virtual void ResetPlaySound()
        {
            PlaySound = DefaultPlaySound;
        }

        /// <summary>
        /// Resets <c>SnoozeTime</c> property to the default value.
        /// </summary>
        public virtual void ResetSnoozeTime()
        {
            SnoozeTime = DateTime.MinValue;
        }

        /// <summary>
        /// Resets <c>SoundPath</c> property to the default value.
        /// </summary>
        public virtual void ResetSoundPath()
        {
            SoundPath = string.Empty;
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return UniqueId.GetHashCode();
        }

        /// <inheritdoc/>
        protected override bool UseGuidForUniqueId => true;

        [Conditional("DEBUG")]
        private static void TestSaveLoad()
        {
            var instance = new CalendarAlarmInfo();

            var replaced = PathUtils.PathVariables.Replace("{DOCUMENTS}/CalendarAlarmInfo.json");

            instance.SaveToFile(replaced);

            instance.LoadFromFile(replaced);
        }
    }
}
