# MayanCalendar

Conversions between the Maya calendar (Long Count, Tzolk'in, Haab', Lords of the Night) and the proleptic Gregorian and
Julian calendars, for .NET 10.

[![Nuget](https://img.shields.io/nuget/v/VPKSoft.MayanCalendar)](https://www.nuget.org/packages/VPKSoft.MayanCalendar) [![.NET Core Desktop](https://github.com/VPKSoft/MayanCalendar/actions/workflows/dotnet-desktop.yml/badge.svg)](https://github.com/VPKSoft/MayanCalendar/actions/workflows/dotnet-desktop.yml) [![.NET Core NuGet publish](https://github.com/VPKSoft/MayanCalendar/actions/workflows/dotnet-nuget.yml/badge.svg)](https://github.com/VPKSoft/MayanCalendar/actions/workflows/dotnet-nuget.yml)

The API follows the TypeScript port, the [mayan-calendar](https://github.com/VPKSoft/mayan-calendar-lib) npm package:
the same types, members and results, with .NET naming (`PascalCase`, `long` day numbers, `DayOfWeek` weekdays).

## Install

```sh
dotnet add package VPKSoft.MayanCalendar
```

## Usage

```cs
using VPKSoft.MayanCalendar;

var date = MayanDate.FromLongCount("13.0.0.0.0");
date.Gregorian;      // 2012-12-21 (CalendarDate { Year = 2012, Month = 12, Day = 21 })
date.CalendarRound;  // "4 Ajaw 3 K'ank'in"
date.LordOfTheNight; // 9 (G9)
date.Jdn;            // 2456283

MayanDate.FromCalendarDate(new CalendarDate(2026, 12, 19)).ToString(); // "13.0.14.3.11"
MayanDate.Today().AddDays(1).Julian; // tomorrow in the Julian calendar
```

Years are astronomical: year 0 is 1 BCE, year -1 is 2 BCE. Use `WesternCalendars.ToEraYear` and
`WesternCalendars.FromEraYear` to convert them to and from CE/BCE years.

### `MayanDate`

An immutable Maya date: a day number (days since the creation date 0.0.0.0.0) and a correlation (the Julian Day Number
of 0.0.0.0.0, GMT 584283 by default).

- Create: `new MayanDate(dayNumber, correlation?)`, `MayanDate.FromLongCount(longCount | "9.12.11.5.18", correlation?)`,
  `MayanDate.FromJdn(jdn, correlation?)`, `MayanDate.FromCalendarDate(date, correlation?, calendar?)`,
  `MayanDate.FromDate(DateOnly, correlation?)`, `MayanDate.FromDateTime(DateTime, correlation?)`,
  `MayanDate.Today(correlation?)`
- Read: `DayNumber`, `Correlation`, `LongCount`, `Jdn`, `Tzolkin`, `Haab`, `CalendarRound`, `LordOfTheNight`,
  `Gregorian`, `Julian`, `Weekday`, `CorrelationName`
- Other: `AddDays(days)`, `WithCorrelation(correlation)`, `Equals(other)` / `==` / `CompareTo` (the correlation is
  ignored), `ToString(longForm?)`

Invalid input throws a `MayanDateException` (`MayanDateError` in the npm package).

### Types, functions and data

| npm package | .NET |
| --- | --- |
| `parseLongCount`, `formatLongCount` | `LongCount.Parse`, `LongCount.TryParse`, `longCount.ToString(longForm?)` |
| `dayNumberToLongCount`, `longCountToDayNumber` | `LongCount.FromDayNumber`, `longCount.ToDayNumber()` |
| `isValidDayNumber`, `maxDayNumber` | `LongCount.IsValidDayNumber`, `LongCount.MaxDayNumber` |
| `periodDays`, `periodSizes`, `shortPeriods`, `writtenPeriods` | `LongCount.PeriodDays`, `LongCount.PeriodSizes`, `LongCount.ShortPeriods`, `LongCount.WrittenPeriods` |
| `tzolkin`, `haab`, `lordOfTheNight`, `tzolkinPosition`, `findCalendarRound` | `CalendarRound.Tzolkin`, `.Haab`, `.LordOfTheNight`, `.TzolkinPosition`, `.FindCalendarRound` |
| `TzolkinDate`, `HaabDate` | `TzolkinDate(Number, DayIndex)` with `Name`, `HaabDate(Day, MonthIndex)` with `Month` |
| `correlations`, `findCorrelation`, `gmtCorrelation` | `Correlations.All`, `Correlations.Find`, `Correlations.Gmt` (and `Correlations.FindById`) |
| `tzolkinDayNames`, `haabMonthNames`, `longCountPeriods`, `longCountPeriodNames`, `tzolkinName`, `haabName` | `Names.TzolkinDayNames`, `.HaabMonthNames`, `.LongCountPeriods`, `.LongCountPeriodNames`, `.TzolkinName`, `.HaabName` |
| `gregorianToJdn`, `jdnToGregorian`, `julianToJdn`, `jdnToJulian`, `calendarDateToJdn`, `jdnToCalendarDate` | `WesternCalendars.GregorianToJdn`, `.JdnToGregorian`, `.JulianToJdn`, `.JdnToJulian`, `.CalendarDateToJdn`, `.JdnToCalendarDate` |
| `jdnToWeekday`, `isLeapYear`, `daysInMonth`, `isValidCalendarDate`, `toEraYear`, `fromEraYear` | `WesternCalendars.JdnToWeekday` (a `DayOfWeek`), `.IsLeapYear`, `.DaysInMonth`, `.IsValidCalendarDate`, `.ToEraYear`, `.FromEraYear` |
| `CalendarDate`, `EraYear`, `WesternCalendar`, `LongCountPeriod` | `CalendarDate` (with `FromDateOnly` / `ToDateOnly`), `EraYear` + `Era`, `WesternCalendar`, `LongCountPeriod` |

## Migrating from 1.x

Version 2.0 is a rewrite with breaking changes:

- Targets .NET 10 (was .NET Standard 2.1).
- All types are in the `VPKSoft.MayanCalendar` namespace (the `Classes`, `Enumerations` and `Helpers` namespaces are
  gone).
- `MayanDate` is immutable and built with the factory methods above instead of the numeric and string constructors;
  the Long Count periods are in `date.LongCount` (`Uinal` is `Winal`). `FromYearMonthDay(y, m, d)` is
  `FromCalendarDate(new CalendarDate(y, m, d))`, `FromDayCount` is `new MayanDate(dayNumber)`, `JDN` is `DayNumber`
  (the Julian Day Number is now `Jdn`), `Date` / `Year` / `Month` / `Day` are `Gregorian`, `ToStringLong()` is
  `ToString(true)`, `BeforeTime` and `GetBeforeTime()` are gone (dates before 0.0.0.0.0 throw).
- The `MayanCorrection` enumeration, `MayanCorrectionContainer`, `JDNCorrectionList`, `SetJDNCorrection` and
  `JDNCorrectionName` are replaced by `Correlations`, `WithCorrelation` and `CorrelationName`.
- `TzolkinDayNumber` / `TzolkinDayName` are `Tzolkin.Number` / `Tzolkin.Name`; `HaabDay` / `HaabMonth` /
  `HaabMonthIndex` are `Haab.Day` / `Haab.Month` / `Haab.MonthIndex`; `LordOfTheNight` is a number 1-9 instead of the
  text `G1`-`G9`; the period name properties (`BaktunName`...) are `Names.LongCountPeriodNames`.
- The `MayaCalendar` (`System.Globalization.Calendar`) class and the `EnumExtension` helper are removed.
- Fixes: the Lord of the Night is counted from the day number (G9 on 0.0.0.0.0) and the Haab' month is right on the
  first days after 0.0.0.0.0. Julian calendar dates and years outside `DateTime`'s 1-9999 range are supported.

## Development

```sh
dotnet build MayanCalendar.slnx
dotnet test --solution MayanCalendar.slnx
```

The tests use [xUnit v3](https://xunit.net) on Microsoft.Testing.Platform (see `global.json`). `MayanCalendar` is a
small Windows Forms sample application.

## Publish

`.github/workflows/dotnet-nuget.yml` publishes the package to nuget.org with
[Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing) when a `v*` tag is pushed:

1. On nuget.org, add a Trusted Publishing policy for the repository owner `VPKSoft`, the repository `MayanCalendar`,
   the workflow file `dotnet-nuget.yml` and the environment `NuGet`.
2. In the repository's _Settings_ > _Environments_ > `NuGet`, add the secret `NUGET_USER` with the nuget.org username
   (the profile name, not the email address).
3. For each release, update `Version` in `VPKSoft.MayanCalendar.csproj` and push a tag such as `v2.0.0`.

## A screenshot of the sample application
![image](https://user-images.githubusercontent.com/40712699/170875275-a1914131-8ae4-4db3-9b25-cdde7027f72e.png)

### Thanks to:
* [JetBrains](http://www.jetbrains.com) for their open source license(s).

![image](https://user-images.githubusercontent.com/40712699/170834690-1a5816b1-9611-47d2-8a5a-6f4505d43b2f.png)
