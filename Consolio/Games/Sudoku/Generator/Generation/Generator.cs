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
        private bool LogHistory;

        private int lastSolveRound;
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
                    var ValueIndex = Puzzle[Position] - 1;
                    var valPos   = GetPossibilityIndex(ValueIndex, Position);
                    var Value    = Puzzle[Position];
                    if (Possibilities[valPos] != 0)
                    {
                        return false;
                    }
                    Mark(Position, Round, Value);
                    if (LogHistory || RecordHistory)
                    {
                        AddHistoryItem(new LogItem(Round, LogType.Given, Value, Position));
                    }
                }
            }
            return true;
        }

        private Difficulty GetDifficulty()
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

        private int GetBacktrackCount()
        {
            return GetLogCount(SolveHistory, LogType.Rollback);
        }

        private void ShuffleRandomArrays()
        {
            RandomBoardArray.Shuffle(Random);
            RandomPossibilityArray.Shuffle(Random);
        }

        private void ClearPuzzle()
        {
            // Clear any existing puzzle
            {
                for (var i = 0; i < FieldSize; i++)
                {
                    Puzzle[i] = 0;
                }
            }
            Reset();
        }

        private bool GeneratePuzzle()
        {
            return GeneratePuzzleSymmetry(Symmetry.None);
        }

        private bool GeneratePuzzleSymmetry(Symmetry Symmetry)
        {
            if (Symmetry == Symmetry.Random)
            {
                Symmetry = GetRandomSymmetry();
            }

            var RecHistory = RecordHistory;
            var lHistory   = LogHistory;

            RecordHistory = false;
            LogHistory    = false;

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
                    var Positionsym1 = -1;
                    var Positionsym2 = -1;
                    var Positionsym3 = -1;

                    switch (Symmetry)
                    {
                        case Symmetry.Rotate90:
                            Positionsym2 = RowColumnToCell(SectionSize - 1 - CellToColumn(Position), CellToRow(Position));
                            Positionsym3 = RowColumnToCell(CellToColumn(Position), SectionSize - 1 - CellToRow(Position));
                        case Symmetry.Rotate180:
                            Positionsym1 = RowColumnToCell(SectionSize - 1 - CellToRow(Position), SectionSize - 1 - CellToColumn(Position));
                            break;
                        case Symmetry.Mirror:
                            Positionsym1 = RowColumnToCell(CellToRow(Position), SectionSize - 1 - CellToColumn(Position));
                            break;
                        case Symmetry.Flip:
                            Positionsym1 = RowColumnToCell(SectionSize - 1 - CellToRow(Position), CellToColumn(Position));
                            break;
                        case Symmetry.Random:
                            break;
                        case Symmetry.None:
                            break;
                    }

                    var savedValue = Puzzle[Position];
                    Puzzle[Position] = 0;

                    var savedSym1 = 0;
                    if (Positionsym1 >= 0)
                    {
                        savedSym1            = Puzzle[Positionsym1];
                        Puzzle[Positionsym1] = 0;
                    }

                    var savedSym2 = 0;
                    if (Positionsym2 >= 0)
                    {
                        savedSym2            = Puzzle[Positionsym2];
                        Puzzle[Positionsym2] = 0;
                    }

                    var savedSym3 = 0;
                    if (Positionsym3 >= 0)
                    {
                        savedSym3            = Puzzle[Positionsym3];
                        Puzzle[Positionsym3] = 0;
                    }

                    Reset();

                    if (CountSolutions(2, true) > 1)
                    {
                        Puzzle[Position] = savedValue;
                        if (Positionsym1 >= 0 && savedSym1 != 0)
                        {
                            Puzzle[Positionsym1] = savedSym1;
                        }
                        if (Positionsym2 >= 0 && savedSym2 != 0)
                        {
                            Puzzle[Positionsym2] = savedSym2;
                        }
                        if (Positionsym3 >= 0 && savedSym3 != 0)
                        {
                            Puzzle[Positionsym3] = savedSym3;
                        }
                    }
                }
            }

            Reset();

            RecordHistory = RecHistory;
            LogHistory    = lHistory;

            return true;
        }

        private void RollbackNonGuesses()
        {
            // Guesses are odd Rounds
            // Non-guesses are even Rounds
            {
                for (var i = 2; i <= lastSolveRound; i += 2)
                {
                    RollbackRound(i);
                }
            }
        }

        private void AddHistoryItem(LogItem Log)
        {
            if (LogHistory)
            {
                cout << endl;
            }
            if (RecordHistory)
            {
                SolveHistory->push_back(Log);
                SolveInstructions->push_back(Log);
            }
            else
            {
                delete Log;
            }
        }

        private bool Solve()
        {
            Reset();
            ShuffleRandomArrays();
            return Solve(2);
        }

        private bool Solve(int Round)
        {
            lastSolveRound = Round;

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

            var nextGuessRound = Round + 1;
            var nextRound      = Round + 2;
            for (var guessNumber = 0; Guess(nextGuessRound, guessNumber); guessNumber++)
            {
                if (IsImpossible() || !Solve(nextRound))
                {
                    RollbackRound(nextRound);
                    RollbackRound(nextGuessRound);
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        private bool HasNoSolution()
        {
            return CountSolutionsLimited() == 0;
        }

        private bool HasUniqueSolution()
        {
            return CountSolutionsLimited() == 1;
        }

        private bool HasMultipleSolutions()
        {
            return CountSolutionsLimited() > 1;
        }

        private int CountSolutions()
        {
            return CountSolutions(false);
        }

        private int CountSolutionsLimited()
        {
            return CountSolutions(true);
        }

        private int CountSolutions(bool LimitToTwo)
        {
            var RecHistory = RecordHistory;
            RecordHistory = false;

            var lHistory = LogHistory;
            LogHistory = false;

            Reset();
            var solutionCount = CountSolutions(2, LimitToTwo);

            RecordHistory = RecHistory;
            LogHistory    = lHistory;

            return solutionCount;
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

            var solutions = 0;
            var nextRound = Round + 1;
            for (var guessNumber = 0; Guess(nextRound, guessNumber); guessNumber++)
            {
                solutions += CountSolutions(nextRound, LimitToTwo);
                if (LimitToTwo && solutions >= 2)
                {
                    RollbackRound(Round);
                    return solutions;
                }
            }
            RollbackRound(Round);
            return solutions;
        }

        private void RollbackRound(int Round)
        {
            if (LogHistory || RecordHistory)
            {
                AddHistoryItem(new LogItem(Round, LogType.Rollback));
            }
            {
                for (var i = 0; i < FieldSize; i++)
                {
                    if (SolutionRound[i] == Round)
                    {
                        SolutionRound[i] = 0;
                        Solution[i]      = 0;
                    }
                }
            }
            {
                for (var i = 0; i < PossibilitySize; i++)
                {
                    if (Possibilities[i] == Round)
                    {
                        Possibilities[i] = 0;
                    }
                }
            }

            while (SolveInstructions.Count > 0 && SolveInstructions->back()->GetRound() == Round)
            {
                SolveInstructions->pop_back();
            }
        }

        private bool IsSolved()
        {
            {
                for (var i = 0; i < FieldSize; i++)
                {
                    if (Solution[i] == 0)
                    {
                        return false;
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
                        var valPos = GetPossibilityIndex(ValueIndex, Position);
                        if (Possibilities[valPos] == 0)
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

        private int findPositionWithFewestPossibilities()
        {
            var minPossibilities = 10;
            var bestPosition     = 0;
            {
                for (var i = 0; i < FieldSize; i++)
                {
                    var Position = RandomBoardArray[i];
                    if (Solution[Position] == 0)
                    {
                        var Count = 0;
                        for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                        {
                            var valPos = GetPossibilityIndex(ValueIndex, Position);
                            if (Possibilities[valPos] == 0)
                            {
                                Count++;
                            }
                        }
                        if (Count < minPossibilities)
                        {
                            minPossibilities = Count;
                            bestPosition     = Position;
                        }
                    }
                }
            }
            return bestPosition;
        }

        private bool Guess(int Round, int GuessNumber)
        {
            var localGuessCount = 0;
            var Position        = findPositionWithFewestPossibilities();
            {
                for (var i = 0; i < SectionSize; i++)
                {
                    var ValueIndex = RandomPossibilityArray[i];
                    var valPos   = GetPossibilityIndex(ValueIndex, Position);
                    if (Possibilities[valPos] == 0)
                    {
                        if (localGuessCount == GuessNumber)
                        {
                            var Value = ValueIndex + 1;
                            if (LogHistory || RecordHistory)
                            {
                                AddHistoryItem(new LogItem(Round, LogType.Guess, Value, Position));
                            }
                            Mark(Position, Round, Value);
                            return true;
                        }
                        localGuessCount++;
                    }
                }
            }
            return false;
        }

        private bool SingleSolveMove(int Round)
        {
            if (onlyPossibilityForCell(Round))
            {
                return true;
            }
            if (onlyValueInSection(Round))
            {
                return true;
            }
            if (onlyValueInRow(Round))
            {
                return true;
            }
            if (onlyValueInColumn(Round))
            {
                return true;
            }
            if (handleNakedPairs(Round))
            {
                return true;
            }
            if (PointingRowReduction(Round))
            {
                return true;
            }
            if (PointingColumnReduction(Round))
            {
                return true;
            }
            if (RowBoxReduction(Round))
            {
                return true;
            }
            if (ColumnBoxReduction(Round))
            {
                return true;
            }
            if (hiddenPairInRow(Round))
            {
                return true;
            }
            if (hiddenPairInColumn(Round))
            {
                return true;
            }
            if (hiddenPairInSection(Round))
            {
                return true;
            }
            return false;
        }

        private bool ColumnBoxReduction(int Round)
        {
            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                for (var col = 0; col < SectionSize; col++)
                {
                    var colStart = ColumnToFirstCell(col);
                    var inOneBox = true;
                    var colBox   = -1;
                    {
                        for (var i = 0; i < GridSize; i++)
                        {
                            for (var j = 0; j < GridSize; j++)
                            {
                                var Row      = i * GridSize + j;
                                var Position = RowColumnToCell(Row, col);
                                var valPos   = GetPossibilityIndex(ValueIndex, Position);
                                if (Possibilities[valPos] == 0)
                                {
                                    if (colBox == -1 || colBox == i)
                                    {
                                        colBox = i;
                                    }
                                    else
                                    {
                                        inOneBox = false;
                                    }
                                }
                            }
                        }
                    }
                    if (inOneBox && colBox != -1)
                    {
                        var doneSomething = false;
                        var Row           = GridSize * colBox;
                        var secStart      = CellToSectionStartCell(RowColumnToCell(Row, col));
                        var secStartRow   = CellToRow(secStart);
                        var secStartCol   = CellToColumn(secStart);
                        {
                            for (var i = 0; i < GridSize; i++)
                            {
                                for (var j = 0; j < GridSize; j++)
                                {
                                    var Row2     = secStartRow + i;
                                    var col2     = secStartCol + j;
                                    var Position = RowColumnToCell(Row2, col2);
                                    var valPos   = GetPossibilityIndex(ValueIndex, Position);
                                    if (col != col2 && Possibilities[valPos] == 0)
                                    {
                                        Possibilities[valPos] = Round;
                                        doneSomething         = true;
                                    }
                                }
                            }
                        }
                        if (doneSomething)
                        {
                            if (LogHistory || RecordHistory)
                            {
                                AddHistoryItem(new LogItem(Round, LogType.ColumnBox, ValueIndex + 1, colStart));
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
                    var inOneBox = true;
                    var RowBox   = -1;
                    {
                        for (var i = 0; i < GridSize; i++)
                        {
                            for (var j = 0; j < GridSize; j++)
                            {
                                var Column   = i * GridSize + j;
                                var Position = RowColumnToCell(Row, Column);
                                var valPos   = GetPossibilityIndex(ValueIndex, Position);
                                if (Possibilities[valPos] == 0)
                                {
                                    if (RowBox == -1 || RowBox == i)
                                    {
                                        RowBox = i;
                                    }
                                    else
                                    {
                                        inOneBox = false;
                                    }
                                }
                            }
                        }
                    }
                    if (inOneBox && RowBox != -1)
                    {
                        var doneSomething = false;
                        var Column        = GridSize * RowBox;
                        var secStart      = CellToSectionStartCell(RowColumnToCell(Row, Column));
                        var secStartRow   = CellToRow(secStart);
                        var secStartCol   = CellToColumn(secStart);
                        {
                            for (var i = 0; i < GridSize; i++)
                            {
                                for (var j = 0; j < GridSize; j++)
                                {
                                    var Row2     = secStartRow + i;
                                    var col2     = secStartCol + j;
                                    var Position = RowColumnToCell(Row2, col2);
                                    var valPos   = GetPossibilityIndex(ValueIndex, Position);
                                    if (Row != Row2 && Possibilities[valPos] == 0)
                                    {
                                        Possibilities[valPos] = Round;
                                        doneSomething         = true;
                                    }
                                }
                            }
                        }
                        if (doneSomething)
                        {
                            if (LogHistory || RecordHistory)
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

        /// <summary>
        /// </summary>
        /// <param name="Round"></param>
        /// <returns></returns>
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
                            if (LogHistory || RecordHistory)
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
                            if (LogHistory || RecordHistory)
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

        private int CountPossibilities(int Position)
        {
            var Count = 0;
            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                var valPos = GetPossibilityIndex(ValueIndex, Position);
                if (Possibilities[valPos] == 0)
                {
                    Count++;
                }
            }
            return Count;
        }

        private bool ArePossibilitiesSame(int Position1, int Position2)
        {
            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                var valPos1 = GetPossibilityIndex(ValueIndex, Position1);
                var valPos2 = GetPossibilityIndex(ValueIndex, Position2);
                if ((Possibilities[valPos1] == 0 || Possibilities[valPos2] == 0) && (Possibilities[valPos1] != 0 || Possibilities[valPos2] != 0))
                {
                    return false;
                }
            }
            return true;
        }

        private bool removePossibilitiesInOneFromTwo(int Position1, int Position2, int Round)
        {
            var doneSomething = false;
            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                var valPos1 = GetPossibilityIndex(ValueIndex, Position1);
                var valPos2 = GetPossibilityIndex(ValueIndex, Position2);
                if (Possibilities[valPos1] == 0 && Possibilities[valPos2] == 0)
                {
                    Possibilities[valPos2] = Round;
                    doneSomething          = true;
                }
            }
            return doneSomething;
        }

        private bool hiddenPairInColumn(int Round)
        {
            for (var Column = 0; Column < SectionSize; Column++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var r1       = -1;
                    var r2       = -1;
                    var valCount = 0;
                    for (var Row = 0; Row < SectionSize; Row++)
                    {
                        var Position = RowColumnToCell(Row, Column);
                        var valPos   = GetPossibilityIndex(ValueIndex, Position);
                        if (Possibilities[valPos] == 0)
                        {
                            if (r1 == -1 || r1 == Row)
                            {
                                r1 = Row;
                            }
                            else if (r2 == -1 || r2 == Row)
                            {
                                r2 = Row;
                            }
                            valCount++;
                        }
                    }
                    if (valCount == 2)
                    {
                        for (var ValueIndex2 = ValueIndex + 1; ValueIndex2 < SectionSize; ValueIndex2++)
                        {
                            var r3        = -1;
                            var r4        = -1;
                            var valCount2 = 0;
                            for (var Row = 0; Row < SectionSize; Row++)
                            {
                                var Position = RowColumnToCell(Row, Column);
                                var valPos   = GetPossibilityIndex(ValueIndex2, Position);
                                if (Possibilities[valPos] == 0)
                                {
                                    if (r3 == -1 || r3 == Row)
                                    {
                                        r3 = Row;
                                    }
                                    else if (r4 == -1 || r4 == Row)
                                    {
                                        r4 = Row;
                                    }
                                    valCount2++;
                                }
                            }
                            if (valCount2 == 2 && r1 == r3 && r2 == r4)
                            {
                                var doneSomething = false;
                                for (var ValueIndex3 = 0; ValueIndex3 < SectionSize; ValueIndex3++)
                                {
                                    if (ValueIndex3 != ValueIndex && ValueIndex3 != ValueIndex2)
                                    {
                                        var Position1 = RowColumnToCell(r1, Column);
                                        var Position2 = RowColumnToCell(r2, Column);
                                        var valPos1   = GetPossibilityIndex(ValueIndex3, Position1);
                                        var valPos2   = GetPossibilityIndex(ValueIndex3, Position2);
                                        if (Possibilities[valPos1] == 0)
                                        {
                                            Possibilities[valPos1] = Round;
                                            doneSomething          = true;
                                        }
                                        if (Possibilities[valPos2] == 0)
                                        {
                                            Possibilities[valPos2] = Round;
                                            doneSomething          = true;
                                        }
                                    }
                                }
                                if (doneSomething)
                                {
                                    if (LogHistory || RecordHistory)
                                    {
                                        AddHistoryItem(new LogItem(Round, LogType.HiddenPairColumn, ValueIndex + 1, RowColumnToCell(r1, Column)));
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

        private bool hiddenPairInSection(int Round)
        {
            for (var Section = 0; Section < SectionSize; Section++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var si1      = -1;
                    var si2      = -1;
                    var valCount = 0;
                    for (var secInd = 0; secInd < SectionSize; secInd++)
                    {
                        var Position = SectionToCell(Section, secInd);
                        var valPos   = GetPossibilityIndex(ValueIndex, Position);
                        if (Possibilities[valPos] == 0)
                        {
                            if (si1 == -1 || si1 == secInd)
                            {
                                si1 = secInd;
                            }
                            else if (si2 == -1 || si2 == secInd)
                            {
                                si2 = secInd;
                            }
                            valCount++;
                        }
                    }
                    if (valCount == 2)
                    {
                        for (var ValueIndex2 = ValueIndex + 1; ValueIndex2 < SectionSize; ValueIndex2++)
                        {
                            var si3       = -1;
                            var si4       = -1;
                            var valCount2 = 0;
                            for (var secInd = 0; secInd < SectionSize; secInd++)
                            {
                                var Position = SectionToCell(Section, secInd);
                                var valPos   = GetPossibilityIndex(ValueIndex2, Position);
                                if (Possibilities[valPos] == 0)
                                {
                                    if (si3 == -1 || si3 == secInd)
                                    {
                                        si3 = secInd;
                                    }
                                    else if (si4 == -1 || si4 == secInd)
                                    {
                                        si4 = secInd;
                                    }
                                    valCount2++;
                                }
                            }
                            if (valCount2 == 2 && si1 == si3 && si2 == si4)
                            {
                                var doneSomething = false;
                                for (var ValueIndex3 = 0; ValueIndex3 < SectionSize; ValueIndex3++)
                                {
                                    if (ValueIndex3 != ValueIndex && ValueIndex3 != ValueIndex2)
                                    {
                                        var Position1 = SectionToCell(Section, si1);
                                        var Position2 = SectionToCell(Section, si2);
                                        var valPos1   = GetPossibilityIndex(ValueIndex3, Position1);
                                        var valPos2   = GetPossibilityIndex(ValueIndex3, Position2);
                                        if (Possibilities[valPos1] == 0)
                                        {
                                            Possibilities[valPos1] = Round;
                                            doneSomething          = true;
                                        }
                                        if (Possibilities[valPos2] == 0)
                                        {
                                            Possibilities[valPos2] = Round;
                                            doneSomething          = true;
                                        }
                                    }
                                }
                                if (doneSomething)
                                {
                                    if (LogHistory || RecordHistory)
                                    {
                                        AddHistoryItem(new LogItem(Round, LogType.HiddenPairSection, ValueIndex + 1, SectionToCell(Section, si1)));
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

        private bool hiddenPairInRow(int Round)
        {
            for (var Row = 0; Row < SectionSize; Row++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var c1       = -1;
                    var c2       = -1;
                    var valCount = 0;
                    for (var Column = 0; Column < SectionSize; Column++)
                    {
                        var Position = RowColumnToCell(Row, Column);
                        var valPos   = GetPossibilityIndex(ValueIndex, Position);
                        if (Possibilities[valPos] == 0)
                        {
                            if (c1 == -1 || c1 == Column)
                            {
                                c1 = Column;
                            }
                            else if (c2 == -1 || c2 == Column)
                            {
                                c2 = Column;
                            }
                            valCount++;
                        }
                    }
                    if (valCount == 2)
                    {
                        for (var ValueIndex2 = ValueIndex + 1; ValueIndex2 < SectionSize; ValueIndex2++)
                        {
                            var c3        = -1;
                            var c4        = -1;
                            var valCount2 = 0;
                            for (var Column = 0; Column < SectionSize; Column++)
                            {
                                var Position = RowColumnToCell(Row, Column);
                                var valPos   = GetPossibilityIndex(ValueIndex2, Position);
                                if (Possibilities[valPos] == 0)
                                {
                                    if (c3 == -1 || c3 == Column)
                                    {
                                        c3 = Column;
                                    }
                                    else if (c4 == -1 || c4 == Column)
                                    {
                                        c4 = Column;
                                    }
                                    valCount2++;
                                }
                            }
                            if (valCount2 == 2 && c1 == c3 && c2 == c4)
                            {
                                var doneSomething = false;
                                for (var ValueIndex3 = 0; ValueIndex3 < SectionSize; ValueIndex3++)
                                {
                                    if (ValueIndex3 != ValueIndex && ValueIndex3 != ValueIndex2)
                                    {
                                        var Position1 = RowColumnToCell(Row, c1);
                                        var Position2 = RowColumnToCell(Row, c2);
                                        var valPos1   = GetPossibilityIndex(ValueIndex3, Position1);
                                        var valPos2   = GetPossibilityIndex(ValueIndex3, Position2);
                                        if (Possibilities[valPos1] == 0)
                                        {
                                            Possibilities[valPos1] = Round;
                                            doneSomething          = true;
                                        }
                                        if (Possibilities[valPos2] == 0)
                                        {
                                            Possibilities[valPos2] = Round;
                                            doneSomething          = true;
                                        }
                                    }
                                }
                                if (doneSomething)
                                {
                                    if (LogHistory || RecordHistory)
                                    {
                                        AddHistoryItem(new LogItem(Round, LogType.HiddenPairRow, ValueIndex + 1, RowColumnToCell(Row, c1)));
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

        private bool handleNakedPairs(int Round)
        {
            for (var Position = 0; Position < FieldSize; Position++)
            {
                var possibilities = CountPossibilities(Position);
                if (possibilities == 2)
                {
                    var Row     = CellToRow(Position);
                    var Column  = CellToColumn(Position);
                    var Section = CellToSectionStartCell(Position);
                    for (var Position2 = Position; Position2 < FieldSize; Position2++)
                    {
                        if (Position != Position2)
                        {
                            var possibilities2 = CountPossibilities(Position2);
                            if (possibilities2 == 2 && ArePossibilitiesSame(Position, Position2))
                            {
                                if (Row == CellToRow(Position2))
                                {
                                    var doneSomething = false;
                                    for (var Column2 = 0; Column2 < SectionSize; Column2++)
                                    {
                                        var Position3 = RowColumnToCell(Row, Column2);
                                        if (Position3 != Position && Position3 != Position2 && removePossibilitiesInOneFromTwo(Position, Position3, Round))
                                        {
                                            doneSomething = true;
                                        }
                                    }
                                    if (doneSomething)
                                    {
                                        if (LogHistory || RecordHistory)
                                        {
                                            AddHistoryItem(new LogItem(Round, LogType.NakedPairRow, 0, Position));
                                        }
                                        return true;
                                    }
                                }
                                if (Column == CellToColumn(Position2))
                                {
                                    var doneSomething = false;
                                    for (var Row2 = 0; Row2 < SectionSize; Row2++)
                                    {
                                        var Position3 = RowColumnToCell(Row2, Column);
                                        if (Position3 != Position && Position3 != Position2 && removePossibilitiesInOneFromTwo(Position, Position3, Round))
                                        {
                                            doneSomething = true;
                                        }
                                    }
                                    if (doneSomething)
                                    {
                                        if (LogHistory || RecordHistory)
                                        {
                                            AddHistoryItem(new LogItem(Round, LogType.NakedPairColumn, 0, Position));
                                        }
                                        return true;
                                    }
                                }
                                if (Section == CellToSectionStartCell(Position2))
                                {
                                    var doneSomething = false;
                                    var secStart      = CellToSectionStartCell(Position);
                                    {
                                        for (var i = 0; i < GridSize; i++)
                                        {
                                            for (var j = 0; j < GridSize; j++)
                                            {
                                                var Position3 = secStart + i + SectionSize * j;
                                                if (Position3 != Position && Position3 != Position2 && removePossibilitiesInOneFromTwo(Position, Position3, Round))
                                                {
                                                    doneSomething = true;
                                                }
                                            }
                                        }
                                    }
                                    if (doneSomething)
                                    {
                                        if (LogHistory || RecordHistory)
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

        private bool onlyValueInRow(int Round)
        {
            for (var Row = 0; Row < SectionSize; Row++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var Count        = 0;
                    var lastPosition = 0;
                    for (var col = 0; col < SectionSize; col++)
                    {
                        var Position = Row * SectionSize + col;
                        var valPos   = GetPossibilityIndex(ValueIndex, Position);
                        if (Possibilities[valPos] == 0)
                        {
                            Count++;
                            lastPosition = Position;
                        }
                    }
                    if (Count == 1)
                    {
                        var Value = ValueIndex + 1;
                        if (LogHistory || RecordHistory)
                        {
                            AddHistoryItem(new LogItem(Round, LogType.HiddenSingleRow, Value, lastPosition));
                        }
                        Mark(lastPosition, Round, Value);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool onlyValueInColumn(int Round)
        {
            for (var col = 0; col < SectionSize; col++)
            {
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var Count        = 0;
                    var lastPosition = 0;
                    for (var Row = 0; Row < SectionSize; Row++)
                    {
                        var Position = RowColumnToCell(Row, col);
                        var valPos   = GetPossibilityIndex(ValueIndex, Position);
                        if (Possibilities[valPos] == 0)
                        {
                            Count++;
                            lastPosition = Position;
                        }
                    }
                    if (Count == 1)
                    {
                        var Value = ValueIndex + 1;
                        if (LogHistory || RecordHistory)
                        {
                            AddHistoryItem(new LogItem(Round, LogType.HiddenSingleColumn, Value, lastPosition));
                        }
                        Mark(lastPosition, Round, Value);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool onlyValueInSection(int Round)
        {
            for (var sec = 0; sec < SectionSize; sec++)
            {
                var secPos = SectionToFirstCell(sec);
                for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                {
                    var Count        = 0;
                    var lastPosition = 0;
                    {
                        for (var i = 0; i < GridSize; i++)
                        {
                            for (var j = 0; j < GridSize; j++)
                            {
                                var Position = secPos + i + SectionSize * j;
                                var valPos   = GetPossibilityIndex(ValueIndex, Position);
                                if (Possibilities[valPos] == 0)
                                {
                                    Count++;
                                    lastPosition = Position;
                                }
                            }
                        }
                    }
                    if (Count == 1)
                    {
                        var Value = ValueIndex + 1;
                        if (LogHistory || RecordHistory)
                        {
                            AddHistoryItem(new LogItem(Round, LogType.HiddenSingleSection, Value, lastPosition));
                        }
                        Mark(lastPosition, Round, Value);
                        return true;
                    }
                }
            }
            return false;
        }

        private bool onlyPossibilityForCell(int Round)
        {
            for (var Position = 0; Position < FieldSize; Position++)
            {
                if (Solution[Position] == 0)
                {
                    var Count     = 0;
                    var lastValue = 0;
                    for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
                    {
                        var valPos = GetPossibilityIndex(ValueIndex, Position);
                        if (Possibilities[valPos] == 0)
                        {
                            Count++;
                            lastValue = ValueIndex + 1;
                        }
                    }
                    if (Count == 1)
                    {
                        Mark(Position, Round, lastValue);
                        if (LogHistory || RecordHistory)
                        {
                            AddHistoryItem(new LogItem(Round, LogType.Single, lastValue, Position));
                        }
                        return true;
                    }
                }
            }
            return false;
        }

        private void Mark(int Position, int Round, int Value)
        {
            if (Solution[Position] != 0)
            {
                throw new Exception("Marking Position that already Has been marked.");
            }
            if (SolutionRound[Position] != 0)
            {
                throw new Exception("Marking Position that was marked another Round.");
            }
            var ValueIndex = Value - 1;
            Solution[Position] = Value;

            var possInd = GetPossibilityIndex(ValueIndex, Position);
            if (Possibilities[possInd] != 0)
            {
                throw new Exception("Marking impossible Position.");
            }

            SolutionRound[Position] = Round;
            var RowStart = CellToRow(Position) * SectionSize;

            for (var col = 0; col < SectionSize; col++)
            {
                var RowVal = RowStart + col;
                var valPos = GetPossibilityIndex(ValueIndex, RowVal);

                if (Possibilities[valPos] == 0)
                {
                    Possibilities[valPos] = Round;
                }
            }

            var colStart = CellToColumn(Position);
            for (var i = 0; i < SectionSize; i++)
            {
                var colVal = colStart + SectionSize * i;
                var valPos = GetPossibilityIndex(ValueIndex, colVal);
                if (Possibilities[valPos] == 0)
                {
                    Possibilities[valPos] = Round;
                }
            }

            var secStart = CellToSectionStartCell(Position);

            for (var i = 0; i < GridSize; i++)
            {
                for (var j = 0; j < GridSize; j++)
                {
                    var secVal = secStart + i + SectionSize * j;
                    var valPos = GetPossibilityIndex(ValueIndex, secVal);

                    if (Possibilities[valPos] == 0)
                    {
                        Possibilities[valPos] = Round;
                    }
                }
            }

            for (var ValueIndex = 0; ValueIndex < SectionSize; ValueIndex++)
            {
                var valPos = GetPossibilityIndex(ValueIndex, Position);
                if (Possibilities[valPos] == 0)
                {
                    Possibilities[valPos] = Round;
                }
            }
        }

        private int GetLogCount(List<LogItem> v, LogType type)
        {
            return v.Count(Log => Log.Type == type);
        }

        private Symmetry GetRandomSymmetry()
        {
            return (Symmetry)Random.Next(1, 5);
        }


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

        private static int SectionToCell(int Section, int offset)
        {
            return SectionToFirstCell(Section)
                + offset / GridSize * SectionSize
                + offset % GridSize;
        }
        #endregion
    }
}