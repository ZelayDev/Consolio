using System.Runtime.CompilerServices;
using System.Text;

namespace Consolio.Snake
{
    internal sealed class Renderer : IRenderer
    {
        private readonly Snake Snake;
        private readonly Field Field;

        private readonly Theme   Theme;
        private readonly Keymap  Keymap;
        private readonly Anchors Anchors;

        private readonly ISnakePalette Palette;

        private readonly string BackgroundColor;
        private readonly string SnakeColor;
        private readonly string FoodColor;
        private readonly string ScoreColor;

        private SessionContext Context;


        public Vector2Int MinScreenSize => Anchors.MinScreenSize;


        public Renderer(Snake Snake, Field Field, Config Config)
        {
            this.Snake = Snake;
            this.Field = Field;

            Context = null!;

            Theme  = Config.Theme;
            Keymap = Config.Keymap;
            
            Anchors = new Anchors(Config);

            Palette = Theme.GetPalette();

            BackgroundColor = Theme.BackgroundColor.GetEscapeSequence();
            SnakeColor      = Theme.SnakeColor.GetEscapeSequence();
            FoodColor       = Theme.FoodColor.GetEscapeSequence();
            ScoreColor      = Theme.IndicatorColor.GetEscapeSequence();
        }


        public void Initialize(SessionContext Context)
        {
            this.Context = Context;
            
            Context.Update();
            Snake.Length.Changed += UpdateScore;
            Snake.PausedChanged  += OnPausedChanged;
        }

        public void OnScreenSizeChanged(int ScreenWidth, int ScreenHeight)
        {
            Anchors.Update(ScreenWidth, ScreenHeight);
            Console.Clear();
            DrawUI();
        }


        public void Update(Vector2Int Position)
        {
            Context.Check();

            var Cell  = Field[Position];
            var View  = Palette.GetPart(Cell);
            var Color = Cell.IsEmpty ? BackgroundColor : SnakeColor;
            var Point = GetConsolePosition(Position);

            Console.Write($"{Color}\x1b[{Point.Y + 1};{Point.X + 1}H{View}\x1b[0m");
        }

        public void DrawFood(Vector2Int Position)
        {
            var Point = GetConsolePosition(Position);
            Console.Write($"{FoodColor}\x1b[{Point.Y + 1};{Point.X + 1}H{Theme.Food}\x1b[0m");
        }

        public void ShowGameOver()
        {
            
        }

        public void OnPausedChanged(bool Paused)
        {
            
        }


        private void UpdateScore(int Old, int New)
        {
            var Text  = New.ToString();
            var Color = ScoreColor;
            var Point = Anchors.StatisticContent;
            
            Point.X -= Text.Length;
            
            Console.Write($"\x1b[{Point.Y + 1};{Point.X + 1}H{Color}{Text}");
        }
        

        private void DrawUI()
        {
            var Anchors = this.Anchors;
            var Theme   = this.Theme;
            var Builder = new StringBuilder(512);

            Builder.DrawBorder(Anchors.HeaderStart, Anchors.HeaderSize, Theme.BorderStyle)
                   .Append(Theme.Header);

            Builder.DrawBorder(Anchors.StatisticStart, Anchors.StatisticSize, Theme.BorderStyle)
                   .AppendIndicator("SCORE", Theme.ScoreColor, Snake.Length.Value, Theme.IndicatorColor, Anchors.StatisticSize.X - 2, Theme.LeaderDots);

            DrawField(Builder);
            DrawKeymap(Builder);

            Console.Out.Write(Builder);
        }

        private void DrawField(StringBuilder Builder)
        {
            var Palette = this.Palette;
    
            var Field   = this.Field;
            var CursorX = Anchors.FieldContent.X;

            var Width = Field.Width;

            var BackgroundColor = this.BackgroundColor;
            var SnakeColor      = this.SnakeColor;

            var IsSnake = false;
            
            Builder.DrawBorder(Anchors.FieldStart, Anchors.FieldSize, Theme.BorderStyle)
                   .SetCursorPosition(Anchors.FieldContent)
                   .Append(BackgroundColor);

            for (var y = Field.Height - 1; y >= 0; y--)
            {
                for (var x = 0; x < Width; x++)
                {
                    var Cell     = Field[x, y];
                    var HasSnake = !Cell.IsEmpty;

                    if (HasSnake != IsSnake)
                    {
                        IsSnake = HasSnake;
                        Builder.Append(IsSnake ? SnakeColor : BackgroundColor);
                    }

                    Builder.Append(Palette.GetPart(Cell));
                }

                Builder.NextLine(CursorX);
            }
        }
        
        private void DrawKeymap(StringBuilder Builder)
        {
            var Start = Anchors.KeymapStart + Vector2Int.OneOne;
            var Size  = Anchors.KeymapSize.X - 1;
            var View  = new KeymapView(Keymap, Theme.KeymapIcons, Theme.LeaderDots, Theme.KeymapBinds, Theme.UseActionIcons);
            
            Builder.DrawBorder(Anchors.KeymapStart, Anchors.KeymapSize, Theme.BorderStyle)
                   .DrawKeymap(Start, Size, View);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Vector2Int GetConsolePosition(Vector2Int Cell)
        {
            var Start = Anchors.FieldContent;

            var X = Start.X + Cell.X * Theme.CellLength;
            var Y = Start.Y + (Field.Height - 1 - Cell.Y);

            return new Vector2Int(X, Y);
        }
    }
}