using AOCDay1;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AOCDay1.Tests;

[TestClass]
public class Day1UnitTests
{
    [TestMethod]
    public void Part1_Main()
    {
        string filePath = "D:/Projects/AOC2026/Day1/sampleData.txt";
        int expected = 186276;

        int actual = Day1.Day1Part1(filePath);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void Part2_Main()
    {
        string filePath = "D:/Projects/AOC2026/Day1/sampleData.txt";
        int expected = 193050;

        int actual = Day1.Day1Part2(filePath);

        // Assert
        Assert.AreEqual(expected, actual);
    }
}