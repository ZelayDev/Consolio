namespace Consolio
{
    public sealed class AsyncEvent<T1, T2>
    {
        private readonly List<AsyncAction<T1, T2>> Actions = new();
        
        
        public void Subscribe(AsyncAction<T1, T2> Action)
        {
            Actions.Add(Action);
        }
        
        public void Subscribe(AsyncAction<T2> Action)
        {
            Actions.Add
            (
                async (_, Item2) =>
                {
                    await Action(Item2);
                }
            );
        }
        
        public void Subscribe(Action<T1, T2> Action)
        {
            Actions.Add
            (
                (Item1, Item2) =>
                {
                    Action(Item1, Item2);
                    return Task.CompletedTask;
                }
            );
        }
        
        public void Subscribe(Action<T2> Action)
        {
            Actions.Add
            (
                (_, Item2) =>
                {
                    Action(Item2);
                    return Task.CompletedTask;
                }
            );
        }
        
        
        public void SubscribeIf(AsyncAction<T1, T2> Action, bool Condition)
        {
            if (Condition)
            {
                Subscribe(Action);
            }
        }
        
        public void SubscribeIf(AsyncAction<T2> Action, bool Condition)
        {
            if (Condition)
            {
                Subscribe(Action);
            }
        }
        
        public void SubscribeIf(Action<T1, T2> Action, bool Condition)
        {
            if (Condition)
            {
                Subscribe(Action);
            }
        }
        
        public void SubscribeIf(Action<T2> Action, bool Condition)
        {
            if (Condition)
            {
                Subscribe(Action);
            }
        }
        

        public async Task Invoke(T1 Item1, T2 Item2)
        {
            foreach (var Action in Actions)
            {
                await Action(Item1, Item2);
            }
        }
    }
}