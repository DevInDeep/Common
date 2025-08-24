namespace Common.Types
{
    public class Optional<T>
    {
        public bool HasValue { get => value.Any(); }
        private readonly IEnumerable<T> value;
        private Optional(IEnumerable<T> value) => this.value = value;
        public void Do(Action<T> OnValue) => value.ToList().ForEach(OnValue);
        public T Reduce(T orElse) => HasValue ? value.First() : orElse;

        public static Optional<T> Create(T value) => new Optional<T>(new T[] { value });
        public static Optional<T> Empty() => new Optional<T>(new T[0]);
        public static Optional<T> CreateOptional(T value) =>
            value == null ?
            Empty() :
            Create(value);
    }
}
