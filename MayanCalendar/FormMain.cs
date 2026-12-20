#region License
/*
MIT License

Copyright(c) 2022 Petteri Kautonen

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

using System.Globalization;
using VPKSoft.MayanCalendar;

namespace MayanCalendar;

public partial class FormMain : Form
{
    private MayanDate current = MayanDate.Today();

    public FormMain()
    {
        InitializeComponent();

        // List the correlations (the Julian Day Number of the Maya creation date 0.0.0.0.0).
        foreach (var correlation in Correlations.All)
        {
            cmbJDNCorrection.Items.Add(correlation);
        }

        cmbJDNCorrection.SelectedItem = Correlations.Find(Correlations.Gmt);

        // Set the date part name texts.
        lbAlautunNumberName.Text = Names.LongCountPeriodNames[LongCountPeriod.Alautun];
        lbKinchiltunNumberName.Text = Names.LongCountPeriodNames[LongCountPeriod.Kinchiltun];
        lbKalabtunNumberName.Text = Names.LongCountPeriodNames[LongCountPeriod.Kalabtun];
        lbPiktunNumberName.Text = Names.LongCountPeriodNames[LongCountPeriod.Piktun];
        lbBaktunNumberName.Text = Names.LongCountPeriodNames[LongCountPeriod.Baktun];
        lbKatunNumberName.Text = Names.LongCountPeriodNames[LongCountPeriod.Katun];
        lbTunNumberName.Text = Names.LongCountPeriodNames[LongCountPeriod.Tun];
        lbWinalNumberName.Text = Names.LongCountPeriodNames[LongCountPeriod.Winal];
        lbKinNumberName.Text = Names.LongCountPeriodNames[LongCountPeriod.Kin];

        // Set the Haab' and Tzolk'in names.
        lbTzolkinName.Text = Names.TzolkinName + " day";
        lbHaabName.Text = Names.HaabName + " month";

        ShowDate();
        ShowMayanDate(false);
    }

    // Try to set the date from the user given date string (Gregorian calendar, day.month.year).
    private void tbDayMonthYear_TextChanged(object? sender, EventArgs e)
    {
        try
        {
            var parts = tbDayMonthYear.Text.Split('.');
            var date = new CalendarDate(
                int.Parse(parts[2], CultureInfo.InvariantCulture),
                int.Parse(parts[1], CultureInfo.InvariantCulture),
                int.Parse(parts[0], CultureInfo.InvariantCulture));
            current = MayanDate.FromCalendarDate(date, current.Correlation);
            tbDayMonthYear.BackColor = SystemColors.Window;
        }
        catch (Exception ex) when (ex is MayanDateException or FormatException or OverflowException or IndexOutOfRangeException)
        {
            tbDayMonthYear.BackColor = Color.Red;
        }

        ShowMayanDate(false);
    }

    // Show the Maya date and its details.
    private void ShowMayanDate(bool detailOnly)
    {
        if (!detailOnly)
        {
            tbMayanDate.TextChanged -= tbMayanDate_TextChanged;
            tbMayanDate.Text = current.ToString();
            tbMayanDate.TextChanged += tbMayanDate_TextChanged;
        }

        var longCount = current.LongCount;
        lbAlautunNumber.Text = longCount.Alautun.ToString(CultureInfo.InvariantCulture);
        lbKinchiltunNumber.Text = longCount.Kinchiltun.ToString(CultureInfo.InvariantCulture);
        lbKalabtunNumber.Text = longCount.Kalabtun.ToString(CultureInfo.InvariantCulture);
        lbPiktunNumber.Text = longCount.Piktun.ToString(CultureInfo.InvariantCulture);
        lbBaktunNumber.Text = longCount.Baktun.ToString(CultureInfo.InvariantCulture);
        lbKatunNumber.Text = longCount.Katun.ToString(CultureInfo.InvariantCulture);
        lbTunNumber.Text = longCount.Tun.ToString(CultureInfo.InvariantCulture);
        lbWinalNumber.Text = longCount.Winal.ToString(CultureInfo.InvariantCulture);
        lbKinNumber.Text = longCount.Kin.ToString(CultureInfo.InvariantCulture);

        var lordOfTheNight = "G" + current.LordOfTheNight.ToString(CultureInfo.InvariantCulture);
        lbTzolkinHaabLord.Text = $"{current.CalendarRound}, {lordOfTheNight}";
        lbTzolkin.Text = current.Tzolkin.ToString();
        lbHaab.Text = current.Haab.ToString();
        lbLordOfTheNight.Text = lordOfTheNight;
    }

    // Show the Gregorian calendar date of the selected date.
    private void ShowDate()
    {
        var gregorian = current.Gregorian;
        tbDayMonthYear.TextChanged -= tbDayMonthYear_TextChanged;
        tbDayMonthYear.Text = string.Create(CultureInfo.InvariantCulture, $"{gregorian.Day}.{gregorian.Month}.{gregorian.Year}");
        tbDayMonthYear.BackColor = SystemColors.Window;
        tbDayMonthYear.TextChanged += tbDayMonthYear_TextChanged;
    }

    // Try to set the date from the user given Long Count string.
    private void tbMayanDate_TextChanged(object? sender, EventArgs e)
    {
        if (LongCount.TryParse(tbMayanDate.Text, out var longCount))
        {
            current = MayanDate.FromLongCount(longCount, current.Correlation);
            ShowDate();
            ShowMayanDate(true);
            tbMayanDate.BackColor = SystemColors.Window;
        }
        else
        {
            tbMayanDate.BackColor = Color.Red;
        }
    }

    // Set the correlation number to the value selected from the combo box.
    private void cmbJDNCorrection_SelectedValueChanged(object? sender, EventArgs e)
    {
        if (cmbJDNCorrection.SelectedItem is Correlation correlation)
        {
            tbJDNCorrectionNumber.Text = correlation.Jdn.ToString(CultureInfo.InvariantCulture);
        }
    }

    // Try to set the correlation number from a string value given by the user.
    private void tbJDNCorrectionNumber_TextChanged(object? sender, EventArgs e)
    {
        if (long.TryParse(tbJDNCorrectionNumber.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var correlation))
        {
            current = current.WithCorrelation(correlation);
            ShowDate();
            tbJDNCorrectionNumber.BackColor = SystemColors.Window;
        }
        else
        {
            tbJDNCorrectionNumber.BackColor = Color.Red;
        }
    }

    // Increase the selected date by one day.
    private void btIncMayanDate_Click(object? sender, EventArgs e) => MoveDays(1);

    // Decrease the selected date by one day.
    private void btDecMayanDate_Click(object? sender, EventArgs e) => MoveDays(-1);

    // Select the current system date.
    private void btCurrentDate_Click(object? sender, EventArgs e)
    {
        current = MayanDate.Today(current.Correlation);
        ShowMayanDate(false);
        ShowDate();
    }

    private void MoveDays(int days)
    {
        try
        {
            current = current.AddDays(days);
        }
        catch (MayanDateException)
        {
            return; // Before 0.0.0.0.0 or after the largest supported date.
        }

        ShowMayanDate(false);
        ShowDate();
    }
}
