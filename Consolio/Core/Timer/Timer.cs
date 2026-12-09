using System.Diagnostics;

namespace Consolio
{
    public sealed class Timer
    {
        private readonly ITickable       Target;
        private readonly ExecutableQueue Queue;
        private readonly Stopwatch       Stopwatch;

        private volatile CancellationTokenSource? TokenSource;

        private volatile int RemainingDelay = -1;
        private volatile int CurrentDelay;


        public Timer(ITickable Target, ExecutableQueue Queue)
        {
            this.Target = Target;
            this.Queue  = Queue;
            Stopwatch   = new Stopwatch();
        }


        public void Start()
        {
            if (TokenSource is not null)
            {
                return;
            }

            var Source = new CancellationTokenSource();
            TokenSource = Source;

            _ = Task.Run(() => RunLoopAsync(Source.Token));
        }

        public void Stop()
        {
            var Source = TokenSource;
            if (Source is null)
            {
                return;
            }

            TokenSource = null;

            Stopwatch.Stop();
            RemainingDelay = Math.Max(0, CurrentDelay - (int)Stopwatch.ElapsedMilliseconds);

            Source.Cancel();
            Source.Dispose();
        }

        public void Restart()
        {
            Stop();
            RemainingDelay = Target.GetTickDelay();
            Start();
        }


        private async Task RunLoopAsync(CancellationToken Token)
        {
            try
            {
                while (!Token.IsCancellationRequested)
                {
                    int Delay;

                    if (RemainingDelay >= 0)
                    {
                        Delay          = RemainingDelay;
                        RemainingDelay = -1;
                    }
                    else
                    {
                        Delay = Target.GetTickDelay();
                    }

                    CurrentDelay = Delay;
                    Stopwatch.Restart();

                    if (Delay > 0)
                    {
                        await Task.Delay(Delay, Token);
                    }

                    if (!Token.IsCancellationRequested)
                    {
                        Queue.AddPriority(Target.Tick);
                    }
                }
            }
            catch (OperationCanceledException) { }
        }
    }
}