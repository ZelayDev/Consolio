namespace Consolio
{
    public sealed class AsyncEvent<T>
    {
        private readonly List<AsyncAction<T>> Actions = new();
        
        public void Subscribe(AsyncAction<T> Action)
        {
            Actions.Add(Action);
        }

        public async Task Invoke(T Item)
        {
            foreach (var Action in Actions)
            {
                await Action(Item);
            }
        }
    }
}