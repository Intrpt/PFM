namespace PFM.Backend.Business.Exceptions;

/// <summary>
/// The year/month filter is incomplete or out of range, e.g. a month without a year (HTTP 400).
/// </summary>
/// <param name="field">Name of the invalid field: "year" or "month".</param>
/// <param name="message">Description of the problem.</param>
public sealed class InvalidPeriodException(string field, string message)
    : BusinessValidationException(field, message);
