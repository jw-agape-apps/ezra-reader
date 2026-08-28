namespace AgapeApps.EzraReader.Core.Models;

public record YearWeekNumber(int year, int weekNumber)
{
    private BaruchDate _dateFirstDayOfWeek = null;
    private BaruchDate _dateFirstDayOfWeekend = null;

    public int Value => year * 100 + weekNumber;
}
