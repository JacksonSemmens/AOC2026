using System.Numerics;

namespace AOCDay2
{
    public class Day2
    {
        static void Main(string[] args)
        {
            string filePath = "D:/Projects/AOC2026/Day2/data.txt";
            int result = Day2Part2(filePath);
            Console.WriteLine(string.Format("Answer: {0}", result));
        }

        public static int Day2Part1(string filePath)
        {
            int result = 0;

            char[] instructions = readFile(filePath);
            result = findDistanceTravelled(instructions);

            return result;
        }

        private static int Day2Part2(string filePath)
        {
            int result = 0;
            char[] instructions = readFile(filePath);
            
            result = Day2Part2(instructions);

            return result;
        }

        public static int Day2Part2(char[] instructions)
        {
            int result = 0;
            char[] newInstructions = deOptimiseArray(instructions);

            result = findDistanceTravelled(newInstructions);

            return result;
        }

        static char[] readFile(string filePath)
        {
            string fileContents = File.ReadAllText(filePath);
            char[] result = fileContents.ToCharArray();
            return result;
        }

        public static int findDistanceTravelled(char[] instructions)
        {
            int totalDistance = 0;
            int currentPosition = 0;

            string waypoints = "roygbv";

            foreach (char letter in instructions)
            {
                int targetPosition = waypoints.IndexOf(letter);

                int distance = (targetPosition - currentPosition + 6) % 6;

                if (distance == 0)
                    distance = 6;

                totalDistance += distance;
                currentPosition = targetPosition;
            }

            return totalDistance;
        }

        private static int findDistanceTravelled(char value1, char Value2)
        {
            char[] charArray = [value1, value1];
            return findDistanceTravelled(charArray);
        }

        public static char[] deOptimiseArray(char[] charArray)
        {
            Dictionary<char, int> freqTable = new Dictionary<char, int>();
            List<char> uniqueValues = new List<char>();
            foreach(char letter in charArray)
            {
                if (freqTable.ContainsKey(letter))
                {
                    freqTable[letter]++;
                }
                else
                {
                    freqTable[letter] = 1;
                    uniqueValues.Add(letter);
                }
            }            
            
            string orderOfInstructions = findOrder(uniqueValues,freqTable);

            List<char> fullList = new List<char>();

            foreach(char colour in orderOfInstructions)
            {
                char[] subCharArray = new char[freqTable[colour]];
                Array.Fill(subCharArray, colour);
                fullList.AddRange(subCharArray);
            }

            char[] result = fullList.ToArray();

            return result;
        }

        public static string findOrder(List<char> uniqueValues, Dictionary<char, int> freqTable)
        {
            int highestValue = int.MinValue;
            string bestOrder = "";

            CheckOrder(new List<char>(), new List<char>(uniqueValues), freqTable, ref highestValue, ref bestOrder);

            return bestOrder;
        }

        private static void CheckOrder(List<char> currentOrder, List<char> remaining, Dictionary<char, int> freqTable, ref int highestValue, ref string bestOrder)
        {
            if (remaining.Count == 0)
            {
                List<char> expandedOrder = new List<char>();

                foreach (char colour in currentOrder)
                {
                    expandedOrder.AddRange(Enumerable.Repeat(colour, freqTable[colour]));
                }

                int totalDistance = findDistanceTravelled(expandedOrder.ToArray());

                if (totalDistance > highestValue)
                {
                    highestValue = totalDistance;
                    bestOrder = new string(currentOrder.ToArray());
                }

                return;
            }

            for (int i = 0; i < remaining.Count; i++)
            {
                char current = remaining[i];

                currentOrder.Add(current);
                remaining.RemoveAt(i);

                CheckOrder(currentOrder, remaining, freqTable, ref highestValue, ref bestOrder);

                remaining.Insert(i, current);
                currentOrder.RemoveAt(currentOrder.Count - 1);
            }
        }
    }
}