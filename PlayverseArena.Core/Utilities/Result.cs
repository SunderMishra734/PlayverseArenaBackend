namespace PlayverseArena.Core.Utilities
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public string Message { get; }
        private readonly T _value;

        public T Value
        {
            get
            {
                if (!IsSuccess)
                    throw new InvalidOperationException("Cannot access Value when operation failed.");
                return _value;
            }
        }

        private Result()
        {
            IsSuccess = false;
            _value = default!;
            Message = string.Empty;
        }

        private Result(string message)
        {
            IsSuccess = false;
            _value = default!;
            Message = message;
        }

        private Result(T value, string message = "")
        {
            IsSuccess = true;
            _value = value;
            Message = message;
        }

        public static Result<T> Failure() => new();
        public static Result<T> Failure(string message) => new(message);
        public static Result<T> Success(T value, string message = "") => new(value, message);
    }
}
