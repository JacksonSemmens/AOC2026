using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace AOCDay1
{
    public class Day1
    {
        static void Main(string[] args)
        {
            string filePath = "D:/Projects/AOC2026/Day1/Data.txt";
            int result = Day1Part2(filePath);
            Console.WriteLine(string.Format("Result: {0}", result.ToString()));
        }

        public static int Day1Part1(string filePath)
        {
            int result = 0;

            Dictionary<int, int> uniqueDictionaryCounter = new Dictionary<int, int>();

            uniqueDictionaryCounter = readInFile(filePath);

            result = findProductOf3Items(uniqueDictionaryCounter, false);

            return result;
        }

        public static int Day1Part2(string filePath)
        {
            int result = 0;

            Dictionary<int, int> uniqueDictionaryCounter = new Dictionary<int, int>();

            uniqueDictionaryCounter = readInFile(filePath);

            result = findProductOf3Items(uniqueDictionaryCounter, true);

            return result;
        }

        private static Dictionary<int, int> readInFile(string filePath)
        {
            Dictionary<int, int> uniqueEntryCounter = new Dictionary<int, int>();

            foreach (int value in File.ReadLines(filePath).Select(int.Parse))
            {
                if (uniqueEntryCounter.ContainsKey(value))
                {
                    uniqueEntryCounter[value]++;
                }
                else
                {
                    uniqueEntryCounter[value] = 1;
                }
            }

            return uniqueEntryCounter;
        }

        private static int findProductOf3Items(Dictionary<int, int> uniqueEntryCounter, bool Ascending)
        {
            int result = 1;

            IOrderedEnumerable<KeyValuePair<int, int>> sorted = uniqueEntryCounter.OrderByDescending(x => x.Value);

            IEnumerable<KeyValuePair<int, int>> threeValues;
            if (Ascending)
            {
                threeValues = sorted.Reverse().Take(3);
            }
            else
            {
                threeValues = sorted.Take(3);
            }


            foreach (var item in threeValues) 
            {
                result *= item.Key;
            }

            return result;
        }
    }
}