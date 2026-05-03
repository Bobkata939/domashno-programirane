namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> inventory = new Dictionary<string, int>();

            while (true)
            {
                string input = Console.ReadLine();
                if (input == "End") break;

                string[] parts = input.Split();
                string command = parts[0];
                string item = parts[1];
                int quantity = int.Parse(parts[2]);

                if (command == "Add")
                {
                    if (!inventory.ContainsKey(item))
                        inventory[item] = 0;

                    inventory[item] += quantity;
                }
                else if (command == "Remove")
                {
                    if (inventory.ContainsKey(item))
                    {
                        inventory[item] -= quantity;

                        if (inventory[item] <= 0)
                            inventory.Remove(item);
                    }
                }
            }

            foreach (var kvp in inventory)
            {
                Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
            }
        }
    }
}
