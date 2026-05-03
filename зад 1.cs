namespace Брой_букви_в_дума
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string word = Console.ReadLine();
            Dictionary<char, int> letters = new Dictionary<char, int>();

            foreach (char c in word)
            {
                if (!letters.ContainsKey(c))
                    letters[c] = 0;

                letters[c]++;
            }

            foreach (var kvp in letters)
            {
                Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
            }
        }
    }
}
