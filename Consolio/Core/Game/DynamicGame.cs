namespace Consolio
{
    public abstract class DynamicGame : Session, ITickable
    {
        private readonly ExecutableQueue ExecutableQueue;
        private readonly Timer           Timer;

        public readonly AsyncEvent<bool> PausedChanged;

        private bool _Paused;

        public bool Paused => _Paused;


        protected DynamicGame(AppManager Manager) : base(Manager)
        {
            ExecutableQueue = new ExecutableQueue();
            Timer           = new Timer(this, ExecutableQueue);
            PausedChanged   = new AsyncEvent<bool>();
        }

        protected DynamicGame(Session Base) : base(Base)
        {
            ExecutableQueue = new ExecutableQueue();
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
            await OnGameOver();
            Exit();
        }

        protected async Task Pause()
        {
            if (Volatile.Read(ref _Paused))
            {
                return;
            }

            Volatile.Write(ref _Paused, true);
            await PausedChanged.Invoke(true);
            Timer.Stop();
        }

        protected async Task Resume()
        {
            if (!Volatile.Read(ref _Paused))
            {
                return;
            }

            Volatile.Write(ref _Paused, false);
            await PausedChanged.Invoke(false);
            Timer.Start();
        }

        protected void Execute(Action Action)
        {
            ExecutableQueue.Add(Action);
        }

        protected void Execute(AsyncAction Action)
        {
            ExecutableQueue.Add(Action);
        }
    }
}