namespace Consolio
{
    public sealed class Observable<T>
    {
        public T Value { get; private set; }

        public readonly AsyncEvent<T, T> Changed;


        public Observable()
        {
            Value   = default!;
            Changed = new();
        }
        
        public Observable(T Value)
        {
            this.Value = Value;
            Changed    = new();
        }


        public async Task SetValue(T NewValue)
        {
            var OldValue = Value;
            Value = NewValue;
            await Changed.Invoke(OldValue, NewValue);
        }
    }
}