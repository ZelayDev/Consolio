namespace Consolio.Snake
{
    internal sealed class UndirectedSnakePalette : ISnakePalette
    {
        // 0:  None  -> None
        // 1:  None  -> Up
        // 2:  None  -> Down
        // 3:  None  -> Left
        // 4:  None  -> Right
        // 5:  Up    -> None
        // 6:  Down  -> None
        // 7:  Left  -> None
        // 8:  Right -> None
        // 9:  Up    -> Up    / Down  -> Down
        // 10: Down  -> Left  / Right -> Up
        // 11: Down  -> Right / Left  -> Up
        // 12: Up    -> Left  / Right -> Down
        // 13: Up    -> Right / Left  -> Down
        // 14: Left  -> Left  / Right -> Right

        private readonly string[] Palette;

        public UndirectedSnakePalette(string[] Palette)
        {
            this.Palette = Palette;
        }

        public string GetPart(Cell Cell)
        {
            return Palette[GetIndex((int)Cell.From, (int)Cell.To)];
        }

        public static int GetIndex(int From, int To)
        {
            if (From == 0)
            {
                return To;
            }
            if (To == 0)
            {
                return 4 + From;
            }

            var A = ((From - 1) ^ 1) + 1;
            var P = A * To;
            
            return 6 + A + To + (P >> 3) + ((P & 6) == 6 ? 1 : 0);
        }
    }
}