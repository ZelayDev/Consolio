using static System.ConsoleKey;

namespace Consolio.Snake
{
    public sealed class Keymap : Keymap<SnakeAction, SnakePauseAction>
    {
        public static readonly Keymap Default = new()
        {
            Left       = [LeftArrow, A, H],
            Up         = [UpArrow, W, K],
            Right      = [RightArrow, D, L],
            Down       = [DownArrow, S,J],
            Accelerate = [Spacebar],
            Pause      = [Escape],
            Resume     = [Enter],
            Exit       = [Backspace, Q]
        };
        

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


        public override IEnumerable<KeyBinds> GetBinds()
        {
            yield return new(Left, "←", "ML");
            yield return new(Up, "↑", "MU");
            yield return new(Right, "→", "MR");
            yield return new(Down, "↓", "MD");
            yield return new(Accelerate, "⇒", "Ac");
            yield return new(Pause, "⏸", "Ps");
            yield return new(Resume, "▷", "Rs");
            yield return new(Exit, "✕", "Ex");
        }
    }
}