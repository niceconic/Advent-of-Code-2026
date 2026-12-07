using System.Transactions;

namespace Day_2_Part_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<char> input = new List<char>();
            char[] temp1 = (File.ReadAllText("..\\input.txt")).ToCharArray();

            List<char> path = new List<char>();
            char[] temp2 = (File.ReadAllText("..\\path.txt")).ToCharArray();

            foreach (char x in temp1)
            {
                input.Add(x);
            }
            foreach (char x in temp2)
            {
                path.Add(x);
            }

            long stepcounter = 0;
            int currentPosition = 0;
            foreach (char n in input)
            {
                int startSearch = currentPosition + 1;
                int temp = -1;
                if (startSearch < path.Count)
                {
                    temp = path.FindIndex(startSearch, item => item == n);
                }
                if (temp != -1)
                {
                    stepcounter += temp - currentPosition;
                    currentPosition = temp;
                }
                else
                {
                    temp = path.FindIndex(0, item => item == n);
                    if (temp != -1)
                    {
                        stepcounter += (path.Count - currentPosition) + temp;
                        currentPosition = temp;
                    }
                }
            }
            Console.WriteLine($"Total distance traveled: {stepcounter}");
        }
    }
}
