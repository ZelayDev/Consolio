using System.Text;

namespace Consolio
{
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("\x1b[?1049h");
            Console.CursorVisible = false;

            try
            {
                var Manager = new AppManager();
                var Hub     = new Hub(Manager);

                Manager.Push(Hub);
            }
            catch (Exception E)
            {
                const string Separator = "-------";

                var Error = Console.Error;

                Console.SetCursorPosition(0, 0);

                Error.WriteLine(E.GetType().FullName);
                Error.WriteLine(Separator);
                Error.WriteLine(E.Source ?? "null");
                Error.WriteLine(Separator);
                Error.WriteLine(E.Message);
                Error.WriteLine(Separator);
                Error.WriteLine(E.StackTrace ?? "null");
            }

            Console.Write("\x1b[?1049l");
            Console.CursorVisible = true;
        }
    }
}