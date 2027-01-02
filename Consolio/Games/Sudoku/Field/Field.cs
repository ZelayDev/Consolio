namespace Consolio.Sudoku
{
    public sealed class Field
    {
        public const int Side = 9;
        
        public readonly Difficulty Difficulty;

        private readonly int[] Puzzle;
        private readonly int[] Solution;


        public Field(int[] Puzzle, int[] Solution, Difficulty Difficulty)
        {
            this.Difficulty = Difficulty;
            this.Puzzle     = Puzzle;
            this.Solution   = Solution;
        }


        public int this[int X, int Y] => Puzzle[Y * Side + X];
        
        public int this[Vector2Int Position] => Puzzle[Position.Y * Side + Position.X];


        public override string ToString()
        {
            return string.Create
            (
                Side * (Side + 1), Puzzle,
                static (Destination, Puzzle) =>
                {
                    int Index = 0;

                    for (int y = 0; y < Side - 1; y++)
                    {
                        for (int x = 0; x < Side; x++)
                        {
                            Destination[Index++] = (char)('0' + Puzzle[y * Side + x]);
                        }
                        Destination[Index++] = '\n';
                    }
                    
                    for (int x = 0; x < Side; x++)
                    {
                        Destination[Index++] = (char)('0' + Puzzle[8 * Side + x]);
                    }
                }
            );
        }
        

        public bool IsGiven(int X, int Y)
        {
            ThrowIfOutOfRange(X, Y);
            return this[X, Y] is >= 10 and <= 18;
        }
        

        private void ThrowIfOutOfRange(int X, int Y)
        {
            if (X is < 0 or >= Side || Y is < 0 or >= Side)
            {
                throw new ArgumentOutOfRangeException($"Position(=[{X}; {Y}]) out of range [[0; 0]; [9; 9])");
            }
        }
    }
}