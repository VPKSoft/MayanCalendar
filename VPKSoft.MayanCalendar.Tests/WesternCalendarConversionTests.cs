using System.Globalization;

namespace VPKSoft.MayanCalendar.Tests;

// The Gregorian and Julian calendar conversions of WesternCalendars, beyond what MayanCalendarTests covers.
public class WesternCalendarConversionTests
{
    // JDN of 0001-01-01 in the proleptic Gregorian calendar, which is DateOnly.DayNumber 0.
    private const long GregorianEpochJdn = 1_721_426;

    [Theory]
    [InlineData(-4713, 11, 24, 0)] // JDN 0
    [InlineData(1, 1, 1, 1_721_426)] // First day of the Common Era
    [InlineData(1582, 10, 15, 2_299_161)] // First day of the Gregorian calendar
    [InlineData(1858, 11, 17, 2_400_001)] // Modified Julian Date 0 (starts at noon of JDN 2 400 000)
    [InlineData(1970, 1, 1, 2_440_588)] // Unix epoch
    [InlineData(2000, 1, 1, 2_451_545)] // J2000.0
    [InlineData(2000, 2, 29, 2_451_604)]
    [InlineData(2012, 12, 21, 2_456_283)]
    [InlineData(9999, 12, 31, 5_373_484)] // DateOnly.MaxValue
    public void ConvertsKnownGregorianDates(int year, int month, int day, long jdn)
    {
        var date = new CalendarDate(year, month, day);
        Assert.Equal(jdn, WesternCalendars.GregorianToJdn(date));
        Assert.Equal(jdn, WesternCalendars.CalendarDateToJdn(date));
        Assert.Equal(date, WesternCalendars.JdnToGregorian(jdn));
        Assert.Equal(date, WesternCalendars.JdnToCalendarDate(jdn));
    }

    [Theory]
    [InlineData(-4712, 1, 1, 0)] // JDN 0
    [InlineData(-3113, 9, 6, 584_283)] // The Maya creation date with the GMT correlation
    [InlineData(1, 1, 1, 1_721_424)]
    [InlineData(1582, 10, 4, 2_299_160)] // Last day of the Julian calendar in Catholic countries
    [InlineData(1900, 2, 29, 2_415_092)] // A Julian leap day that the Gregorian calendar doesn't have
    [InlineData(2000, 1, 1, 2_451_558)]
    public void ConvertsKnownJulianDates(int year, int month, int day, long jdn)
    {
        var date = new CalendarDate(year, month, day);
        Assert.Equal(jdn, WesternCalendars.JulianToJdn(date));
        Assert.Equal(jdn, WesternCalendars.CalendarDateToJdn(date, WesternCalendar.Julian));
        Assert.Equal(date, WesternCalendars.JdnToJulian(jdn));
        Assert.Equal(date, WesternCalendars.JdnToCalendarDate(jdn, WesternCalendar.Julian));
    }

    [Theory]
    [InlineData(1582, 10, 5, 1582, 10, 15)] // Catholic countries, 10 days
    [InlineData(1700, 2, 18, 1700, 2, 28)] // 10 days until the Julian leap day of 1700
    [InlineData(1700, 2, 19, 1700, 3, 1)]
    [InlineData(1700, 2, 29, 1700, 3, 11)] // 11 days from the Julian leap day on
    [InlineData(1700, 3, 1, 1700, 3, 12)]
    [InlineData(1752, 9, 3, 1752, 9, 14)] // Great Britain and its colonies, 11 days
    [InlineData(1918, 2, 1, 1918, 2, 14)] // Russia, 13 days
    [InlineData(2100, 2, 15, 2100, 2, 28)] // 13 days until the Julian leap day of 2100
    [InlineData(2100, 2, 16, 2100, 3, 1)]
    [InlineData(2100, 2, 29, 2100, 3, 14)] // 14 days from the Julian leap day on
    [InlineData(2100, 3, 1, 2100, 3, 15)]
    [InlineData(-500, 3, 1, -500, 2, 24)] // The Gregorian calendar runs ahead of the Julian before 200 CE
    public void ConvertsJulianDatesToGregorianDates(
        int julianYear, int julianMonth, int julianDay, int gregorianYear, int gregorianMonth, int gregorianDay)
    {
        var julian = new CalendarDate(julianYear, julianMonth, julianDay);
        var gregorian = new CalendarDate(gregorianYear, gregorianMonth, gregorianDay);
        Assert.Equal(gregorian, WesternCalendars.JdnToGregorian(WesternCalendars.JulianToJdn(julian)));
        Assert.Equal(julian, WesternCalendars.JdnToJulian(WesternCalendars.GregorianToJdn(gregorian)));
    }

