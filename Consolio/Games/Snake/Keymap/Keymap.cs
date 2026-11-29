using static System.ConsoleKey;

namespace Consolio.Snake
{
    public sealed class Keymap
    {
        public static readonly Keymap Default = new()
        {
            Left       = [LeftArrow, A],
            Up         = [UpArrow, W],
            Right      = [RightArrow, D],
            Down       = [DownArrow, S],
            Accelerate = [Spacebar],
            Pause      = [Escape],
            Resume     = [Enter],
            Exit       = [Backspace, Q]
        };

        private readonly Dictionary<ConsoleKey, SnakeAction> Map = new();
        private readonly Dictionary<ConsoleKey, SnakePauseAction> PauseMap = new();

        public ConsoleKey[] Left
        {
            get;
            init => field = BindKeys(value, SnakeAction.Left);
        } = [LeftArrow, A];
        
        public ConsoleKey[] Up
        {
            get;
            init => field = BindKeys(value, SnakeAction.Up);
        } = [UpArrow, W];
        
        public ConsoleKey[] Right
        {
            get;
            init => field = BindKeys(value, SnakeAction.Right);
        } = [RightArrow, D];
        
        public ConsoleKey[] Down
        {
            get;
            init => field = BindKeys(value, SnakeAction.Down);
        } = [DownArrow, S];
        
        public ConsoleKey[] Accelerate
        {
            get;
            init => field = BindKeys(value, SnakeAction.Accelerate);
        } = [Spacebar];
        
        public ConsoleKey[] Pause
        {
            get;
            init => field = BindKeys(value, SnakeAction.Pause);
        } = [Escape];
        
        public ConsoleKey[] Resume
        {
            get;
            init => field = BindKeys(value, SnakePauseAction.Resume);
        } = [Enter];
        
        public ConsoleKey[] Exit
        {
            get;
            init => field = BindKeys(value, SnakePauseAction.Exit);
        } = [Backspace, Q];


        internal SnakeAction GetAction(ConsoleKey Key)
        {
            return Map.GetValueOrDefault(Key);
        }
        
        internal SnakePauseAction GetPauseAction(ConsoleKey Key)
        {
            return PauseMap.GetValueOrDefault(Key);
        }
        
        
        private ConsoleKey[] BindKeys(ConsoleKey[] Keys, SnakeAction Action)
        {
            return Map.Add(Keys, Action);
        }
        
        private ConsoleKey[] BindKeys(ConsoleKey[] Keys, SnakePauseAction Action)
        {
            return PauseMap.Add(Keys, Action);
        }
    }
}