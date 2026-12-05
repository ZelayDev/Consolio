using System.Text;

namespace Consolio.Tetromino
{
    internal sealed class Renderer : IRenderer
    {
        private readonly Keymap    Keymap;
        private readonly Theme     Theme;
        private readonly Anchors   Anchors;
        private readonly Tetromino Tetromino;
        private readonly Field     Field;

        private readonly BorderStyle BorderStyle;
        private readonly string[]    Palette;

        private readonly string BlockView;
        private readonly string EmptyView;


        public Renderer(Tetromino Tetromino, Field Field, Config Config)
        {
            this.Tetromino = Tetromino;
            this.Field     = Field;

            Keymap = Config.Keymap;
            Theme  = Config.Theme;

            BlockView = Theme.Block;
            EmptyView = Theme.Empty;

            Anchors = new Anchors(Config);

            BorderStyle = Theme.BorderStyle;
            Palette     = Array.ConvertAll(Theme.Colors, static Color => $"\x1b[38;2;{Color.R};{Color.G};{Color.B}m");
        }


        public async Task Initialize()
        {
            Tetromino.PausedChanged.Subscribe(UpdatePaused);
            Tetromino.Score.Changed.Subscribe(UpdateScore);
            Tetromino.Lines.Changed.Subscribe(UpdateLines);
            Tetromino.Level.Changed.Subscribe(UpdateLevel);

            Tetromino.CurrentBlock.Changed.Subscribe(UpdateBlock);
            Tetromino.Shadow.Changed.Subscribe(UpdateBlock);
            Tetromino.OnBlockPlaced.Subscribe(UpdateBlockCount);
            Tetromino.NextBlocksChanged.Subscribe(UpdateNextBlocks);

            await UpdateScreen();
        }

        public async Task UpdateLinesAbove(int Line)
        {
            await CheckScreen();

            var Field   = this.Field;
            var Palette = this.Palette;
            var Anchors = this.Anchors;

            var BlockView = this.BlockView;
            var EmptyView = this.EmptyView;

            var Size  = Field.Size;
            var Start = Anchors.FieldContent;

            var CursorX = $"\x1b[{Start.X + 1}G";
            var Builder = new StringBuilder(512);

            var LastColor = -1;

            void DrawLine(int Y)
            {
                for (var i = 0; i < Size.X; i++)
                {
                    var Cell = Field[i, Y];
                    var View = Cell != 0 ? BlockView : EmptyView;

                    if (Cell != LastColor)
                    {
                        Builder.Append(Palette[Cell]);
                        LastColor = Cell;
                    }

                    Builder.Append(View);
                }
            }

            Builder.SetCursorPosition(Start);

            for (var i = Size.Y - 1; i >= Line; i--)
            {
                DrawLine(i);
                Builder.Append('\n');
                Builder.Append(CursorX);
            }

            Builder.ResetColor();

            Console.Out.Write(Builder);
        }

        public async Task ShowGameOver()
        {
            await DrawOverlay("GAME OVER");
        }


        public Vector2Int GetMinScreenSize()
        {
            return Anchors.MinScreenSize;
        }

        public async Task OnScreenSizeChanged(Vector2Int ScreenSize)
        {
            Anchors.Update(ScreenSize);
            Console.Clear();
            await DrawUI();
        }


        private async Task UpdateBlocks()
        {
            await UpdateBlock(Tetromino.CurrentBlock);
            await UpdateBlock(Tetromino.Shadow);
        }

        private async Task UpdateBlock(Observable<PlacedBlock> Block)
        {
            var Value = Block.Value;
            await UpdateBlock(Value, Value);
        }

        private async Task UpdateBlock(PlacedBlock Old, PlacedBlock New)
        {
            await CheckScreen();
            
            if (New.Block.Id == Old.Block.Id)
            {
                RemoveBlock(Old);
            }
            DrawBlock(New);
        }

