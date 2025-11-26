namespace financialApi.Application.Common;

public class OperationResult<T>
{
    private OperationResult(bool isSuccess, T? value, string? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public string? Error { get; }

    public static OperationResult<T> Success(T value) => new(true, value, default);

    public static OperationResult<T> Failure(string error) => new(false, default, error);
}
