using System.Text;

namespace Consolio
{
    public static class Program
    {
        public static async Task Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("\x1b[?1049h");
            Console.CursorVisible = false;

            try
            {
                var Manager = new AppManager();
                var Hub     = new Hub(Manager);

                await Hub.Run();
            }
            catch (Exception E)
            {
                const string Separator = "-------";

                var Error = Console.Error;

                Console.SetCursorPosition(0, 0);
                Console.Clear();

                await Error.WriteLineAsync("Type:    " + E.GetType().FullName);
                await Error.WriteLineAsync(Separator);
                await Error.WriteLineAsync("Source:  " + E.Source);
                await Error.WriteLineAsync(Separator);
                await Error.WriteLineAsync("Message: " + E.Message);
                await Error.WriteLineAsync(Separator);
                await Error.WriteLineAsync(E.StackTrace ?? "null");

                Console.ReadKey(true);
            }

            Console.Write("\x1b[?1049l");
            Console.CursorVisible = true;
        }
    }
}