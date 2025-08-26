using CmisTest.Logic.Data;
using CmisTest.Logic.Data.Enums;
using CmisTest.Logic.Extensions;

namespace CmisTest.Logic.Tools.Implementations;

public class CrosswordSolver : ICrosswordSolver
{
    const string SolvedCharacter = "*";

    ParallelOptions _options = new() { MaxDegreeOfParallelism = 500 };
    bool _runSolverInParallel = true;
    
    public SolvedCrosswordData SolveCrossword(CrosswordData crosswordData)
    {
        crosswordData.Words.Sort();
        var result = new SolvedCrosswordData()
        {
            SolvedCharacters = new(),
            SolvedWords = crosswordData.Words.Select(word => new SolvedWordData()
            {
                Word = word,
                StartColumn = -1,
                StartRow = -1,
                MatrixLength = 0,
            }).ToList()
        };

        int lastColumn = crosswordData.Columns - 1;
        int lastRow = crosswordData.Rows - 1;
        var context = new SolveCrosswordContext()
        {
            CrosswordData = crosswordData,
            SolvedCrosswordData = result,
            SolvedCharacterMatrix = crosswordData.CrosswordMatrix
                .Select(charArray => (charArray.Clone() as string[]) ?? throw new Exception("Couldn't clone character matrix!"))
                .ToArray()
        };

        For(_runSolverInParallel, 0, crosswordData.Rows,
            (row) => SolveDirection(context, row, 0, 0, 1, SolvedWordDirectionEnum.LeftHorizontal));

        For(_runSolverInParallel, 0, crosswordData.Rows,
            (row) => SolveDirection(context, row, lastColumn, 0, -1, SolvedWordDirectionEnum.RightHorizontal));

        For(_runSolverInParallel, 0, crosswordData.Columns,
            (column) => SolveDirection(context, 0, column, 1, 0, SolvedWordDirectionEnum.TopVertical));

        For(_runSolverInParallel, 0, crosswordData.Columns,
            (column) => SolveDirection(context, lastRow, column, -1, 0, SolvedWordDirectionEnum.BottomVertical));

        For(_runSolverInParallel, 0, crosswordData.Rows,
            (row) => SolveDirection(context, row, 0, 1, 1, SolvedWordDirectionEnum.LeftTopDiagonal));
        For(_runSolverInParallel, 1, crosswordData.Columns,
            (column) => SolveDirection(context, 0, column, 1, 1, SolvedWordDirectionEnum.LeftTopDiagonal));

        For(_runSolverInParallel, 0, crosswordData.Rows,
            (row) => SolveDirection(context, row, lastColumn, -1, -1, SolvedWordDirectionEnum.RightBottomDiagonal));
        For(_runSolverInParallel, 1, crosswordData.Columns,
            (column) => SolveDirection(context, lastRow, lastColumn - column, -1, -1, SolvedWordDirectionEnum.RightBottomDiagonal));


        For(_runSolverInParallel, 0, crosswordData.Rows,
            (row) => SolveDirection(context, row, lastColumn, 1, -1, SolvedWordDirectionEnum.RightTopDiagonal));
        For(_runSolverInParallel, 1, crosswordData.Columns,
            (column) => SolveDirection(context, 0, lastColumn - column, 1, -1, SolvedWordDirectionEnum.RightTopDiagonal));

        For(_runSolverInParallel, 0, crosswordData.Rows,
            (row) => SolveDirection(context, row, 0, -1, 1, SolvedWordDirectionEnum.LeftBottomDiagonal));
        For(_runSolverInParallel, 1, crosswordData.Columns,
            (column) => SolveDirection(context, lastRow, column, -1, 1, SolvedWordDirectionEnum.LeftBottomDiagonal));

        if (result.SolvedWords.FirstOrDefault(word => word.DirectionEnum == null) is SolvedWordData wordData)
            throw new Exception($"Word '{wordData.Word}' was not found!");

        FindSolvedCharacters(context);

        return result;
    }

