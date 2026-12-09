namespace Consolio.Snake
{
    public sealed class Config
    {
        public static readonly Config Default = new();


        public Vector2Int FieldSize
        {
            get;
            init => field = Vector2Int.Max(value, Field.MinSize);
        } = Field.DefaultSize;

        public Delay Delay { get; init; } = new()
        {
            StartDelay = 200,
            MinDelay = 90
        };

        public int BoostDelay { get; init; } = 80;

        public int BoostSteps { get; init; } = 5;


        public int InputBuffer
        {
            get;
            init => field = Math.Max(1, value);
        } = 5;
        
        public int PremoveBuffer
        {
            get;
            init => field = Math.Max(1, value);
        } = 2;
        
        public Theme  Theme  { get; init; } = Theme.Default;
        public Keymap Keymap { get; init; } = Keymap.Default;
    }
}