namespace Consolio.Snake
{
    public sealed class Snake : Game
    {
        #region Constants
        private const int StartLength = 3;
        #endregion

        #region Data
        private readonly Field           Field;
        private readonly Renderer        Renderer;
        private readonly Config          Config;
        private readonly ExecutableQueue ExecutableQueue;
        private readonly Random          Random;

        internal readonly Observable<bool> Paused = new();
        internal readonly Observable<int>  Length = new(StartLength);

        private CancellationTokenSource? GameLoopCancellationToken;

        private Vector2Int HeadPosition;
        private Vector2Int TailPosition;
        private Vector2Int FoodPosition;

        private Direction LastDirection;
        private Direction Direction;

        private int Delay;

        private volatile bool GameOver;
        #endregion

        #region Properties
        protected override string Name => "Snake";

        public override IScreen Screen => Renderer;
        #endregion

        #region Constructors
        public Snake()
        {
            Config          = LoadConfig(Config.Default);
            Field           = new Field(Config.FieldSize);
            Renderer        = new Renderer(this, Field, Config);
            ExecutableQueue = new ExecutableQueue(Config.InputBuffer);
            Random          = new Random();

            LastDirection = Direction.Right;
            Direction     = Direction.Right;
        }
        #endregion

        #region OverrideMethods
        public override async Task Run()
        {
            PlaceSnake(StartLength);
            Renderer.Initialize();
            PlaceFood();

            Delay = Config.Delay.StartDelay;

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
        #endregion

        #region Loops
        private async Task GameLoop(CancellationToken Token)
        {
            try
            {
                while (!Token.IsCancellationRequested && !GameOver)
                {
                    await Task.Delay(Delay, Token);
                    if (!Paused.Value)
                    {
                        ExecutableQueue.AddPriority(Move);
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
                    HandleKey(Console.ReadKey(true).Key);

                    if (GameOver)
                    {
                        Exit();
                        break;
                    }
                }
            }
            catch
            {
                GameLoopCancellationToken?.Cancel();
            }
        }


        private void HandleKey(ConsoleKey Key)
        {
            if (GameOver)
            {
                return;
            }
            
            var Keymap = Config.Keymap;

            if (Paused.Value)
            {
                switch (Keymap.GetPauseAction(Key))
                {
                    case SnakePauseAction.Resume:
                        ExecutableQueue.Add(Resume);
                        break;

                    case SnakePauseAction.Exit:
                        GameOver = true;
                        break;
                }
            }

            switch (Keymap.GetAction(Key))
            {
                case SnakeAction.Left:
                    ExecutableQueue.Add(Left);
                    break;

                case SnakeAction.Up:
                    ExecutableQueue.Add(Up);
                    break;

                case SnakeAction.Right:
                    ExecutableQueue.Add(Right);
                    break;

                case SnakeAction.Down:
                    ExecutableQueue.Add(Down);
                    break;

                case SnakeAction.Accelerate:
                    ExecutableQueue.Add(Accelerate);
                    break;

                case SnakeAction.Pause:
                    ExecutableQueue.Add(Pause);
                    break;
            }
        }

        private void Move()
        {
            if (GameOver)
            {
                return;
            }

            var DirectionVector = new Vector2Int(Direction);

            var LastHeadPosition = HeadPosition;
            var NewHeadPosition  = LastHeadPosition + DirectionVector;

            var WillEat = NewHeadPosition == FoodPosition;

            if (!Field.IsWithin(NewHeadPosition))
            {
                GameOver = true;
                Exit();
                return;
            }

            var TargetCell = Field[NewHeadPosition];
            var IsTailCell = TargetCell.From == Direction.None && TargetCell.To != Direction.None;

            if (!TargetCell.IsEmpty && !(IsTailCell && !WillEat))
            {
                GameOver = true;
                Exit();
                return;
            }

            if (!WillEat)
            {
                var LastTailPosition = TailPosition;

                TailPosition = Field.RemoveTail(LastTailPosition);
                Renderer.Update(LastTailPosition);
            }

            Field[LastHeadPosition] = new Cell(Field[LastHeadPosition].From, Direction);
            Field[NewHeadPosition]  = new Cell(Direction, Direction.None);

            HeadPosition  = NewHeadPosition;
            LastDirection = Direction;

            Renderer.Update(LastHeadPosition);
            Renderer.Update(NewHeadPosition);

            if (WillEat)
            {
                Length.Value++;
                PlaceFood();
            }
        }
        #endregion

        #region Management
        private void Up()
        {
            SetDirection(Direction.Up);
        }

        private void Right()
        {
            SetDirection(Direction.Right);
        }

        private void Down()
        {
            SetDirection(Direction.Down);
        }

        private void Left()
        {
            SetDirection(Direction.Left);
        }


        private void Accelerate()
        {
        }
        #endregion

        #region Pause
        private void Pause()
        {
            if (Paused.Value)
            {
                return;
            }

            Paused.Value = true;
        }

        private void Resume()
        {
            if (!Paused.Value)
            {
                return;
            }

            var Delay = Config.Delay.ResumeDelay;

            if (Delay <= 0)
            {
                Paused.Value = false;
            }
            else
            {
                Task.Run
                (async () =>
                    {
                        await Task.Delay(Delay);
                        Paused.Value = false;
                    }
                );
            }
        }

        private void Exit()
        {
            GameLoopCancellationToken!.Cancel();
        }
        #endregion

        #region HelpMehods
        private void SetDirection(Direction NewDirection)
        {
            if (NewDirection != LastDirection && NewDirection != Opposite(LastDirection))
            {
                Direction = NewDirection;
            }
        }


        private void PlaceFood()
        {
            var Field     = this.Field;
            var Random    = this.Random;
            var FieldSize = Field.Size;

            Vector2Int Position;

            do
            {
                Position = Random.NextVector2Int(FieldSize);
            } while (!Field.IsEmpty(Position));

            Renderer.DrawFood(Position);
            FoodPosition = Position;
        }

        private void PlaceSnake(int Length)
        {
            var Field = this.Field;
            var Size  = Field.Size;

            var Y = Size.Y / 2;
            var X = (Size.X - Length) / 2;

            var MiddleCell = new Cell(Direction.Right, Direction.Right);

            Field[X, Y] = new Cell(Direction.None, Direction.Right);
            
            for (var i = 1; i < Length; i++)
            {
                Field[X + i, Y] = MiddleCell;
            }

            Field[X + Length, Y] = new Cell(Direction.Right, Direction.None);

            HeadPosition = new Vector2Int(X + Length, Y);
            TailPosition = new Vector2Int(X, Y);
        }

        private static Direction Opposite(Direction Direction)
        {
            return Direction switch
            {
                Direction.Left  => Direction.Right,
                Direction.Right => Direction.Left,
                Direction.Up    => Direction.Down,
                Direction.Down  => Direction.Up,
                _               => Direction.None
            };
        }
        #endregion
    }
}