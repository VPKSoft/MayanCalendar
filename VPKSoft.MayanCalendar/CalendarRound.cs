#region License
/*
MIT License

Copyright(c) 2026 Petteri Kautonen

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/
#endregion

namespace VPKSoft.MayanCalendar;

/// <summary>
/// A Tzolk'in date, e.g. 4 Ajaw.
/// </summary>
/// <param name="Number">The day number, 1-13.</param>
/// <param name="DayIndex">The index of the day name, 0 (Imix') to 19 (Ajaw).</param>
public readonly record struct TzolkinDate(int Number, int DayIndex)
{
    /// <summary>
    /// Gets the day name.
    /// </summary>
    public string Name => DayIndex is >= 0 and < 20 ? Names.TzolkinDayNames[DayIndex] : string.Empty;

    /// <summary>
    /// Gets the Tzolk'in date as text, e.g. <c>4 Ajaw</c>.
    /// </summary>
    /// <returns>The Tzolk'in date as text.</returns>
    public override string ToString() => $"{Number} {Name}";
}

/// <summary>
/// A Haab' date, e.g. 8 Kumk'u.
/// </summary>
/// <param name="Day">The day of the month, 0 (the "seating" of the month) to 19 (0 to 4 in Wayeb').</param>
/// <param name="MonthIndex">The index of the month, 0 (Pop) to 18 (Wayeb').</param>
public readonly record struct HaabDate(int Day, int MonthIndex)
{
    /// <summary>
    /// Gets the month name.
    /// </summary>
    public string Month => MonthIndex is >= 0 and < 19 ? Names.HaabMonthNames[MonthIndex] : string.Empty;

    /// <summary>
    /// Gets the Haab' date as text, e.g. <c>8 Kumk'u</c>.
    /// </summary>
    /// <returns>The Haab' date as text.</returns>
    public override string ToString() => $"{Day} {Month}";
}

/// <summary>
/// The Calendar Round: the 260-day Tzolk'in, the 365-day Haab' and the nine Lords of the Night. All of them are
/// computed from the day number (days since the creation date 0.0.0.0.0, which is 4 Ajaw 8 Kumk'u, G9).
/// </summary>
public static class CalendarRound
{
    /// <summary>
    /// The position of the creation date in the Haab': 8 Kumk'u is day 17 * 20 + 8 of the year.
    /// </summary>
    private const int HaabEpoch = 17 * 20 + 8;

    /// <summary>
    /// The modulo that is never negative.
    /// </summary>
    internal static long Mod(long value, long divisor) => ((value % divisor) + divisor) % divisor;

    /// <summary>
    /// Gets the Tzolk'in date of a day number.
    /// </summary>
    /// <param name="dayNumber">The number of days since 0.0.0.0.0.</param>
    /// <returns>The Tzolk'in date.</returns>
    /// <exception cref="MayanDateException">The day number is not supported.</exception>
    public static TzolkinDate Tzolkin(long dayNumber)
    {
        LongCount.AssertDayNumber(dayNumber);
        return new TzolkinDate((int)Mod(dayNumber + 3, 13) + 1, (int)Mod(dayNumber + 19, 20));
    }

    /// <summary>
    /// Gets the Haab' date of a day number.
    /// </summary>
    /// <param name="dayNumber">The number of days since 0.0.0.0.0.</param>
    /// <returns>The Haab' date.</returns>
    /// <exception cref="MayanDateException">The day number is not supported.</exception>
    public static HaabDate Haab(long dayNumber)
    {
        LongCount.AssertDayNumber(dayNumber);
        var position = (int)Mod(dayNumber + HaabEpoch, 365);
        return new HaabDate(position % 20, position / 20);
    }

    /// <summary>
    /// Gets the Lord of the Night (G1-G9) of a day number as a number 1-9.
    /// </summary>
    /// <param name="dayNumber">The number of days since 0.0.0.0.0.</param>
    /// <returns>The Lord of the Night, 1-9.</returns>
    /// <exception cref="MayanDateException">The day number is not supported.</exception>
    public static int LordOfTheNight(long dayNumber)
    {
        LongCount.AssertDayNumber(dayNumber);
        return (int)Mod(dayNumber - 1, 9) + 1;
    }

    /// <summary>
    /// Gets the position (0-259) of a Tzolk'in date in the 260-day cycle that starts with 1 Imix'.
    /// </summary>
    /// <param name="number">The Tzolk'in day number, 1-13.</param>
    /// <param name="dayIndex">The index of the Tzolk'in day name, 0-19.</param>
    /// <returns>The position in the 260-day cycle.</returns>
    /// <exception cref="MayanDateException">The number or the day index is out of range.</exception>
    public static int TzolkinPosition(int number, int dayIndex)
    {
        if (number is < 1 or > 13)
        {
            throw new MayanDateException("The Tzolk'in number must be between 1 and 13.");
        }

        if (dayIndex is < 0 or > 19)
        {
            throw new MayanDateException("The Tzolk'in day index must be between 0 and 19.");
        }

        // The position p satisfies p ≡ number - 1 (mod 13) and p ≡ dayIndex (mod 20); 40 ≡ 1 (mod 13), 40 ≡ 0 (mod 20).
        return (int)Mod(dayIndex + 40 * Mod(number - 1 - dayIndex, 13), 260);
    }

    /// <summary>
    /// Gets the position (0-259) of a Tzolk'in date in the 260-day cycle that starts with 1 Imix'.
    /// </summary>
    /// <param name="tzolkin">The Tzolk'in date.</param>
    /// <returns>The position in the 260-day cycle.</returns>
    /// <exception cref="MayanDateException">The number or the day index is out of range.</exception>
    public static int TzolkinPosition(TzolkinDate tzolkin) => TzolkinPosition(tzolkin.Number, tzolkin.DayIndex);

    /// <summary>
    /// Finds the first day number at or after <paramref name="from"/> with the given Tzolk'in and Haab' dates, or
    /// <c>null</c> when the combination never occurs (only a quarter of the combinations exist in the Calendar Round of
    /// 18 980 days).
    /// </summary>
    /// <param name="from">The day number to start the search from.</param>
    /// <param name="tzolkin">The Tzolk'in date.</param>
    /// <param name="haab">The Haab' date.</param>
    /// <returns>The day number, or <c>null</c> if the combination does not exist.</returns>
    /// <exception cref="MayanDateException">An argument is out of range.</exception>
    public static long? FindCalendarRound(long from, TzolkinDate tzolkin, HaabDate haab)
    {
        LongCount.AssertDayNumber(from);
        var (day, monthIndex) = haab;
        if (monthIndex is < 0 or > 18)
        {
            throw new MayanDateException("The Haab' month index must be between 0 and 18.");
        }

        if (day < 0 || day > (monthIndex == 18 ? 4 : 19))
        {
            throw new MayanDateException("The Haab' day is out of range.");
        }

        var tzolkinTarget = TzolkinPosition(tzolkin);
        var haabTarget = monthIndex * 20 + day;

        // Walk the Haab' matches (every 365 days) until the Tzolk'in matches too: at most 52 steps.
        var firstHaab = from + Mod(haabTarget - HaabEpoch - from, 365);
        for (var step = 0; step < 52; step++)
        {
            var candidate = firstHaab + step * 365L;
            if (!LongCount.IsValidDayNumber(candidate))
            {
                return null;
            }

            if (TzolkinPosition(Tzolkin(candidate)) == tzolkinTarget)
            {
                return candidate;
            }
        }

        return null;
    }
}
