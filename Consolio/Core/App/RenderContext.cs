namespace Consolio
{
    public sealed class RenderContext
    {
        private readonly AppManager AppManager;
        private readonly Session    Source;

        public RenderContext(Session Source, AppManager AppManager)
        {
            this.AppManager = AppManager;
            this.Source     = Source;
        }
        
        
        public async Task UpdateScreen()
        {
            await AppManager.UpdateScreenSize(Source);
        }

        public async Task CheckScreen()
        {
            await AppManager.CheckScreenSize(Source);
        }

        public async Task CheckScreen<T>(T Item1)
        {
            await CheckScreen();
        }

        public async Task CheckScreen<T>(T Item1, T Item2)
        {
            await CheckScreen();
        }
    }
}