    [Fact]
    public void BothCalendarsAgreeBetweenMarch200AndFebruary300()
    {
        var first = WesternCalendars.GregorianToJdn(new CalendarDate(200, 3, 1));
        var last = WesternCalendars.GregorianToJdn(new CalendarDate(300, 2, 28));
        Assert.Equal(new CalendarDate(200, 2, 29), WesternCalendars.JdnToJulian(first - 1));
        Assert.Equal(new CalendarDate(200, 2, 28), WesternCalendars.JdnToGregorian(first - 1));
        Assert.Equal(new CalendarDate(300, 2, 29), WesternCalendars.JdnToJulian(last + 1));

        for (var jdn = first; jdn <= last; jdn++)
        {
            Assert.Equal(WesternCalendars.JdnToJulian(jdn), WesternCalendars.JdnToGregorian(jdn));
        }
    }

    [Fact]
    public void AgreesWithDateOnlyOnEveryDay()
    {
        for (var date = DateOnly.MinValue; ; date = date.AddDays(1))
        {
            var jdn = GregorianEpochJdn + date.DayNumber;
            var calendarDate = CalendarDate.FromDateOnly(date);
            Assert.Equal(jdn, WesternCalendars.GregorianToJdn(calendarDate));
            Assert.Equal(calendarDate, WesternCalendars.JdnToGregorian(jdn));
            Assert.Equal(date.DayOfWeek, WesternCalendars.JdnToWeekday(jdn));

            if (date == DateOnly.MaxValue)
            {
                break;
            }
        }
    }

    [Fact]
    public void AgreesWithJulianCalendarOnEveryDay()
    {
        var calendar = new JulianCalendar();
        for (var date = DateTime.MinValue.Date; ; date = date.AddDays(1))
        {
            var jdn = GregorianEpochJdn + DateOnly.FromDateTime(date).DayNumber;
            var julian = new CalendarDate(calendar.GetYear(date), calendar.GetMonth(date), calendar.GetDayOfMonth(date));
            Assert.Equal(jdn, WesternCalendars.JulianToJdn(julian));
            Assert.Equal(julian, WesternCalendars.JdnToJulian(jdn));

            if (date == DateTime.MaxValue.Date)
            {
                break;
            }
        }
    }

    [Theory]
    [InlineData(0, DayOfWeek.Monday)]
    [InlineData(584_283, DayOfWeek.Monday)] // The Maya creation date with the GMT correlation
    [InlineData(2_299_160, DayOfWeek.Thursday)] // 1582-10-04 Julian
    [InlineData(2_299_161, DayOfWeek.Friday)] // 1582-10-15 Gregorian
    [InlineData(2_440_588, DayOfWeek.Thursday)] // 1970-01-01
    [InlineData(2_451_545, DayOfWeek.Saturday)] // 2000-01-01
    [InlineData(2_456_283, DayOfWeek.Friday)] // 2012-12-21
    public void GivesTheWeekday(long jdn, DayOfWeek weekday)
    {
        Assert.Equal(weekday, WesternCalendars.JdnToWeekday(jdn));
    }