    private void For(bool parallel, int fromInclusive, int toExclusive, Action<int> action)
    {
        if (parallel)
        {
            Parallel.For(fromInclusive, toExclusive, _options,
                (index, _) => action(index));
        }
        else
        {
            for (int i = fromInclusive; i < toExclusive; i++)
                action(i);
        }
    }

    private static void FindSolvedCharacters(SolveCrosswordContext context)
    {
        for (int row = 0; row < context.CrosswordData.Rows; row++)
        {
            for (int column = 0; column < context.CrosswordData.Columns; column++)
            {
                if (context.SolvedCharacterMatrix[row][column] != SolvedCharacter)
                {
                    context.SolvedCrosswordData.SolvedCharacters.Add(new()
                    {
                        Character = context.SolvedCharacterMatrix[row][column],
                        Column = column,
                        Row = row
                    });
                }
            }
        }
    }

    class SolveCrosswordContext
    {
        public required CrosswordData CrosswordData { get; set; }
        public required SolvedCrosswordData SolvedCrosswordData { get; set; }
        public required string[][] SolvedCharacterMatrix { get; set; }
    }

    private void SolveDirection(SolveCrosswordContext context, int startRow, int startColumn, int rowMovement, int columnMovement, SolvedWordDirectionEnum direction)
    {
        var crosswordData = context.CrosswordData;
        var result = context.SolvedCrosswordData;

        int row = startRow;
        int column = startColumn;

        while (row.IsInRange(0, crosswordData.Rows) && column.IsInRange(0, crosswordData.Columns))
        {
            if (startRow == 6 && direction == SolvedWordDirectionEnum.LeftTopDiagonal)
            {

            }
            CheckForWords(context, row, column, rowMovement, columnMovement, direction);
            row += rowMovement;
            column += columnMovement;
        }
    }

    private SolvedWordData? CheckForWords(SolveCrosswordContext context, int row, int column, int rowMovement, int columnMovement, SolvedWordDirectionEnum direction)
    {
        int wordMatrixLength = 0;
        SolvedWordData? wordData = null;
        foreach (var word in context.SolvedCrosswordData.SolvedWords)
        {
            if (word.DirectionEnum != null)
                continue;

            if (IsWordsPosition(context, word.Word, row, column, rowMovement, columnMovement, out var matrixLength))
            {
                wordMatrixLength = matrixLength;
                wordData = word;
            }
        }

        if (wordData != null)
        {
            wordData.DirectionEnum = direction;
            wordData.StartColumn = column;
            wordData.StartRow = row;
            wordData.MatrixLength = wordMatrixLength;
        }
        return wordData;
    }

    private bool IsWordsPosition(SolveCrosswordContext context, string word, int row, int column, int rowMovement, int columnMovement, out int matrixLength)
    {
        matrixLength = 0; // movement in matrix and word have to be different cause if some character is folded by two characters, it will mess computation otherwise.
        for (int i = 0; i < word.Length;)
        {
            int currentRow = row + matrixLength * rowMovement;
            int currentColumn = column + matrixLength * columnMovement;
            if (!currentRow.IsInRange(0, context.CrosswordData.Rows) || !currentColumn.IsInRange(0, context.CrosswordData.Columns))
                return false;

            //This part is comparing size of chars because in czech alphabet is character 'ch' created from two symbols
            var currentChar = context.CrosswordData.CrosswordMatrix[currentRow][currentColumn];
            int endOfChar = i + currentChar.Length;

            if (endOfChar > word.Length || word[i..endOfChar] != currentChar)
                return false;


            i += currentChar.Length;
            matrixLength++;
        }

        matrixLength = 0;
        for (int i = 0; i < word.Length; )
        {
            int currentRow = row + matrixLength * rowMovement;
            int currentColumn = column + matrixLength * columnMovement;

            var currentCharLength = context.CrosswordData.CrosswordMatrix[currentRow][currentColumn].Length;
            context.SolvedCharacterMatrix[currentRow][currentColumn] = SolvedCharacter;
            i += currentCharLength;
            matrixLength++;
        }

        return true;
    }
}
