using System.Text.Json.Serialization;

namespace Consolio.Snake
{
    public sealed class Theme
    {
        public static readonly Theme Default = new();

        public RGBColor BackgroundColor { get; init; } = new(40, 40, 40);
        public RGBColor SnakeColor      { get; init; } = new(43, 147, 29);
        public RGBColor FoodColor       { get; init; } = new(231, 223, 42);

        public RGBColor ScoreColor     { get; init; } = new(250, 80, 3);
        public RGBColor IndicatorColor { get; init; } = new(255, 123, 0);
        public RGBColor LeaderDots     { get; init; } = new(150, 150, 150);
        public RGBColor OverlayColor   { get; init; } = new(211, 235, 33);

        public RGBColor KeymapIcons { get; init; } = new(191, 230, 53);
        public RGBColor KeymapBinds { get; init; } = new(24, 154, 201);

        public ColorText Header { get; init; } = new()
        {
            Text  = "===SNAKE===",
            Color = new RGBColor(211, 235, 33)
        };

        public BorderStyle BorderStyle { get; init; } = new()
        {
            Style = BorderLine.DoubleLine,
            Color = new RGBColor(22, 148, 139)
        };

        public string Food { get; init; } = "0 ";

        public string[] Cells { get; init; } =
        [
            ". ", "a ", "@ "
        ];
        
        //TODO: Remove tests
        
        // [
        //     ". ", //none
        //     "1 ", //
        //     "2 ", //
        //     "3 ", //
        //     "4 ", //
        //     "5 ", //head -> up
        //     "6 ", //head -> down
        //     "7 ", //head -> left
        //     "8 ", //head -> right
        //     "9 ", //down -> up
        //     "10", //left -> up
        //     "11", //up -> right
        //     "12", //down -> left
        //     "13", //right -> down
        //     "14", //right -> left
        // ];
        // [
        //     ". ", //none
        //     "1 ",
        //     "2 ",
        //     "3 ",
        //     "4 ",
        //     "5 ", //head -> up
        //     "6 ", //down -> up
        //     "7 ", //---
        //     "8 ", //down -> left
        //     "9 ", //down -> right
        //     "10", //head -> down
        //     "11", //---
        //     "12", //up -> down
        //     "13", //up -> left
        //     "14", //up -> right
        //     "15", //head -> left
        //     "16", //right -> up
        //     "17", //right -> down
        //     "18", //right -> left
        //     "19", //---
        //     "20", //head -> right
        //     "21", //left -> up
        //     "22", //left -> down
        //     "23", //---
        //     "24", //left -> right
        // ];

        public int Offset { get; init; } = 1;
        
        public bool UseActionIcons { get; init; } = false;


        [JsonIgnore] public int CellLength => Cells[0].Length;


        internal ISnakePalette GetPalette()
        {
            var Palette = Cells;

            return Palette.Length switch
            {
                3  => new SingleSnakePalette(Palette),
                15 => new UndirectedSnakePalette(Palette),
                25 => new DirectedSnakePalette(Palette),
                _ => throw new InvalidOperationException($"Unknow palette type: {Palette.Length}")
            };
        }
    }
}