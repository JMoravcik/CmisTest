using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CmisTest.Logic.Extensions;

public static class IntExtensions
{
    public static bool IsInRange(this int number, int min, int max)
        => number >= min && number < max;

}
