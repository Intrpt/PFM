namespace PFM.Backend.Business.Exceptions;

/// <summary>
/// The request conflicts with the current state, e.g. a duplicate name (HTTP 409).
/// </summary>
public sealed class ConflictException(string message) : BusinessException(message);
