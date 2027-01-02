using System.Text;

namespace Consolio
{
    public sealed class Hub : Session
    {
        #region Constants & StaticFields
        private const string SectionTitle = "Games";

        private static readonly GameFactory[] GameFactories =
        [
            new("Tetromino", static Manager => new Tetromino.Tetromino(Manager)),
            new("Snake", static Manager => new Snake.Snake(Manager)),
            new("Sudoku", static Manager => new Sudoku.Sudoku(Manager))
        ];

        private static readonly string[] HeaderLines =
        [
            @"⣾⠟⠛⠛⣷",
            @"⣿⠀⠀⠀⠀⢰⡿⠛⠛⢿⡆⣿⠞⠛⠻⣦⢰⡿⠛⠛⢿⡆⣾⠟⠛⠻⣷⠀⣿⠀⠛⠀⣾⠟⠛⠻⣷",
            @"⣿⠀⠀⠀⠀⢸⡇⠀⠀⢸⡇⣿⠀⠀⠀⣿⠸⣧⣀⣀⡈⠁⣿⠀⠀⠀⣿⠀⣿⠀⣿⠀⣿⠀⠀⠀⣿",
            @"⣿⠀⠀⠀⣀⢸⡇⠀⠀⢸⡇⣿⠀⠀⠀⣿⢀⡈⠉⠉⢻⡆⣿⠀⠀⠀⣿⠀⣿⠀⣿⠀⣿⠀⠀⠀⣿",
            @"⢿⣦⣤⣴⡿⠸⣷⣤⣤⣾⠇⣿⠀⠀⠀⣿⠸⣷⣤⣤⣾⠃⢿⣦⣤⣴⡿⠀⣿⠀⣿⠀⢿⣦⣤⣴⡿"
        ];

        private static readonly Vector2Int HeaderSize = new(HeaderLines.Max(static Line => Line.Length), HeaderLines.Length);
        private static readonly Vector2Int MenuSize   = new(GetLongestNameLength(GameFactories) + 4, GameFactories.Length);
        #endregion

        #region Fields
        private readonly HubTheme        Theme;
        private readonly Observable<int> Selection;

        private Vector2Int Start;
        #endregion

        #region Properties
        public override bool AutoScreenCheck => true;
        #endregion

        #region Constructors
        public Hub(AppManager Manager) : base(Manager)
        {
            Theme     = LoadTheme();
            Selection = new Observable<int>();
            Selection.Changed.Subscribe(UpdateSelection);
        }
        #endregion

        #region Session
        protected override async Task OnEnter()
        {
            await UpdateScreen();
        }


        public override async Task OnKeyDown(ConsoleKeyInfo KeyInfo)
        {
            switch (KeyInfo.Key)
            {
                case ConsoleKey.DownArrow or ConsoleKey.S:
                    await MoveSelectionDown();
                    break;

                case ConsoleKey.UpArrow or ConsoleKey.W:
                    await MoveSelectionUp();
                    break;

                case ConsoleKey.Enter or ConsoleKey.Spacebar or ConsoleKey.RightArrow:
                    _ = Task.Run(() => Run(GameFactories[Selection.Value].Factory(this)));
                    break;

                case ConsoleKey.Escape or ConsoleKey.Backspace or ConsoleKey.Q:
                    Exit();
                    break;
            }
        }

        public override async Task OnScreenSizeChanged(Vector2Int ScreenSize)
        {
            await DrawMenu(ScreenSize);
        }

        public override Vector2Int GetMinScreenSize()
        {
            var Size = HeaderSize;
            Size.Y += GameFactories.Length + 2;
            //TODO: Check Y
            return HeaderSize;
        }
        #endregion

        #region Interactive
        private async Task MoveSelectionDown()
        {
            var NewSelection = Selection.Value + 1;
            if (NewSelection >= GameFactories.Length)
            {
                NewSelection = 0;
            }
            await Selection.SetValue(NewSelection);
        }

