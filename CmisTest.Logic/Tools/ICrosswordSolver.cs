using CmisTest.Logic.Data;

namespace CmisTest.Logic.Tools;

public interface ICrosswordSolver
{
    public SolvedCrosswordData SolveCrossword(CrosswordData crosswordData);
}
