namespace Consolio.Tetromino
{
    public sealed class Tetromino : Game
    {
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

        internal event Action<int, int>?     OnBlockPlaced;
        internal event Action<Queue<Block>>? NextBlocksChanged;

        private readonly Vector2Int StartBlockPosition;

        private int Delay;
        #endregion

        #region Properties
        public ReadOnlySpan<int> BlockStatistic => PlacedBlocks;
        #endregion

        #region Constructors
        public Tetromino()
        {
            Config   = ConfigLoader.Load("Tetromino", Config.Default);
            Field    = new Field(Config.FieldSize);
            Renderer = new Renderer(this, Field, Config);
            
            BlockRandomizer    = GetRandomizer(Config.RandomizerKind, Config.Theme.Colors.Length);
            StartBlockPosition = GetStartBlockPosition(Config.FieldSize);

            NextBlocks = new Queue<Block>(Config.BlockQueue);

            CurrentBlock.Changed += UpdateShadow;
            Lines.Changed        += UpdateLevel;
            Level.Changed        += UpdateDelay;
        }
        #endregion

        #region OverrideMethods
        public override int GetTickDelay()
        {
            return Delay;
        }
        
        public override void Tick()
        {
            var Block       = CurrentBlock.Value;
            var NewPosition = Block.Position;
            NewPosition.Y--;

            if (Field.Overlaps(NewPosition, Block.Block))
            {
                PlaceBlock(Block);
            }
            else
            {
                CurrentBlock.Value = new PlacedBlock(NewPosition, Block.Block);
            }
        }
        
        
        protected override void Initialize()
        {
            CurrentBlock.Value = new PlacedBlock(StartBlockPosition, BlockRandomizer.Next());
            FillBlockQueue();
            
            Renderer.Initialize(SessionContext);

            Delay = Config.Delay.StartDelay;

            Score.Value = 0;
            Lines.Value = 0;
            Level.Value = 0;
        }

        protected override void OnGameOver()
        {
            Renderer.ShowGameOver();
        }

        
        protected override int GetResumeDelay()
        {
            return Config.Delay.ResumeDelay;
        }


        protected override void HandleKey(ConsoleKeyInfo KeyInfo)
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
        }

        protected override void HandleKeyPaused(ConsoleKeyInfo KeyInfo)
        {
            switch (Config.Keymap.GetPauseAction(KeyInfo.Key))
            {
                case TetrominoPauseAction.Resume:
                    Execute(Resume);
                    break;

                case TetrominoPauseAction.Exit:
                    Execute(Exit);
                    break;
            }
        }
        
        
        protected override IRenderer GetRenderer()
        {
            return Renderer;
        }
        #endregion

        #region Movement
        private void MoveLeft()
        {
            Move(-1);
        }

        private void MoveRight()
        {
            Move(1);
        }

        private void PushLeft()
        {
            var Block       = CurrentBlock.Value;
            var NewPosition = GetSlidingPosition(Block, Vector2Int.Left);

            if (Block.Position != NewPosition)
            {
                CurrentBlock.Value = new PlacedBlock(NewPosition, Block.Block);
            }
        }

        private void PushRight()
        {
            var Block       = CurrentBlock.Value;
            var NewPosition = GetSlidingPosition(Block, Vector2Int.Right);

            if (Block.Position != NewPosition)
            {
                CurrentBlock.Value = new PlacedBlock(NewPosition, Block.Block);
            }
        }
        
        private void RotateLeft()
        {
            var Block   = CurrentBlock.Value;
            var Rotated = Block.Block.RotateLeft();
            if (!Field.Overlaps(Block.Position, Rotated))
            {
                CurrentBlock.Value = new PlacedBlock(Block.Position, Rotated);
            }
        }

        private void RotateRight()
        {
            var Block   = CurrentBlock.Value;
            var Rotated = Block.Block.RotateRight();
            if (!Field.Overlaps(Block.Position, Rotated))
            {
                CurrentBlock.Value = new PlacedBlock(Block.Position, Rotated);
            }
        }

        private void HardDrop()
        {
            var Block = CurrentBlock.Value;

            if (StartBlockPosition.Y - Block.Position.Y < 2)
            {
                return;
            }

            var Final = new PlacedBlock(Shadow.Value.Position, Block.Block);
            CurrentBlock.Value = Final;
            PlaceBlock(Final);
        }
        #endregion

        #region Update
        private void UpdateLevel(int OldLines, int NewLines)
        {
            var Current = Level.Value;
            var Target  = Math.Min(20, NewLines / 10);

            if (Target != Current)
            {
                Level.Value = Target;

                if (Target >= 20)
                {
                    Lines.Changed -= UpdateLevel;
                }
            }
        }

        private void UpdateDelay(int OldLevel, int NewLevel)
        {
            var DelayConfig = Config.Delay;
            Delay = (int)float.Lerp(DelayConfig.StartDelay, DelayConfig.MinDelay, NewLevel / 20f);
        }

        private void UpdateShadow(PlacedBlock Old, PlacedBlock New)
        {
            if (Old.Block != New.Block || Old.Position.X != New.Position.X)
            {
                Shadow.Value = new PlacedBlock(GetShadowPosition(New), new Block(New.Block.Index, 1, New.Block.Id));
            }
        }
        #endregion

        #region LineClearing
        private void RemoveFullLines(Vector2Int BlockPosition, Block Block)
        {
            var Cleared = Block.EnumerateUniqueYs(BlockPosition)
                               .Where(Field.IsFullLine)
                               .ToList();

            var ClearedCount = Cleared.Count;

            if (ClearedCount == 0)
            {
                return;
            }

            Lines.Value += ClearedCount;
            Score.Value += ClearedCount switch
            {
                1 => 100,
                2 => 300,
                3 => 500,
                4 => 1000,
                _ => 0
            };

            Cleared.Sort();

            RemoveLines(Cleared);

            Renderer.UpdateLinesAbove(Cleared[0]);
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
        private void Move(int Offset)
        {
            var Block       = CurrentBlock.Value;
            var NewPosition = Block.Position;
            NewPosition.X += Offset;

            if (!Field.Overlaps(NewPosition, Block.Block))
            {
                CurrentBlock.Value = new PlacedBlock(NewPosition, Block.Block);
            }
        }
        
        private void PlaceBlock(PlacedBlock Block)
        {
            if (!Field.Add(Block.Position, Block.Block))
            {
                GameOver();
                return;
            }

            RemoveFullLines(Block.Position, Block.Block);
            ChangeBlock();

            var BlockIndex = Block.Block.Index >> 4;
            var Count      = PlacedBlocks[BlockIndex] + 1;
            PlacedBlocks[BlockIndex] = Count;
            OnBlockPlaced?.Invoke(BlockIndex, Count);
        }
        
        
        private void ChangeBlock()
        {
            var NextBlock = NextBlocks.Dequeue();
            NextBlocks.Enqueue(BlockRandomizer.Next());
            CurrentBlock.Value = new PlacedBlock(StartBlockPosition, NextBlock);
            NextBlocksChanged?.Invoke(NextBlocks);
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