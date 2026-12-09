namespace Consolio.Snake
{
    internal sealed class Anchors
    {
        private readonly int FieldOffset;
        
        public readonly Vector2Int HeaderSize;
        public readonly Vector2Int StatisticSize;
        public readonly Vector2Int FieldSize;
        public readonly Vector2Int KeymapSize;
        public readonly Vector2Int MinScreenSize;
        public readonly Vector2Int OverlaySize;

        public Vector2Int HeaderStart;
        public Vector2Int StatisticStart;
        public Vector2Int FieldStart;
        public Vector2Int KeymapStart;
        public Vector2Int OverlayStart;
        
        public Vector2Int FieldContent;
        public Vector2Int StatisticContent;
        
        
        public Anchors(Config Config)
        {
            var Theme      = Config.Theme;
            var CellLength = Theme.CellLength;
            
            var Width = Theme.Offset + Config.FieldSize.X * CellLength + 2;
            
            HeaderSize    = new Vector2Int(Theme.Header.Length + 2, 3);
            StatisticSize = new Vector2Int(Width, 3);
            FieldSize     = new Vector2Int(Width, Config.FieldSize.Y + 2);
            KeymapSize    = new Vector2Int(20, 10);
            OverlaySize   = new Vector2Int(KeymapSize.X, 3);

            MinScreenSize = new Vector2Int
            (
                Math.Max(HeaderSize.X, FieldSize.X + KeymapSize.X),
                HeaderSize.Y + Math.Max(StatisticSize.Y, FieldSize.Y)
            );
            
            FieldOffset = Theme.Offset + 1;
        }

        
        public void Update(Vector2Int ScreenSize)
        {
            var CenterX = ScreenSize.X / 2;

            HeaderStart    = new Vector2Int(CenterX - HeaderSize.X / 2, 0);
            StatisticStart = new Vector2Int(CenterX - StatisticSize.X / 2, HeaderStart.Y + HeaderSize.Y);
            FieldStart     = new Vector2Int(CenterX - FieldSize.X / 2, StatisticStart.Y + StatisticSize.Y);
            KeymapStart    = new Vector2Int(FieldStart.X + FieldSize.X, FieldStart.Y);
            OverlayStart   = new Vector2Int(KeymapStart.X, KeymapStart.Y + KeymapSize.Y);
            
            FieldContent = FieldStart + new Vector2Int(FieldOffset, 1);
            StatisticContent = new Vector2Int(StatisticStart.X + StatisticSize.X - 1, StatisticStart.Y + StatisticSize.Y - 2);
        }
    }
}