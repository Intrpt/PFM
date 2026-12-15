namespace PFM.Backend.Business.Exceptions;

/// <summary>
/// The referenced category exists but has the wrong type for this operation, e.g. a budget for an
/// income category (HTTP 400).
/// </summary>
/// <param name="field">Name of the field holding the reference, e.g. "CategoryId".</param>
/// <param name="message">Description of the problem.</param>
public sealed class InvalidCategoryTypeException(string field, string message)
    : BusinessValidationException(field, message);
