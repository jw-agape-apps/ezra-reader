namespace AgapeApps.EzraReader.Core.Models;

public sealed class BaruchDate
{
    private DateTime _value = DateTime.MinValue;

    public BaruchDate(DateTime date) => _value = date;
    public BaruchDate(DateTime? date) => _value = date.HasValue ? date.Value : default;
    public BaruchDate(int year, int month, int day) => _value = new DateTime(year, month, day);
    public BaruchDate(int year, int month, int day, int hour, int minute, int second) => _value = new DateTime(year, month, day, hour, minute, second);

    public DateTime Value => _value;

    public override string ToString() => _value.ToString();
    public string ToString(string format) => _value.ToString(format);
    public string ToLongDateString() => _value.ToLongDateString();

    public YearMonth ToYearMonth =>
        new YearMonth(_value.Year, _value.Month);
    public int ToServiceYear =>
        ToYearMonth.month >= 9 ? ToYearMonth.year + 1 : ToYearMonth.year;


    public int Year => _value.Year;
    public int Month => _value.Month;
    public int Day => _value.Day;
    public DateTime Date => _value.Date;

    public BaruchDate AddDays(int days)
    {
        return new(_value.AddDays(days));
    }
    public BaruchDate AddMonths(int months)
    {
        return new(_value.AddMonths(months));
    }
    public BaruchDate AddYears(int years)
    {
        return new(_value.AddYears(years));
    }
}
