namespace AgapeApps.EzraReader.Core.Entities;

public abstract class BaseEntity : IBaseEntity
{
    [PrimaryKey]
    public Guid ID { get; set; }

    public DateTime GetDateTime(int year, int weekNumber)
    {
        DateTime firstDayOfYear = new DateTime(year, 1, 1);

        // Get the first day of the first week of the year
        DateTime firstWeekStart = firstDayOfYear.AddDays(-(int)firstDayOfYear.DayOfWeek + (int)CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek);

        // Calculate the first day of the given week number
        DateTime weekStartDate = firstWeekStart.AddDays((weekNumber - 1) * 7);
        DateTime firstDayOfMonth = new DateTime(year, weekStartDate.Month, 1);
        return firstDayOfMonth;
    }
}
