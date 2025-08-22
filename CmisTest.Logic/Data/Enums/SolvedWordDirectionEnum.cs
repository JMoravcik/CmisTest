using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CmisTest.Logic.Data.Enums;

public enum SolvedWordDirectionEnum
{
    /// <summary>
    /// Solved word starts from left horizontal and continue to right horizontal
    /// </summary>
    LeftHorizontal,

    /// <summary>
    /// Solved word starts from right horizontal and continue to left horizontal
    /// </summary>
    RightHorizontal,

    /// <summary>
    /// Solved word starts from top vertical and continue to bottom vertical
    /// </summary>
    TopVertical,

    /// <summary>
    /// Solved word starts from bottom vertical and continue to top vertical
    /// </summary>
    BottomVertical,

    /// <summary>
    /// Solved word starts from left top diagonal and continue to right bottom diagonal
    /// </summary>
    LeftTopDiagonal,

    /// <summary>
    /// Solved word starts from right bottom diagonal and continue to top left diagonal
    /// </summary>
    RightBottomDiagonal,

    /// <summary>
    /// Solved word starts from right top diagonal and continue to left bottom diagonal
    /// </summary>
    RightTopDiagonal,

    /// <summary>
    /// Solved word starts from left bottom diagonal and continue to right top diagonal
    /// </summary>
    LeftBottomDiagonal,
}
