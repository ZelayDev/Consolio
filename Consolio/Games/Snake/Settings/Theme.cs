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

        public int Offset { get; init; } = 1;
        
        public bool UseActionIcons { get; init; } = false;


        [JsonIgnore] public int CellLength => Cells[0].Length; //TODO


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