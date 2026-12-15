namespace PFM.Backend.Business.Exceptions;

/// <summary>
/// A field in the request body refers to an entity that does not exist, e.g. an unknown <c>CategoryId</c>
/// (HTTP 400). Unlike <see cref="NotFoundException"/> (404), the requested URL itself is valid.
/// </summary>
/// <param name="field">Name of the field holding the reference, e.g. "CategoryId".</param>
/// <param name="entityName">Name of the referenced entity, e.g. "Category".</param>
/// <param name="id">The id that was not found.</param>
public sealed class InvalidReferenceException(string field, string entityName, Guid id)
    : BusinessValidationException(field, $"{entityName} '{id}' does not exist.");
