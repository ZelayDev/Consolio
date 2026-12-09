namespace Consolio.Snake
{
    public sealed class Snake : DynamicGame
    {
        #region Constants
        private const int StartLength = 3;
        #endregion

        #region Data
        private readonly Field    Field;
        private readonly Renderer Renderer;
        private readonly Config   Config;
        private readonly Random   Random;

        private readonly Queue<Direction> Premoves;

        internal readonly Observable<int> Length = new(StartLength);

        private readonly int BoostDelay;
        private readonly int MaxBoostSteps;

        private Vector2Int HeadPosition;
        private Vector2Int TailPosition;
        private Vector2Int FoodPosition;

        private Direction LastDirection;

        private int Delay;
        private int BoostSteps;
        #endregion

        #region Properties
        private Direction Direction => Premoves.TryPeek(out var Direction) ? Direction : LastDirection;
        #endregion

        #region Constructors
        public Snake(Session Base) : base(Base)
        {
            Config = ConfigLoader.Load("Snake", Config.Default);

            Field    = new Field(Config.FieldSize);
            Renderer = new Renderer(this, RenderContext, Field, Config);
            Random   = new Random();
            Premoves = new Queue<Direction>(Config.PremoveBuffer);

            MaxBoostSteps = Config.BoostSteps;
            BoostDelay    = Config.BoostDelay;
            Delay         = Config.Delay.StartDelay;

            LastDirection = Direction.Right;
            
            Length.Changed.Subscribe(OnLengthChanged);

            PlaceSnake(StartLength);
            FoodPosition = GetRandomFoodPosition();
        }
        #endregion

        #region OverrideMethods
        public override int GetTickDelay()
        {
            return BoostSteps > 0 ? BoostDelay : Delay;
        }

        public override async Task Tick()
        {
            if (!Premoves.TryDequeue(out var Direction))
            {
                Direction = LastDirection;
            }

            var DirectionVector = new Vector2Int(Direction);

            var LastHeadPosition = HeadPosition;
            var NewHeadPosition  = LastHeadPosition + DirectionVector;

            var WillEat = NewHeadPosition == FoodPosition;

            if (!Field.IsWithin(NewHeadPosition))
            {
                await GameOver();
                return;
            }

            var TargetCell = Field[NewHeadPosition];
            var IsTailCell = TargetCell.From == Direction.None && TargetCell.To != Direction.None;

            if (!TargetCell.IsEmpty && !(IsTailCell && !WillEat))
            {
                await GameOver();
                return;
            }

            if (!WillEat)
            {
                var LastTailPosition = TailPosition;

                TailPosition = Field.RemoveTail(LastTailPosition);
                await Renderer.Update(LastTailPosition);
            }

            Field[LastHeadPosition] = new Cell(Field[LastHeadPosition].From, Direction);
            Field[NewHeadPosition]  = new Cell(Direction, Direction.None);

            HeadPosition  = NewHeadPosition;
            LastDirection = Direction;

            await Renderer.Update(LastHeadPosition);
            await Renderer.Update(NewHeadPosition);

            if (WillEat)
            {
                await Length.SetValue(Length.Value + 1);
                PlaceFood();
            }

            if (BoostSteps > 0)
            {
                BoostSteps--;
            }
        }


        protected override async Task Initialize()
        {
            await Renderer.Initialize();
        }

        protected override async Task OnGameOver()
        {
            await Renderer.ShowGameOver();
        }


        protected override Task HandleKey(ConsoleKeyInfo KeyInfo)
        {
            switch (Config.Keymap.GetAction(KeyInfo.Key))
            {
                case SnakeAction.Left:
                    Execute(Left);
                    break;

                case SnakeAction.Up:
                    Execute(Up);
                    break;

                case SnakeAction.Right:
                    Execute(Right);
                    break;

                case SnakeAction.Down:
                    Execute(Down);
                    break;

                case SnakeAction.Accelerate:
                    Execute(Accelerate);
                    break;

                case SnakeAction.Pause:
                    Execute(Pause);
                    break;
            }
            return Task.CompletedTask;
        }

        protected override Task HandleKeyPaused(ConsoleKeyInfo KeyInfo)
        {
            switch (Config.Keymap.GetPauseAction(KeyInfo.Key))
            {
                case SnakePauseAction.Resume:
                    Execute(Resume);
                    break;

                case SnakePauseAction.Exit:
                    Exit();
                    break;
            }
            return Task.CompletedTask;
        }


        protected override IRenderer GetRenderer()
        {
            return Renderer;
        }
        #endregion

        #region Management
        private void Up()
        {
            Move(Direction.Up);
        }

        private void Right()
        {
            Move(Direction.Right);
        }

        private void Down()
        {
            Move(Direction.Down);
        }

        private void Left()
        {
            Move(Direction.Left);
        }

        private void Accelerate()
        {
            BoostSteps = MaxBoostSteps;
        }
        #endregion

        #region PublicMethods
        public Vector2Int GetFoodPosition()
        {
            return FoodPosition;
        }
        #endregion

        #region HelpMehods
        private void Move(Direction NewDirection)
        {
            if (Premoves.Count >= Premoves.Capacity)
            {
                return;
            }

            var LastDirection = Direction;

            if (NewDirection != LastDirection && NewDirection != Opposite(LastDirection))
            {
                Premoves.Enqueue(NewDirection);
            }
        }

        private void OnLengthChanged(int Old, int New)
        {
            var Size = Field.Size;
            Delay = Config.Delay.GetDelay(New, Size.X * Size.Y);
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

        private void PlaceFood()
        {
            var Position = GetRandomFoodPosition();

            Renderer.DrawFood(Position);
            FoodPosition = Position;
        }


        private Vector2Int GetRandomFoodPosition()
        {
            var Field     = this.Field;
            var Random    = this.Random;
            var FieldSize = Field.Size;

            Vector2Int Position;

            do
            {
                Position = Random.NextVector2Int(FieldSize);
            } while (!Field.IsEmpty(Position));

            return Position;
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