namespace Consolio
{
    public abstract class DynamicGame : Session, ITickable
    {
        private readonly ExecutableQueue ExecutableQueue;
        private readonly Timer           Timer;

        public readonly AsyncEvent<bool> PausedChanged;

        private volatile bool _Paused;
        private volatile bool _GameOver;

        public bool Paused => _Paused;


        protected DynamicGame(Session Base) : base(Base)
        {
            ExecutableQueue = new ExecutableQueue(CancellationToken);
            Timer           = new Timer(this, ExecutableQueue);
            PausedChanged   = new AsyncEvent<bool>();
        }


        public abstract int GetTickDelay();

        public abstract Task Tick();


        protected abstract Task HandleKey(ConsoleKeyInfo KeyInfo);

        protected abstract Task HandleKeyPaused(ConsoleKeyInfo KeyInfo);

        protected abstract IRenderer GetRenderer();


        protected virtual Task Initialize()
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnGameOver()
        {
            return Task.CompletedTask;
        }


        protected sealed override async Task OnRun()
        {
            await Initialize();
            Timer.Start();
        }

        protected override async Task OnEnter()
        {
            await Resume();
        }

        protected override async Task OnLeave()
        {
            await Pause();
        }


        public sealed override async Task OnKeyDown(ConsoleKeyInfo KeyInfo)
        {
            if (_GameOver)
            {
                Exit();
                return;
            }
            
            if (_Paused)
            {
                await HandleKeyPaused(KeyInfo);
            }
            else
            {
                await HandleKey(KeyInfo);
            }
        }

        public sealed override async Task OnScreenSizeChanged(Vector2Int ScreenSize)
        {
            await GetRenderer().OnScreenSizeChanged(ScreenSize);
        }

        public sealed override Vector2Int GetMinScreenSize()
        {
            return GetRenderer().GetMinScreenSize();
        }


        protected async Task GameOver()
        {
            _GameOver = true;
            Timer.Stop();
            await OnGameOver();
        }

        protected async Task Pause()
        {
            if (_GameOver || _Paused)
            {
                return;
            }

            Timer.Stop();
            await SetPaused(true);
        }

        protected async Task Resume()
        {
            if (_GameOver || !_Paused)
            {
                return;
            }

            Timer.Start();
            await SetPaused(false);
        }

        protected void Execute(Action Action)
        {
            ExecutableQueue.Add(Action);
        }

        protected void Execute(AsyncAction Action)
        {
            ExecutableQueue.Add(Action);
        }


        private async Task SetPaused(bool Paused)
        {
            SetAutoScreenCheck(Paused);
            _Paused = Paused;
            await PausedChanged.Invoke(Paused);
        }
    }
}