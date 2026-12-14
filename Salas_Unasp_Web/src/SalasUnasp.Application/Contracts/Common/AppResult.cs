namespace SalasUnasp.Application.Contracts.Common;

public enum ResultStatus { Success, Invalid, Unauthorized, Forbidden, NotFound, Conflict }

public sealed record AppResult<T>(ResultStatus Status, T? Value = default, string? Message = null)
{
    public static AppResult<T> Ok(T value) => new(ResultStatus.Success, value);
    public static AppResult<T> Fail(ResultStatus status, string message) => new(status, default, message);
}