        private async Task UpdateNextBlocks(Queue<Block> Queue)
        {
            await CheckScreen();
            
            var Builder = new StringBuilder(128);

            var Start = Anchors.NextBlocksContent;
            var Size  = Anchors.NextBlocks;

            var Total  = Size.X * Size.Y;
            var Filled = Math.Min(Queue.Count, Total);

            var Colors = Palette;
            var Blocks = Theme.Blocks;

            if (Filled == 0)
            {
                return;
            }

            var Index = 0;

            foreach (var Block in Queue)
            {
                if (Index >= Total)
                {
                    break;
                }

                var X = Start.X + Index / Size.Y * 6;
                var Y = Start.Y + Index % Size.Y * 2;

                var Color = Colors[Block.Color % Colors.Length];
                var View  = Blocks[Block.Index >> 4];

                Builder.SetCursorPosition(X, Y)
                       .Append(Color)
                       .Append(View);

                Index++;
            }

            Builder.ResetColor();
            Console.Out.Write(Builder);
        }


        private async Task UpdateScore(int Old, int New)
        {
            await UpdateIndicator(Anchors.ScorePosition, New);
        }

        private async Task UpdateLines(int Old, int New)
        {
            await UpdateIndicator(Anchors.LinesPosition, New);
        }

        private async Task UpdateLevel(int Old, int New)
        {
            await UpdateIndicator(Anchors.LevelPosition, New);
        }

        private async Task UpdateIndicator(Vector2Int Position, int Value)
        {
            await CheckScreen();
            
            var Builder = new StringBuilder(64);
            var String  = Value.ToString();

            Builder.SetCursorPosition(Position.X - String.Length, Position.Y)
                   .Append(String, Theme.IndicatorColor)
                   .ResetColor();

            await Console.Out.WriteAsync(Builder);
        }


        private async Task UpdateBlockCount(int Index, int Count)
        {
            await CheckScreen();
            
            var String   = Count.ToString();
            var Position = Anchors.BlockStatisticContent + new Vector2Int(-String.Length, Index * 2 + 1);
            var Builder  = new StringBuilder(64);

            Builder.SetCursorPosition(Position).SetColor(Theme.IndicatorColor).Append(String).ResetColor();
            await Console.Out.WriteAsync(Builder);
        }

        private async Task UpdatePaused(bool New)
        {
            if (New)
            {
                await DrawOverlay("PAUSE");
            }
            else
            {
                await HideOverlay();
            }
        }


        private async Task DrawOverlay(string Text)
        {
            await CheckScreen();
            
            var Builder = new StringBuilder(256);

            var Border  = Theme.BorderStyle;
            var Palette = Border.Palette;

            var FieldSize     = Anchors.FieldSize;
            var FieldPosition = Anchors.FieldStart;

            var X = FieldPosition.X;
            var Y = FieldPosition.Y + (FieldSize.Y >> 1) - 1;

            var StartX = X + 1;

            var Inner = FieldSize.X - 2;
            var TextX = X + 1 + ((Inner - Text.Length) >> 1);

            Builder.SetCursorPosition(X, Y);

            void DrawLine()
            {
                Builder.SetColor(Border.Color)
                       .Append(Palette[6])
                       .Append(Palette[0], Inner)
                       .Append(Palette[7]);
            }

            DrawLine();

            Builder.NextLine(StartX)
                   .Append(' ', TextX - X - 1)
                   .Append(Text, Theme.PauseColor)
                   .Append(' ', X + FieldSize.X - 1 - TextX - Text.Length)
                   .NextLine(X);

            DrawLine();

            Builder.ResetColor();
            Console.Out.Write(Builder);
        }

