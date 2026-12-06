using System;
using System.Collections.Generic;
using System.Text;

#if ANDROID
using Android.Media;
using Android.App;

#endif

#if IOS || MACCATALYST
using UIKit;
#endif

namespace Alternet.UI
{
    /// <summary>
    /// Implements <see cref="ISoundFactoryHandler"/> interface for MAUI platform.
    /// </summary>
    public partial class MauiSoundFactoryHandler : DisposableObject, ISoundFactoryHandler
    {
        /// <summary>
        /// Represents settings for Android platform.
        /// </summary>
        public static class Android
        {
            /// <summary>
            /// Gets or sets a value indicating whether to use tone generator on Android platform.
            /// </summary>
            public static bool UseToneGenerator { get; set; }
        }

        /// <summary>
        /// Represents settings for iOS platform.
        /// </summary>
        public static class IOS
        {
            /// <summary>
            /// Gets or sets a value indicating whether to use notification feedback on iOS platform.
            /// </summary>
            public static bool UseNotificationFeedback { get; set; }

            /// <summary>
            /// Gets or sets a value indicating whether to play system sound on iOS platform.
            /// </summary>
            public static bool PlaySystemSound { get; set; }
        }

        /// <summary>
        /// Represents settings for Mac Catalyst platform.
        /// </summary>
        public static class MacCatalyst
        {
            /// <summary>
            /// Gets or sets a value indicating whether to use notification feedback on Mac Catalyst platform.
            /// </summary>
            public static bool UseNotificationFeedback { get; set; }

            /// <summary>
            /// Gets or sets a value indicating whether to play system sound on Mac Catalyst platform.
            /// </summary>
            public static bool PlaySystemSound { get; set; }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to ignore sound on all platforms.
        /// </summary>
        public static bool IgnoreSound { get; set; }

        /// <summary>
        /// Gets or sets a function that creates an instance of <see cref="MauiSoundFactoryHandler"/>.
        /// </summary>
        public static Func<MauiSoundFactoryHandler> CreateSoundFactoryHandler { get; set; }
            = () => new MauiSoundFactoryHandler();

        /// <inheritdoc/>
        public virtual void Bell()
        {
            MessageBeep(SystemSoundType.Beep);
        }

        /// <inheritdoc/>
        public virtual ISoundPlayerHandler CreateSoundPlayerHandler(string fileName)
        {
            return MauiSoundPlayerHandler.CreateSoundPlayerHandler(fileName);
        }

        /// <inheritdoc/>
        public virtual void MessageBeep(SystemSoundType soundType)
        {
            if (IgnoreSound)
                return;

            try
            {
#if WINDOWS
            switch (soundType)
            {
                case SystemSoundType.Asterisk:
                    SystemSounds.Asterisk.Play();
                    break;
                case SystemSoundType.Exclamation:
                    SystemSounds.Exclamation.Play();
                    break;
                case SystemSoundType.Hand:
                    SystemSounds.Hand.Play();
                    break;
                case SystemSoundType.Question:
                    SystemSounds.Question.Play();
                    break;
                default:
                    SystemSounds.Beep.Play();
                    break;
            }
#endif

#if ANDROID
                if (Android.UseToneGenerator)
                {
                    static Tone GetTone(SystemSoundType sound) =>
                        sound switch
                        {
                            SystemSoundType.Beep => Tone.PropBeep,
                            SystemSoundType.Hand => Tone.PropNack,
                            SystemSoundType.Question => Tone.PropPrompt,
                            SystemSoundType.Exclamation => Tone.PropBeep2,
                            SystemSoundType.Asterisk => Tone.PropAck,

                            _ => Tone.PropBeep
                        };

                    using var toneGenerator = new ToneGenerator(Stream.Notification, volume: 100);
                    toneGenerator.StartTone(GetTone(soundType), durationMs: 150);
                }
                else
                {
                    RingtoneType ringtoneType = soundType switch
                    {
                        SystemSoundType.Asterisk => RingtoneType.Notification,
                        SystemSoundType.Exclamation => RingtoneType.Notification,
                        SystemSoundType.Hand => RingtoneType.Alarm,
                        SystemSoundType.Question => RingtoneType.Ringtone,
                        _ => RingtoneType.Notification,
                    };

                    var notification = RingtoneManager.GetDefaultUri(ringtoneType);
                    var ringtone = RingtoneManager.GetRingtone(
                        global::Android.App.Application.Context,
                        notification);

                    ringtone?.Play();
                }
#endif

#if IOS || MACCATALYST
                static void NotificationFeedback(SystemSoundType sound)
                {
                    var generator = new UINotificationFeedbackGenerator();

                    switch (sound)
                    {
                        case SystemSoundType.Hand:
                            generator.NotificationOccurred(UINotificationFeedbackType.Error);
                            break;

                        case SystemSoundType.Question:
                        case SystemSoundType.Exclamation:
                            generator.NotificationOccurred(UINotificationFeedbackType.Warning);
                            break;

                        case SystemSoundType.Asterisk:
                        case SystemSoundType.Beep:
                            generator.NotificationOccurred(UINotificationFeedbackType.Success);
                            break;
                    }
                }

#if IOS
                if (IOS.UseNotificationFeedback)
                    NotificationFeedback(soundType);

                if (IOS.PlaySystemSound)
                    AudioToolbox.SystemSound.Vibrate.PlaySystemSound();
#endif

#if MACCATALYST
                if (MacCatalyst.UseNotificationFeedback)
                    NotificationFeedback(soundType);
                if (MacCatalyst.PlaySystemSound)
                    AudioToolbox.SystemSound.Vibrate.PlaySystemSound();
#endif

#endif
            }
            catch (Exception ex)
            {
                BaseObject.Nop(ex);
            }
        }

        /// <inheritdoc/>
        public virtual void StopSound()
        {
        }
    }
}
