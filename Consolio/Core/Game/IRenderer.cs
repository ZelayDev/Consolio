namespace Consolio
{
    public interface IRenderer
    {
        public Vector2Int MinScreenSize { get; }

        public void OnScreenSizeChanged(int ScreenWidth, int ScreenHeight);
    }
}