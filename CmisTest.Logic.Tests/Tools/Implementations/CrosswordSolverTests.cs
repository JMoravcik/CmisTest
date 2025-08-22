using CmisTest.Logic.Data;

namespace CmisTest.Logic.Tools.Implementations.Tests;

[TestClass()]
public partial class CrosswordSolverTests
{

    [TestMethod()]
    public void SolveCrosswordAsyncTest()
    {
        var crosswordSolver = new CrosswordSolver();
        var solvedData = crosswordSolver.SolveCrossword(_data2);
    }
}