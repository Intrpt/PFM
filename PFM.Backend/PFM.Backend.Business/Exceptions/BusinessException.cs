namespace PFM.Backend.Business.Exceptions;

/// <summary>
/// Base class for all expected errors raised by the business layer.
/// The API layer translates these into HTTP error responses.
/// </summary>
public abstract class BusinessException(string message) : Exception(message);
