using System.Globalization;
using VPKSoft.MayanCalendar;

namespace VPKSoft.MayanCalendar.Tests;

// Ported from tests/MayanCalendar.test.ts of the mayan-calendar npm package.
public class LongCountTests
{
    [Fact]
    public void Converts13000ToDecember21st2012WithGmt()
    {
        var date = MayanDate.FromLongCount("13.0.0.0.0");
        Assert.Equal(1_872_000, date.DayNumber);
        Assert.Equal(2_456_283, date.Jdn);
        Assert.Equal(new CalendarDate(2012, 12, 21), date.Gregorian);
        Assert.Equal(DayOfWeek.Friday, date.Weekday);
        Assert.Equal("4 Ajaw 3 K'ank'in", date.CalendarRound);
        Assert.Equal(9, date.LordOfTheNight);
    }

    [Fact]
    public void PlacesTheCreationDate()
    {
        var date = new MayanDate(0);
        Assert.Equal(new CalendarDate(-3113, 8, 11), date.Gregorian);
        Assert.Equal(new CalendarDate(-3113, 9, 6), date.Julian);
        Assert.Equal("4 Ajaw 8 Kumk'u", date.CalendarRound);
        Assert.Equal(9, date.LordOfTheNight);
    }

    [Fact]
    public void ConvertsGregorianDatesBackToTheSameLongCount()
    {
        Assert.Equal("13.0.0.0.0", MayanDate.FromCalendarDate(new CalendarDate(2012, 12, 21)).ToString());
        Assert.Equal("12.19.19.17.19", MayanDate.FromCalendarDate(new CalendarDate(2012, 12, 20)).ToString());
        Assert.Equal("13.0.14.3.11", MayanDate.FromCalendarDate(new CalendarDate(2026, 12, 19)).ToString());
    }

    [Fact]
    public void GivesTheDeathOfPakal()
    {
        var date = MayanDate.FromLongCount("9.12.11.5.18");
        Assert.Equal("6 Etz'nab' 11 Yax", date.CalendarRound);
        Assert.Equal(new CalendarDate(683, 8, 28), date.WithCorrelation(584285).Julian);
        Assert.Equal(new CalendarDate(683, 8, 26), date.Julian);
    }

    [Fact]
    public void ParsesAndFormatsTheHigherPeriods()
    {
        var piktun = LongCount.Parse("1.0.0.0.0.0");
        Assert.Equal(1, piktun.Piktun);
        Assert.Equal(0, piktun.Baktun);
        Assert.Equal(0, piktun.Kin);
        Assert.Equal(2_880_000, MayanDate.FromLongCount("1.0.0.0.0.0").DayNumber);
        Assert.Equal("1.0.0.0.0.0", MayanDate.FromLongCount("1.0.0.0.0.0").ToString());
        Assert.Equal("0.0.0.0.5", new MayanDate(5).ToString());
        Assert.Equal("0.0.0.0.0.0.0.0.5", new MayanDate(5).ToString(true));
        Assert.Equal("19.19.19.19.19.19.19.17.19", new MayanDate(LongCount.MaxDayNumber).ToString());
        Assert.Equal(new LongCount(9, 12, 11, 5, 18), LongCount.Parse(" 9 . 12 .11.5.18 "));
    }

    [Theory]
    [InlineData("13.0.0.18.0")]
    [InlineData("13.0.0.0.20")]
    [InlineData("13.0.x.0.0")]
    [InlineData("1.1.1.1.1.1.1.1.1.1")]
    [InlineData("")]
    [InlineData("1..0")]
    [InlineData("-1.0.0.0.0")]
    [InlineData("99999999999.0.0.0.0")]
    public void RejectsInvalidLongCountDates(string text)
    {
        Assert.Throws<MayanDateException>(() => LongCount.Parse(text));
        Assert.False(LongCount.TryParse(text, out _));
    }

    [Fact]
    public void RejectsOutOfRangeDayNumbers()
    {
        Assert.Throws<MayanDateException>(() => new MayanDate(-1));
        Assert.Throws<MayanDateException>(() => new MayanDate(LongCount.MaxDayNumber + 1));
        Assert.Throws<MayanDateException>(() => MayanDate.FromCalendarDate(new CalendarDate(-3113, 8, 10)));
        Assert.Throws<MayanDateException>(() => new MayanDate(0, -1));
    }

