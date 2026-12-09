namespace Consolio.Tetromino
{
    public sealed class Tetromino : DynamicGame
    {
        #region Constants
        private const int MaxLevel = 20;
        #endregion

        #region Data
        private readonly Config   Config;
        private readonly Field    Field;
        private readonly Renderer Renderer;

        private readonly IBlockRandomizer BlockRandomizer;

        internal readonly Observable<int> Score = new();
        internal readonly Observable<int> Lines = new();
        internal readonly Observable<int> Level = new();

        internal readonly Observable<PlacedBlock> CurrentBlock = new();
        internal readonly Observable<PlacedBlock> Shadow       = new();
        internal readonly Queue<Block>            NextBlocks;

        private readonly int[] PlacedBlocks = new int[7];

        internal readonly AsyncEvent<int, int>     OnBlockPlaced = new();
        internal readonly AsyncEvent<Queue<Block>> NextBlocksChanged = new();

        private readonly Vector2Int StartBlockPosition;

        private int Delay;
        #endregion

        #region Properties
        public ReadOnlySpan<int> BlockStatistic => PlacedBlocks;
        #endregion

        #region Constructors
        public Tetromino(Session Base) : base(Base)
        {
            Config   = ConfigLoader.Load("Tetromino", Config.Default);
            Field    = new Field(Config.FieldSize);
            Renderer = new Renderer(this, RenderContext, Field, Config);

            BlockRandomizer    = GetRandomizer(Config.RandomizerKind, Config.Theme.Colors.Length);
            StartBlockPosition = GetStartBlockPosition(Config.FieldSize);

            NextBlocks = new Queue<Block>(Config.BlockQueue);

            CurrentBlock.Changed.Subscribe(UpdateShadow);
            Lines.Changed.Subscribe(UpdateLevel);
            Level.Changed.Subscribe(UpdateDelay);
        }
        #endregion

        #region OverrideMethods
        public override int GetTickDelay()
        {
            return Delay;
        }

        public override async Task Tick()
        {
            var Block       = CurrentBlock.Value;
            var NewPosition = Block.Position;
            NewPosition.Y--;

            if (Field.Overlaps(NewPosition, Block.Block))
            {
                await PlaceBlock(Block);
            }
            else
            {
                await CurrentBlock.SetValue(new PlacedBlock(NewPosition, Block.Block));
            }
        }


        protected override async Task Initialize()
        {
            await CurrentBlock.SetValue(new PlacedBlock(StartBlockPosition, BlockRandomizer.Next()));
            FillBlockQueue();

            await Renderer.Initialize();

            Delay = Config.Delay.StartDelay;

            await Score.SetValue(0);
            await Lines.SetValue(0);
            await Level.SetValue(0);
        }
        
        protected override async Task OnGameOver()
        {
            await Renderer.ShowGameOver();
        }


        protected override Task HandleKey(ConsoleKeyInfo KeyInfo)
        {
            switch (Config.Keymap.GetAction(KeyInfo.Key))
            {
                case TetrominoAction.MoveLeft:
                    Execute(KeyInfo.Modifiers == ConsoleModifiers.Shift ? PushLeft : MoveLeft);
                    break;

                case TetrominoAction.MoveRight:
                    Execute(KeyInfo.Modifiers == ConsoleModifiers.Shift ? PushRight : MoveRight);
                    break;

                case TetrominoAction.RotateLeft:
                    Execute(RotateLeft);
                    break;

                case TetrominoAction.RotateRight:
                    Execute(RotateRight);
                    break;

                case TetrominoAction.HardDrop:
                    Execute(HardDrop);
                    break;

                case TetrominoAction.Pause:
                    Execute(Pause);
                    break;
            }
            return Task.CompletedTask;
        }

        protected override Task HandleKeyPaused(ConsoleKeyInfo KeyInfo)
        {
            switch (Config.Keymap.GetPauseAction(KeyInfo.Key))
            {
                case TetrominoPauseAction.Resume:
                    Execute(Resume);
                    break;

                case TetrominoPauseAction.Exit:
                    Exit();
                    break;
            }
            return Task.CompletedTask;
        }


        protected override IRenderer GetRenderer()
        {
            return Renderer;
        }
        #endregion

        #region Movement
        private async Task MoveLeft()
        {
            await Move(-1);
        }

        private async Task MoveRight()
        {
            await Move(1);
        }

        private async Task PushLeft()
        {
            var Block       = CurrentBlock.Value;
            var NewPosition = GetSlidingPosition(Block, Vector2Int.Left);

            if (Block.Position != NewPosition)
            {
                await CurrentBlock.SetValue(new PlacedBlock(NewPosition, Block.Block));
            }
        }

        private async Task PushRight()
        {
            var Block       = CurrentBlock.Value;
            var NewPosition = GetSlidingPosition(Block, Vector2Int.Right);

            if (Block.Position != NewPosition)
            {
                await CurrentBlock.SetValue(new PlacedBlock(NewPosition, Block.Block));
            }
        }

        private async Task RotateLeft()
        {
            var Block   = CurrentBlock.Value;
            var Rotated = Block.Block.RotateLeft();
            if (!Field.Overlaps(Block.Position, Rotated))
            {
                await CurrentBlock.SetValue(new PlacedBlock(Block.Position, Rotated));
            }
        }

        private async Task RotateRight()
        {
            var Block   = CurrentBlock.Value;
            var Rotated = Block.Block.RotateRight();
            if (!Field.Overlaps(Block.Position, Rotated))
            {
                await CurrentBlock.SetValue(new PlacedBlock(Block.Position, Rotated));
            }
        }

        private async Task HardDrop()
        {
            var Block = CurrentBlock.Value;

            if (StartBlockPosition.Y - Block.Position.Y < 2)
            {
                return;
            }

            var Final = new PlacedBlock(Shadow.Value.Position, Block.Block);
            await CurrentBlock.SetValue(Final);
            await PlaceBlock(Final);
        }
        #endregion

        #region Update
        private async Task UpdateLevel(int OldLines, int NewLines)
        {
            var Current = Level.Value;
            var Target  = Math.Min(20, NewLines / 10);

            if (Target >= MaxLevel)
            {
                return;
            }

            if (Target != Current)
            {
                await Level.SetValue(Target);
            }
        }

        private async Task UpdateShadow(PlacedBlock Old, PlacedBlock New)
        {
            if (Old.Block != New.Block || Old.Position.X != New.Position.X)
            {
                await Shadow.SetValue(new PlacedBlock(GetShadowPosition(New), new Block(New.Block.Index, 1, New.Block.Id)));
            }
        }

        private void UpdateDelay(int OldLevel, int NewLevel)
        {
            var DelayConfig = Config.Delay;
            Delay = (int)float.Lerp(DelayConfig.StartDelay, DelayConfig.MinDelay, NewLevel / 20f);
        }
        #endregion

        #region LineClearing
        private async Task RemoveFullLines(Vector2Int BlockPosition, Block Block)
        {
            var Cleared = Block.EnumerateUniqueYs(BlockPosition)
                               .Where(Field.IsFullLine)
                               .ToList();

            var ClearedCount = Cleared.Count;

            if (ClearedCount == 0)
            {
                return;
            }

            var NewScore = ClearedCount switch
            {
                1 => 100,
                2 => 300,
                3 => 500,
                4 => 1000,
                _ => 0
            };

            await Lines.SetValue(ClearedCount);
            await Score.SetValue(NewScore);

            Cleared.Sort();

            RemoveLines(Cleared);

            await Renderer.UpdateLinesAbove(Cleared[0]);
        }

        private void RemoveLines(List<int> Lines)
        {
            var Shift     = 0;
            var LineIndex = 0;

            for (var ReadY = 0; ReadY < Field.Height; ReadY++)
            {
                if (LineIndex < Lines.Count && ReadY == Lines[LineIndex])
                {
                    Shift++;
                    LineIndex++;
                    continue;
                }

                var WriteY = ReadY - Shift;
                if (WriteY != ReadY)
                {
                    Field.CopyRow(ReadY, WriteY);
                }
            }

            for (var Y = Field.Height - Shift; Y < Field.Height; Y++)
            {
                Field.ClearRow(Y);
            }
        }
        #endregion

        #region HelpMethods
        private async Task Move(int Offset)
        {
            var Block       = CurrentBlock.Value;
            var NewPosition = Block.Position;
            NewPosition.X += Offset;

            if (!Field.Overlaps(NewPosition, Block.Block))
            {
                await CurrentBlock.SetValue(new PlacedBlock(NewPosition, Block.Block));
            }
        }

        private async Task PlaceBlock(PlacedBlock Block)
        {
            if (!Field.Add(Block.Position, Block.Block))
            {
                await GameOver();
                return;
            }

            await RemoveFullLines(Block.Position, Block.Block);
            await ChangeBlock();

            var BlockIndex = Block.Block.Index >> 4;
            var Count      = PlacedBlocks[BlockIndex] + 1;
            PlacedBlocks[BlockIndex] = Count;
            await OnBlockPlaced.Invoke(BlockIndex, Count);
        }


        private async Task ChangeBlock()
        {
            var NextBlock = NextBlocks.Dequeue();
            NextBlocks.Enqueue(BlockRandomizer.Next());
            
            await CurrentBlock.SetValue(new PlacedBlock(StartBlockPosition, NextBlock));
            await NextBlocksChanged.Invoke(NextBlocks);
        }

        private void FillBlockQueue()
        {
            var Queue      = NextBlocks;
            var Randomizer = BlockRandomizer;

            for (var i = 0; i < Queue.Capacity; i++)
            {
                Queue.Enqueue(Randomizer.Next());
            }
        }


        private Vector2Int GetShadowPosition(PlacedBlock Block)
        {
            return GetSlidingPosition(Block, Vector2Int.Down);
        }

        private Vector2Int GetSlidingPosition(PlacedBlock Block, Vector2Int Direction)
        {
            var Field    = this.Field;
            var Position = Block.Position;

            while (true)
            {
                var NewPosition = Position + Direction;

                if (Field.Overlaps(NewPosition, Block.Block))
                {
                    break;
                }

                Position = NewPosition;
            }

            return Position;
        }


        private static Vector2Int GetStartBlockPosition(Vector2Int FieldSize)
        {
            return new Vector2Int((FieldSize.X >> 1) - 1, FieldSize.Y + 2);
        }

        private static IBlockRandomizer GetRandomizer(RandomizerKind Kind, int ColorCount)
        {
            return Kind switch
            {
                RandomizerKind.Bag => new BagRandomizer(ColorCount),
                _                  => new BlockRandomizer(ColorCount)
            };
        }
        #endregion
    }
}