namespace Consolio.Snake
{
    internal readonly struct Cell
    {
        public readonly Direction From;
        public readonly Direction To;

        public bool IsEmpty => From == Direction.None && To == Direction.None;

        
        public Cell(Direction From, Direction To)
        {
            this.From = From;
            this.To   = To;
        }
    }
}