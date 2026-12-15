using PFM.Backend.Business.Exceptions;

namespace PFM.Backend.Business.Common;

/// <summary>
/// A calendar month or a whole year as a date range: <see cref="Start"/> inclusive, <see cref="End"/> exclusive.
/// Queries use <c>Date &gt;= Start &amp;&amp; Date &lt; End</c>.
/// </summary>
/// <param name="Start">First day of the period.</param>
/// <param name="End">First day after the period.</param>
internal readonly record struct DatePeriod(DateOnly Start, DateOnly End)
{
    /// <summary>Smallest accepted year.</summary>
    public const int MinYear = 2000;

    /// <summary>Largest accepted year.</summary>
    public const int MaxYear = 2100;

    /// <summary>
    /// Validates year and month and creates the period for that month.
    /// </summary>
    /// <exception cref="InvalidPeriodException">Year or month is out of range.</exception>
    public static DatePeriod CreateMonth(int year, int month)
    {
        ValidateYear(year);
        ValidateMonth(month);

        var start = new DateOnly(year, month, 1);
        return new DatePeriod(start, start.AddMonths(1));
    }

    /// <summary>
    /// Validates the year and creates the period for the whole year.
    /// </summary>
    /// <exception cref="InvalidPeriodException">Year is out of range.</exception>
    public static DatePeriod CreateYear(int year)
    {
        ValidateYear(year);

        var start = new DateOnly(year, 1, 1);
        return new DatePeriod(start, start.AddYears(1));
    }

    /// <summary>
    /// Creates the period for an optional filter: a month when both values are set, a whole year when only
    /// <paramref name="year"/> is set.
    /// </summary>
    /// <returns>The period, or null when neither value was given.</returns>
    /// <exception cref="InvalidPeriodException">Month is set without year, or a value is out of range.</exception>
    public static DatePeriod? CreateOptional(int? year, int? month) =>
        (year, month) switch
        {
            (null, null) => null,
            (null, _) => throw new InvalidPeriodException("year", "Year is required when month is specified."),
            ({ } y, null) => CreateYear(y),
            ({ } y, { } m) => CreateMonth(y, m),
        };

    private static void ValidateYear(int year)
    {
        if (year is < MinYear or > MaxYear)
        {
            throw new InvalidPeriodException("year", $"Year must be between {MinYear} and {MaxYear}.");
        }
    }

    private static void ValidateMonth(int month)
    {
        if (month is < 1 or > 12)
        {
            throw new InvalidPeriodException("month", "Month must be between 1 and 12.");
        }
    }
}