        private async Task HideOverlay()
        {
            await CheckScreen();
            
            var Builder = new StringBuilder(256);

            var Border  = Theme.BorderStyle;
            var Palette = Border.Palette;

            var FieldSize     = Anchors.FieldSize;
            var FieldPosition = Anchors.FieldStart;

            var X = FieldPosition.X;
            var Y = FieldPosition.Y + (FieldSize.Y >> 1) - 1;

            var StartX = X + 1;
            var EndX   = X + FieldSize.X - 1;

            var Field       = this.Field;
            var FieldWidth  = Field.Width;
            var FieldHeight = Field.Height;

            var StartLine = FieldHeight - 1 - (Y - FieldPosition.Y - 1);

            var BlockView = this.BlockView;
            var EmptyView = this.EmptyView;

            var Colors = this.Palette;

            void DrawRow(int Line, int ScreenY)
            {
                var LastColor = -1;

                Builder.SetColor(Border.Color);
                Builder.SetCursorPosition(X, ScreenY).Append(Palette[1]);

                Builder.SetCursorPosition(StartX, ScreenY);

                for (var I = 0; I < FieldWidth; I++)
                {
                    var Cell = Field[I, Line];
                    var View = Cell != 0 ? BlockView : EmptyView;

                    if (Cell != LastColor)
                    {
                        Builder.Append(Colors[Cell]);
                        LastColor = Cell;
                    }

                    Builder.Append(View);
                }

                Builder.SetColor(Border.Color);
                Builder.SetCursorX(EndX).Append(Palette[1]);
            }

            DrawRow(StartLine, Y);
            DrawRow(StartLine - 1, Y + 1);
            DrawRow(StartLine - 2, Y + 2);

            Builder.ResetColor();
            await Console.Out.WriteAsync(Builder);

            await UpdateBlocks();
        }


        private async Task DrawUI()
        {
            var Anchors     = this.Anchors;
            var BorderStyle = this.BorderStyle;

            //Header
            UIHelper.DrawBorder(Anchors.HeaderStart, Anchors.HeaderSize, BorderStyle);
            Console.Write(Theme.Header);

            //Field
            UIHelper.DrawBorder(Anchors.FieldStart, Anchors.FieldSize, BorderStyle);
            await UpdateLinesAbove(0);

            //Statistics
            UIHelper.DrawBorder(Anchors.StatisticStart, Anchors.StatisticSize, BorderStyle);
            await DrawStatisticUI();

            //BlockStatistic
            UIHelper.DrawBorder(Anchors.BlockStatisticStart, Anchors.BlockStatisticSize, BorderStyle);
            await DrawBlockStatisticUI();

            //NextBlocks
            UIHelper.DrawBorder(Anchors.NextBlocksStart, Anchors.NextBlocksSize, BorderStyle);
            await DrawNextBlocksUI();

            //Keymap
            UIHelper.DrawBorder(Anchors.KeymapStart, Anchors.KeymapSize, BorderStyle);
            await DrawKeymap();

            if (Tetromino.Paused)
            {
                await UpdatePaused(true);
            }
            else
            {
                await UpdateBlocks();
            }
        }

        private async Task DrawStatisticUI()
        {
            var Theme   = this.Theme;
            var Builder = new StringBuilder(128);

            var CursorX    = Anchors.StatisticStart.X + 1;
            var TotalWidth = Anchors.StatisticSize.X - 2;

            var LeaderDots     = Theme.LeaderDots;
            var IndicatorColor = Theme.IndicatorColor;

            void AppendIndicator(string Header, RGBColor HeaderColor, Observable<int> Value)
            {
                Builder.AppendIndicator(Header, HeaderColor, Value.Value, IndicatorColor, TotalWidth, LeaderDots);
            }

            AppendIndicator("SCORE: ", Theme.ScoreColor, Tetromino.Score);
            Builder.NextLine(CursorX);

            AppendIndicator("LINES: ", Theme.LinesColor, Tetromino.Lines);
            Builder.NextLine(CursorX);

            AppendIndicator("LEVEL: ", Theme.LevelColor, Tetromino.Level);
            Builder.ResetColor();

            await Console.Out.WriteAsync(Builder);
        }

