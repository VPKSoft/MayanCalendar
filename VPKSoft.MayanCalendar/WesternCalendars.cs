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
/// A western calendar.
/// </summary>
public enum WesternCalendar
{
    /// <summary>The proleptic Gregorian calendar.</summary>
    Gregorian,

    /// <summary>The (proleptic) Julian calendar.</summary>
    Julian,
}

/// <summary>
/// An era of a western calendar year.
/// </summary>
public enum Era
{
    /// <summary>The common era (AD).</summary>
    CE,

    /// <summary>Before the common era (BC).</summary>
    BCE,
}

/// <summary>
/// A date of a western calendar.
/// </summary>
/// <param name="Year">The astronomical year: 0 is 1 BCE, -1 is 2 BCE.</param>
/// <param name="Month">The month, 1-12.</param>
/// <param name="Day">The day of the month, 1-31.</param>
public readonly record struct CalendarDate(int Year, int Month, int Day)
{
    /// <summary>
    /// Creates a calendar date from a <see cref="DateOnly"/> (a proleptic Gregorian date).
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>The calendar date.</returns>
    public static CalendarDate FromDateOnly(DateOnly date) => new(date.Year, date.Month, date.Day);

    /// <summary>
    /// Converts this proleptic Gregorian calendar date to a <see cref="DateOnly"/>.
    /// </summary>
    /// <returns>The date.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The year is not between 1 and 9999.</exception>
    public DateOnly ToDateOnly() => new(Year, Month, Day);

    /// <summary>
    /// Gets the date as text in the ISO 8601 order: <c>year-month-day</c>.
    /// </summary>
    /// <returns>The date as text.</returns>
    public override string ToString() =>
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{Year}-{Month:D2}-{Day:D2}");
}

/// <summary>
/// A year with its era: CE (common era, AD) or BCE (before common era, BC).
/// </summary>
/// <param name="Year">The year, 1 or more.</param>
/// <param name="Era">The era.</param>
public readonly record struct EraYear(int Year, Era Era);

