namespace AgapeApps.EzraReader.Core.Models;

public record YearMonth(int year, int month)
{
    public string MonthName
    {
        get
        {
            var cultureInfo = CultureInfo.InvariantCulture;
            return cultureInfo.DateTimeFormat.GetMonthName(month);
        }
    }

    public BaruchDate Date
    {
        get
        {
            if (year < 2020 || month < 1 || month > 12)
                return null;
            return new BaruchDate(year, month, 1);
        }
    }

    public BaruchDate FirstDayOfMonth
    {
        get
        {
            DateTime firstDayOfMonth = new DateTime(year, month, 1);

            // Calculate the day of the week for the first day of the month
            return new BaruchDate(year, month, (int)firstDayOfMonth.DayOfWeek);
        }
    }

    public int TotalDays => DateTime.DaysInMonth(year, month);

    public int TotalWeeks
    {
        get
        {
            DateTime firstDayOfMonth = new DateTime(year, month, 1);
            DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

            // Week numbers based on the start of the week being Monday
            int firstWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(firstDayOfMonth, CalendarWeekRule.FirstDay, DayOfWeek.Monday);
            int lastWeek = CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(lastDayOfMonth, CalendarWeekRule.FirstDay, DayOfWeek.Monday);

            return lastWeek - firstWeek + 1;
        }
    }

    public int ServiceYear => month >= 9 ? Date.Year + 1 : Date.Year;

    public (int serviceYear, int serviceMonth) ServiceYearMonthIndex
    {
        get
        {
            int serviceYear = year;
            int serviceMonth = month - 9; // Shift September to 0, October to 1, ..., August to 11

            // If the month is before September (Jan–Aug), it belongs to the previous service year
            if (serviceMonth < 0)
            {
                serviceYear--; // Move to the previous year
                serviceMonth += 12; // Convert negative index to positive (Jan=4, Feb=5, ..., Aug=11)
            }

            return (serviceYear, serviceMonth);
        }
    }
    public YearMonth AddMonths(int months)
    {
        int totalMonths = this.year * 12 + this.month + months - 1;
        int newYear = totalMonths / 12;
        int newMonth = totalMonths % 12 + 1;

        return new YearMonth(newYear, newMonth);
    }

    public override string ToString()
    {
        return Date.Value.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
    }
}
