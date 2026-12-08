using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleSolvers;
using RT.Util.ExtensionMethods;

namespace PuzzleSolverTester;

[TestClass]
public class SkyscraperTests : PuzzleTestFixture
{
    [TestMethod]
    public void TestSkyscraper()
    {
        var skyscraper = new LatinSquare(sideLength: 6, minValue: 1);

        // Row clues
        skyscraper.AddConstraint(new SkyscraperConstraint(3, "A-F2".TranslateCoordinates(6).Reversed()));
        skyscraper.AddConstraint(new SkyscraperConstraint(4, "A-F3".TranslateCoordinates(6)));
        skyscraper.AddConstraint(new SkyscraperConstraint(2, "A-F4".TranslateCoordinates(6)));
        skyscraper.AddConstraint(new SkyscraperConstraint(4, "A-F5".TranslateCoordinates(6).Reversed()));
        skyscraper.AddConstraint(new SkyscraperConstraint(4, "A-F6".TranslateCoordinates(6)));
        skyscraper.AddConstraint(new SkyscraperConstraint(3, "A-F6".TranslateCoordinates(6).Reversed()));

        // Column clues
        skyscraper.AddConstraint(new SkyscraperConstraint(3, "B1-6".TranslateCoordinates(6)));
        skyscraper.AddConstraint(new SkyscraperConstraint(2, "C1-6".TranslateCoordinates(6)));
        skyscraper.AddConstraint(new SkyscraperConstraint(2, "C1-6".TranslateCoordinates(6).Reversed()));
        skyscraper.AddConstraint(new SkyscraperConstraint(3, "D1-6".TranslateCoordinates(6)));
        skyscraper.AddConstraint(new SkyscraperConstraint(4, "E1-6".TranslateCoordinates(6)));

        // Given
        skyscraper.AddConstraint(new GivenConstraint("C3".TranslateCoordinate(6), 1));

        var solutions = skyscraper.Solve().ToArray();
        Assert.HasCount(1, solutions);
        Assert.AreEqual("632415456132241356513264364521125643", solutions[0].JoinString());
    }
}
