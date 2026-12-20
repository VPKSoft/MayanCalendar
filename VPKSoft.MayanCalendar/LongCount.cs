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

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace VPKSoft.MayanCalendar;

/// <summary>
/// A Maya Long Count date: the number of each period. The Long Count counts the days since the creation date
/// 0.0.0.0.0 (written 13.0.0.0.0 by the Maya), 11 August 3114 BCE in the proleptic Gregorian calendar with the GMT
/// correlation. That count is called the "day number" here.
/// </summary>
/// <remarks>
/// Besides the five classic periods (b'ak'tun, k'atun, tun, winal and k'in) the higher periods piktun, kalabtun,
/// k'inchiltun and alautun (Mayanist inventions) are supported. The static members are the functions and the data of
/// the <c>LongCount</c> module of the npm package.
/// </remarks>
public readonly record struct LongCount
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LongCount"/> struct with the five classic periods.
    /// </summary>
    /// <param name="baktun">The b'ak'tun.</param>
    /// <param name="katun">The k'atun.</param>
    /// <param name="tun">The tun.</param>
    /// <param name="winal">The winal.</param>
    /// <param name="kin">The k'in.</param>
    public LongCount(int baktun, int katun, int tun, int winal, int kin)
    {
        Baktun = baktun;
        Katun = katun;
        Tun = tun;
        Winal = winal;
        Kin = kin;
    }

    /// <summary>Gets the k'in (0-19).</summary>
    public int Kin { get; init; }

    /// <summary>Gets the winal (0-17).</summary>
    public int Winal { get; init; }

    /// <summary>Gets the tun (0-19).</summary>
    public int Tun { get; init; }

    /// <summary>Gets the k'atun (0-19).</summary>
    public int Katun { get; init; }

    /// <summary>Gets the b'ak'tun (0-19).</summary>
    public int Baktun { get; init; }

    /// <summary>Gets the piktun (0-19).</summary>
    public int Piktun { get; init; }

    /// <summary>Gets the kalabtun (0-19).</summary>
    public int Kalabtun { get; init; }

    /// <summary>Gets the k'inchiltun (0-19).</summary>
    public int Kinchiltun { get; init; }

    /// <summary>Gets the alautun (0-19).</summary>
    public int Alautun { get; init; }

    /// <summary>
    /// Gets the number of the given period.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <returns>The number of the period.</returns>
    public int this[LongCountPeriod period] => period switch
    {
        LongCountPeriod.Kin => Kin,
        LongCountPeriod.Winal => Winal,
        LongCountPeriod.Tun => Tun,
        LongCountPeriod.Katun => Katun,
        LongCountPeriod.Baktun => Baktun,
        LongCountPeriod.Piktun => Piktun,
        LongCountPeriod.Kalabtun => Kalabtun,
        LongCountPeriod.Kinchiltun => Kinchiltun,
        LongCountPeriod.Alautun => Alautun,
        _ => throw new ArgumentOutOfRangeException(nameof(period)),
    };

    /// <summary>
    /// Gets a copy of this Long Count with the number of the given period replaced.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="value">The new number of the period.</param>
    /// <returns>The new Long Count.</returns>
    public LongCount With(LongCountPeriod period, int value) => period switch
    {
        LongCountPeriod.Kin => this with { Kin = value },
        LongCountPeriod.Winal => this with { Winal = value },
        LongCountPeriod.Tun => this with { Tun = value },
        LongCountPeriod.Katun => this with { Katun = value },
        LongCountPeriod.Baktun => this with { Baktun = value },
        LongCountPeriod.Piktun => this with { Piktun = value },
        LongCountPeriod.Kalabtun => this with { Kalabtun = value },
        LongCountPeriod.Kinchiltun => this with { Kinchiltun = value },
        LongCountPeriod.Alautun => this with { Alautun = value },
        _ => throw new ArgumentOutOfRangeException(nameof(period)),
    };

    /// <summary>
    /// The number of days in each Long Count period.
    /// </summary>
    public static IReadOnlyDictionary<LongCountPeriod, long> PeriodDays { get; } =
        new Dictionary<LongCountPeriod, long>
        {
            [LongCountPeriod.Kin] = 1,
            [LongCountPeriod.Winal] = 20,
            [LongCountPeriod.Tun] = 360,
            [LongCountPeriod.Katun] = 7_200,
            [LongCountPeriod.Baktun] = 144_000,
            [LongCountPeriod.Piktun] = 2_880_000,
            [LongCountPeriod.Kalabtun] = 57_600_000,
            [LongCountPeriod.Kinchiltun] = 1_152_000_000,
            [LongCountPeriod.Alautun] = 23_040_000_000,
        }.AsReadOnly();

    /// <summary>
    /// The number of values of each period: a winal has 18 (0-17), the others 20 (0-19).
    /// </summary>
    public static IReadOnlyDictionary<LongCountPeriod, int> PeriodSizes { get; } =
        Names.LongCountPeriods.ToDictionary(p => p, p => p == LongCountPeriod.Winal ? 18 : 20).AsReadOnly();

    /// <summary>
    /// The largest supported day number: 19.19.19.19.19.19.19.17.19.
    /// </summary>
    public const long MaxDayNumber = 23_040_000_000L * 20 - 1;

    /// <summary>
    /// The periods of the classic (short) Long Count, from b'ak'tun down to k'in.
    /// </summary>
    public static IReadOnlyList<LongCountPeriod> ShortPeriods { get; } =
        [LongCountPeriod.Baktun, LongCountPeriod.Katun, LongCountPeriod.Tun, LongCountPeriod.Winal, LongCountPeriod.Kin];

    /// <summary>
    /// All periods from alautun down to k'in, the order they are written in.
    /// </summary>
    public static IReadOnlyList<LongCountPeriod> WrittenPeriods { get; } = Names.LongCountPeriods.Reverse().ToArray();

    /// <summary>
    /// Gets a value indicating whether the value is a supported day number (0 to <see cref="MaxDayNumber"/>).
    /// </summary>
    /// <param name="dayNumber">The number of days since 0.0.0.0.0.</param>
    /// <returns><c>true</c> if the day number is supported; otherwise <c>false</c>.</returns>
    public static bool IsValidDayNumber(long dayNumber) => dayNumber is >= 0 and <= MaxDayNumber;

    /// <summary>
    /// Throws a <see cref="MayanDateException"/> unless the value is a supported day number.
    /// </summary>
    internal static void AssertDayNumber(long dayNumber)
    {
        if (!IsValidDayNumber(dayNumber))
        {
            throw new MayanDateException(
                dayNumber < 0
                    ? "The date is before the Maya creation date 0.0.0.0.0 (13.0.0.0.0)."
                    : $"The day number must be an integer between 0 and {MaxDayNumber}.");
        }
    }

    /// <summary>
    /// Converts a day number (days since 0.0.0.0.0) to a Long Count date (<c>dayNumberToLongCount</c>).
    /// </summary>
    /// <param name="dayNumber">The number of days since 0.0.0.0.0.</param>
    /// <returns>The Long Count date.</returns>
    /// <exception cref="MayanDateException">The day number is not supported.</exception>
    public static LongCount FromDayNumber(long dayNumber)
    {
        AssertDayNumber(dayNumber);
        var result = new LongCount();
        var days = dayNumber;
        foreach (var period in WrittenPeriods)
        {
            var value = days / PeriodDays[period];
            result = result.With(period, (int)value);
            days -= value * PeriodDays[period];
        }

        return result;
    }

    /// <summary>
    /// Converts this Long Count date to a day number (<c>longCountToDayNumber</c>).
    /// </summary>
    /// <returns>The number of days since 0.0.0.0.0.</returns>
    /// <exception cref="MayanDateException">A period is out of its range.</exception>
    public long ToDayNumber()
    {
        long dayNumber = 0;
        foreach (var period in Names.LongCountPeriods)
        {
            var value = this[period];
            if (value < 0 || value >= PeriodSizes[period])
            {
                throw new MayanDateException(
                    $"The {period.ToString().ToLowerInvariant()} must be an integer between 0 and {PeriodSizes[period] - 1}.");
            }

            dayNumber += value * PeriodDays[period];
        }

        return dayNumber;
    }

    /// <summary>
    /// Gets a value indicating whether every period of this Long Count date is within its range.
    /// </summary>
    public bool IsValid
    {
        get
        {
            var self = this;
            return Names.LongCountPeriods.All(p => self[p] >= 0 && self[p] < PeriodSizes[p]);
        }
    }

    /// <summary>
    /// Parses a Long Count date written with dots, e.g. <c>13.0.0.0.0</c> or <c>1.0.0.0.0.0</c> (the last number is
    /// the k'in). Accepts 1 to 9 numbers; spaces around the numbers are ignored (<c>parseLongCount</c>).
    /// </summary>
    /// <param name="text">The text to parse.</param>
    /// <returns>The Long Count date.</returns>
    /// <exception cref="MayanDateException">The text is not a valid Long Count date.</exception>
    public static LongCount Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var parts = text.Trim().Split('.');
        if (parts.Length > WrittenPeriods.Count)
        {
            throw new MayanDateException($"Invalid Long Count date: '{text}'.");
        }

        var result = new LongCount();
        for (var i = 0; i < parts.Length; i++)
        {
            var part = parts[parts.Length - 1 - i].Trim();
            if (part.Length == 0 || !part.All(char.IsAsciiDigit) ||
                !int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
            {
                throw new MayanDateException($"Invalid Long Count date: '{text}'.");
            }

            result = result.With(Names.LongCountPeriods[i], value);
        }

        return FromDayNumber(result.ToDayNumber());
    }

    /// <summary>
    /// Tries to parse a Long Count date written with dots; see <see cref="Parse"/>.
    /// </summary>
    /// <param name="text">The text to parse.</param>
    /// <param name="result">The Long Count date if the parsing succeeded.</param>
    /// <returns><c>true</c> if the text is a valid Long Count date; otherwise <c>false</c>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? text, out LongCount result)
    {
        result = default;
        if (text is null)
        {
            return false;
        }

        try
        {
            result = Parse(text);
            return true;
        }
        catch (MayanDateException)
        {
            return false;
        }
    }

    /// <summary>
    /// Formats the Long Count date with dots (<c>formatLongCount</c>). The short form has the five classic periods
    /// (b'ak'tun to k'in) plus any higher period that is not zero; the long form has all nine periods.
    /// </summary>
    /// <param name="longForm">Whether to write all nine periods.</param>
    /// <returns>The Long Count date as text, e.g. <c>13.0.0.0.0</c>.</returns>
    public string ToString(bool longForm)
    {
        IEnumerable<LongCountPeriod> periods = WrittenPeriods;
        if (!longForm)
        {
            var firstNonZero = -1;
            for (var i = 0; i < WrittenPeriods.Count; i++)
            {
                if (this[WrittenPeriods[i]] != 0)
                {
                    firstNonZero = i;
                    break;
                }
            }

            var firstShort = WrittenPeriods.Count - ShortPeriods.Count;
            periods = WrittenPeriods.Skip(firstNonZero == -1 ? firstShort : Math.Min(firstNonZero, firstShort));
        }

        var self = this;
        return string.Join('.', periods.Select(p => self[p].ToString(CultureInfo.InvariantCulture)));
    }

    /// <summary>
    /// Formats the Long Count date with dots in the short form; see <see cref="ToString(bool)"/>.
    /// </summary>
    /// <returns>The Long Count date as text, e.g. <c>13.0.0.0.0</c>.</returns>
    public override string ToString() => ToString(false);
}
