namespace BinRahat.Web.Models.DTOs.Common;

/// <summary>Outcome of a service call: success with data, or a list of errors to show the user.</summary>
public class ServiceResult
{
    public bool Succeeded { get; protected init; }
    public IReadOnlyList<string> Errors { get; protected init; } = [];

    public static ServiceResult Success() => new() { Succeeded = true };
    public static ServiceResult Failure(params string[] errors) => new() { Succeeded = false, Errors = errors };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private init; }

    public static ServiceResult<T> Success(T data) => new() { Succeeded = true, Data = data };
    public new static ServiceResult<T> Failure(params string[] errors) => new() { Succeeded = false, Errors = errors };
}
