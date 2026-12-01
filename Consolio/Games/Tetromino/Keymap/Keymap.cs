using static System.ConsoleKey;

namespace Consolio.Tetromino
{
    public sealed class Keymap : Keymap<TetrominoAction, TetrominoPauseAction>
    {
        public static readonly Keymap Default = new()
        {
            MoveLeft    = [LeftArrow, A, H],
            MoveRight   = [RightArrow, D, L],
            RotateLeft  = [Q, J],
            RotateRight = [UpArrow, E, K],
            HardDrop    = [Spacebar],
            Pause       = [Escape],
            Resume      = [Enter],
            Exit        = [Backspace, Q]
        };


        public ConsoleKey[] MoveLeft
        {
            get;
            init => field = BindKeys(value, TetrominoAction.MoveLeft);
        } = [];

        public ConsoleKey[] MoveRight
        {
            get;
            init => field = BindKeys(value, TetrominoAction.MoveRight);
        } = [];

        public ConsoleKey[] RotateLeft
        {
            get;
            init => field = BindKeys(value, TetrominoAction.RotateLeft);
        } = [];

        public ConsoleKey[] RotateRight
        {
            get;
            init => field = BindKeys(value, TetrominoAction.RotateRight);
        } = [];

        public ConsoleKey[] HardDrop
        {
            get;
            init => field = BindKeys(value, TetrominoAction.HardDrop);
        } = [];

        public ConsoleKey[] Pause
        {
            get;
            init => field = BindKeys(value, TetrominoAction.Pause);
        } = [];

        public ConsoleKey[] Resume
        {
            get;
            init => field = BindKeys(value, TetrominoPauseAction.Resume);
        } = [];

        public ConsoleKey[] Exit
        {
            get;
            init => field = BindKeys(value, TetrominoPauseAction.Exit);
        } = [];


        public override IEnumerable<KeyBinds> GetBinds()
        {
            yield return new KeyBinds(MoveLeft, "◀", "ML");
            yield return new KeyBinds(MoveRight, "▶", "MR");
            yield return new KeyBinds(RotateLeft, "↺", "RL");
            yield return new KeyBinds(RotateRight, "↻", "RR");
            yield return new KeyBinds(HardDrop, "⤓", "HD");
            yield return new KeyBinds(Pause, "⏸", "Ps");
            yield return new KeyBinds(Resume, "▷", "Rs");
            yield return new KeyBinds(Exit, "✕", "Ex");
        }
    }
}