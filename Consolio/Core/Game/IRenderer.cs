namespace Consolio
{
    public interface IRenderer
    {
        public Vector2Int GetMinScreenSize();

        public Task OnScreenSizeChanged(Vector2Int ScreenSize);
    }
}