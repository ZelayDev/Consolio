namespace Consolio
{
    public sealed class SessionContext
    {
        private readonly AppManager AppManager;
        
        
        public int ScreenWidth => AppManager.ScreenWidth;
        
        public int ScreenHeight => AppManager.ScreenHeight;
        
        public Vector2Int ScreenSize => AppManager.ScreenSize;
        
        
        public SessionContext(AppManager Manager)
        {
            AppManager = Manager;
        }
        
        public SessionContext(SessionContext Session)
        {
            AppManager = Session.AppManager;
        }
        
        
        public void Update()
        {
            AppManager.Update();
        }
        
        public void Check()
        {
            AppManager.Check();
        }

        public void Check<T>(T Item1)
        {
            AppManager.Check();
        }
        
        public void Check<T>(T Item1, T Item2)
        {
            AppManager.Check();
        }
    }
}