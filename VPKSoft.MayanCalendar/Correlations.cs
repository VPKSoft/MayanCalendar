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
/// A correlation constant between the Maya Long Count and the Julian Day Number (JDN) with its name.
/// </summary>
/// <param name="Id">A stable identifier of the correlation.</param>
/// <param name="Name">The name of the correlation (usually its authors).</param>
/// <param name="Jdn">The Julian Day Number of the Long Count date 0.0.0.0.0.</param>
public sealed record Correlation(string Id, string Name, long Jdn)
{
    /// <summary>
    /// Gets the name of the correlation.
    /// </summary>
    /// <returns>The name of the correlation.</returns>
    public override string ToString() => Name;
}

/// <summary>
/// The correlations between the Maya Long Count and the Julian Day Number (JDN): the JDN of the Maya creation date
/// 0.0.0.0.0 (13.0.0.0.0) 4 Ajaw 8 Kumk'u. The list is the one on the English Wikipedia (Maya calendar,
/// "Correlations between Western calendars and the Long Count").
/// </summary>
public static class Correlations
{
    /// <summary>
    /// The JDN of the Goodman–Martinez–Thompson correlation, the one most Mayanists use (<c>gmtCorrelation</c>).
    /// </summary>
    public const long Gmt = 584283;

    /// <summary>
    /// The known correlations, in ascending order of the JDN (<c>correlations</c>).
    /// </summary>
    public static IReadOnlyList<Correlation> All { get; } =
    [
        new("bowditch", "Bowditch", 394483),
        new("willson", "Willson", 438906),
        new("smiley", "Smiley", 482699),
        new("makemson", "Makemson", 489138),
        new("modifiedSpinden", "Modified Spinden", 489383),
        new("spinden", "Spinden", 489384),
        new("teeple", "Teeple", 492622),
        new("dinsmoor", "Dinsmoor", 497879),
        new("minus4CR", "−4CR", 508363),
        new("minus2CR", "−2CR", 546323),
        new("stock", "Stock", 556408),
        new("goodman", "Goodman", 584280),
        new("martinezHernandez", "Martinez–Hernandez", 584281),
        new("gmt", "GMT (Goodman–Martinez–Thompson)", Gmt),
        new("modifiedThompson1", "Modified Thompson 1", 584284),
        new("thompsonLounsbury", "Thompson (Lounsbury)", 584285),
        new("pogo", "Pogo", 588626),
        new("plus2CR", "+2CR", 622243),
        new("bohmBohm", "Böhm & Böhm", 622261),
        new("kreichgauer", "Kreichgauer", 626927),
        new("plus4CR", "+4CR", 660203),
        new("fuls", "Fuls, et al.", 660208),
        new("hochleitner", "Hochleitner", 674265),
        new("schultz", "Schultz", 677723),
        new("escalonaRamos", "Escalona–Ramos", 679108),
        new("vaillant", "Vaillant", 679183),
        new("weitzel", "Weitzel", 774078),
    ];

    /// <summary>
    /// Gets the correlation with the given JDN, or <c>null</c> for a custom value (<c>findCorrelation</c>).
    /// </summary>
    /// <param name="jdn">The Julian Day Number of the Long Count date 0.0.0.0.0.</param>
    /// <returns>The correlation, or <c>null</c> if it is not one of <see cref="All"/>.</returns>
    public static Correlation? Find(long jdn) => All.FirstOrDefault(c => c.Jdn == jdn);

    /// <summary>
    /// Gets the correlation with the given identifier (e.g. <c>gmt</c>), or <c>null</c> if there is none.
    /// </summary>
    /// <param name="id">The identifier of the correlation; the case is ignored.</param>
    /// <returns>The correlation, or <c>null</c> if there is none with the identifier.</returns>
    public static Correlation? FindById(string id) =>
        All.FirstOrDefault(c => string.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase));
}
