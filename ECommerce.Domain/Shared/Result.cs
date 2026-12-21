
namespace ECommerce.Domain.Shared
{
    public class Result
    {
        protected Result(bool isSuccess, Error error)
        {
            if (isSuccess && error != Error.None)
                throw new InvalidOperationException("Success result cannot have an error.");
            if (!isSuccess && error == Error.None)
                throw new InvalidOperationException("Failed result must have an error.");
            IsSuccess = isSuccess;
            Error = error;
        }
        protected Result() { }
        public bool IsSuccess { get; }
        public Error Error { get; }
        public bool IsFailure => !IsSuccess;

        public static Result Success()
            => new(true, Error.None);

        public static Result Failure(Error error)
            => new(false, error);

    }


    public sealed class Result<TValue> : Result
    {
        private readonly TValue? _value;
        private Result(
            TValue? value,
            bool isSuccess,
            Error error,
            SuccessType successType)
            : base(isSuccess, error)
        {
            _value = value;
        }
        public TValue Value =>
            IsSuccess ?
            _value!
            : throw new InvalidOperationException(
                "Cannot access the value of a failed result.");
        public static Result<TValue> Success(TValue value)
            => new(value, true, Error.None, SuccessType.Ok);

        public new static Result<TValue> Failure(Error error)
            => new(default, false, error, SuccessType.Ok);

        public TResult Match<TResult>
            (Func<TValue, TResult> onSuccess,
            Func<Error, TResult> onFailure)
        {
            return IsSuccess ? onSuccess(_value) : onFailure(Error!);
        }

        public static implicit operator Result<TValue>(TValue value)
            => Success(value);
    }

}