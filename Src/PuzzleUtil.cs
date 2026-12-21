using System;
using System.Collections.Generic;
using System.Linq;
using RT.Util.ExtensionMethods;

namespace PuzzleSolvers;

/// <summary>Contains extension methods for code related to PuzzleSolvers.</summary>
public static class PuzzleUtil
{
    /// <summary>
    ///     Converts a convenient coordinate notation into a puzzle-grid index.</summary>
    /// <param name="str">
    ///     A string such as <c>"E2"</c>. The letter is assumed to be a column (starting from A) while the digit is a row
    ///     (starting from 1).</param>
    /// <param name="gridWidth">
    ///     The width of the puzzle grid. For a standard Sudoku, this is 9.</param>
    /// <returns>
    ///     A cell index.</returns>
    public static int TranslateCoordinate(this string str, int gridWidth = 9) => Constraint.TranslateCoordinate(str, gridWidth);

    /// <summary>
    ///     Converts a convenient coordinate notation into puzzle-grid indices.</summary>
    /// <param name="str">
    ///     A string such as <c>"A1-4,B-E1,E2"</c>. The letters are assumed to be columns (starting from A) while the digits
    ///     are rows (starting from 1). Ranges can be combined to create rectangles; thus, <c>A-C1-3</c> generates a 3×3
    ///     square.</param>
    /// <param name="gridWidth">
    ///     The width of the puzzle grid. For a standard Sudoku, this is 9.</param>
    /// <returns>
    ///     An array of cell indices.</returns>
    public static IEnumerable<int> TranslateCoordinates(this string str, int gridWidth = 9) => Constraint.TranslateCoordinates(str, gridWidth);

    /// <summary>
    ///     Expresses the given cell as letter-number coordinates (top-left corner is A1).</summary>
    /// <param name="cell">
    ///     The index of the cell to turn into coordinates.</param>
    /// <param name="gridWidth">
    ///     The width of the puzzle grid.</param>
    public static string AsCoordinate(this int cell, int gridWidth = 9) => $"{(char) ('A' + cell % gridWidth)}{cell / gridWidth + 1}";

    /// <summary>
    ///     Generates all increasing sequences of <paramref name="numDigits"/> digits, each between <paramref
    ///     name="minValue"/> and <paramref name="maxValue"/>.</summary>
    /// <param name="minValue">
    ///     Minimum value to use.</param>
    /// <param name="maxValue">
    ///     Maximum value to use.</param>
    /// <param name="numDigits">
    ///     Number of digits in each combination.</param>
    /// <param name="allowDuplicates">
    ///     If <c>true</c>, duplicated digits are allowed.</param>
    public static IEnumerable<int[]> UnorderedCombinations(int minValue, int maxValue, int numDigits, bool allowDuplicates = false)
    {
        IEnumerable<int[]> recurse(int[] sofar, int ix)
        {
            if (ix == numDigits)
            {
                yield return sofar.ToArray();
                yield break;
            }
            for (var value = ix == 0 ? minValue : allowDuplicates ? sofar[ix - 1] : sofar[ix - 1] + 1; value <= maxValue; value++)
            {
                sofar[ix] = value;
                foreach (var combination in recurse(sofar, ix + 1))
                    yield return combination;
            }
        }
        return recurse(new int[numDigits], 0);
    }

    /// <summary>
    ///     Generates all combinations of <paramref name="numDigits"/> digits, each between <paramref name="minValue"/> and
    ///     <paramref name="maxValue"/>.</summary>
    /// <param name="minValue">
    ///     Minimum value to use.</param>
    /// <param name="maxValue">
    ///     Maximum value to use.</param>
    /// <param name="numDigits">
    ///     Number of digits in each combination.</param>
    /// <param name="allowDuplicates">
    ///     If <c>true</c>, duplicated digits are allowed.</param>
    public static IEnumerable<int[]> Combinations(int minValue, int maxValue, int numDigits, bool allowDuplicates = false)
    {
        IEnumerable<int[]> recurse(int[] sofar, int ix)
        {
            if (ix == numDigits)
            {
                yield return sofar.ToArray();
                yield break;
            }
            for (var value = minValue; value <= maxValue; value++)
                if (allowDuplicates || !sofar.Take(ix).Contains(value))
                {
                    sofar[ix] = value;
                    foreach (var combination in recurse(sofar, ix + 1))
                        yield return combination;
                }
        }
        return recurse(new int[numDigits], 0);
    }

