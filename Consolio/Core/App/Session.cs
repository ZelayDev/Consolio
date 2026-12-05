namespace Consolio
{
    public abstract class Session : ISession
    {
        protected SessionContext SessionContext { get; private set; }
        
        
        public bool IsClosed { get; private set; }

        public abstract Vector2Int MinScreenSize { get; }
        
        public virtual bool AutoScreenUpdate => false;


        public void Run(SessionContext Context)
        {
            SessionContext = Context;
            Run();
        }


        protected virtual void Run() { }


        public virtual void OnEnter()
        {
            
        }

        public virtual void OnLeave()
        {
            
        }

        public virtual void OnExit()
        {
            IsClosed = true;
        }

        
        public virtual void OnKeyDown(ConsoleKeyInfo KeyInfo) { }
        
        public virtual void OnScreenSizeChanged(int ScreenWidth, int ScreenHeight) { }


        //TODO
        protected void Exit()
        {
            
        }
    }
}