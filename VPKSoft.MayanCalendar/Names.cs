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
/// A Long Count period, from the smallest (k'in, one day) to the largest (alautun).
/// </summary>
public enum LongCountPeriod
{
    /// <summary>The k'in: one day.</summary>
    Kin,

    /// <summary>The winal (uinal): 20 days.</summary>
    Winal,

    /// <summary>The tun: 18 winals, 360 days.</summary>
    Tun,

    /// <summary>The k'atun: 20 tuns, 7 200 days.</summary>
    Katun,

    /// <summary>The b'ak'tun: 20 k'atuns, 144 000 days.</summary>
    Baktun,

    /// <summary>The piktun: 20 b'ak'tuns (a Mayanist invention).</summary>
    Piktun,

    /// <summary>The kalabtun: 20 piktuns (a Mayanist invention).</summary>
    Kalabtun,

    /// <summary>The k'inchiltun: 20 kalabtuns (a Mayanist invention).</summary>
    Kinchiltun,

    /// <summary>The alautun: 20 k'inchiltuns (a Mayanist invention).</summary>
    Alautun,
}

/// <summary>
/// The names used by the Maya calendar, in the modern orthography (Academia de Lenguas Mayas de Guatemala) that the
/// English Wikipedia uses. The names are not translated: they are the same in every language.
/// </summary>
public static class Names
{
    /// <summary>
    /// The 20 day names of the Tzolk'in, from Imix' (index 0) to Ajaw (index 19).
    /// </summary>
    public static IReadOnlyList<string> TzolkinDayNames { get; } =
    [
        "Imix'", "Ik'", "Ak'b'al", "K'an", "Chikchan", "Kimi", "Manik'", "Lamat", "Muluk", "Ok",
        "Chuwen", "Eb'", "B'en", "Ix", "Men", "K'ib'", "Kab'an", "Etz'nab'", "Kawak", "Ajaw",
    ];

    /// <summary>
    /// The 19 month names of the Haab': 18 months of 20 days and the 5 days of Wayeb'.
    /// </summary>
    public static IReadOnlyList<string> HaabMonthNames { get; } =
    [
        "Pop", "Wo'", "Sip", "Sotz'", "Sek", "Xul", "Yaxk'in'", "Mol", "Ch'en", "Yax",
        "Sak'", "Keh", "Mak", "K'ank'in", "Muwan'", "Pax", "K'ayab", "Kumk'u", "Wayeb'",
    ];

    /// <summary>
    /// The Long Count periods, from the smallest (k'in, one day) to the largest (alautun).
    /// </summary>
    public static IReadOnlyList<LongCountPeriod> LongCountPeriods { get; } = Enum.GetValues<LongCountPeriod>();

    /// <summary>
    /// The written names of the Long Count periods.
    /// </summary>
    public static IReadOnlyDictionary<LongCountPeriod, string> LongCountPeriodNames { get; } =
        new Dictionary<LongCountPeriod, string>
        {
            [LongCountPeriod.Kin] = "K'in",
            [LongCountPeriod.Winal] = "Winal",
            [LongCountPeriod.Tun] = "Tun",
            [LongCountPeriod.Katun] = "K'atun",
            [LongCountPeriod.Baktun] = "B'ak'tun",
            [LongCountPeriod.Piktun] = "Piktun",
            [LongCountPeriod.Kalabtun] = "Kalabtun",
            [LongCountPeriod.Kinchiltun] = "K'inchiltun",
            [LongCountPeriod.Alautun] = "Alautun",
        }.AsReadOnly();

    /// <summary>
    /// The name of the 260-day ritual calendar.
    /// </summary>
    public const string TzolkinName = "Tzolk'in";

    /// <summary>
    /// The name of the 365-day "vague year" calendar.
    /// </summary>
    public const string HaabName = "Haab'";
}