/// <summary>
/// Conversions between the Julian Day Number (JDN) and the proleptic Gregorian and Julian calendars.
/// </summary>
/// <remarks>Years are astronomical: year 0 is 1 BCE, year -1 is 2 BCE and so on (see <see cref="ToEraYear"/>).</remarks>
public static class WesternCalendars
{
    /// <summary>
    /// Gets a value indicating whether the year is a leap year in the calendar.
    /// </summary>
    /// <param name="year">The astronomical year.</param>
    /// <param name="calendar">The calendar.</param>
    /// <returns><c>true</c> if the year is a leap year; otherwise <c>false</c>.</returns>
    public static bool IsLeapYear(int year, WesternCalendar calendar = WesternCalendar.Gregorian) =>
        calendar == WesternCalendar.Julian
            ? year % 4 == 0
            : year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);

    /// <summary>
    /// Gets the number of days in a month (1-12) of the year in the calendar.
    /// </summary>
    /// <param name="year">The astronomical year.</param>
    /// <param name="month">The month, 1-12.</param>
    /// <param name="calendar">The calendar.</param>
    /// <returns>The number of days in the month.</returns>
    public static int DaysInMonth(int year, int month, WesternCalendar calendar = WesternCalendar.Gregorian) =>
        month switch
        {
            2 => IsLeapYear(year, calendar) ? 29 : 28,
            4 or 6 or 9 or 11 => 30,
            _ => 31,
        };

    /// <summary>
    /// Gets a value indicating whether the date exists in the calendar.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="calendar">The calendar.</param>
    /// <returns><c>true</c> if the date exists; otherwise <c>false</c>.</returns>
    public static bool IsValidCalendarDate(CalendarDate date, WesternCalendar calendar = WesternCalendar.Gregorian) =>
        date.Month is >= 1 and <= 12 && date.Day >= 1 && date.Day <= DaysInMonth(date.Year, date.Month, calendar);

    /// <summary>
    /// Converts a calendar date to a Julian Day Number (the JDN of the day's noon).
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="calendar">The calendar.</param>
    /// <returns>The Julian Day Number.</returns>
    /// <exception cref="MayanDateException">The date does not exist or is before JDN 0 (1 January 4713 BCE, Julian).</exception>
    public static long CalendarDateToJdn(CalendarDate date, WesternCalendar calendar = WesternCalendar.Gregorian)
    {
        if (!IsValidCalendarDate(date, calendar))
        {
            throw new MayanDateException(
                $"Invalid {calendar.ToString().ToLowerInvariant()} date: {date.Year}-{date.Month}-{date.Day}.");
        }

        // JDN 0 is -4713-11-24 (Gregorian) and -4712-01-01 (Julian); the arithmetic below needs a non-negative y.
        if (date.Year < -4713)
        {
            throw new MayanDateException("Dates before the Julian Day Number 0 are not supported.");
        }

        long a = (14 - date.Month) / 12;
        var y = date.Year + 4800L - a;
        var m = date.Month + 12 * a - 3;
        var jdn = date.Day + (153 * m + 2) / 5 + 365 * y + y / 4;
        jdn += calendar == WesternCalendar.Julian ? -32083 : -(y / 100) + y / 400 - 32045;

        if (jdn < 0)
        {
            throw new MayanDateException("Dates before the Julian Day Number 0 are not supported.");
        }

        return jdn;
    }

    /// <summary>
    /// Converts a Julian Day Number to a calendar date.
    /// </summary>
    /// <param name="jdn">The Julian Day Number, 0 or more.</param>
    /// <param name="calendar">The calendar.</param>
    /// <returns>The calendar date.</returns>
    /// <exception cref="MayanDateException">The Julian Day Number is negative.</exception>
    public static CalendarDate JdnToCalendarDate(long jdn, WesternCalendar calendar = WesternCalendar.Gregorian)
    {
        if (jdn < 0)
        {
            throw new MayanDateException("Dates before the Julian Day Number 0 are not supported.");
        }

        // E. G. Richards, "Mapping Time" (algorithm for the Explanatory Supplement to the Astronomical Almanac).
        var f = jdn + 1401;
        if (calendar == WesternCalendar.Gregorian)
        {
            f += (4 * jdn + 274277) / 146097 * 3 / 4 - 38;
        }

        var e = 4 * f + 3;
        var g = e % 1461 / 4;
        var h = 5 * g + 2;
        var day = h % 153 / 5 + 1;
        var month = (h / 153 + 2) % 12 + 1;
        var year = e / 1461 - 4716 + (14 - month) / 12;
        return new CalendarDate((int)year, (int)month, (int)day);
    }

    /// <summary>
    /// Converts a proleptic Gregorian calendar date to a Julian Day Number.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>The Julian Day Number.</returns>
    /// <exception cref="MayanDateException">The date does not exist or is before JDN 0.</exception>
    public static long GregorianToJdn(CalendarDate date) => CalendarDateToJdn(date, WesternCalendar.Gregorian);

    /// <summary>
    /// Converts a Julian Day Number to a proleptic Gregorian calendar date.
    /// </summary>
    /// <param name="jdn">The Julian Day Number.</param>
    /// <returns>The calendar date.</returns>
    public static CalendarDate JdnToGregorian(long jdn) => JdnToCalendarDate(jdn, WesternCalendar.Gregorian);

    /// <summary>
    /// Converts a Julian calendar date to a Julian Day Number.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>The Julian Day Number.</returns>
    /// <exception cref="MayanDateException">The date does not exist or is before JDN 0.</exception>
    public static long JulianToJdn(CalendarDate date) => CalendarDateToJdn(date, WesternCalendar.Julian);

    /// <summary>
    /// Converts a Julian Day Number to a Julian calendar date.
    /// </summary>
    /// <param name="jdn">The Julian Day Number.</param>
    /// <returns>The calendar date.</returns>
    public static CalendarDate JdnToJulian(long jdn) => JdnToCalendarDate(jdn, WesternCalendar.Julian);

    /// <summary>
    /// Gets the day of the week of a Julian Day Number.
    /// </summary>
    /// <param name="jdn">The Julian Day Number.</param>
    /// <returns>The day of the week.</returns>
    public static DayOfWeek JdnToWeekday(long jdn) => (DayOfWeek)CalendarRound.Mod(jdn + 1, 7);

    /// <summary>
    /// Converts an astronomical year to a year with an era: 0 is 1 BCE, -1 is 2 BCE.
    /// </summary>
    /// <param name="year">The astronomical year.</param>
    /// <returns>The year with its era.</returns>
    public static EraYear ToEraYear(int year) => year > 0 ? new EraYear(year, Era.CE) : new EraYear(1 - year, Era.BCE);

    /// <summary>
    /// Converts a year with an era to an astronomical year: 1 BCE is 0, 2 BCE is -1.
    /// </summary>
    /// <param name="eraYear">The year with its era.</param>
    /// <returns>The astronomical year.</returns>
    public static int FromEraYear(EraYear eraYear) => eraYear.Era == Era.CE ? eraYear.Year : 1 - eraYear.Year;
}
