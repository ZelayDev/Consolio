namespace Consolio
{
    public sealed class AppManager
    {
        private readonly Stack<ISession> Sessions = new();

        private bool       AutoScreenUpdate;
        private Vector2Int MinScreenSize;

        public int ScreenWidth  { get; private set; }
        public int ScreenHeight { get; private set; }

        public Vector2Int ScreenSize => new(ScreenWidth, ScreenHeight);

        
        public void Push(ISession Session)
        {
            if (Sessions.TryPeek(out var LastSession))
            {
                LastSession.OnLeave();
            }
            
            Sessions.Push(Session);
            Apply(Session);
            Session.Run(new SessionContext(this));
            
            if (Sessions.Count == 1)
            {
                ReadKeys();
            }
        }

        public void Pop()
        {
            if (Sessions.TryPop(out var LastSession))
            {
                LastSession.OnExit();
            }
            
            if (Sessions.TryPeek(out var Session))
            {
                Apply(Session);
                Session.OnEnter();
            }
        }


        public void Update()
        {
            if (!Sessions.TryPeek(out var Session))
            {
                return;
            }

            ScreenWidth  = Console.WindowWidth;
            ScreenHeight = Console.WindowHeight;

            if (CheckMinScreenSize(ScreenWidth, ScreenHeight))
            {
                return;
            }

            Session.OnScreenSizeChanged(ScreenWidth, ScreenHeight);
        }
        
        public void Check()
        {
            if (!Sessions.TryPeek(out var Session))
            {
                return;
            }

            var WindowWidth  = Console.WindowWidth;
            var WindowHeight = Console.WindowHeight;

            if (WindowWidth != ScreenWidth || WindowHeight != ScreenHeight)
            {
                ScreenWidth  = WindowWidth;
                ScreenHeight = WindowHeight;

                if (CheckMinScreenSize(WindowWidth, WindowHeight))
                {
                    return;
                }

                Session.OnScreenSizeChanged(ScreenWidth, ScreenHeight);
            }
        }


        private void ReadKeys()
        {
            var Sessions = this.Sessions;

            while (true)
            {
                var Key = Console.ReadKey(true);

                if (Sessions.Count > 0)
                {
                    Sessions.Peek().OnKeyDown(Key);
                }
                else
                {
                    break;
                }
            }
        }

        private async Task CheckScreenSize()
        {
            const int Delay = 200;

            while (AutoScreenUpdate)
            {
                await Task.Delay(Delay);
                Check();
            }
        }
        
        
        private bool CheckMinScreenSize(int ScreenWidth, int ScreenHeight)
        {
            var MinSize = MinScreenSize;

            if (ScreenWidth < MinSize.X || ScreenHeight < MinSize.Y)
            {
                Push(new TooSmallScreen(MinSize));
                return true;
            }

            return false;
        }

        private void Apply(ISession Session)
        {
            MinScreenSize    = Session.MinScreenSize;
            AutoScreenUpdate = Session.AutoScreenUpdate;

            if (Session.AutoScreenUpdate)
            {
                Task.Run(CheckScreenSize);
            }
        }
    }
}