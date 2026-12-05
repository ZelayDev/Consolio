namespace Consolio
{
    public sealed class AppManager
    {
        private readonly Stack<Session> Sessions = new();

        private Vector2Int MinScreenSize;
        private Vector2Int ScreenSize;
        
        
        public void Push(Session Session)
        {
            Sessions.Push(Session);
            MinScreenSize = Session.GetMinScreenSize();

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
                MinScreenSize = Session.GetMinScreenSize();
            }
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
            var Size = GetScreenSize();

            if (ScreenSize == Size)
            {
                return;
            }
            else
            {
                ScreenSize = Size;
            }
            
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
            while (Sessions.Count > 0)
            {
                var KeyInfo = Console.ReadKey(true);

                if (Sessions.TryPeek(out var Session))
                {
                    await Session.OnKeyDown(KeyInfo);
                }
            }
        }


        private static Vector2Int GetScreenSize()
        {
            return new Vector2Int(Console.WindowWidth, Console.WindowHeight);
        }
    }
}