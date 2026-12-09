namespace Consolio.Snake
{
    internal sealed class Field
    {
        public static readonly Vector2Int MinSize     = new(11, 11);
        public static readonly Vector2Int DefaultSize = new(20, 20);

        private readonly Cell[,] Data;

        public readonly Vector2Int Size;

        public int Width  => Size.X;
        public int Height => Size.Y;

        public Field(Vector2Int Size)
        {
            Data      = new Cell[Size.X, Size.Y];
            this.Size = Size;
        }


        public Cell this[int X, int Y]
        {
            get => Data[X, Y];
            set => Data[X, Y] = value;
        }

        public Cell this[Vector2Int Position]
        {
            get => Data[Position.X, Position.Y];
            set => Data[Position.X, Position.Y] = value;
        }


        public bool IsWithin(Vector2Int Position)
        {
            return Position >= Vector2Int.Zero && Position < Size;
        }

        public bool IsEmpty(Vector2Int Position)
        {
            return this[Position].IsEmpty;
        }


        public Vector2Int RemoveTail(Vector2Int Position)
        {
            var Cell = this[Position];
            var Next = Position + Cell.To;

            var NextCell = this[Next];
            
            this[Position] = default;
            this[Next]     = new Cell(Direction.None, NextCell.To);

            return Next;
        }
    }
}