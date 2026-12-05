namespace Consolio
{
    public sealed class TooSmallScreen : Session
    {
        private readonly Vector2Int MinSize;
        
        public override Vector2Int MinScreenSize => new(0, 0);

        
        public TooSmallScreen(Vector2Int MinScreenSize)
        {
            MinSize = MinScreenSize;
        }
        
        
        public override void OnKeyDown(ConsoleKeyInfo KeyInfo)
        {
            var ScreenSize = SessionContext.ScreenSize;
            
            if (ScreenSize >= MinSize)
            {
                Exit();
            }
        }
    }
}