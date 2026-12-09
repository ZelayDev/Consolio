namespace Consolio
{
    public sealed class ScreenChecker
    {
        private readonly int        Interval;
        private readonly AppManager AppManager;

        private CancellationTokenSource? CancellationTokenSource;

        private Task? Loop;


        public ScreenChecker(int IntervalMs, AppManager Manager)
        {
            Interval   = IntervalMs;
            AppManager = Manager;
        }


        public void Start()
        {
            if (CancellationTokenSource is not null)
            {
                return;
            }

            CancellationTokenSource = new CancellationTokenSource();

            Loop = Task.Run(() => LoopAsync(CancellationTokenSource.Token));
        }

        public void Stop()
        {
            var Source = CancellationTokenSource;

            if (Source is null)
            {
                return;
            }

            CancellationTokenSource = null;
            Source.Cancel();
            Source.Dispose();
        }


        private async Task LoopAsync(CancellationToken Token)
        {
            var Interval   = this.Interval;
            var AppManager = this.AppManager;

            try
            {
                while (!Token.IsCancellationRequested)
                {
                    await Task.Delay(Interval, Token);
                    await AppManager.CheckScreenSize();
                }
            }
            catch (OperationCanceledException) { }
        }
    }
}