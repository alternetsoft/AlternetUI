using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Alternet.UI
{
    /// <summary>
    /// Contains static methods and properties related to enums.
    /// </summary>
    public static class EnumUtils
    {
        /// <summary>
        /// Parses the specified string representation of an enumeration value to its corresponding enum value.
        /// </summary>
        /// <typeparam name="TEnum">The type of the enumeration.</typeparam>
        /// <param name="value">The string representation of the enumeration value.</param>
        /// <param name="defaultValue">The default value to return if parsing fails.</param>
        /// <returns>The parsed enumeration value, or the default value if parsing fails.</returns>
        public static TEnum ParseOrDefault<TEnum>(string? value, TEnum defaultValue)
            where TEnum : struct, Enum
        {
            if (value is null)
                return defaultValue;
            if (Enum.TryParse<TEnum>(value, out var result))
                return result;
            return defaultValue;
        }

        /// <summary>
        /// Gets an array of values of the specified enumeration type, optionally removing the zero value.
        /// </summary>
        /// <typeparam name="TEnum">The type of the enumeration.</typeparam>
        /// <param name="removeZero">If <c>true</c>, removes the zero value from the result.</param>
        /// <returns>An array of enumeration values.</returns>
        public static TEnum[] GetEnumValues<TEnum>(bool removeZero = true)
            where TEnum : struct, Enum
        {
            var result = Enum.GetValues<TEnum>();

            if (removeZero)
            {
                result = result.Where(x => Convert.ToInt64(x) != 0).ToArray();
            }

            return result;
        }

        /// <summary>
        /// Converts the values of a specified enumeration type
        /// into a collection of <see cref="ListControlItem"/>
        /// objects.
        /// </summary>
        /// <remarks>Each <see cref="ListControlItem"/> in the returned collection
        /// has its <see cref="ListControlItem.Value"/> property set to the enumeration
        /// value and its <see cref="ListControlItem.Text"/> property set to the
        /// string representation provided by <paramref name="valueToString"/>.</remarks>
        /// <param name="enumType">The type of the enumeration to convert.
        /// Must be a valid enumeration type. If <c>null</c>, the method returns
        /// <c>null</c>.</param>
        /// <param name="valueToString">A function that converts an enumeration value
        /// to its string representation. Cannot be <c>null</c>.</param>
        /// <param name="isValueIncluded">A function that determines whether an enumeration
        /// value is included in the result collection.</param>
        /// <returns>A <see cref="BaseCollection{T}"/> containing
        /// <see cref="ListControlItem"/> objects, where each item
        /// represents a value from the specified enumeration. Returns <c>null</c>
        /// if <paramref name="enumType"/> is <c>null</c>.</returns>
        public static BaseCollection<ListControlItem>? GetEnumItemsAsListItems(
            Type? enumType,
            Func<object?, string?>? valueToString = null,
            Func<object?, bool>? isValueIncluded = null)
        {
            if (enumType is null)
                return null;

            valueToString ??= (obj) =>
            {
                return obj?.ToString();
            };

            var collection = new BaseCollection<ListControlItem>();
            var values = Enum.GetValues(enumType);
            foreach (var v in values)
            {
                if (isValueIncluded != null && !isValueIncluded(v))
                    continue;

                ListControlItem item = new();
                item.Value = v;
                item.Text = valueToString(v) ?? string.Empty;
                collection.Add(item);
            }

            return collection;
        }

        /// <summary>
        /// Converts <see cref="ModalResult"/> to <see cref="DialogResult"/>.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static DialogResult ToDialogResult(ModalResult value)
        {
            switch (value)
            {
                case ModalResult.None:
                default:
                    return DialogResult.None;
                case ModalResult.Canceled:
                    return DialogResult.Cancel;
                case ModalResult.Accepted:
                    return DialogResult.OK;
            }
        }

        /// <summary>
        /// Gets maximum value of the enum using max enum element.
        /// </summary>
        /// <typeparam name="T">Type of the enum.</typeparam>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetMaxValueUseMax<T>()
            where T : struct, Enum
        {
            var result = Enum.GetValues<T>().Max();
            return result;
        }

        /// <summary>
        /// Gets whether the specified enum value is the largest.
        /// This method uses last enum element to gets maximum value of the enum.
        /// </summary>
        /// <param name="value">Value to check.</param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsMaxValueUseLast<T>(T value)
            where T : struct, Enum
        {
            return value.Equals(EnumUtils.GetMaxValueUseLast<T>());
        }

        /// <summary>
        /// Gets maximum value of the enum using last enum element.
        /// </summary>
        /// <typeparam name="T">Type of the enum.</typeparam>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetMaxValueUseLast<T>()
            where T : struct, Enum
        {
            var enumValues = Enum.GetValues<T>();
            var result = enumValues[enumValues.Length - 1];
            return result;
        }

        /// <summary>
        /// Returns <paramref name="maxValue"/> if it's specified; otherwise uses
        /// <see cref="GetMaxValueUseLastAsInt{T}()"/> in order to obtain the result.
        /// </summary>
        /// <typeparam name="T">Type of the enum.</typeparam>
        /// <param name="maxValue">Max value in the enum.</param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetMaxValueUseLastOrDefault<T>(T? maxValue)
            where T : struct, Enum
        {
            int result;

            if (maxValue is null)
                result = EnumUtils.GetMaxValueUseLastAsInt<T>();
            else
                result = System.Convert.ToInt32(maxValue.Value);

            return result;
        }

        /// <summary>
        /// Gets maximum value of the enum as integer using last enum element.
        /// </summary>
        /// <typeparam name="T">Type of the enum.</typeparam>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetMaxValueUseLastAsInt<T>()
            where T : struct, Enum
        {
            var result = GetMaxValueUseLast<T>();
            return System.Convert.ToInt32(result);
        }

        /// <summary>
        /// Gets maximum value of the enum as integer using max enum element.
        /// </summary>
        /// <typeparam name="T">Type of the enum.</typeparam>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int GetMaxValueUseMaxAsInt<T>()
            where T : struct, Enum
        {
#pragma warning disable
            var result = Enum.GetValues(typeof(T)).Cast<int>().Max();
#pragma warning restore
            return result;
        }

        /// <summary>
        /// Returns the next value of an enum, cycling to the first value if at the end.
        /// </summary>
        public static TEnum NextValue<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            var values = Enum.GetValues<TEnum>();
            int index = Array.IndexOf(values, value);
            int nextIndex = (index + 1) % values.Length;
            return values[nextIndex];
        }

        /// <summary>
        /// Returns either the next or previous value in the enumeration, relative to the specified value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type to operate on. Must be a value type that implements Enum.</typeparam>
        /// <param name="value">The enumeration value from which to determine the next or previous value.</param>
        /// <param name="next">If <see langword="true"/>, returns the next value;
        /// if <see langword="false"/>, returns the previous value.</param>
        /// <returns>The next or previous value in the enumeration, depending on the value of <paramref name="next"/>.</returns>
        public static TEnum NextOrPreviousValue<TEnum>(TEnum value, bool next) where TEnum : struct, Enum
        {
            return next ? NextValue(value) : PreviousValue(value);
        }

        /// <summary>
        /// Returns the previous value in the specified enumeration, cycling to the last value if the input is the first
        /// value.
        /// </summary>
        /// <remarks>This method treats the enumeration as circular, so calling it with the first value
        /// returns the last value. The order of values is determined by the order in which they are defined in the
        /// enumeration.</remarks>
        /// <typeparam name="TEnum">The enumeration type for which to retrieve the previous value. Must be an enum.</typeparam>
        /// <param name="value">The current enumeration value for which to find the previous value.</param>
        /// <returns>The previous value in the enumeration of type TEnum. If the input value is the first defined value, returns
        /// the last value in the enumeration.</returns>
        public static TEnum PreviousValue<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            var values = Enum.GetValues<TEnum>();
            int index = Array.IndexOf(values, value);
            int prevIndex = (index - 1 + values.Length) % values.Length;
            return values[prevIndex];
        }
    }
}