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
            yield return new KeyBinds(MoveLeft, SpecialChars.LeftString, "ML");
            yield return new KeyBinds(MoveRight, SpecialChars.RightString, "MR");
            yield return new KeyBinds(RotateLeft, SpecialChars.RotateLeftString, "RL");
            yield return new KeyBinds(RotateRight, SpecialChars.RotateRightString, "RR");
            yield return new KeyBinds(HardDrop, SpecialChars.DropString, "HD");
            yield return new KeyBinds(Pause, SpecialChars.PauseString, "Ps");
            yield return new KeyBinds(Resume, SpecialChars.ResumeString, "Rs");
            yield return new KeyBinds(Exit, SpecialChars.ExitString, "Ex");
        }
    }
}