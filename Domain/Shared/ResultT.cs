namespace Domain.Shared;

public class Result<TValue> : Result
{
    private readonly TValue? _value;

    protected internal Result(TValue? value, bool isSuccess, Error error, string message = "")
        : base(isSuccess, error)
    {
        _value = value;
        Message = message;
    }

    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("The value of a failure result cannot be accessed.");

    public string Message { get; } // ✅ Added a message property

    public static Result<TValue> Success(TValue value, string message = "Operation succeeded.")
        => new(value, true, Error.None, message);

    public static Result<TValue> Failure(Error error, string message = "Operation failed.")
        => new(default, false, error, message);

    public static implicit operator Result<TValue>(TValue? value) => value is not null ? Success(value) : Failure(Error.NullValue, "Value cannot be null.");
}