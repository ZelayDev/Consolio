namespace Consolio.Tetromino
{
    internal sealed class Anchors
    {
        private readonly int HeaderLength;

        public readonly Vector2Int HeaderSize;
        public readonly Vector2Int FieldSize;
        public readonly Vector2Int StatisticSize;
        public readonly Vector2Int NextBlocksSize;
        public readonly Vector2Int KeymapSize;
        public readonly Vector2Int BlockStatisticSize;
        public readonly Vector2Int NextBlocks;
        public readonly Vector2Int MinScreenSize;

        public Vector2Int HeaderStart         { get; private set; }
        public Vector2Int FieldStart          { get; private set; }
        public Vector2Int StatisticStart      { get; private set; }
        public Vector2Int NextBlocksStart     { get; private set; }
        public Vector2Int KeymapStart         { get; private set; }
        public Vector2Int BlockStatisticStart { get; private set; }

        public Vector2Int FieldContent          => FieldStart + Vector2Int.OneOne;
        public Vector2Int NextBlocksContent     => NextBlocksStart + Vector2Int.OneOne;
        public Vector2Int BlockStatisticContent => BlockStatisticStart + new Vector2Int(BlockStatisticSize.X - 1, 1);

        public Vector2Int ScorePosition => StatisticStart + new Vector2Int(StatisticSize.X - 1, 1);
        public Vector2Int LinesPosition => StatisticStart + new Vector2Int(StatisticSize.X - 1, 2);
        public Vector2Int LevelPosition => StatisticStart + new Vector2Int(StatisticSize.X - 1, 3);
        

        public Anchors(Config Config)
        {
            HeaderLength = Config.Theme.Header.Length;
            var BlockLength1 = Config.Theme.Block.Length;

            HeaderSize         = new Vector2Int(HeaderLength + 2, 3);
            FieldSize          = new Vector2Int(BlockLength1 * Config.FieldSize.X + 2, Config.FieldSize.Y + 2);
            StatisticSize      = new Vector2Int(20, 5);
            BlockStatisticSize = new Vector2Int(20, 17);
            NextBlocksSize     = new Vector2Int(20, 12);
            KeymapSize         = new Vector2Int(20, 10);

            MinScreenSize = new Vector2Int
            (
                Math.Max(HeaderSize.X, Math.Max(StatisticSize.X, BlockStatisticSize.X) + FieldSize.X + Math.Max(NextBlocksSize.X, KeymapSize.X)),
                HeaderSize.Y + Math.Max(Math.Max(StatisticSize.Y + BlockStatisticSize.Y, NextBlocksSize.Y + KeymapSize.Y), FieldSize.Y)
            );

            NextBlocks = new Vector2Int((NextBlocksSize.X - 2) / 6, (NextBlocksSize.Y - 2) / 2);
        }


        public void Update(int ScreenWidth, int ScreenHeight)
        {
            var Center = (ScreenWidth + 1) / 2;

            HeaderStart         = new Vector2Int(Center - (HeaderLength + 1) / 2, 0);
            FieldStart          = new Vector2Int(Center - FieldSize.X / 2 + 1, 3);
            StatisticStart      = new Vector2Int(FieldStart.X - StatisticSize.X, FieldStart.Y);
            NextBlocksStart     = new Vector2Int(FieldStart.X + FieldSize.X, FieldStart.Y);
            KeymapStart         = new Vector2Int(NextBlocksStart.X, NextBlocksStart.Y + NextBlocksSize.Y);
            BlockStatisticStart = new Vector2Int(StatisticStart.X, StatisticStart.Y + 5);
        }
    }
}