    /// <summary>
    ///     Generates all combinations of <paramref name="numDigits"/> digits, each between <paramref name="minValue"/> and
    ///     <paramref name="maxValue"/>, such that digits at indexes shared by any of the <paramref name="uniquenessRanges"/>
    ///     are different..</summary>
    /// <param name="minValue">
    ///     Minimum value to use.</param>
    /// <param name="maxValue">
    ///     Maximum value to use.</param>
    /// <param name="numDigits">
    ///     Number of digits in each combination.</param>
    /// <param name="uniquenessRanges">
    ///     Sets of indexes into the combinations returned that must have differing values. For example, if only the set [0,
    ///     1] is passed in, the first two digits are different but the rest of the digits can have repeats.</param>
    public static IEnumerable<int[]> Combinations(int minValue, int maxValue, int numDigits, params int[][] uniquenessRanges)
    {
        if (uniquenessRanges == null)
            return Combinations(minValue, maxValue, numDigits, allowDuplicates: true);
        IEnumerable<int[]> recurse(int[] sofar, int ix)
        {
            if (ix == numDigits)
            {
                yield return sofar.ToArray();
                yield break;
            }
            var rejectedValues = new bool[maxValue - minValue + 1];
            var applicableRanges = uniquenessRanges.Where(ur => ur.Contains(ix)).ToArray();
            if (applicableRanges.Length > 0)
                for (var i = 0; i < ix; i++)
                    if (!rejectedValues[sofar[i] - minValue] && applicableRanges.Any(ur => ur.Contains(i)))
                        rejectedValues[sofar[i] - minValue] = true;
            for (var value = minValue; value <= maxValue; value++)
                if (!rejectedValues[value - minValue])
                {
                    sofar[ix] = value;
                    foreach (var combination in recurse(sofar, ix + 1))
                        yield return combination;
                }
        }
        return recurse(new int[numDigits], 0);
    }

    /// <summary>
    ///     Generates all combinations of digits that can be placed in a given set of <paramref name="cells"/>, each between
    ///     <paramref name="minValue"/> and <paramref name="maxValue"/>, such that digits in cells shared by any of the
    ///     <paramref name="uniquenessAreas"/> are different..</summary>
    /// <param name="minValue">
    ///     Minimum value to use.</param>
    /// <param name="maxValue">
    ///     Maximum value to use.</param>
    /// <param name="cells">
    ///     Indexes that idenfity cells in your puzzle that can receive the digits generated.</param>
    /// <param name="uniquenessAreas">
    ///     Sets of cells that must have differing values. For example, if <paramref name="cells"/> is <c>[0, 10, 20, 30, 40,
    ///     50, 60, 70, 80]</c> (representing the main diagonal in a Sudoku grid), you would pass in the sets <c>[0, 10,
    ///     20]</c>, <c>[30, 40, 50]</c> and <c>[60, 70, 80]</c> to represent the cells in each Sudoku 3×3 box. <paramref
    ///     name="uniquenessAreas"/> may have cells in them not mentioned in <paramref name="cells"/>; those will simply be
    ///     ignored.</param>
    public static IEnumerable<int[]> Combinations(int minValue, int maxValue, int[] cells, params int[][] uniquenessAreas) =>
        Combinations(minValue, maxValue, cells.Length, uniquenessRanges: uniquenessAreas
            .Select(area => area.Select(cell => cells.IndexOf(cell)).Where(i => i != -1).ToArray())
            .Where(area => area.Length > 1)
            .ToArray());

