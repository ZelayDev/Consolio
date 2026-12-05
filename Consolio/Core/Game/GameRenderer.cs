namespace Consolio
{
    public abstract class GameRenderer : IRenderer
    {
        private readonly RenderContext Context;

        
        protected GameRenderer(RenderContext Context)
        {
            this.Context = Context;
        }
        
        
        public abstract Vector2Int GetMinScreenSize();

        public abstract Task OnScreenSizeChanged(Vector2Int ScreenSize);
        
        
        protected async Task UpdateScreen()
        {
            await Context.UpdateScreen();
        }

        protected async Task CheckScreen()
        {
            await Context.CheckScreen();
        }

        protected async Task CheckScreen<T>(T Item1)
        {
            await Context.CheckScreen();
        }

        protected async Task CheckScreen<T>(T Item1, T Item2)
        {
            await Context.CheckScreen();
        }
    }
}