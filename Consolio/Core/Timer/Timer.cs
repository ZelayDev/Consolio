using System.Diagnostics;

namespace Consolio
{
    public sealed class Timer
    {
        private readonly ITickable       Target;
        private readonly ExecutableQueue Queue;

        private readonly Stopwatch Stopwatch;

        private CancellationTokenSource? TokenSource;

        private int RemainingDelay;
        private int CurrentDelay;


        public Timer(ITickable Target, ExecutableQueue Queue)
        {
            this.Target = Target;
            this.Queue  = Queue;

            Stopwatch      = new Stopwatch();
            RemainingDelay = -1;
        }


        public void Start()
        {
            if (TokenSource is not null)
            {
                return;
            }

            TokenSource = new CancellationTokenSource();
            var Token = TokenSource.Token;

            Task.Run(() => RunLoopAsync(Token), Token);
        }

        public void Stop()
        {
            if (TokenSource is null)
            {
                return;
            }

            Stopwatch.Stop();
            TokenSource.Cancel();
            TokenSource.Dispose();
            TokenSource = null;

            RemainingDelay = Math.Max(0, CurrentDelay - (int)Stopwatch.ElapsedMilliseconds);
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
                    if (RemainingDelay >= 0)
                    {
                        CurrentDelay   = RemainingDelay;
                        RemainingDelay = -1;
                    }
                    else
                    {
                        CurrentDelay = Target.GetTickDelay();
                    }

                    Stopwatch.Restart();

                    if (CurrentDelay > 0)
                    {
                        await Task.Delay(CurrentDelay, Token);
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