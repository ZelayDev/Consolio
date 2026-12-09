namespace Consolio
{
    public sealed class AppManager
    {
        private const int IntervalMs = 100;
        
        private readonly Stack<Session> Sessions;
        private readonly ScreenChecker  ScreenChecker;

        private Vector2Int MinScreenSize;
        private Vector2Int ScreenSize;


        public AppManager()
        {
            Sessions      = new Stack<Session>();
            ScreenChecker = new ScreenChecker(IntervalMs, this);
        }


        public void Push(Session Session)
        {
            Sessions.Push(Session);
            Apply(Session);
            
            if (Sessions.Count == 1)
            {
                Task.Run(ReadKeys);
            }
        }

        public void Pop()
        {
            Sessions.Pop();

            if (Sessions.TryPeek(out var Session))
            {
                Apply(Session);
            }
        }

        
        public void SetAutoScreenCheck(Session Session, bool Value)
        {
            if (IsActive(Session))
            {
                if (Value)
                {
                    ScreenChecker.Start();
                }
                else
                {
                    ScreenChecker.Stop();
                }
            }
        }

        public bool IsActive(Session Session)
        {
            return Sessions.TryPeek(out var Current) && ReferenceEquals(Current, Session);
        }


        public async Task UpdateScreenSize(Session Source)
        {
            if (Sessions.TryPeek(out var Session) && ReferenceEquals(Session, Source))
            {
                await UpdateScreenSize();
            }
        }

        public async Task CheckScreenSize(Session Source)
        {
            if (Sessions.TryPeek(out var Session) && ReferenceEquals(Session, Source))
            {
                await CheckScreenSize();
            }
        }


        public async Task UpdateScreenSize()
        {
            if (!Sessions.TryPeek(out var Session))
            {
                return;
            }

            var MinSize = MinScreenSize;
            var Size    = GetScreenSize();

            ScreenSize = Size;

            if (Size.X < MinSize.X || Size.Y < MinSize.Y)
            {
                await new TooSmallScreen(this, MinSize).Run();
            }

            await Session.OnScreenSizeChanged(GetScreenSize());
        }

        public async Task CheckScreenSize()
        {
            if (!Sessions.TryPeek(out var Session))
            {
                return;
            }

            var MinSize = MinScreenSize;
            var Size    = GetScreenSize();

            if (ScreenSize == Size)
            {
                return;
            }

            if (Size.X < MinSize.X || Size.Y < MinSize.Y)
            {
                await new TooSmallScreen(this, MinSize).Run();
                ScreenSize = GetScreenSize();
            }
            else
            {
                ScreenSize = Size;
            }

            await Session.OnScreenSizeChanged(ScreenSize);
        }


        private async Task ReadKeys()
        {
            var Sessions = this.Sessions;

            while (Sessions.Count > 0)
            {
                var KeyInfo = Console.ReadKey(true);

                if (Sessions.TryPeek(out var Session))
                {
                    await Session.OnKeyDown(KeyInfo);
                }
            }
        }


        private void Apply(Session Session)
        {
            MinScreenSize = Session.GetMinScreenSize();
            
            if (Session.AutoScreenCheck)
            {
                ScreenChecker.Start();
            }
            else
            {
                ScreenChecker.Stop();
            }
        }

        private static Vector2Int GetScreenSize()
        {
            return new Vector2Int(Console.WindowWidth, Console.WindowHeight);
        }
    }
}