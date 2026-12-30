using System.Text;

namespace Consolio
{
    public sealed class TooSmallScreen : Session
    {
        private readonly Vector2Int MinSize;

        private Vector2Int ScreenSize;


        public TooSmallScreen(AppManager Manager, Vector2Int MinScreenSize) : base(Manager)
        {
            MinSize = MinScreenSize;
        }


        protected override async Task OnRun()
        {
            await UpdateScreen();
        }

        protected override Task OnEnter()
        {
            var ScreenSize = this.ScreenSize;

            var Builder           = new StringBuilder(128);
            var MinSizeString     = MinSize.ToString();
            var CurrentSizeString = ScreenSize.ToString();

            var Size = new Vector2Int(Math.Max(17, Math.Max(MinSizeString.Length, CurrentSizeString.Length) + 5) + 2, 6);

            if (ScreenSize >= Size)
            {
                var Start   = new Vector2Int((ScreenSize.X + Size.X) / 2, 0);
                var CursorX = Start.X + 1;

                Builder.DrawBorder(Start, Size, BorderStyle.Default)
                       .Append("Screen too small")
                       .NextLine(CursorX)
                       .Append("Cur | ").Append(CurrentSizeString)
                       .NextLine(CursorX)
                       .Append("Min | ").Append(MinSizeString)
                       .NextLine(CursorX)
                       .Append("--Press any key--");
            }
            else
            {
                Builder.SetCursorPosition(0, 0)
                       .SetColor(new RGBColor(250, 0, 0))
                       .Append("Screen too small")
                       .ResetColor();
            }

            Console.Out.Write(Builder);

            return Task.CompletedTask;
        }


        public override Task OnKeyDown(ConsoleKeyInfo KeyInfo)
        {
            if (ScreenSize >= MinSize)
            {
                Exit();
            }
            return Task.CompletedTask;
        }

        public override Task OnScreenSizeChanged(Vector2Int ScreenSize)
        {
            this.ScreenSize = ScreenSize;
            OnEnter();
            return Task.CompletedTask;
        }

        public override Vector2Int GetMinScreenSize()
        {
            return Vector2Int.Zero;
        }
    }
}