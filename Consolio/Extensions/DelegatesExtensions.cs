namespace Consolio
{
    public static class DelegatesExtensions
    {
        public static AsyncAction ToAsync(this Action Action)
        {
            return () =>
            {
                Action();
                return Task.CompletedTask;
            };
        }
    }
}