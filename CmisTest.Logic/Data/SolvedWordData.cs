using CmisTest.Logic.Data.Enums;

namespace CmisTest.Logic.Data;

public class SolvedWordData
{
    public required string Word { get; set; }

    /// <summary>
    /// Thanks to 'Ch' in czech alphabet, length of word and length of word in matrix can be different
    /// </summary>
    public int MatrixLength { get; set; }
    public int StartColumn { get; set; }
    public int StartRow { get; set; }
    public SolvedWordDirectionEnum? DirectionEnum { get; set; }
}
