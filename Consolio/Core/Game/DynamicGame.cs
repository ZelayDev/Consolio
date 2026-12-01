namespace Consolio
{
    public abstract class DynamicGame : Game
    {
        private readonly ExecutableQueue ExecutableQueue;

        private CancellationTokenSource GameLoopCancellationToken;

        private volatile bool _Paused;
        
        private bool _GameOver;
        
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


        protected DynamicGame(int InputBuffer)
        {
            ExecutableQueue           = new ExecutableQueue(InputBuffer);
            GameLoopCancellationToken = null!;
        }


        protected abstract int GetTickDelay();

        protected abstract void Tick();

        protected abstract void HandleKey(ConsoleKeyInfo KeyInfo);
        
        protected abstract void HandleKeyPaused(ConsoleKeyInfo KeyInfo);


        protected virtual int GetResumeDelay()
        {
            return GetTickDelay();
        }

        protected virtual void Initialize() { }
        
        protected virtual void OnGameOver() { }
        
        protected virtual void OnExit() { }


        protected void Pause()
        {
            if (Paused)
            {
                return;
            }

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


        public override async Task Run()
        {
            Initialize();

            GameLoopCancellationToken = new CancellationTokenSource();
            var Token = GameLoopCancellationToken.Token;

            Task.Run(() => InputLoop(Token));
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

            GameLoopCancellationToken?.Dispose();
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