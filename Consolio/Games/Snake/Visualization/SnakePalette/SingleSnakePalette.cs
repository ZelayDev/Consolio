namespace Consolio.Snake
{
    internal sealed class SingleSnakePalette : ISnakePalette
    {
        //0: Empty
        //1: Tail
        //2: Head
        
        
        private readonly string Empty;
        private readonly string Tail;
        private readonly string Head;
        
        public SingleSnakePalette(string[] Palette)
        {
            Empty = Palette[0];
            Tail = Palette[1];
            Head = Palette[2];
        }

        public string GetPart(Cell Cell)
        {
            return Cell.To == Direction.None
                ? Cell.From == Direction.None ? Empty : Head
                : Tail;
        }
    }
}