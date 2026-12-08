using System;
using System.Collections.Generic;
using System.Linq;

namespace PuzzleSolvers;

/// <summary>
///     Describes a Skyscraper constraint: the numbers in the grid represent the height of a skyscraper; taller skyscrapers
///     obscure the view of smaller and same-size ones behind them; and the clue specifies how many skyscrapers are visible
///     from the direction of the clue. This constraint does not imply uniqueness.</summary>
/// <param name="clue">
///     The number of skyscrapers that must be visible.</param>
/// <param name="affectedCells">
///     The ordered set of cells affected by this constraint, usually a column or row in a grid. Cannot be <c>null</c>.</param>
public class SkyscraperConstraint(int clue, IEnumerable<int> affectedCells) : Constraint(affectedCells ?? throw new ArgumentNullException(nameof(affectedCells)))
{
    /// <summary>The number of skyscrapers visible.</summary>
    public int Clue { get; private set; } = clue;

    /// <inheritdoc/>
    public override bool CanReevaluate => true;

    /// <inheritdoc/>
    public override ConstraintResult Process(SolverState state)
    {
        var numHeights = state.MaxValue - state.MinValue + 1;
        var cache = new int[AffectedCells.Length * AffectedCells.Length * numHeights];

        // Determines if the rest of the row is still fillable from ‘index’ given the height of the tallest skyscraper so far and the number of visible skyscrapers so far
        bool restOfRowPossible(int index, int tallestSoFar, int numVisibleSoFar)
        {
            // If we overshot the clue, the answer is no
            if (numVisibleSoFar > Clue)
                return false;
            // If there is no more room in the rest of the row to place enough skyscrapers to get to the clue, the answer is no
            if (numVisibleSoFar + AffectedCells.Length - index < Clue)
                return false;
            // If there aren’t enough taller skyscrapers available to get to the clue, the answer is no
            if (numVisibleSoFar + state.MaxValue - tallestSoFar < Clue)
                return false;

            // If we reached the end of the row, the answer is yes if and only if the number of visible skyscrapers matches the clue
            if (index == AffectedCells.Length)
                return numVisibleSoFar == Clue;

            // Cache results as they would otherwise be calculated many times
            var cacheIx = ((tallestSoFar - state.MinValue) * AffectedCells.Length + numVisibleSoFar) * AffectedCells.Length + index;
            switch (cache[cacheIx])
            {
                case 1: return false;
                case 2: return true;

                default:     // Not yet calculated
                    var result = state.Possible(AffectedCells[index])
                        .Any(value => restOfRowPossible(index + 1, Math.Max(tallestSoFar, value), numVisibleSoFar + (index == 0 || value > tallestSoFar ? 1 : 0)));
                    cache[cacheIx] = result ? 2 : 1;
                    return result;
            }
        }

        // For each affected cell, check which values as still possible
        // To do so, we need to keep track of which combination of “tallest skyscrapers” and “number of visible skyscrapers” are reachable at each cell
        var reachableCombinations = new HashSet<(int tallest, int numVisible)> { (state.MinValue, 0) };
        for (var index = 0; index < AffectedCells.Length; index++)
        {
            var newReachableCombinations = new HashSet<(int tallest, int numVisible)>();
            foreach (var value in state.Possible(AffectedCells[index]))
            {
                var isPossible = false;
                foreach (var (tallest, numVisible) in reachableCombinations)
                {
                    var newNumVisible = numVisible + (index == 0 || value > tallest ? 1 : 0);
                    var newTallest = Math.Max(tallest, value);
                    if (restOfRowPossible(index + 1, newTallest, newNumVisible))
                    {
                        isPossible = true;
                        newReachableCombinations.Add((newTallest, newNumVisible));
                    }
                }
                if (!isPossible)
                    state.MarkImpossible(AffectedCells[index], value);
            }
            reachableCombinations = newReachableCombinations;
        }
        return null;
    }

    /// <summary>Calculates what the Skyscraper clue would be for a given row of numbers.</summary>
    public static int CalculateSkyscraperClue(IEnumerable<int> values)
    {
        var clue = 0;
        int? highest = null;
        foreach (var value in values)
            if (highest == null || value > highest.Value)
            {
                clue++;
                highest = value;
            }
        return clue;
    }
}