    /// <summary>
    ///     Returns the set of cells adjacent to the specified cell (including diagonals).</summary>
    /// <seealso cref="Diagonal(int, int, int)"/>
    /// <seealso cref="Orthogonal(int, int, int)"/>
    /// <seealso cref="IsAdjacent(int, int, int, int)"/>
    public static IEnumerable<int> Adjacent(int cell, int gridWidth = 9, int gridHeight = 9)
    {
        var x = cell % gridWidth;
        var y = cell / gridWidth;
        for (var xx = x - 1; xx <= x + 1; xx++)
            if (xx >= 0 && xx < gridWidth)
                for (var yy = y - 1; yy <= y + 1; yy++)
                    if (yy >= 0 && yy < gridHeight && (xx != x || yy != y))
                        yield return xx + gridWidth * yy;
    }

    /// <summary>
    ///     Determines if <paramref name="cell1"/> and <paramref name="cell2"/> are adjacent (including diagonally).</summary>
    /// <seealso cref="IsDiagonal(int, int, int, int)"/>
    /// <seealso cref="IsOrthogonal(int, int, int, int)"/>
    /// <seealso cref="Adjacent(int, int, int)"/>
    public static bool IsAdjacent(this int cell1, int cell2, int gridWidth = 9, int gridHeight = 9) => Adjacent(cell1, gridWidth, gridHeight).Contains(cell2);

    /// <summary>
    ///     Returns the set of cells orthogonally adjacent to the specified cell (no diagonals).</summary>
    /// <seealso cref="Adjacent(int, int, int)"/>
    /// <seealso cref="Diagonal(int, int, int)"/>
    /// <seealso cref="IsOrthogonal(int, int, int, int)"/>
    public static IEnumerable<int> Orthogonal(int cell, int gridWidth = 9, int gridHeight = 9)
    {
        var x = cell % gridWidth;
        var y = cell / gridWidth;
        for (var xx = x - 1; xx <= x + 1; xx++)
            if (xx >= 0 && xx < gridWidth)
                for (var yy = y - 1; yy <= y + 1; yy++)
                    if (yy >= 0 && yy < gridHeight && (xx == x || yy == y) && (xx != x || yy != y))
                        yield return xx + gridWidth * yy;
    }

    /// <summary>
    ///     Determines if <paramref name="cell1"/> and <paramref name="cell2"/> are orthogonally adjacent (not including
    ///     diagonally).</summary>
    /// <seealso cref="IsAdjacent(int, int, int, int)"/>
    /// <seealso cref="IsDiagonal(int, int, int, int)"/>
    /// <seealso cref="Orthogonal(int, int, int)"/>
    public static bool IsOrthogonal(this int cell1, int cell2, int gridWidth = 9, int gridHeight = 9) => Orthogonal(cell1, gridWidth, gridHeight).Contains(cell2);

    /// <summary>
    ///     Returns the set of cells diagonal from the specified cell.</summary>
    /// <seealso cref="Adjacent(int, int, int)"/>
    /// <seealso cref="Orthogonal(int, int, int)"/>
    /// <seealso cref="IsDiagonal(int, int, int, int)"/>
    public static IEnumerable<int> Diagonal(int cell, int gridWidth = 9, int gridHeight = 9)
    {
        var x = cell % gridWidth;
        var y = cell / gridWidth;
        for (var xx = x - 1; xx <= x + 1; xx += 2)
            if (xx >= 0 && xx < gridWidth)
                for (var yy = y - 1; yy <= y + 1; yy += 2)
                    if (yy >= 0 && yy < gridHeight)
                        yield return xx + gridWidth * yy;
    }

    /// <summary>
    ///     Determines if <paramref name="cell1"/> and <paramref name="cell2"/> are diagonally adjacent.</summary>
    /// <seealso cref="IsAdjacent(int, int, int, int)"/>
    /// <seealso cref="IsOrthogonal(int, int, int, int)"/>
    /// <seealso cref="Diagonal(int, int, int)"/>
    public static bool IsDiagonal(this int cell1, int cell2, int gridWidth = 9, int gridHeight = 9) => Diagonal(cell1, gridWidth, gridHeight).Contains(cell2);


    /// <summary>Specifies the delta-x for directions Up, Right, Down, Left in order.</summary>
    public static readonly int[] Dxs = [0, 1, 0, -1];
    /// <summary>Specifies the delta-y for directions Up, Right, Down, Left in order.</summary>
    public static readonly int[] Dys = [-1, 0, 1, 0];
}
