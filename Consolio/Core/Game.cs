namespace Consolio
{
    public abstract class Game
    {
        public abstract IScreen Screen { get; }
        
        public abstract Task Run();
    }
}