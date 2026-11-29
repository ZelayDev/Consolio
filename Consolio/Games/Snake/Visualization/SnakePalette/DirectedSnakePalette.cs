namespace Consolio.Snake
{
    internal sealed class DirectedSnakePalette : ISnakePalette
    {
        //0:  No    -> None
        //1:  No    -> Up
        //2:  No    -> Down
        //3:  No    -> Left
        //4:  No    -> Right
        //5:  Up    -> None
        //6:  Up    -> Up
        //7:  Up    -> Down
        //8:  Up    -> Left
        //9:  Up    -> Right
        //10: Down  -> None
        //11: Down  -> Up
        //12: Down  -> Down
        //13: Down  -> Left
        //14: Down  -> Right
        //15: Left  -> None
        //16: Left  -> Up
        //17: Left  -> Down
        //18: Left  -> Left
        //19: Left  -> Right
        //20: Right -> None
        //21: Right -> Up
        //22: Right -> Down
        //23: Right -> Left
        //24: Right -> Right
        
        
        private readonly string[] Palette;

        public DirectedSnakePalette(string[] Palette)
        {
            this.Palette = Palette;
        }

        public string GetPart(Cell Cell)
        {
            return Palette[(int)Cell.From * 5 + (int)Cell.To];
        }
    }
}