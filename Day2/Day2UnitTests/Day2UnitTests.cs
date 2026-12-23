using AOCDay2;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Day2UnitTests
{
    [TestClass]
    public class Day2Part1UnitTests
    {
        [TestMethod]
        public void FindDistanceTravelled_TestCase1()
        {
            string instructions = "obbvb";
            char[] formattedInstructions = instructions.ToCharArray();

            int expectedResult = 16;
            int result = Day2.findDistanceTravelled(formattedInstructions);

            Assert.AreEqual(expectedResult, result);
        }

        [TestMethod]
        public void FindDistanceTravelled_TestCase2()
        {
            string instructions = "roygbv";
            char[] formattedInstructions = instructions.ToCharArray();

            int expectedResult = 11;
            int result = Day2.findDistanceTravelled(formattedInstructions);

            Assert.AreEqual(expectedResult, result);
        }

        [TestMethod]
        public void FindDistanceTravelled_TestCase3()
        {
            string instructions = "vbgyor";
            char[] formattedInstructions = instructions.ToCharArray();

            int expectedResult = 30;
            int result = Day2.findDistanceTravelled(formattedInstructions);

            Assert.AreEqual(expectedResult, result);
        }

        [TestMethod]
        public void FindDistanceTravelled_TestCase4()
        {
            string instructions = "vvvvvv";
            char[] formattedInstructions = instructions.ToCharArray();

            int expectedResult = 35;
            int result = Day2.findDistanceTravelled(formattedInstructions);

            Assert.AreEqual(expectedResult, result);
        }
    }

    [TestClass]
    public class Day2Part2UnitTests
    {
        [TestMethod]
        public void deOptimiseArray_TestCase1()
        {
            string expectedResult = "rrbbyy";

            string input = "rybryb";
            char[] inputCharArray = input.ToCharArray();

            char[] result = Day2.deOptimiseArray(inputCharArray);

            string resultString = new string(result);

            Assert.AreEqual(expectedResult, resultString, 
                string.Format("Was Expecting {0}, Result was actually {1}", 
                expectedResult, 
                resultString
                ));
        }

        [TestMethod]
        public void deOptimiseArray_TestCase2()
        {
            string expectedResult = "rvvvbg";

            string input = "vrvbvg";
            char[] inputCharArray = input.ToCharArray();

            char[] result = Day2.deOptimiseArray(inputCharArray);

            string resultString = new string(result);

            Assert.AreEqual(expectedResult, resultString, 
                string.Format("Was Expecting {0}, Result was actually {1}", 
                expectedResult, 
                resultString
                ));
        }

        [TestMethod]
        public void Day2Main_TestCase1()
        {
            int expectedResult = 32;

            string inputString = "rybryb";
            char[] charArray = inputString.ToCharArray();
            int actualResult = Day2.Day2Part2(charArray);

            Assert.AreEqual(expectedResult, actualResult, 
                string.Format("Was Expecting {0}, Result was actually {1}", 
                expectedResult.ToString(), 
                actualResult.ToString()
                ));
        }

        [TestMethod]
        public void Day2Main_TestCase2()
        {
            int expectedResult = 33;

            string inputString = "vrvbvg";
            char[] charArray = inputString.ToCharArray();
            int actualResult = Day2.Day2Part2(charArray);

            Assert.AreEqual(expectedResult, actualResult, 
                string.Format("Was Expecting {0}, Result was actually {1}", 
                expectedResult.ToString(), 
                actualResult.ToString()
                ));
        }

        [TestMethod]
        public void Day2Main_TestCase3()
        {
            int expectedResult = 55;

            string inputString = "groovyyoyo";
            char[] charArray = inputString.ToCharArray();
            int actualResult = Day2.Day2Part2(charArray);

            Assert.AreEqual(expectedResult, actualResult, 
                string.Format("Was Expecting {0}, Result was actually {1}", 
                expectedResult.ToString(), 
                actualResult.ToString()
                ));
        }

        [TestMethod]
        public void Day2Main_TestCase4()
        {
            int expectedResult = 103;

            string inputString = "roygbvroygbvroygbv";
            char[] charArray = inputString.ToCharArray();
            int actualResult = Day2.Day2Part2(charArray);

            Assert.AreEqual(expectedResult, actualResult, 
                string.Format("Was Expecting {0}, Result was actually {1}", 
                expectedResult.ToString(), 
                actualResult.ToString()
                ));
        }
    }
}