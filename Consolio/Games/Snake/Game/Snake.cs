namespace Consolio.Snake
{
    public sealed class Snake : DynamicGame
    {
        #region Constants
        private const int StartLength = 3;
        #endregion

        #region Data
        private readonly Field           Field;
        private readonly Renderer        Renderer;
        private readonly Config          Config;
        private readonly Random          Random;

        internal readonly Observable<bool> Paused = new();
        internal readonly Observable<int>  Length = new(StartLength);

        private Vector2Int HeadPosition;
        private Vector2Int TailPosition;
        private Vector2Int FoodPosition;

        private Direction LastDirection;
        private Direction Direction;

        private int Delay;
        #endregion

        #region Properties
        public override IScreen Screen => Renderer;
        #endregion

        #region Constructors
        public Snake(Config Config) : base(Config.InputBuffer)
        {
            this.Config = Config;

            Field           = new Field(Config.FieldSize);
            Renderer        = new Renderer(this, Field, Config);
            Random          = new Random();

            LastDirection = Direction.Right;
            Direction     = Direction.Right;

            Delay = Config.Delay.StartDelay;
            
            Length.Changed += OnLengthChanged;
        }
        #endregion

        #region OverrideMethods
        protected override void Initialize()
        {
            PlaceSnake(StartLength);
            Renderer.Initialize();
            PlaceFood();
        }
        
        protected override void Tick()
        {
            var DirectionVector = new Vector2Int(Direction);

            var LastHeadPosition = HeadPosition;
            var NewHeadPosition  = LastHeadPosition + DirectionVector;

            var WillEat = NewHeadPosition == FoodPosition;

            if (!Field.IsWithin(NewHeadPosition))
            {
                GameOver();
                return;
            }

            var TargetCell = Field[NewHeadPosition];
            var IsTailCell = TargetCell.From == Direction.None && TargetCell.To != Direction.None;

            if (!TargetCell.IsEmpty && !(IsTailCell && !WillEat))
            {
                GameOver();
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
        
        protected override void HandleKey(ConsoleKeyInfo KeyInfo)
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
        }

        protected override void HandleKeyPaused(ConsoleKeyInfo KeyInfo)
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
        }

        protected override int GetTickDelay()
        {
            return Delay;
        }

        protected override int GetResumeDelay()
        {
            return Config.Delay.ResumeDelay;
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

        #region HelpMehods
        private void SetDirection(Direction NewDirection)
        {
            if (NewDirection != LastDirection && NewDirection != Opposite(LastDirection))
            {
                Direction = NewDirection;
            }
        }

        private void OnLengthChanged(int Old, int New)
        {
            var Size = Field.Size;
            Delay = Config.Delay.GetDelay(New, Size.X * Size.Y);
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