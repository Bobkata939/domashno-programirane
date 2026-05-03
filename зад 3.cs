namespace Държави_и_столици
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> countries = new Dictionary<string, string>();

            while (true)
            {
                string input = Console.ReadLine();
                if (input == "End") break;

                string[] parts = input.Split();

                if (parts[0] == "Add")
                {
                    countries[parts[1]] = parts[2];
                }
                else if (parts[0] == "Find")
                {
                    string country = parts[1];

                    if (countries.ContainsKey(country))
                        Console.WriteLine($"{country} -> {countries[country]}");
                    else
                        Console.WriteLine($"{country} not found");
                }
            }
        }
    }
}
