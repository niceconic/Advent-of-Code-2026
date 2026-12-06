namespace Day_1_Part_One
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> input = new List<int>();
            string[] lines = File.ReadAllLines("..\\input.txt");
            foreach (string f in lines)
            {
                input.Add(Convert.ToInt16(f));
            }
            List<int> count3most = input
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .Take(3)
                .Select(g => g.Key)
                .ToList();
            int i = 1;
            for (int x = 0; x < count3most.Count; x++) 
            {
                i = i * count3most[x];
            }
            Console.WriteLine("Multiplication of the 3 most ID's:" + i);

            List<int> count3least = input
                .GroupBy(x => x)
                .OrderBy(g => g.Count())
                .ThenBy(g => g.Key)
                .Take(3)
                .Select(g => g.Key)
                .ToList();
            int l = 1;
            for (int x = 0;x< count3least.Count; x++)
            {
                l = l* count3least[x];
            }
            Console.WriteLine("Multiplication of the 3 least ID's:" + l);
        }
    }
}
