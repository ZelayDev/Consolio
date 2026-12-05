namespace Consolio
{
    public interface ISession : IRenderer
    {
        public bool IsClosed { get; }
        
        public bool AutoScreenUpdate { get; }

        
        public void Run(SessionContext Context);
        
        public void OnEnter();

        public void OnLeave();

        public void OnExit();
        
        public void OnKeyDown(ConsoleKeyInfo KeyInfo);
    }
}