    [Fact]
    public void AddsDaysAcrossPeriodBoundaries()
    {
        var date = MayanDate.FromLongCount("12.19.19.17.19").AddDays(1);
        Assert.Equal("13.0.0.0.0", date.ToString());
        Assert.Equal("12.19.19.17.19", date.AddDays(-1).ToString());
    }

    [Fact]
    public void RoundTripsDayNumbers()
    {
        foreach (var dayNumber in new[] { 0L, 1L, 19L, 20L, 359L, 360L, 1_872_000L, 2_880_000L, LongCount.MaxDayNumber })
        {
            var longCount = LongCount.FromDayNumber(dayNumber);
            Assert.Equal(dayNumber, longCount.ToDayNumber());
            Assert.Equal(longCount, LongCount.Parse(longCount.ToString(true)));
        }
    }

    [Fact]
    public void ComparesDatesByTheDayNumber()
    {
        var gmt = MayanDate.FromLongCount("13.0.0.0.0");
        var thompson = gmt.WithCorrelation(584285);
        Assert.Equal(gmt, thompson);
        Assert.True(gmt == thompson);
        Assert.True(gmt.AddDays(1).CompareTo(gmt) > 0);
    }
}

public class CalendarRoundTests
{
    [Fact]
    public void CyclesTheTzolkinAndTheHaab()
    {
        var seen = new HashSet<string>();
        for (var day = 0; day < 260; day++)
        {
            seen.Add(CalendarRound.Tzolkin(day).ToString());
        }

        Assert.Equal(260, seen.Count);
        Assert.Equal(CalendarRound.Tzolkin(0), CalendarRound.Tzolkin(260));
        Assert.Equal(CalendarRound.Haab(0), CalendarRound.Haab(365));

        // The five days of Wayeb' end the Haab' year and are followed by 0 Pop.
        const int firstPop = 365 - (17 * 20 + 8);
        Assert.Equal(new HaabDate(0, 0), CalendarRound.Haab(firstPop));
        Assert.Equal("Pop", CalendarRound.Haab(firstPop).Month);
        Assert.Equal(new HaabDate(4, 18), CalendarRound.Haab(firstPop - 1));
        Assert.Equal("Wayeb'", CalendarRound.Haab(firstPop - 1).Month);
        Assert.Equal(new TzolkinDate(5, 0), CalendarRound.Tzolkin(1));
        Assert.Equal(Names.TzolkinDayNames[0], CalendarRound.Tzolkin(1).Name);
    }

    [Fact]
    public void CyclesTheLordsOfTheNight()
    {
        Assert.Equal([9, 1, 2, 8, 9], new long[] { 0, 1, 2, 8, 9 }.Select(CalendarRound.LordOfTheNight));
    }

    [Fact]
    public void FindsTheNextOccurrenceOfACalendarRoundDate()
    {
        Assert.Equal(18_980, CalendarRound.FindCalendarRound(1, new TzolkinDate(4, 19), new HaabDate(8, 17)));
        Assert.Equal(0, CalendarRound.FindCalendarRound(0, new TzolkinDate(4, 19), new HaabDate(8, 17)));
        Assert.Null(CalendarRound.FindCalendarRound(0, new TzolkinDate(1, 19), new HaabDate(0, 0)));
        Assert.Throws<MayanDateException>(() => CalendarRound.FindCalendarRound(0, new TzolkinDate(1, 0), new HaabDate(5, 18)));
    }
}

public class WesternCalendarTests
{
    [Fact]
    public void ConvertsBetweenTheJulianDayNumberAndTheGregorianCalendar()
    {
        Assert.Equal(2_451_545, WesternCalendars.GregorianToJdn(new CalendarDate(2000, 1, 1)));
        Assert.Equal(new CalendarDate(2000, 1, 1), WesternCalendars.JdnToGregorian(2_451_545));
        Assert.Equal(new CalendarDate(1582, 10, 5), WesternCalendars.JdnToJulian(2_299_161));
        Assert.Equal(new CalendarDate(1582, 10, 15), WesternCalendars.JdnToGregorian(2_299_161));
        Assert.Equal(new CalendarDate(-4713, 11, 24), WesternCalendars.JdnToGregorian(0));
        Assert.Equal(new CalendarDate(-4712, 1, 1), WesternCalendars.JdnToJulian(0));
        Assert.Throws<MayanDateException>(() => WesternCalendars.GregorianToJdn(new CalendarDate(-4713, 11, 23)));
    }

