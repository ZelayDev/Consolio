namespace Consolio
{
    public interface ITickable
    {
        public int GetTickDelay();

        public Task Tick();
    }
}