        private async Task DrawBlockStatisticUI()
        {
            var Theme   = this.Theme;
            var Builder = new StringBuilder(512);

            var Colors = Theme.Colors.AsSpan(2);
            var Blocks = Theme.Blocks;

            var LeaderDotsColor = Theme.LeaderDots;
            var IndicatorColor  = Theme.IndicatorColor;

            var Statistic  = Tetromino.BlockStatistic;
            var TotalWidth = Anchors.BlockStatisticSize.X - 2;
            var CursorX    = Anchors.BlockStatisticStart.X + 1;

            var NextLine = $"\n\n\x1b[{CursorX + 1}G";

            void AddBlock(Span<RGBColor> Colors, int Index, int Value, bool IsNotLast = true)
            {
                var Color = Colors[Index % Colors.Length];
                var Block = Blocks[Index];

                Builder.AppendIndicator(Block, Color, Value, IndicatorColor, TotalWidth, LeaderDotsColor);

                if (IsNotLast)
                {
                    Builder.Append(NextLine);
                }
            }

            Builder.NextLine(CursorX);

            AddBlock(Colors, 0, Statistic[0]);
            AddBlock(Colors, 1, Statistic[1]);
            AddBlock(Colors, 2, Statistic[2]);
            AddBlock(Colors, 3, Statistic[3]);
            AddBlock(Colors, 4, Statistic[4]);
            AddBlock(Colors, 5, Statistic[5]);
            AddBlock(Colors, 6, Statistic[6], false);

            Builder.ResetColor();

            await Console.Out.WriteAsync(Builder);
        }

        private async Task DrawNextBlocksUI()
        {
            var Builder = new StringBuilder(256);

            var Anchors     = this.Anchors;
            var Placeholder = Theme.QueuePlaceHolder;

            var Size   = Anchors.NextBlocks;
            var Total  = Size.X * Size.Y;
            var Filled = Math.Min(Tetromino.NextBlocks.Count, Total);

            var Start = Anchors.NextBlocksContent;

            Builder.SetColor(Placeholder.Color);

            for (var Index = Filled; Index < Total; Index++)
            {
                var X = Start.X + Index / Size.Y * 6;
                var Y = Start.Y + Index % Size.Y * 2;

                Builder.SetCursorPosition(X, Y)
                       .Append(Placeholder.Text);
            }

            Builder.ResetColor();
            await Console.Out.WriteAsync(Builder);

            await UpdateNextBlocks(Tetromino.NextBlocks);
        }

        private async Task DrawKeymap()
        {
            var Builder = new StringBuilder(128);

            var Start = Anchors.KeymapStart + Vector2Int.OneOne;
            var Size  = Anchors.KeymapSize.X - 1;
            var View  = new KeymapView(Keymap, Theme.KeymapIcons, Theme.LeaderDots, Theme.KeymapBinds, Theme.UseActionIcons);

            Builder.DrawBorder(Anchors.KeymapStart, Anchors.KeymapSize, Theme.BorderStyle)
                   .DrawKeymap(Start, Size, View);

            await Console.Out.WriteAsync(Builder);
        }


        private void RemoveBlock(PlacedBlock Block)
        {
            DrawBlock(Block, EmptyView, Palette[0]);
        }

        private void DrawBlock(PlacedBlock Block)
        {
            DrawBlock(Block, BlockView, Palette[Block.Block.Color]);
        }

        private void DrawBlock(PlacedBlock Block, string View, string Color)
        {
            var Builder = new StringBuilder(64);

            var Start       = Anchors.FieldContent;
            var Size        = Field.Size;
            var BlockLength = BlockView.Length;

            Builder.Append(Color);

            foreach (var Cell in Block.EnumerateAbsolutePositions())
            {
                if (Cell.Y < Size.Y)
                {
                    var X = Start.X + Cell.X * BlockLength;
                    var Y = Start.Y + (Size.Y - 1 - Cell.Y);

                    Builder.SetCursorPosition(X, Y);
                    Builder.Append(View);
                }
            }

            Builder.ResetColor();
            Console.Out.Write(Builder);
        }


        
        //TODO: Out methods
        private Task CheckScreen()
        {
            return Task.CompletedTask;
        }
        
        private async Task UpdateScreen()
        {
            await OnScreenSizeChanged(new Vector2Int(Console.WindowWidth, Console.WindowHeight));
        }
    }
}