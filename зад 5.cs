namespace Средна_температура_на_градове
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, List<double>> cities = new Dictionary<string, List<double>>();

            while (true)
            {
                string input = Console.ReadLine();
                if (input == "End") break;

                string[] parts = input.Split();
                string city = parts[0];
                double temp = double.Parse(parts[1]);

                if (!cities.ContainsKey(city))
                    cities[city] = new List<double>();

                cities[city].Add(temp);
            }

            foreach (var kvp in cities)
            {
                double avg = kvp.Value.Average();
                Console.WriteLine($"{kvp.Key} -> {avg:F2}");
            }
        }
    }
    
}
