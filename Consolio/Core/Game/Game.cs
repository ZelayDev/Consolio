namespace Consolio
{
    public abstract class Game : ISession, ITickable
    {
        private readonly ExecutableQueue ExecutableQueue;
        private readonly Timer           Timer;

        private   CancellationTokenSource GameLoopCancellationToken;
        protected SessionContext          SessionContext;

        private          bool _GameOver;
        private volatile bool _Paused;

        public bool Paused
        {
            get => _Paused;
            private set
            {
                if (value != _Paused)
                {
                    _Paused = value;
                    PausedChanged?.Invoke(value);
                }
            }
        }

        public event Action<bool>? PausedChanged;


        public bool IsClosed { get; private set; }

        public bool AutoScreenUpdate => false;

        public Vector2Int MinScreenSize => GetRenderer().MinScreenSize;


        protected Game()
        {
            ExecutableQueue           = new ExecutableQueue();
            Timer                     = new Timer(this);
            GameLoopCancellationToken = null!;
            SessionContext            = null!;
        }


        public void Run(SessionContext Context)
        {
            SessionContext = Context;
            Initialize();
            Task.Run(RunAsync);
        }

        public void OnEnter()
        {
            Resume();
        }

        public void OnLeave()
        {
            Pause();
        }

        public void OnExit()
        {
            GameLoopCancellationToken.Dispose();
            IsClosed = true;
        }


        public void OnKeyDown(ConsoleKeyInfo KeyInfo)
        {
            if (Paused)
            {
                HandleKeyPaused(KeyInfo);
            }
            else
            {
                HandleKey(KeyInfo);
            }
        }

        public void OnScreenSizeChanged(int ScreenWidth, int ScreenHeight)
        {
            GetRenderer().OnScreenSizeChanged(ScreenWidth, ScreenHeight);
        }


        public abstract int GetTickDelay();

        public abstract void Tick();


        protected abstract void HandleKey(ConsoleKeyInfo KeyInfo);

        protected abstract void HandleKeyPaused(ConsoleKeyInfo KeyInfo);
        
        
        protected abstract IRenderer GetRenderer();


        protected virtual void Initialize() { }

        protected virtual void OnGameOver() { }

        protected virtual int GetResumeDelay()
        {
            return GetTickDelay();
        }


        protected void Pause()
        {
            if (Paused)
            {
                return;
            }

            Timer.Stop();
            Paused = true;
        }

        protected void Resume()
        {
            if (!Paused)
            {
                return;
            }

            var Delay = GetResumeDelay();

            if (Delay <= 0)
            {
                Paused = false;
            }
            else
            {
                Task.Run
                (
                    async () =>
                    {
                        await Task.Delay(Delay);
                        Timer.Resume();
                        Paused = false;
                    },
                    GameLoopCancellationToken.Token
                );
            }
        }

        protected void GameOver()
        {
            if (!GameLoopCancellationToken.IsCancellationRequested)
            {
                OnGameOver();
                _GameOver = true;
            }
        }

        protected void Exit()
        {
            if (!GameLoopCancellationToken.IsCancellationRequested)
            {
                OnExit();
                GameLoopCancellationToken.Cancel();
            }
        }

        protected void Execute(Action Action)
        {
            ExecutableQueue.Add(Action);
        }


        private async Task RunAsync()
        {
            GameLoopCancellationToken = new CancellationTokenSource();
            var Token = GameLoopCancellationToken.Token;

            _ = Task.Run(() => InputLoop(Token));
            var GameTask  = GameLoop(Token);
            var QueueTask = ExecutableQueue.Run(Token);

            try
            {
                await QueueTask;
            }
            catch (OperationCanceledException) { }

            try
            {
                await GameTask;
            }
            catch (OperationCanceledException) { }
        }

        private async Task GameLoop(CancellationToken Token)
        {
            try
            {
                while (!Token.IsCancellationRequested)
                {
                    await Task.Delay(GetTickDelay(), Token);
                    if (!Paused)
                    {
                        ExecutableQueue.AddPriority(Tick);
                    }
                }
            }
            catch (OperationCanceledException) { }
        }

        private void InputLoop(CancellationToken Token)
        {
            try
            {
                while (!Token.IsCancellationRequested)
                {
                    var Key = Console.ReadKey(true);

                    if (_GameOver)
                    {
                        GameLoopCancellationToken.Cancel();
                        break;
                    }

                    if (Token.IsCancellationRequested)
                    {
                        break;
                    }

                    if (_Paused)
                    {
                        HandleKeyPaused(Key);
                    }
                    else
                    {
                        HandleKey(Key);
                    }
                }
            }
            catch (OperationCanceledException) { }
        }
    }
}