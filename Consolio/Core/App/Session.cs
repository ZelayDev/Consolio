namespace Consolio
{
    public abstract class Session : IRenderer
    {
        private readonly AppManager              AppManager;
        private readonly TaskCompletionSource    CompletionSource;
        private readonly CancellationTokenSource CancellationTokenSource;

        protected readonly RenderContext RenderContext;

        protected CancellationToken CancellationToken => CancellationTokenSource.Token;

        public bool IsCompleted => CompletionSource.Task.IsCompleted;


        public virtual bool AutoScreenCheck => false;
        

        protected Session(AppManager Manager)
        {
            AppManager              = Manager;
            CompletionSource        = new TaskCompletionSource();
            RenderContext           = new RenderContext(this, AppManager);
            CancellationTokenSource = new CancellationTokenSource();
        }

        protected Session(Session Base) : this(Base.AppManager) { }


        public async Task Run()
        {
            if (CompletionSource.Task.IsCompleted)
            {
                return;
            }

            AppManager.Push(this);

            await OnRun();
            await OnEnter();
            await CompletionSource.Task;
            await OnExit();

            AppManager.Pop();
        }


        protected virtual Task OnRun()
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnEnter()
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnLeave()
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnExit()
        {
            return Task.CompletedTask;
        }


        public abstract Task OnKeyDown(ConsoleKeyInfo KeyInfo);

        public abstract Task OnScreenSizeChanged(Vector2Int ScreenSize);

        public abstract Vector2Int GetMinScreenSize();


        protected async Task UpdateScreen()
        {
            await AppManager.UpdateScreenSize();
        }

        protected async Task CheckScreen()
        {
            await AppManager.CheckScreenSize();
        }

        protected async Task CheckScreen<T>(T Item1)
        {
            await CheckScreen();
        }

        protected async Task CheckScreen<T>(T Item1, T Item2)
        {
            await CheckScreen();
        }

        protected async Task Run(Session Session)
        {
            if (Session.IsCompleted)
            {
                return;
            }

            await OnLeave();
            await Session.Run();
            await OnEnter();
        }

        protected void SetAutoScreenCheck(bool Value)
        {
            AppManager.SetAutoScreenCheck(this, Value);
        }
        
        protected void Exit()
        {
            CompletionSource.SetResult();
            CancellationTokenSource.Cancel();
        }
    }
}