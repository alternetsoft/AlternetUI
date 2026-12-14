using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Alternet.UI
{
    /// <summary>
    /// Contains static methods and properties related to <see cref="int"/>.
    /// </summary>
    public static class IntUtils
    {
        /// <summary>
        /// Attempts to convert the specified object to an integer.
        /// If the conversion is successful, returns the integer value; otherwise, returns null.
        /// </summary>
        /// <param name="value">The object to convert to an integer.</param>
        /// <returns>The integer value if the conversion is successful; otherwise, null.</returns>
        /// 
        public static int? AsInt(object? value)
        {
            switch (value)
            {
                case null:
                    return null;

                case int i:
                    return i;

                case byte b:
                    return b;

                case sbyte sb:
                    return sb;

                case short s:
                    return s;

                case ushort us:
                    return us;

                case uint ui when ui <= int.MaxValue:
                    return (int)ui;

                case long l when l >= int.MinValue && l <= int.MaxValue:
                    return (int)l;

                case ulong ul when ul <= int.MaxValue:
                    return (int)ul;

                case float f when float.IsFinite(f)
                    && f >= int.MinValue && f < 2147483648.0f:
                    return (int)f;

                case double d when double.IsFinite(d)
                    && d >= int.MinValue && d < 2147483648.0:
                    return (int)d;

                case decimal m when m >= int.MinValue && m <= int.MaxValue:
                    return (int)m;

                default:
                    return int.TryParse(value.ToString(), out int result)
                        ? result
                        : null;
            }
        }

        /// <summary>
        /// Determines whether two integers have the same evenness (both even or both odd).
        /// </summary>
        /// <param name="a">The first integer to compare.</param>
        /// <param name="b">The second integer to compare.</param>
        /// <returns><c>true</c> if both integers are either even
        /// or odd; otherwise, <c>false</c>.</returns>
        public static bool IsEqualEven(int a, int b)
        {
            return IsEven(a) == IsEven(b);
        }

        /// <summary>
        /// Determines whether the specified integer value is even.
        /// </summary>
        /// <param name="value">The integer value to check.</param>
        /// <returns><c>true</c> if the value is even; otherwise, <c>false</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsEven(int value)
        {
            return value % 2 == 0;
        }

        /// <summary>
        /// Gets an integer value as a binary string (containing 0 and 1).
        /// </summary>
        /// <param name="value">Value to convert.</param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string AsBinaryString(int value)
        {
            return Convert.ToString(value, 2).PadLeft(32, '0');
        }

        /// <summary>
        /// Sets a bit at the specified position to 1.
        /// </summary>
        /// <param name="value">Original value.</param>
        /// <param name="position">Bit position.</param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int SetBit(int value, int position)
        {
            return value |= 1 << position;
        }

        /// <summary>
        /// Sets a bit at the specified position to 0.
        /// </summary>
        /// <param name="value">Original value.</param>
        /// <param name="position">Bit position.</param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int UnsetBit(int value, int position)
        {
            return value & ~(1 << position);
        }

        /// <summary>
        /// Checks whether a bit at the specified position is equal to 1.
        /// </summary>
        /// <param name="value">Value to check.</param>
        /// <param name="position">Bit position.</param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsBitSet(int value, int position)
        {
            return (value & (1 << position)) != 0;
        }

        /// <summary>
        /// Checks whether a bit at the specified position is equal to 0.
        /// </summary>
        /// <param name="value">Value to check.</param>
        /// <param name="position">Bit position.</param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsBitUnset(int value, int position)
        {
            return !IsBitSet(value, position);
        }
    }
}
