namespace ECommerce.Domain.Exceptions;

/// <summary>
/// Represents a business rule violation (or input validation failure) whose error message(s)
/// are safe to display directly to the end user (already localized, no sensitive/internal details).
/// Use this instead of generic exceptions (<see cref="InvalidOperationException"/>,
/// <see cref="KeyNotFoundException"/>, <see cref="UnauthorizedAccessException"/>) so that
/// the API can return one single, predictable error shape that the client can reliably parse.
/// </summary>
public class UserFriendlyException : Exception
{
    public int StatusCode { get; }

    /// <summary>
    /// Field-level errors, keyed by property name (e.g. "Email", "Password").
    /// Empty string key is used for general, non-field-specific errors.
    /// </summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public UserFriendlyException(string message, int statusCode = UserFriendlyStatusCodes.BadRequest)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = new Dictionary<string, string[]> { [string.Empty] = new[] { message } };
    }

    public UserFriendlyException(string message, string propertyName, int statusCode = UserFriendlyStatusCodes.BadRequest)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = new Dictionary<string, string[]> { [propertyName] = new[] { message } };
    }

    public UserFriendlyException(IDictionary<string, string[]> errors, string message = "Doðrulama hatasý oluþtu.", int statusCode = UserFriendlyStatusCodes.BadRequest)
        : base(message)
    {
        StatusCode = statusCode;
        Errors = new Dictionary<string, string[]>(errors);
    }

    public static UserFriendlyException NotFound(string message) => new(message, UserFriendlyStatusCodes.NotFound);

    public static UserFriendlyException Forbidden(string message) => new(message, UserFriendlyStatusCodes.Forbidden);

    public static UserFriendlyException BadRequest(string message) => new(message, UserFriendlyStatusCodes.BadRequest);

    public static UserFriendlyException BadRequest(string message, string propertyName) => new(message, propertyName, UserFriendlyStatusCodes.BadRequest);
}

/// <summary>
/// Common HTTP status codes, duplicated here to avoid a dependency from Domain onto ASP.NET Core.
/// </summary>
public static class UserFriendlyStatusCodes
{
    public const int BadRequest = 400;
    public const int Forbidden = 403;
    public const int NotFound = 404;
}