    [Theory]
    [InlineData(2024, true, true)]
    [InlineData(2023, false, false)]
    [InlineData(2000, true, true)]
    [InlineData(1900, false, true)]
    [InlineData(2100, false, true)]
    [InlineData(4, true, true)]
    [InlineData(0, true, true)] // 1 BCE
    [InlineData(-1, false, false)]
    [InlineData(-4, true, true)]
    [InlineData(-100, false, true)]
    [InlineData(-400, true, true)]
    [InlineData(-4712, true, true)] // The year of JDN 0
    public void KnowsTheLeapYears(int year, bool gregorian, bool julian)
    {
        Assert.Equal(gregorian, WesternCalendars.IsLeapYear(year));
        Assert.Equal(gregorian, WesternCalendars.IsLeapYear(year, WesternCalendar.Gregorian));
        Assert.Equal(julian, WesternCalendars.IsLeapYear(year, WesternCalendar.Julian));
        Assert.Equal(gregorian ? 366 : 365, DaysInYear(year, WesternCalendar.Gregorian));
        Assert.Equal(julian ? 366 : 365, DaysInYear(year, WesternCalendar.Julian));
    }

    [Theory]
    [InlineData(WesternCalendar.Gregorian)]
    [InlineData(WesternCalendar.Julian)]
    public void KnowsTheLengthOfEveryMonth(WesternCalendar calendar)
    {
        int[] lengths = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
        for (var month = 1; month <= 12; month++)
        {
            var expected = month == 2 ? 29 : lengths[month - 1];
            Assert.Equal(expected, WesternCalendars.DaysInMonth(2024, month, calendar));
            Assert.Equal(lengths[month - 1], WesternCalendars.DaysInMonth(2023, month, calendar));

            // The month really has that many days: its last day is followed by the first day of the next month.
            var last = new CalendarDate(2023, month, lengths[month - 1]);
            var next = month == 12 ? new CalendarDate(2024, 1, 1) : new CalendarDate(2023, month + 1, 1);
            Assert.Equal(
                WesternCalendars.CalendarDateToJdn(last, calendar) + 1,
                WesternCalendars.CalendarDateToJdn(next, calendar));
        }
    }

