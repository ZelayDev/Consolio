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
            Down       = [DownArrow, S, J],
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
            yield return new KeyBinds(Left, SpecialChars.LeftString, "ML");
            yield return new KeyBinds(Up, SpecialChars.UpString, "MU");
            yield return new KeyBinds(Right, SpecialChars.RightString, "MR");
            yield return new KeyBinds(Down, SpecialChars.DownString, "MD");
            yield return new KeyBinds(Accelerate, SpecialChars.AccelerateString, "Ac");
            yield return new KeyBinds(Pause, SpecialChars.PauseString, "Ps");
            yield return new KeyBinds(Resume, SpecialChars.ResumeString, "Rs");
            yield return new KeyBinds(Exit, SpecialChars.ExitString, "Ex");
        }
    }
}