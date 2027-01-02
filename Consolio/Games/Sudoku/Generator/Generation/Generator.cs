namespace Consolio.Sudoku
{
    public sealed class Generator
    {
        #region Constants
        private const int GridSize         = 3;
        private const int SectionSize      = 9;
        private const int SectionGroupSize = 27;
        private const int FieldSize        = 81;
        private const int PossibilitySize  = 729;
        #endregion

        #region Fields
        private readonly Random        Random;
        private readonly List<LogItem> SolveHistory;
        private readonly List<LogItem> SolveInstructions;

        private readonly int[] Puzzle;
        private readonly int[] Solution;
        private readonly int[] SolutionRound;
        private readonly int[] Possibilities;
        private readonly int[] RandomBoardArray;
        private readonly int[] RandomPossibilityArray;

        private bool RecordHistory;
        private int  LastSolveRound;
        #endregion

        #region Constructors
        public Generator()
        {
            Random            = new Random();
            SolveHistory      = new List<LogItem>();
            SolveInstructions = new List<LogItem>();

            Puzzle                 = new int[FieldSize];
            Solution               = new int[FieldSize];
            SolutionRound          = new int[FieldSize];
            Possibilities          = new int[PossibilitySize];
            RandomBoardArray       = new int[FieldSize];
            RandomPossibilityArray = new int[SectionSize];

            for (var i = 0; i < FieldSize; i++)
            {
                RandomBoardArray[i] = i;
            }
            for (var i = 0; i < SectionSize; i++)
            {
                RandomPossibilityArray[i] = i;
            }
        }
        #endregion

        #region PublicMethods
        public Field Generate(Symmetry Symmetry = Symmetry.None, Difficulty Difficulty = Difficulty.Unknown)
        {
            var Record = RecordHistory;
            RecordHistory = true;

            try
            {
                while (true)
                {
                    if (!GeneratePuzzleSymmetry(Symmetry))
                    {
                        continue;
                    }
                    
                    Solve();

                    var PuzzleDifficulty = GetDifficulty();
                    
                    if (Difficulty == Difficulty.Unknown  || PuzzleDifficulty == Difficulty)
                    {
                        return new Field(Puzzle.Copy(), Solution.Copy(), PuzzleDifficulty);
                    }
                }
            }
            finally
            {
                RecordHistory = Record;
            }
        }

        public bool GeneratePuzzleSymmetry(Symmetry Symmetry)
        {
            if (Symmetry == Symmetry.Random)
            {
                Symmetry = GetRandomSymmetry();
            }

            var Record = RecordHistory;
            RecordHistory = false;

            ClearPuzzle();
            ShuffleRandomArrays();
            Solve();

            if (Symmetry == Symmetry.None)
            {
                RollbackNonGuesses();
            }

            for (var i = 0; i < FieldSize; i++)
            {
                Puzzle[i] = Solution[i];
            }

            ShuffleRandomArrays();

            for (var i = 0; i < FieldSize; i++)
            {
                var Position = RandomBoardArray[i];
                if (Puzzle[Position] > 0)
                {
                    var Position1 = -1;
                    var Position2 = -1;
                    var Position3 = -1;

                    switch (Symmetry)
                    {
                        case Symmetry.Rotate90:
                            Position1 = RowColumnToCell(SectionSize - 1 - CellToRow(Position), SectionSize - 1 - CellToColumn(Position));
                            Position2 = RowColumnToCell(SectionSize - 1 - CellToColumn(Position), CellToRow(Position));
                            Position3 = RowColumnToCell(CellToColumn(Position), SectionSize - 1 - CellToRow(Position));
                            break;

                        case Symmetry.Rotate180:
                            Position1 = RowColumnToCell(SectionSize - 1 - CellToRow(Position), SectionSize - 1 - CellToColumn(Position));
                            break;

                        case Symmetry.Mirror:
                            Position1 = RowColumnToCell(CellToRow(Position), SectionSize - 1 - CellToColumn(Position));
                            break;

                        case Symmetry.Flip:
                            Position1 = RowColumnToCell(SectionSize - 1 - CellToRow(Position), CellToColumn(Position));
                            break;

                        case Symmetry.None:
                            break;
                    }

                    var SavedValue = Puzzle[Position];
                    Puzzle[Position] = 0;

                    var Saved1 = 0;
                    if (Position1 >= 0)
                    {
                        Saved1            = Puzzle[Position1];
                        Puzzle[Position1] = 0;
                    }

                    var Saved2 = 0;
                    if (Position2 >= 0)
                    {
                        Saved2            = Puzzle[Position2];
                        Puzzle[Position2] = 0;
                    }

                    var Saved3 = 0;
                    if (Position3 >= 0)
                    {
                        Saved3            = Puzzle[Position3];
                        Puzzle[Position3] = 0;
                    }

                    Reset();

                    //TODO: Вынести if (PositionX >= 0 ...) { ... }
                    if (CountSolutions(2, true) > 1)
                    {
                        Puzzle[Position] = SavedValue;

                        if (Position1 >= 0 && Saved1 != 0)
                        {
                            Puzzle[Position1] = Saved1;
                        }
                        if (Position2 >= 0 && Saved2 != 0)
                        {
                            Puzzle[Position2] = Saved2;
                        }
                        if (Position3 >= 0 && Saved3 != 0)
                        {
                            Puzzle[Position3] = Saved3;
                        }
                    }
                }
            }

            Reset();

            RecordHistory = Record;
            return true;
        }


        public bool Solve()
        {
            Reset();
            ShuffleRandomArrays();
            return Solve(2);
        }

        public bool IsSolved()
        {
            for (var i = 0; i < FieldSize; i++)
            {
                if (Solution[i] == 0)
                {
                    return false;
                }
            }

            return true;
        }


        public int CountSolutionsLimited()
        {
            return CountSolutions(true);
        }

        public int CountSolutions()
        {
            return CountSolutions(false);
        }


        public bool HasNoSolution()
        {
            return CountSolutionsLimited() == 0;
        }

        public bool HasUniqueSolution()
        {
            return CountSolutionsLimited() == 1;
        }

        public bool HasMultipleSolutions()
        {
            return CountSolutionsLimited() > 1;
        }
        
        
        public Difficulty GetDifficulty()
        {
            var Complexity = 0;

            void SetMinDifficulty(int Difficulty)
            {
                if (Difficulty > Complexity)
                {
                    Complexity = Difficulty;
                }
            }

            for (var i = 0; i < SolveInstructions.Count; i++)
            {
                switch (SolveInstructions[i].Type)
                {
                    case LogType.Guess:
                        return Difficulty.Expert;

                    case LogType.RowBox or LogType.ColumnBox
                        or LogType.PointingPairTripleRow or LogType.PointingPairTripleColumn
                        or LogType.HiddenPairRow or LogType.HiddenPairColumn or LogType.HiddenPairSection
                        or LogType.NakedPairRow or LogType.NakedPairColumn or LogType.NakedPairSection:
                        SetMinDifficulty((int)Difficulty.Intermediate);
                        break;

                    case LogType.HiddenSingleRow or LogType.HiddenSingleColumn or LogType.HiddenSingleSection:
                        SetMinDifficulty((int)Difficulty.Easy);
                        break;

                    case LogType.Single:
                        SetMinDifficulty((int)Difficulty.Simple);
                        break;
                }
            }

            return (Difficulty)Complexity;
        }
        #endregion

        #region PrivateMethods
        private void ShuffleRandomArrays()
        {
            RandomBoardArray.Shuffle(Random);
            RandomPossibilityArray.Shuffle(Random);
        }

        private void ClearPuzzle()
        {
            Array.Clear(Puzzle);
            Reset();
        }

        private void RollbackNonGuesses()
        {
            for (var i = 2; i <= LastSolveRound; i += 2)
            {
                RollbackRound(i);
            }
        }

        private void AddHistoryItem(LogItem Log)
        {
            if (RecordHistory)
            {
                SolveHistory.Add(Log);
                SolveInstructions.Add(Log);
            }
        }

        private void Mark(int Position, int Round, int Value)
        {
            if (Solution[Position] != 0)
            {
                throw new InvalidOperationException("Marking position that already has been marked.");
            }

            if (SolutionRound[Position] != 0)
            {
                throw new InvalidOperationException("Marking position that was marked another round.");
            }

            var ValueIndex = Value - 1;
            Solution[Position] = Value;

            var PossibleIndex = GetPossibilityIndex(ValueIndex, Position);
            if (Possibilities[PossibleIndex] != 0)
            {
                throw new InvalidOperationException("Marking impossible position.");
            }

            SolutionRound[Position] = Round;
            var RowStart = CellToRow(Position) * SectionSize;

            for (var Column = 0; Column < SectionSize; Column++)
            {
                var RowValue      = RowStart + Column;
                var ValuePosition = GetPossibilityIndex(ValueIndex, RowValue);

                if (Possibilities[ValuePosition] == 0)
                {
                    Possibilities[ValuePosition] = Round;
                }
            }

            var ColumnStart = CellToColumn(Position);
            for (var i = 0; i < SectionSize; i++)
            {
                var ColumnValue   = ColumnStart + SectionSize * i;
                var ValuePosition = GetPossibilityIndex(ValueIndex, ColumnValue);

                if (Possibilities[ValuePosition] == 0)
                {
                    Possibilities[ValuePosition] = Round;
                }
            }

            var SectionStart = CellToSectionStartCell(Position);
            for (var i = 0; i < GridSize; i++)
            {
                for (var j = 0; j < GridSize; j++)
                {
                    var SectionValue  = SectionStart + i + SectionSize * j;
                    var ValuePosition = GetPossibilityIndex(ValueIndex, SectionValue);

                    if (Possibilities[ValuePosition] == 0)
                    {
                        Possibilities[ValuePosition] = Round;
                    }
                }
            }

            for (var i = 0; i < SectionSize; i++)
            {
                var ValuePosition = GetPossibilityIndex(i, Position);

                if (Possibilities[ValuePosition] == 0)
                {
                    Possibilities[ValuePosition] = Round;
                }
            }
        }

        private void RollbackRound(int Round)
        {
            if (RecordHistory)
            {
                AddHistoryItem(new LogItem(Round, LogType.Rollback));
            }

            for (var i = 0; i < FieldSize; i++)
            {
                if (SolutionRound[i] == Round)
                {
                    SolutionRound[i] = 0;
                    Solution[i]      = 0;
                }
            }

            for (var i = 0; i < PossibilitySize; i++)
            {
                if (Possibilities[i] == Round)
                {
                    Possibilities[i] = 0;
                }
            }

            while (SolveInstructions.Count > 0 && SolveInstructions[^1].Round == Round)
            {
                SolveInstructions.RemoveAt(SolveInstructions.Count - 1);
            }
        }


        private bool Solve(int Round)
        {
            LastSolveRound = Round;

            while (SingleSolveMove(Round))
            {
                if (IsSolved())
                {
                    return true;
                }
                if (IsImpossible())
                {
                    return false;
                }
            }

            var NextGuessRound = Round + 1;
            var NextRound      = Round + 2;

            for (var GuessNumber = 0; Guess(NextGuessRound, GuessNumber); GuessNumber++)
            {
                if (IsImpossible() || !Solve(NextRound))
                {
                    RollbackRound(NextRound);
                    RollbackRound(NextGuessRound);
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        private bool Reset()
        {
            Array.Clear(Solution);
            Array.Clear(SolutionRound);
            Array.Clear(Possibilities);

            SolveHistory.Clear();
            SolveInstructions.Clear();

            var Round = 1;

            for (var Position = 0; Position < FieldSize; Position++)
            {
                if (Puzzle[Position] > 0)
                {
                    var ValueIndex    = Puzzle[Position] - 1;
                    var ValuePosition = GetPossibilityIndex(ValueIndex, Position);
                    var Value         = Puzzle[Position];

                    if (Possibilities[ValuePosition] != 0)
                    {
                        return false;
                    }

                    Mark(Position, Round, Value);

                    if (RecordHistory)
                    {
                        AddHistoryItem(new LogItem(Round, LogType.Given, Value, Position));
                    }
                }
            }
            return true;
        }

        private bool IsImpossible()
        {
            for (var Position = 0; Position < FieldSize; Position++)
            {
                if (Solution[Position] == 0)
                {
                    var Count = 0;

                    for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                    {
                        if (Possibilities[GetPossibilityIndex(ValueIndex, Position)] == 0)
                        {
                            Count++;
                        }
                    }

                    if (Count == 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool Guess(int Round, int GuessNumber)
        {
            var LocalGuessCount = 0;
            var Position        = FindPositionWithFewestPossibilities();

            for (var i = 0; i < SectionSize; i++)
            {
                var ValueIndex    = RandomPossibilityArray[i];
                var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                if (Possibilities[ValuePosition] == 0)
                {
                    if (LocalGuessCount == GuessNumber)
                    {
                        var Value = ValueIndex + 1;

                        if (RecordHistory)
                        {
                            AddHistoryItem(new LogItem(Round, LogType.Guess, Value, Position));
                        }

                        Mark(Position, Round, Value);
                        return true;
                    }

                    LocalGuessCount++;
                }
            }

            return false;
        }

        private bool SingleSolveMove(int Round)
        {
            //TODO: Optimize
            return OnlyPossibilityForCell(Round) || OnlyValueInSection(Round)
                || OnlyValueInRow(Round) || OnlyValueInColumn(Round)
                || HandleNakedPairs(Round) || PointingRowReduction(Round)
                || PointingColumnReduction(Round) || RowBoxReduction(Round)
                || ColumnBoxReduction(Round) || HiddenPairInRow(Round)
                || HiddenPairInColumn(Round) || HiddenPairInSection(Round);
        }

        private bool ColumnBoxReduction(int Round)
        {
            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                for (var Column = 0; Column < SectionSize; Column++)
                {
                    var ColumnStart = ColumnToFirstCell(Column);
                    var InOneBox    = true;
                    var ColumnBox   = -1;

                    for (var i = 0; i < GridSize; i++)
                    {
                        for (var j = 0; j < GridSize; j++)
                        {
                            var Row           = i * GridSize + j;
                            var Position      = RowColumnToCell(Row, Column);
                            var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                            if (Possibilities[ValuePosition] == 0)
                            {
                                if (ColumnBox == -1 || ColumnBox == i)
                                {
                                    ColumnBox = i;
                                }
                                else
                                {
                                    InOneBox = false;
                                }
                            }
                        }
                    }

                    if (InOneBox && ColumnBox != -1)
                    {
                        var DoneSomething = false;
                        var Row           = GridSize * ColumnBox;

                        var SectionStart    = CellToSectionStartCell(RowColumnToCell(Row, Column));
                        var SectionStartRow = CellToRow(SectionStart);
                        var SectionStartCol = CellToColumn(SectionStart);

                        for (var i = 0; i < GridSize; i++)
                        {
                            for (var j = 0; j < GridSize; j++)
                            {
                                var Row2 = SectionStartRow + i;
                                var Col2 = SectionStartCol + j;

                                var Position      = RowColumnToCell(Row2, Col2);
                                var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                                if (Column != Col2 && Possibilities[ValuePosition] == 0)
                                {
                                    Possibilities[ValuePosition] = Round;
                                    DoneSomething                = true;
                                }
                            }
                        }

                        if (DoneSomething)
                        {
                            if (RecordHistory)
                            {
                                AddHistoryItem(new LogItem(Round, LogType.ColumnBox, ValueIndex + 1, ColumnStart));
                            }
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool RowBoxReduction(int Round)
        {
            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                for (var Row = 0; Row < SectionSize; Row++)
                {
                    var RowStart = RowToFirstCell(Row);
                    var InOneBox = true;
                    var RowBox   = -1;

                    for (var i = 0; i < GridSize; i++)
                    {
                        for (var j = 0; j < GridSize; j++)
                        {
                            var Column        = i * GridSize + j;
                            var Position      = RowColumnToCell(Row, Column);
                            var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                            if (Possibilities[ValuePosition] == 0)
                            {
                                if (RowBox == -1 || RowBox == i)
                                {
                                    RowBox = i;
                                }
                                else
                                {
                                    InOneBox = false;
                                }
                            }
                        }
                    }

                    if (InOneBox && RowBox != -1)
                    {
                        var DoneSomething   = false;
                        var Column          = GridSize * RowBox;
                        var SectionStart    = CellToSectionStartCell(RowColumnToCell(Row, Column));
                        var SectionStartRow = CellToRow(SectionStart);
                        var SectionStartCol = CellToColumn(SectionStart);

                        for (var i = 0; i < GridSize; i++)
                        {
                            for (var j = 0; j < GridSize; j++)
                            {
                                var Row2          = SectionStartRow + i;
                                var Col2          = SectionStartCol + j;
                                var Position      = RowColumnToCell(Row2, Col2);
                                var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                                if (Row != Row2 && Possibilities[ValuePosition] == 0)
                                {
                                    Possibilities[ValuePosition] = Round;
                                    DoneSomething                = true;
                                }
                            }
                        }

                        if (DoneSomething)
                        {
                            if (RecordHistory)
                            {
                                AddHistoryItem(new LogItem(Round, LogType.RowBox, ValueIndex + 1, RowStart));
                            }
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool PointingRowReduction(int Round)
        {
            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                for (var Section = 0; Section < SectionSize; Section++)
                {
                    var SectionStart = SectionToFirstCell(Section);
                    var InOneRow     = true;
                    var BoxRow       = -1;

                    for (var j = 0; j < GridSize; j++)
                    {
                        for (var i = 0; i < GridSize; i++)
                        {
                            var SectionValue  = SectionStart + i + SectionSize * j;
                            var ValuePosition = GetPossibilityIndex(ValueIndex, SectionValue);

                            if (Possibilities[ValuePosition] == 0)
                            {
                                if (BoxRow == -1 || BoxRow == j)
                                {
                                    BoxRow = j;
                                }
                                else
                                {
                                    InOneRow = false;
                                }
                            }
                        }
                    }

                    if (InOneRow && BoxRow != -1)
                    {
                        var DoneSomething = false;
                        var Row           = CellToRow(SectionStart) + BoxRow;
                        var RowStart      = RowToFirstCell(Row);

                        for (var i = 0; i < SectionSize; i++)
                        {
                            var Position      = RowStart + i;
                            var Section2      = CellToSection(Position);
                            var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                            if (Section != Section2 && Possibilities[ValuePosition] == 0)
                            {
                                Possibilities[ValuePosition] = Round;
                                DoneSomething                = true;
                            }
                        }

                        if (DoneSomething)
                        {
                            if (RecordHistory)
                            {
                                AddHistoryItem(new LogItem(Round, LogType.PointingPairTripleRow, ValueIndex + 1, RowStart));
                            }
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private bool PointingColumnReduction(int Round)
        {
            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                for (var Section = 0; Section < SectionSize; Section++)
                {
                    var SectionStart = SectionToFirstCell(Section);
                    var InOneColumn  = true;
                    var BoxColumn    = -1;

                    for (var i = 0; i < GridSize; i++)
                    {
                        for (var j = 0; j < GridSize; j++)
                        {
                            var SectionValue  = SectionStart + i + SectionSize * j;
                            var ValuePosition = GetPossibilityIndex(ValueIndex, SectionValue);

                            if (Possibilities[ValuePosition] == 0)
                            {
                                if (BoxColumn == -1 || BoxColumn == i)
                                {
                                    BoxColumn = i;
                                }
                                else
                                {
                                    InOneColumn = false;
                                }
                            }
                        }
                    }

                    if (InOneColumn && BoxColumn != -1)
                    {
                        var DoneSomething = false;
                        var Column        = CellToColumn(SectionStart) + BoxColumn;
                        var ColumnStart   = ColumnToFirstCell(Column);

                        for (var i = 0; i < SectionSize; i++)
                        {
                            var Position      = ColumnStart + SectionSize * i;
                            var Section2      = CellToSection(Position);
                            var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                            if (Section != Section2 && Possibilities[ValuePosition] == 0)
                            {
                                Possibilities[ValuePosition] = Round;
                                DoneSomething                = true;
                            }
                        }

                        if (DoneSomething)
                        {
                            if (RecordHistory)
                            {
                                AddHistoryItem(new LogItem(Round, LogType.PointingPairTripleColumn, ValueIndex + 1, ColumnStart));
                            }
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private bool ArePossibilitiesSame(int Position1, int Position2)
        {
            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                var ValuePosition1 = GetPossibilityIndex(ValueIndex, Position1);
                var ValuePosition2 = GetPossibilityIndex(ValueIndex, Position2);

                if ((Possibilities[ValuePosition1] == 0 || Possibilities[ValuePosition2] == 0) && (Possibilities[ValuePosition1] != 0 || Possibilities[ValuePosition2] != 0))
                {
                    return false;
                }
            }
            return true;
        }

        private bool RemovePossibilitiesInOneFromTwo(int Position1, int Position2, int Round)
        {
            var DoneSomething = false;

            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                var ValuePosition1 = GetPossibilityIndex(ValueIndex, Position1);
                var ValuePosition2 = GetPossibilityIndex(ValueIndex, Position2);

                if (Possibilities[ValuePosition1] == 0 && Possibilities[ValuePosition2] == 0)
                {
                    Possibilities[ValuePosition2] = Round;
                    DoneSomething                 = true;
                }
            }

            return DoneSomething;
        }

        private bool HiddenPairInColumn(int Round)
        {
            for (var Column = 0; Column < SectionSize; Column++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var Row1       = -1;
                    var Row2       = -1;
                    var ValueCount = 0;

                    for (var Row = 0; Row < SectionSize; Row++)
                    {
                        var Position      = RowColumnToCell(Row, Column);
                        var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                        if (Possibilities[ValuePosition] == 0)
                        {
                            if (Row1 == -1 || Row1 == Row)
                            {
                                Row1 = Row;
                            }
                            else if (Row2 == -1 || Row2 == Row)
                            {
                                Row2 = Row;
                            }

                            ValueCount++;
                        }
                    }

                    if (ValueCount == 2)
                    {
                        for (var ValueIndex2 = ValueIndex + 1; ValueIndex2 < SectionSize; ValueIndex2++)
                        {
                            var Row3        = -1;
                            var Row4        = -1;
                            var ValueCount2 = 0;

                            for (var Row = 0; Row < SectionSize; Row++)
                            {
                                var Position      = RowColumnToCell(Row, Column);
                                var ValuePosition = GetPossibilityIndex(ValueIndex2, Position);

                                if (Possibilities[ValuePosition] == 0)
                                {
                                    if (Row3 == -1 || Row3 == Row)
                                    {
                                        Row3 = Row;
                                    }
                                    else if (Row4 == -1 || Row4 == Row)
                                    {
                                        Row4 = Row;
                                    }

                                    ValueCount2++;
                                }
                            }

                            if (ValueCount2 == 2 && Row1 == Row3 && Row2 == Row4)
                            {
                                var DoneSomething = false;

                                for (var ValueIndex3 = 0; ValueIndex3 < SectionSize; ValueIndex3++)
                                {
                                    if (ValueIndex3 != ValueIndex && ValueIndex3 != ValueIndex2)
                                    {
                                        var Position1      = RowColumnToCell(Row1, Column);
                                        var Position2      = RowColumnToCell(Row2, Column);
                                        var ValuePosition1 = GetPossibilityIndex(ValueIndex3, Position1);
                                        var ValuePosition2 = GetPossibilityIndex(ValueIndex3, Position2);

                                        if (Possibilities[ValuePosition1] == 0)
                                        {
                                            Possibilities[ValuePosition1] = Round;
                                            DoneSomething                 = true;
                                        }
                                        if (Possibilities[ValuePosition2] == 0)
                                        {
                                            Possibilities[ValuePosition2] = Round;
                                            DoneSomething                 = true;
                                        }
                                    }
                                }

                                if (DoneSomething)
                                {
                                    if (RecordHistory)
                                    {
                                        AddHistoryItem(new LogItem(Round, LogType.HiddenPairColumn, ValueIndex + 1, RowColumnToCell(Row1, Column)));
                                    }
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool HiddenPairInSection(int Round)
        {
            for (var Section = 0; Section < SectionSize; Section++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var Section1   = -1;
                    var Section2   = -1;
                    var ValueCount = 0;

                    for (var SectionIndex = 0; SectionIndex < SectionSize; SectionIndex++)
                    {
                        var Position      = SectionToCell(Section, SectionIndex);
                        var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                        if (Possibilities[ValuePosition] == 0)
                        {
                            if (Section1 == -1 || Section1 == SectionIndex)
                            {
                                Section1 = SectionIndex;
                            }
                            else if (Section2 == -1 || Section2 == SectionIndex)
                            {
                                Section2 = SectionIndex;
                            }

                            ValueCount++;
                        }
                    }
                    if (ValueCount == 2)
                    {
                        for (var ValueIndex2 = ValueIndex + 1; ValueIndex2 < SectionSize; ValueIndex2++)
                        {
                            var Section3    = -1;
                            var Section4    = -1;
                            var ValueCount2 = 0;

                            for (var SectionInd = 0; SectionInd < SectionSize; SectionInd++)
                            {
                                var Position      = SectionToCell(Section, SectionInd);
                                var ValuePosition = GetPossibilityIndex(ValueIndex2, Position);

                                if (Possibilities[ValuePosition] == 0)
                                {
                                    if (Section3 == -1 || Section3 == SectionInd)
                                    {
                                        Section3 = SectionInd;
                                    }
                                    else if (Section4 == -1 || Section4 == SectionInd)
                                    {
                                        Section4 = SectionInd;
                                    }

                                    ValueCount2++;
                                }
                            }

                            if (ValueCount2 == 2 && Section1 == Section3 && Section2 == Section4)
                            {
                                var DoneSomething = false;

                                for (var ValueIndex3 = 0; ValueIndex3 < SectionSize; ValueIndex3++)
                                {
                                    if (ValueIndex3 != ValueIndex && ValueIndex3 != ValueIndex2)
                                    {
                                        var Position1      = SectionToCell(Section, Section1);
                                        var Position2      = SectionToCell(Section, Section2);
                                        var ValuePosition1 = GetPossibilityIndex(ValueIndex3, Position1);
                                        var ValuePosition2 = GetPossibilityIndex(ValueIndex3, Position2);

                                        if (Possibilities[ValuePosition1] == 0)
                                        {
                                            Possibilities[ValuePosition1] = Round;
                                            DoneSomething                 = true;
                                        }
                                        if (Possibilities[ValuePosition2] == 0)
                                        {
                                            Possibilities[ValuePosition2] = Round;
                                            DoneSomething                 = true;
                                        }
                                    }
                                }

                                if (DoneSomething)
                                {
                                    if (RecordHistory)
                                    {
                                        AddHistoryItem(new LogItem(Round, LogType.HiddenPairSection, ValueIndex + 1, SectionToCell(Section, Section1)));
                                    }
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool HiddenPairInRow(int Round)
        {
            for (var Row = 0; Row < SectionSize; Row++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var Column1    = -1;
                    var Column2    = -1;
                    var ValueCount = 0;

                    for (var Column = 0; Column < SectionSize; Column++)
                    {
                        var Position      = RowColumnToCell(Row, Column);
                        var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                        if (Possibilities[ValuePosition] == 0)
                        {
                            if (Column1 == -1 || Column1 == Column)
                            {
                                Column1 = Column;
                            }
                            else if (Column2 == -1 || Column2 == Column)
                            {
                                Column2 = Column;
                            }

                            ValueCount++;
                        }
                    }

                    if (ValueCount == 2)
                    {
                        for (var ValueIndex2 = ValueIndex + 1; ValueIndex2 < SectionSize; ValueIndex2++)
                        {
                            var Column3     = -1;
                            var Column4     = -1;
                            var ValueCount2 = 0;

                            for (var Column = 0; Column < SectionSize; Column++)
                            {
                                var Position      = RowColumnToCell(Row, Column);
                                var ValuePosition = GetPossibilityIndex(ValueIndex2, Position);

                                if (Possibilities[ValuePosition] == 0)
                                {
                                    if (Column3 == -1 || Column3 == Column)
                                    {
                                        Column3 = Column;
                                    }
                                    else if (Column4 == -1 || Column4 == Column)
                                    {
                                        Column4 = Column;
                                    }

                                    ValueCount2++;
                                }
                            }

                            if (ValueCount2 == 2 && Column1 == Column3 && Column2 == Column4)
                            {
                                var DoneSomething = false;

                                for (var ValueIndex3 = 0; ValueIndex3 < SectionSize; ValueIndex3++)
                                {
                                    if (ValueIndex3 != ValueIndex && ValueIndex3 != ValueIndex2)
                                    {
                                        var Position1      = RowColumnToCell(Row, Column1);
                                        var Position2      = RowColumnToCell(Row, Column2);
                                        var ValuePosition1 = GetPossibilityIndex(ValueIndex3, Position1);
                                        var ValuePosition2 = GetPossibilityIndex(ValueIndex3, Position2);

                                        if (Possibilities[ValuePosition1] == 0)
                                        {
                                            Possibilities[ValuePosition1] = Round;
                                            DoneSomething                 = true;
                                        }
                                        if (Possibilities[ValuePosition2] == 0)
                                        {
                                            Possibilities[ValuePosition2] = Round;
                                            DoneSomething                 = true;
                                        }
                                    }
                                }
                                if (DoneSomething)
                                {
                                    if (RecordHistory)
                                    {
                                        AddHistoryItem(new LogItem(Round, LogType.HiddenPairRow, ValueIndex + 1, RowColumnToCell(Row, Column1)));
                                    }
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool HandleNakedPairs(int Round)
        {
            for (var Position = 0; Position < FieldSize; Position++)
            {
                var Possibilities = CountPossibilities(Position);

                if (Possibilities == 2)
                {
                    var Row     = CellToRow(Position);
                    var Column  = CellToColumn(Position);
                    var Section = CellToSectionStartCell(Position);

                    for (var Position2 = Position; Position2 < FieldSize; Position2++)
                    {
                        if (Position != Position2)
                        {
                            var Possibilities2 = CountPossibilities(Position2);

                            if (Possibilities2 == 2 && ArePossibilitiesSame(Position, Position2))
                            {
                                if (Row == CellToRow(Position2))
                                {
                                    var DoneSomething = false;

                                    for (var Column2 = 0; Column2 < SectionSize; Column2++)
                                    {
                                        var Position3 = RowColumnToCell(Row, Column2);
                                        if (Position3 != Position && Position3 != Position2 && RemovePossibilitiesInOneFromTwo(Position, Position3, Round))
                                        {
                                            DoneSomething = true;
                                        }
                                    }

                                    if (DoneSomething)
                                    {
                                        if (RecordHistory)
                                        {
                                            AddHistoryItem(new LogItem(Round, LogType.NakedPairRow, 0, Position));
                                        }
                                        return true;
                                    }
                                }
                                if (Column == CellToColumn(Position2))
                                {
                                    var DoneSomething = false;
                                    for (var Row2 = 0; Row2 < SectionSize; Row2++)
                                    {
                                        var Position3 = RowColumnToCell(Row2, Column);
                                        if (Position3 != Position && Position3 != Position2 && RemovePossibilitiesInOneFromTwo(Position, Position3, Round))
                                        {
                                            DoneSomething = true;
                                        }
                                    }

                                    if (DoneSomething)
                                    {
                                        if (RecordHistory)
                                        {
                                            AddHistoryItem(new LogItem(Round, LogType.NakedPairColumn, 0, Position));
                                        }
                                        return true;
                                    }
                                }

                                if (Section == CellToSectionStartCell(Position2))
                                {
                                    var DoneSomething = false;
                                    var SectionStart  = CellToSectionStartCell(Position);
                                    {
                                        for (var i = 0; i < GridSize; i++)
                                        {
                                            for (var j = 0; j < GridSize; j++)
                                            {
                                                var Position3 = SectionStart + i + SectionSize * j;
                                                if (Position3 != Position && Position3 != Position2 && RemovePossibilitiesInOneFromTwo(Position, Position3, Round))
                                                {
                                                    DoneSomething = true;
                                                }
                                            }
                                        }
                                    }

                                    if (DoneSomething)
                                    {
                                        if (RecordHistory)
                                        {
                                            AddHistoryItem(new LogItem(Round, LogType.NakedPairSection, 0, Position));
                                        }
                                        return true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool OnlyValueInRow(int Round)
        {
            for (var Row = 0; Row < SectionSize; Row++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var Count        = 0;
                    var LastPosition = 0;

                    for (var col = 0; col < SectionSize; col++)
                    {
                        var Position      = Row * SectionSize + col;
                        var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                        if (Possibilities[ValuePosition] == 0)
                        {
                            Count++;
                            LastPosition = Position;
                        }
                    }
                    if (Count == 1)
                    {
                        var Value = ValueIndex + 1;
                        if (RecordHistory)
                        {
                            AddHistoryItem(new LogItem(Round, LogType.HiddenSingleRow, Value, LastPosition));
                        }
                        Mark(LastPosition, Round, Value);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool OnlyValueInColumn(int Round)
        {
            for (var Column = 0; Column < SectionSize; Column++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var Count        = 0;
                    var LastPosition = 0;

                    for (var Row = 0; Row < SectionSize; Row++)
                    {
                        var Position      = RowColumnToCell(Row, Column);
                        var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                        if (Possibilities[ValuePosition] == 0)
                        {
                            Count++;
                            LastPosition = Position;
                        }
                    }

                    if (Count == 1)
                    {
                        var Value = ValueIndex + 1;
                        if (RecordHistory)
                        {
                            AddHistoryItem(new LogItem(Round, LogType.HiddenSingleColumn, Value, LastPosition));
                        }
                        Mark(LastPosition, Round, Value);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool OnlyValueInSection(int Round)
        {
            for (var Section = 0; Section < SectionSize; Section++)
            {
                var SectionPos = SectionToFirstCell(Section);

                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var Count        = 0;
                    var LastPosition = 0;

                    for (var i = 0; i < GridSize; i++)
                    {
                        for (var j = 0; j < GridSize; j++)
                        {
                            var Position      = SectionPos + i + SectionSize * j;
                            var ValuePosition = GetPossibilityIndex(ValueIndex, Position);
                            if (Possibilities[ValuePosition] == 0)
                            {
                                Count++;
                                LastPosition = Position;
                            }
                        }
                    }

                    if (Count == 1)
                    {
                        var Value = ValueIndex + 1;
                        if (RecordHistory)
                        {
                            AddHistoryItem(new LogItem(Round, LogType.HiddenSingleSection, Value, LastPosition));
                        }
                        Mark(LastPosition, Round, Value);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool OnlyPossibilityForCell(int Round)
        {
            for (var Position = 0; Position < FieldSize; Position++)
            {
                if (Solution[Position] == 0)
                {
                    var Count     = 0;
                    var LastValue = 0;

                    for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                    {
                        var ValuePosition = GetPossibilityIndex(ValueIndex, Position);

                        if (Possibilities[ValuePosition] == 0)
                        {
                            Count++;
                            LastValue = ValueIndex + 1;
                        }
                    }

                    if (Count == 1)
                    {
                        Mark(Position, Round, LastValue);
                        if (RecordHistory)
                        {
                            AddHistoryItem(new LogItem(Round, LogType.Single, LastValue, Position));
                        }
                        return true;
                    }
                }
            }
            return false;
        }


        private int CountSolutions(bool LimitToTwo)
        {
            var Record = RecordHistory;
            RecordHistory = false;

            Reset();
            var SolutionCount = CountSolutions(2, LimitToTwo);

            RecordHistory = Record;
            return SolutionCount;
        }
        
        private int CountSolutions(int Round, bool LimitToTwo)
        {
            while (SingleSolveMove(Round))
            {
                if (IsSolved())
                {
                    RollbackRound(Round);
                    return 1;
                }
                if (IsImpossible())
                {
                    RollbackRound(Round);
                    return 0;
                }
            }

            var Solutions = 0;
            var NextRound = Round + 1;

            for (var GuessNumber = 0; Guess(NextRound, GuessNumber); GuessNumber++)
            {
                Solutions += CountSolutions(NextRound, LimitToTwo);

                if (LimitToTwo && Solutions >= 2)
                {
                    RollbackRound(Round);
                    return Solutions;
                }
            }

            RollbackRound(Round);
            return Solutions;
        }

        private int CountPossibilities(int Position)
        {
            var Count = 0;

            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                if (Possibilities[GetPossibilityIndex(ValueIndex, Position)] == 0)
                {
                    Count++;
                }
            }

            return Count;
        }

        private int FindPositionWithFewestPossibilities()
        {
            var MinPossibilities = 10;
            var BestPosition     = 0;

            for (var i = 0; i < FieldSize; i++)
            {
                var Position = RandomBoardArray[i];

                if (Solution[Position] == 0)
                {
                    var Count = 0;

                    for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                    {
                        if (Possibilities[GetPossibilityIndex(ValueIndex, Position)] == 0)
                        {
                            Count++;
                        }
                    }

                    if (Count < MinPossibilities)
                    {
                        MinPossibilities = Count;
                        BestPosition     = Position;
                    }
                }
            }

            return BestPosition;
        }
        

        private Symmetry GetRandomSymmetry()
        {
            return Random.Next(4) switch
            {
                0 => Symmetry.Rotate90,
                1 => Symmetry.Rotate180,
                2 => Symmetry.Mirror,
                3 => Symmetry.Flip,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        #endregion

        #region StaticMethods
        private static int CellToColumn(int Cell)
        {
            return Cell % SectionSize;
        }

        private static int CellToRow(int Cell)
        {
            return Cell / SectionSize;
        }

        private static int CellToSection(int Cell)
        {
            return Cell / SectionGroupSize * GridSize
                + CellToColumn(Cell) / GridSize;
        }

        private static int CellToSectionStartCell(int Cell)
        {
            return Cell / SectionGroupSize * SectionGroupSize
                + CellToColumn(Cell) / GridSize * GridSize;
        }

        private static int RowToFirstCell(int Row)
        {
            return SectionSize * Row;
        }

        private static int ColumnToFirstCell(int Column)
        {
            return Column;
        }

        private static int SectionToFirstCell(int Section)
        {
            return Section % GridSize * GridSize
                + Section / GridSize * SectionGroupSize;
        }

        private static int GetPossibilityIndex(int ValueIndex, int Cell)
        {
            return ValueIndex + SectionSize * Cell;
        }

        private static int RowColumnToCell(int Row, int Column)
        {
            return Row * SectionSize + Column;
        }

        private static int SectionToCell(int Section, int Offset)
        {
            return SectionToFirstCell(Section)
                + Offset / GridSize * SectionSize
                + Offset % GridSize;
        }
        #endregion
    }
}