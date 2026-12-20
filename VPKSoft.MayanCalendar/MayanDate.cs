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

using Round = VPKSoft.MayanCalendar.CalendarRound;

namespace VPKSoft.MayanCalendar;

/// <summary>
/// An immutable Maya date: a day number (days since the creation date 0.0.0.0.0) and the correlation (the Julian Day
/// Number of 0.0.0.0.0) used to convert it to and from western calendars.
/// </summary>
/// <example>
/// <code>
/// var date = MayanDate.FromLongCount("13.0.0.0.0");
/// date.Gregorian;     // 2012-12-21
/// date.CalendarRound; // "4 Ajaw 3 K'ank'in"
/// </code>
/// </example>
public sealed class MayanDate : IEquatable<MayanDate>, IComparable<MayanDate>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MayanDate"/> class from a day number.
    /// </summary>
    /// <param name="dayNumber">The number of days since 0.0.0.0.0.</param>
    /// <param name="correlation">The Julian Day Number of 0.0.0.0.0; the GMT correlation (584283) by default.</param>
    /// <exception cref="MayanDateException">The day number or the correlation is invalid.</exception>
    public MayanDate(long dayNumber, long correlation = Correlations.Gmt)
    {
        LongCount.AssertDayNumber(dayNumber);
        if (correlation < 0)
        {
            throw new MayanDateException("The correlation must be a non-negative integer Julian Day Number.");
        }

        DayNumber = dayNumber;
        Correlation = correlation;
    }

    /// <summary>
    /// Gets the number of days since the creation date 0.0.0.0.0.
    /// </summary>
    public long DayNumber { get; }

    /// <summary>
    /// Gets the Julian Day Number of the creation date 0.0.0.0.0 (the correlation constant).
    /// </summary>
    public long Correlation { get; }

    /// <summary>
    /// Creates a Maya date from a Long Count date.
    /// </summary>
    /// <param name="longCount">The Long Count date.</param>
    /// <param name="correlation">The Julian Day Number of 0.0.0.0.0.</param>
    /// <returns>The Maya date.</returns>
    /// <exception cref="MayanDateException">A period is out of its range.</exception>
    public static MayanDate FromLongCount(LongCount longCount, long correlation = Correlations.Gmt) =>
        new(longCount.ToDayNumber(), correlation);

    /// <summary>
    /// Creates a Maya date from a Long Count date written with dots, such as <c>13.0.0.0.0</c>.
    /// </summary>
    /// <param name="longCount">The Long Count date as text.</param>
    /// <param name="correlation">The Julian Day Number of 0.0.0.0.0.</param>
    /// <returns>The Maya date.</returns>
    /// <exception cref="MayanDateException">The text is not a valid Long Count date.</exception>
    public static MayanDate FromLongCount(string longCount, long correlation = Correlations.Gmt) =>
        FromLongCount(LongCount.Parse(longCount), correlation);

    /// <summary>
    /// Creates a Maya date from a Julian Day Number.
    /// </summary>
    /// <param name="jdn">The Julian Day Number.</param>
    /// <param name="correlation">The Julian Day Number of 0.0.0.0.0.</param>
    /// <returns>The Maya date.</returns>
    /// <exception cref="MayanDateException">The date is before 0.0.0.0.0 or after the largest supported date.</exception>
    public static MayanDate FromJdn(long jdn, long correlation = Correlations.Gmt) =>
        new(jdn - correlation, correlation);

    /// <summary>
    /// Creates a Maya date from a proleptic Gregorian (or Julian) calendar date; the year is astronomical.
    /// </summary>
    /// <param name="date">The calendar date.</param>
    /// <param name="correlation">The Julian Day Number of 0.0.0.0.0.</param>
    /// <param name="calendar">The calendar of the date.</param>
    /// <returns>The Maya date.</returns>
    /// <exception cref="MayanDateException">The date is invalid or out of the supported range.</exception>
    public static MayanDate FromCalendarDate(CalendarDate date, long correlation = Correlations.Gmt,
        WesternCalendar calendar = WesternCalendar.Gregorian) =>
        FromJdn(WesternCalendars.CalendarDateToJdn(date, calendar), correlation);

    /// <summary>
    /// Creates a Maya date from a <see cref="DateOnly"/>.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="correlation">The Julian Day Number of 0.0.0.0.0.</param>
    /// <returns>The Maya date.</returns>
    public static MayanDate FromDate(DateOnly date, long correlation = Correlations.Gmt) =>
        FromCalendarDate(CalendarDate.FromDateOnly(date), correlation);

    /// <summary>
    /// Creates a Maya date from the date part of a <see cref="DateTime"/> (the time and the kind are ignored).
    /// </summary>
    /// <param name="dateTime">The date and time.</param>
    /// <param name="correlation">The Julian Day Number of 0.0.0.0.0.</param>
    /// <returns>The Maya date.</returns>
    public static MayanDate FromDateTime(DateTime dateTime, long correlation = Correlations.Gmt) =>
        FromDate(DateOnly.FromDateTime(dateTime), correlation);

    /// <summary>
    /// Gets today's Maya date (by the local time).
    /// </summary>
    /// <param name="correlation">The Julian Day Number of 0.0.0.0.0.</param>
    /// <returns>The Maya date of today.</returns>
    public static MayanDate Today(long correlation = Correlations.Gmt) => FromDateTime(DateTime.Now, correlation);

    /// <summary>
    /// Gets the Long Count date.
    /// </summary>
    public LongCount LongCount => LongCount.FromDayNumber(DayNumber);

    /// <summary>
    /// Gets the Julian Day Number.
    /// </summary>
    public long Jdn => DayNumber + Correlation;

    /// <summary>
    /// Gets the Tzolk'in date.
    /// </summary>
    public TzolkinDate Tzolkin => Round.Tzolkin(DayNumber);

    /// <summary>
    /// Gets the Haab' date.
    /// </summary>
    public HaabDate Haab => Round.Haab(DayNumber);

    /// <summary>
    /// Gets the Lord of the Night as a number 1-9 (G1-G9).
    /// </summary>
    public int LordOfTheNight => Round.LordOfTheNight(DayNumber);

    /// <summary>
    /// Gets the Calendar Round as text, e.g. <c>4 Ajaw 8 Kumk'u</c>.
    /// </summary>
    public string CalendarRound => $"{Tzolkin} {Haab}";

    /// <summary>
    /// Gets the proleptic Gregorian calendar date; the year is astronomical (0 is 1 BCE).
    /// </summary>
    public CalendarDate Gregorian => WesternCalendars.JdnToCalendarDate(Jdn, WesternCalendar.Gregorian);

    /// <summary>
    /// Gets the Julian calendar date; the year is astronomical (0 is 1 BCE).
    /// </summary>
    public CalendarDate Julian => WesternCalendars.JdnToCalendarDate(Jdn, WesternCalendar.Julian);

    /// <summary>
    /// Gets the day of the week.
    /// </summary>
    public DayOfWeek Weekday => WesternCalendars.JdnToWeekday(Jdn);

    /// <summary>
    /// Gets the name of the correlation, or <c>null</c> for a custom one.
    /// </summary>
    public string? CorrelationName => Correlations.Find(Correlation)?.Name;

    /// <summary>
    /// Gets a new date the given number of days later (or earlier, if negative).
    /// </summary>
    /// <param name="days">The number of days to add.</param>
    /// <returns>The new Maya date.</returns>
    /// <exception cref="MayanDateException">The result is out of the supported range.</exception>
    public MayanDate AddDays(long days) => new(DayNumber + days, Correlation);

    /// <summary>
    /// Gets the same Maya date with another correlation (so a different western date).
    /// </summary>
    /// <param name="correlation">The Julian Day Number of 0.0.0.0.0.</param>
    /// <returns>The new Maya date.</returns>
    public MayanDate WithCorrelation(long correlation) => new(DayNumber, correlation);

    /// <summary>
    /// Gets a value indicating whether the dates are the same day (the correlation is ignored).
    /// </summary>
    /// <param name="other">The other date.</param>
    /// <returns><c>true</c> if the dates have the same day number; otherwise <c>false</c>.</returns>
    public bool Equals(MayanDate? other) => other is not null && DayNumber == other.DayNumber;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is MayanDate other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => DayNumber.GetHashCode();

    /// <summary>
    /// Compares the day numbers of the dates (the correlation is ignored).
    /// </summary>
    /// <param name="other">The other date.</param>
    /// <returns>A negative number, zero or a positive number when this date is before, on or after the other.</returns>
    public int CompareTo(MayanDate? other) => other is null ? 1 : DayNumber.CompareTo(other.DayNumber);

    /// <summary>Determines whether two dates are the same day (the correlation is ignored).</summary>
    /// <param name="left">The first date.</param>
    /// <param name="right">The second date.</param>
    /// <returns><c>true</c> if the dates are the same day.</returns>
    public static bool operator ==(MayanDate? left, MayanDate? right) => left?.Equals(right) ?? right is null;

    /// <summary>Determines whether two dates are different days (the correlation is ignored).</summary>
    /// <param name="left">The first date.</param>
    /// <param name="right">The second date.</param>
    /// <returns><c>true</c> if the dates are different days.</returns>
    public static bool operator !=(MayanDate? left, MayanDate? right) => !(left == right);

    /// <summary>
    /// Gets the Long Count date with dots: the five classic periods (and any higher period that is not zero), or all
    /// nine periods when <paramref name="longForm"/> is <c>true</c>.
    /// </summary>
    /// <param name="longForm">Whether to write all nine periods.</param>
    /// <returns>The Long Count date as text.</returns>
    public string ToString(bool longForm) => LongCount.ToString(longForm);

    /// <summary>
    /// Gets the Long Count date with dots in the short form, e.g. <c>13.0.0.0.0</c>.
    /// </summary>
    /// <returns>The Long Count date as text.</returns>
    public override string ToString() => ToString(false);
}
