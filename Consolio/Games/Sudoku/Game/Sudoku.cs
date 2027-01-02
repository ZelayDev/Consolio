using System.Diagnostics;

namespace Consolio.Sudoku
{
    public sealed class Sudoku : Session
    {
        public Sudoku(AppManager Manager) : base(Manager) { }

        public Sudoku(Session Base) : base(Base) { }

        protected override Task OnRun()
        {
            var Generator = new Generator();

            Console.SetCursorPosition(0, 0);
            Console.Clear();
            
            var sw = Stopwatch.StartNew();
            
            Console.WriteLine(1);
            Console.WriteLine(Generator.Generate(Symmetry.None, Difficulty.Simple).ToString().Replace('0', '.') + "\n\n");
            Console.WriteLine(sw.Elapsed.Seconds);
            sw.Restart();
            
            Console.WriteLine(2);
            Console.WriteLine(Generator.Generate(Symmetry.None, Difficulty.Easy).ToString().Replace('0', '.') + "\n\n");
            Console.WriteLine(sw.Elapsed.Seconds);
            sw.Restart();
            
            Console.WriteLine(3);
            Console.WriteLine(Generator.Generate(Symmetry.None, Difficulty.Intermediate).ToString().Replace('0', '.') + "\n\n");
            Console.WriteLine(sw.Elapsed.Seconds);
            sw.Restart();
            
            Console.WriteLine(4);
            Console.WriteLine(Generator.Generate(Symmetry.None, Difficulty.Expert).ToString().Replace('0', '.') + "\n\n");
            Console.WriteLine(sw.Elapsed.Seconds);
            sw.Restart();
            
            Console.WriteLine("End");
            
            return Task.CompletedTask;
        }

        public override Task OnKeyDown(ConsoleKeyInfo KeyInfo)
        {
            return Task.CompletedTask;
        }

        public override Task OnScreenSizeChanged(Vector2Int ScreenSize)
        {
            return Task.CompletedTask;
        }

        public override Vector2Int GetMinScreenSize()
        {
            return Vector2Int.Zero;
        }
    }
}