        private async Task MoveSelectionUp()
        {
            var NewSelection = Selection.Value - 1;
            if (NewSelection < 0)
            {
                NewSelection = GameFactories.Length - 1;
            }
            await Selection.SetValue(NewSelection);
        }
        #endregion

        #region Visual
        private async Task DrawMenu(Vector2Int ScreenSize)
        {
            await CheckScreen();

            var Theme   = this.Theme;
            var Builder = new StringBuilder(512);

            var SeparatorWidth = MenuSize.X + 2;

            var HeaderStart    = new Vector2Int((ScreenSize.X - HeaderSize.X) / 2, 0);
            var SectionStart   = new Vector2Int((ScreenSize.X - SectionTitle.Length) / 2, HeaderSize.Y + 1);
            var SeparatorStart = new Vector2Int((ScreenSize.X - SeparatorWidth) / 2, 0);
            var MenuStart      = new Vector2Int((ScreenSize.X - MenuSize.X - 1) / 2, SectionStart.Y + 2);

            Start = MenuStart;

            void DrawSeparator(int Y)
            {
                Builder.SetColor(Theme.SeparatorColor)
                       .SetCursorPosition(SeparatorStart.X, Y)
                       .Append('━', SeparatorWidth);
            }

            Builder.SetColor(Theme.HeaderColor);
            Builder.SetCursorX(HeaderStart.X);

            foreach (var Line in HeaderLines)
            {
                Builder.Append(Line);
                Builder.NextLine(HeaderStart.X);
            }

            DrawSeparator(HeaderSize.Y);

            Builder.SetColor(Theme.SectionColor)
                   .SetCursorPosition(SectionStart.X, SectionStart.Y)
                   .Append(SectionTitle);

            DrawSeparator(SectionStart.Y + 1);

            DrawMenu(Builder, MenuStart.X, MenuStart.Y);

            Builder.ResetColor();

            Console.Clear();
            await Console.Out.WriteAsync(Builder);
        }

        private async Task UpdateSelection(int Old, int New)
        {
            await CheckScreen();

            var Start = this.Start;

            var Builder = new StringBuilder();

            Builder.SetCursorPosition(Start.X, Start.Y + Old)
                   .SetColor(Theme.NameColor)
                   .Append("  ")
                   .Append(GameFactories[Old].Name)
                   .SetCursorX(Start.X + MenuSize.X)
                   .Append("  ");

            Builder.SetCursorPosition(Start.X, Start.Y + New)
                   .SetColor(Theme.SelectedNameColor)
                   .Append("< ")
                   .Append(GameFactories[New].Name)
                   .SetCursorX(Start.X + MenuSize.X)
                   .Append(" >");

            await Console.Out.WriteAsync(Builder);
        }


        private void DrawMenu(StringBuilder Builder, int StartX, int StartY)
        {
            var Theme     = this.Theme;
            var Selection = this.Selection.Value;
            var Games     = GameFactories;

            var CursorX = StartX + 2;

            Builder.SetCursorY(StartY);

            if (Selection > 0)
            {
                Builder.SetColor(Theme.NameColor);

                for (var i = 0; i < Selection; i++)
                {
                    Builder.SetCursorX(CursorX)
                           .Append(Games[i].Name)
                           .Append('\n');
                }
            }

            Builder.SetColor(Theme.SelectedNameColor)
                   .SetCursorX(StartX)
                   .Append("< ")
                   .Append(Games[Selection].Name)
                   .SetCursorX(Start.X + MenuSize.X)
                   .Append(" >\n");

            if (Selection < GameFactories.Length - 1)
            {
                Builder.SetColor(Theme.NameColor);

                for (var i = Selection + 1; i < Games.Length; i++)
                {
                    Builder.SetCursorX(CursorX)
                           .Append(Games[i].Name)
                           .Append('\n');
                }
            }
        }
        #endregion

        #region HelperMethods
        private static int GetLongestNameLength(GameFactory[] Games)
        {
            return Games.Select(static Game => Game.Name.Length).Max();
        }

        private static HubTheme LoadTheme()
        {
            return HubTheme.Default;
        }
        #endregion
    }
}