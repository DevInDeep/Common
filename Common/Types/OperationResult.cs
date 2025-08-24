namespace Common.Types
{
    public class OperationResult<T>
    {
        private readonly T result;
        private readonly bool success;
        public bool Success { get => success; }
        private readonly string errorMessage;

        private OperationResult(T result, bool success, string errorMessage)
        {
            this.result = result;
            this.success = success;
            this.errorMessage = errorMessage;
        }

        public OperationResult<T> OnSuccess(Action<T> onSuccess)
        {
            if (success)
                onSuccess(result);
            return this;
        }

        public OperationResult<T> OnError(Action<string> onError)
        {
            if (!success)
                onError(errorMessage);
            return this;
        }

        public static OperationResult<T> Create(T result) => new OperationResult<T>(result, true, string.Empty);
        public static OperationResult<T> Error(string errorMessage) => new OperationResult<T>(default(T), false, errorMessage);
    }
}
