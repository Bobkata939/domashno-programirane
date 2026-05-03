namespace Магазин_и_цени
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, double> products = new Dictionary<string, double>();

            while (true)
            {
                string input = Console.ReadLine();
                if (input == "End") break;

                string[] parts = input.Split();

                if (parts[0] == "Add")
                {
                    string name = parts[1];
                    double price = double.Parse(parts[2]);

                    products[name] = price;
                }
                else if (parts[0] == "Find")
                {
                    string name = parts[1];

                    if (products.ContainsKey(name))
                        Console.WriteLine($"{name} - {products[name]:F2}");
                    else
                        Console.WriteLine($"{name} not found");
                }
            }
        }
    }
}
