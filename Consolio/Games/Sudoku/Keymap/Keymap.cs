using static System.ConsoleKey;

namespace Consolio.Sudoku
{
    public sealed class Keymap : Keymap<SudokuAction, SudokuPauseAction>
    {
        public static readonly Keymap Default = new()
        {
            Set1      = [D1, NumPad1],
            Set2      = [D2, NumPad2],
            Set3      = [D3, NumPad3],
            Set4      = [D4, NumPad4],
            Set5      = [D5, NumPad5],
            Set6      = [D6, NumPad6],
            Set7      = [D7, NumPad7],
            Set8      = [D8, NumPad8],
            Set9      = [D9, NumPad9],
            Remove    = [R],
            MoveLeft  = [LeftArrow, H, A],
            MoveUp    = [UpArrow, J, W],
            MoveRight = [RightArrow, L, D],
            MoveDown  = [DownArrow, J, S],
            Pause     = [Escape],
            Resume    = [Enter],
            Exit      = [Backspace, Q]
        };

        public ConsoleKey[] Set1
        {
            get;
            init => field = BindKeys(value, SudokuAction.Set1);
        }

        public ConsoleKey[] Set2
        {
            get;
            init => field = BindKeys(value, SudokuAction.Set2);
        }

        public ConsoleKey[] Set3
        {
            get;
            init => field = BindKeys(value, SudokuAction.Set3);
        }

        public ConsoleKey[] Set4
        {
            get;
            init => field = BindKeys(value, SudokuAction.Set4);
        }

        public ConsoleKey[] Set5
        {
            get;
            init => field = BindKeys(value, SudokuAction.Set5);
        }

        public ConsoleKey[] Set6
        {
            get;
            init => field = BindKeys(value, SudokuAction.Set6);
        }

        public ConsoleKey[] Set7
        {
            get;
            init => field = BindKeys(value, SudokuAction.Set7);
        }

        public ConsoleKey[] Set8
        {
            get;
            init => field = BindKeys(value, SudokuAction.Set8);
        }

        public ConsoleKey[] Set9
        {
            get;
            init => field = BindKeys(value, SudokuAction.Set9);
        }

        public ConsoleKey[] Remove
        {
            get;
            init => field = BindKeys(value, SudokuAction.Remove);
        }

        public ConsoleKey[] MoveLeft
        {
            get;
            init => field = BindKeys(value, SudokuAction.MoveLeft);
        }

        public ConsoleKey[] MoveUp
        {
            get;
            init => field = BindKeys(value, SudokuAction.MoveUp);
        }

        public ConsoleKey[] MoveRight
        {
            get;
            init => field = BindKeys(value, SudokuAction.MoveRight);
        }

        public ConsoleKey[] MoveDown
        {
            get;
            init => field = BindKeys(value, SudokuAction.MoveDown);
        }

        public ConsoleKey[] Pause
        {
            get;
            init => field = BindKeys(value, SudokuAction.Pause);
        }

        public ConsoleKey[] Resume
        {
            get;
            init => field = BindKeys(value, SudokuPauseAction.Resume);
        } = [Enter];

        public ConsoleKey[] Exit
        {
            get;
            init => field = BindKeys(value, SudokuPauseAction.Exit);
        } = [Backspace, Q];


        public override IEnumerable<KeyBinds> GetBinds()
        {
            yield return new KeyBinds(Set1, "1", "1");
            yield return new KeyBinds(Set2, "2", "2");
            yield return new KeyBinds(Set3, "3", "3");
            yield return new KeyBinds(Set4, "4", "4");
            yield return new KeyBinds(Set5, "5", "5");
            yield return new KeyBinds(Set6, "6", "6");
            yield return new KeyBinds(Set7, "7", "7");
            yield return new KeyBinds(Set8, "8", "8");
            yield return new KeyBinds(Set9, "9", "9");
            yield return new KeyBinds(Remove, SpecialChars.RemoveString, "Rm");
            yield return new KeyBinds(MoveLeft, SpecialChars.LeftString, "ML");
            yield return new KeyBinds(MoveUp, SpecialChars.UpString, "MU");
            yield return new KeyBinds(MoveRight, SpecialChars.RightString, "MR");
            yield return new KeyBinds(MoveDown, SpecialChars.DownString, "MD");
            yield return new KeyBinds(Pause, SpecialChars.PauseString, "Ps");
            yield return new KeyBinds(Resume, SpecialChars.ResumeString, "Rs");
            yield return new KeyBinds(Exit, SpecialChars.ExitString, "Ex");
        }
    }
}