    [Fact]
    public void RoundTripsEveryDayFromJdnZero()
    {
        // From JDN 0 well past the creation date, day by day, in both calendars.
        CalendarDate? previousGregorian = null;
        for (long jdn = 0; jdn < 2_000_000; jdn++)
        {
            var gregorian = WesternCalendars.JdnToGregorian(jdn);
            var julian = WesternCalendars.JdnToJulian(jdn);
            Assert.Equal(jdn, WesternCalendars.GregorianToJdn(gregorian));
            Assert.Equal(jdn, WesternCalendars.JulianToJdn(julian));
            Assert.NotEqual(previousGregorian, gregorian);
            previousGregorian = gregorian;
        }
    }

    [Fact]
    public void AgreesWithTheDotNetCalendars()
    {
        var julianCalendar = new JulianCalendar();
        for (var date = new DateTime(1, 1, 1); date.Year < 9999; date = date.AddDays(97))
        {
            var mayan = MayanDate.FromDateTime(date);
            Assert.Equal(DateOnly.FromDateTime(date), mayan.Gregorian.ToDateOnly());
            Assert.Equal(date.DayOfWeek, mayan.Weekday);
            Assert.Equal(
                new CalendarDate(julianCalendar.GetYear(date), julianCalendar.GetMonth(date), julianCalendar.GetDayOfMonth(date)),
                mayan.Julian);
        }
    }

    [Fact]
    public void KnowsTheMonthLengthsAndLeapYears()
    {
        Assert.Equal(29, WesternCalendars.DaysInMonth(2024, 2));
        Assert.Equal(28, WesternCalendars.DaysInMonth(1900, 2));
        Assert.Equal(29, WesternCalendars.DaysInMonth(1900, 2, WesternCalendar.Julian));
        Assert.Equal(30, WesternCalendars.DaysInMonth(2025, 4));
        Assert.Throws<MayanDateException>(() => WesternCalendars.GregorianToJdn(new CalendarDate(2025, 2, 29)));
    }

    [Fact]
    public void ConvertsAstronomicalYearsToYearsWithAnEra()
    {
        Assert.Equal(new EraYear(1, Era.BCE), WesternCalendars.ToEraYear(0));
        Assert.Equal(new EraYear(3114, Era.BCE), WesternCalendars.ToEraYear(-3113));
        Assert.Equal(-3113, WesternCalendars.FromEraYear(new EraYear(3114, Era.BCE)));
        Assert.Equal(2012, WesternCalendars.FromEraYear(new EraYear(2012, Era.CE)));
    }

    [Fact]
    public void ConvertsTheLargestDate()
    {
        var date = new MayanDate(LongCount.MaxDayNumber);
        Assert.Equal(date.Jdn, WesternCalendars.GregorianToJdn(date.Gregorian));
        Assert.Equal(date.Jdn, WesternCalendars.JulianToJdn(date.Julian));
    }
}

public class CorrelationTests
{
    [Fact]
    public void ListsUniqueCorrelationsInAscendingOrderWithGmt()
    {
        var jdns = Correlations.All.Select(c => c.Jdn).ToList();
        Assert.Equal(jdns.Order(), jdns);
        Assert.Equal(jdns.Count, jdns.Distinct().Count());
        Assert.Equal(27, jdns.Count);
        Assert.StartsWith("GMT", new MayanDate(0).CorrelationName);
        Assert.Null(new MayanDate(0, 1).CorrelationName);
        Assert.Equal(584285, Correlations.FindById("thompsonLounsbury")?.Jdn);
    }

    [Fact]
    public void KeepsTheMayaDateAndMovesTheWesternDateWhenTheCorrelationChanges()
    {
        var date = MayanDate.FromLongCount("13.0.0.0.0").WithCorrelation(584285);
        Assert.Equal("13.0.0.0.0", date.ToString());
        Assert.Equal(new CalendarDate(2012, 12, 23), date.Gregorian);
    }
}
