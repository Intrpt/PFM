namespace PFM.Backend.Business.Exceptions;

/// <summary>
/// The requested entity does not exist (HTTP 404).
/// </summary>
public sealed class NotFoundException(string message) : BusinessException(message)
{
    /// <summary>
    /// Creates the exception with a standard message, e.g. "Category '...' was not found.".
    /// </summary>
    public static NotFoundException For(string entityName, Guid id) =>
        new($"{entityName} '{id}' was not found.");
}
