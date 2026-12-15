namespace PFM.Backend.Business.Exceptions;

/// <summary>
/// Base class for requests that break a business rule (HTTP 400). Throw one of the specific subclasses.
/// </summary>
/// <param name="field">Name of the invalid field, e.g. "CategoryId".</param>
/// <param name="message">Description of the problem.</param>
public abstract class BusinessValidationException(string field, string message) : BusinessException(message)
{
    /// <summary>
    /// Name of the invalid field, e.g. "CategoryId".
    /// </summary>
    public string Field { get; } = field;
}
