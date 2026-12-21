using System.Collections.Generic;
using System.Linq;

namespace PuzzleSolvers;

/// <summary>Describes a standard 9×9 Sudoku puzzle.</summary>
public class Sudoku : LatinSquare
{
    /// <summary>Contains a ready-made collection of the rows, columns and boxes in a standard 9×9 Sudoku.</summary>
    public static int[][] UniquenessRegions => _uniquenessRegions ??= generateUniquenessRegions().ToArray();
    private static int[][] _uniquenessRegions;
    private static IEnumerable<int[]> generateUniquenessRegions()
    {
        // Rows
        for (var row = 0; row < 9; row++)
            yield return Enumerable.Range(9 * row, 9).ToArray();
        // Columns
        for (var col = 0; col < 9; col++)
            yield return Enumerable.Range(0, 9).Select(row => 9 * row + col).ToArray();
        // 3×3 boxes
        for (var box = 0; box < 9; box++)
            yield return Enumerable.Range(0, 9).Select(i => i % 3 + 3 * (box % 3) + 9 * (i / 3 + 3 * (box / 3))).ToArray();
    }

    /// <summary>Constructor.</summary>
    public Sudoku(int minValue = 1) : base(9, minValue)
    {
        for (var r = 0; r < 9; r++)
            Constraints.Add(new UniquenessConstraint(Enumerable.Range(0, 9).Select(i => i % 3 + 3 * (r % 3) + 9 * (i / 3 + 3 * (r / 3)))));
    }
}
