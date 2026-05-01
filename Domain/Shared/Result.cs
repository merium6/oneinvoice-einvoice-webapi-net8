using Domain.Shared;

public class Result
{
    public string Message { get; } // ✅ Add Message Property

    protected internal Result(bool isSuccess, Error error, string message = "")
    {
        if (isSuccess && error != Error.None)
        {
            throw new InvalidOperationException();
        }

        if (!isSuccess && error == Error.None)
        {
            throw new InvalidOperationException();
        }

        IsSuccess = isSuccess;
        Error = error;
        Message = message;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    public static Result Success(string message = "Operation succeeded.")
        => new(true, Error.None, message);

    public static Result<TValue> Success<TValue>(TValue value, string message = "Operation succeeded.")
        => new(value, true, Error.None, message);

    public static Result Failure(Error error) => new(false, error);
    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);
}
