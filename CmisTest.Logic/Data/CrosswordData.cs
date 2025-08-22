namespace CmisTest.Logic.Data;

public class CrosswordData
{
    public required int Columns { get; set; }
    public required int Rows { get; set; }
    public required string[][] CrosswordMatrix { get; set; }
    public required List<string> Words { get; set; }
}