    [Theory]
    [InlineData(2025, 0, 1)]
    [InlineData(2025, 13, 1)]
    [InlineData(2025, 1, 0)]
    [InlineData(2025, 1, 32)]
    [InlineData(2025, 4, 31)]
    [InlineData(2025, 2, 29)]
    [InlineData(2024, 2, 30)]
    [InlineData(2025, -1, 1)]
    [InlineData(2025, 1, -1)]
    public void RejectsInvalidDatesInBothCalendars(int year, int month, int day)
    {
        var date = new CalendarDate(year, month, day);
        foreach (var calendar in new[] { WesternCalendar.Gregorian, WesternCalendar.Julian })
        {
            Assert.False(WesternCalendars.IsValidCalendarDate(date, calendar));
            var exception = Assert.Throws<MayanDateException>(() => WesternCalendars.CalendarDateToJdn(date, calendar));
            Assert.Contains(calendar.ToString().ToLowerInvariant(), exception.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void AcceptsTheJulianLeapDayOfACenturyYearOnlyInTheJulianCalendar()
    {
        var date = new CalendarDate(1900, 2, 29);
        Assert.True(WesternCalendars.IsValidCalendarDate(date, WesternCalendar.Julian));
        Assert.False(WesternCalendars.IsValidCalendarDate(date));
        Assert.Throws<MayanDateException>(() => WesternCalendars.GregorianToJdn(date));
        Assert.Equal(new CalendarDate(1900, 3, 13), WesternCalendars.JdnToGregorian(WesternCalendars.JulianToJdn(date)));
    }

    [Fact]
    public void RejectsDatesBeforeJdnZero()
    {
        Assert.Throws<MayanDateException>(() => WesternCalendars.JdnToGregorian(-1));
        Assert.Throws<MayanDateException>(() => WesternCalendars.JdnToJulian(-1));
        Assert.Throws<MayanDateException>(() => WesternCalendars.JdnToCalendarDate(long.MinValue));

        // The year is in range, but the date is before JDN 0.
        Assert.Throws<MayanDateException>(() => WesternCalendars.GregorianToJdn(new CalendarDate(-4713, 11, 23)));
        Assert.Throws<MayanDateException>(() => WesternCalendars.JulianToJdn(new CalendarDate(-4713, 12, 31)));

        // The year is out of range.
        Assert.Throws<MayanDateException>(() => WesternCalendars.GregorianToJdn(new CalendarDate(-4714, 12, 31)));
        Assert.Throws<MayanDateException>(() => WesternCalendars.JulianToJdn(new CalendarDate(-10000, 1, 1)));
    }

    [Fact]
    public void ConvertsDatesFarInTheFuture()
    {
        var gregorian = new CalendarDate(100_000, 3, 1);
        var jdn = WesternCalendars.GregorianToJdn(gregorian);
        Assert.Equal(gregorian, WesternCalendars.JdnToGregorian(jdn));
        Assert.Equal(jdn, WesternCalendars.JulianToJdn(WesternCalendars.JdnToJulian(jdn)));

        // 400 Gregorian years are always 146 097 days, and 4 Julian years 1 461 days.
        Assert.Equal(jdn + 146_097, WesternCalendars.GregorianToJdn(gregorian with { Year = 100_400 }));
        var julian = WesternCalendars.JdnToJulian(jdn);
        Assert.Equal(jdn + 1_461, WesternCalendars.JulianToJdn(julian with { Year = julian.Year + 4 }));
    }

    [Theory]
    [InlineData(2012, 12, 21, "2012-12-21")]
    [InlineData(1, 1, 1, "1-01-01")]
    [InlineData(0, 3, 4, "0-03-04")]
    [InlineData(-3113, 8, 11, "-3113-08-11")]
    public void FormatsCalendarDatesAsIsoDates(int year, int month, int day, string expected)
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("ar-SA");
            Assert.Equal(expected, new CalendarDate(year, month, day).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact]
    public void ConvertsBetweenCalendarDateAndDateOnly()
    {
        var date = new DateOnly(2026, 12, 20);
        Assert.Equal(new CalendarDate(2026, 12, 20), CalendarDate.FromDateOnly(date));
        Assert.Equal(date, CalendarDate.FromDateOnly(date).ToDateOnly());
        Assert.Equal(DateOnly.MinValue, new CalendarDate(1, 1, 1).ToDateOnly());
        Assert.Equal(DateOnly.MaxValue, new CalendarDate(9999, 12, 31).ToDateOnly());

        // DateOnly has no year 0 or earlier.
        Assert.Throws<ArgumentOutOfRangeException>(() => new CalendarDate(0, 1, 1).ToDateOnly());
        Assert.Throws<ArgumentOutOfRangeException>(() => new CalendarDate(-3113, 8, 11).ToDateOnly());
    }

    [Theory]
    [InlineData(1, 1, Era.CE)]
    [InlineData(2026, 2026, Era.CE)]
    [InlineData(0, 1, Era.BCE)]
    [InlineData(-1, 2, Era.BCE)]
    [InlineData(-4713, 4714, Era.BCE)]
    public void ConvertsAstronomicalYearsToEraYearsAndBack(int year, int eraYear, Era era)
    {
        Assert.Equal(new EraYear(eraYear, era), WesternCalendars.ToEraYear(year));
        Assert.Equal(year, WesternCalendars.FromEraYear(new EraYear(eraYear, era)));
    }

    [Fact]
    public void RoundTripsEraYears()
    {
        for (var year = -10_000; year <= 10_000; year++)
        {
            var eraYear = WesternCalendars.ToEraYear(year);
            Assert.True(eraYear.Year >= 1);
            Assert.Equal(year, WesternCalendars.FromEraYear(eraYear));
        }
    }

    private static long DaysInYear(int year, WesternCalendar calendar) =>
        WesternCalendars.CalendarDateToJdn(new CalendarDate(year + 1, 1, 1), calendar) -
        WesternCalendars.CalendarDateToJdn(new CalendarDate(year, 1, 1), calendar);
}
