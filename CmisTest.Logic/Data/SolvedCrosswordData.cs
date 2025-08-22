using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CmisTest.Logic.Data;

public class SolvedCrosswordData
{
    public required List<SolvedWordData> SolvedWords { get; set; }
    public required List<SolvedCharacterData> SolvedCharacters { get; set; }

}
