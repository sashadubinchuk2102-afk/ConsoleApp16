using System.Text.RegularExpressions;

namespace ConsoleApp16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = "text.txt";
            string text = File.ReadAllText(path);

            Console.WriteLine("TEXT FROM FILE:");
            Console.WriteLine(text);
            Console.WriteLine("------------");

            Console.WriteLine("FLOAT NUMBERS:");

            string floatPattern = @"\d+[.,]\d+";
            MatchCollection floatMatches = Regex.Matches(text, floatPattern);

            foreach (Match item in floatMatches)
            {
                Console.WriteLine(item.Value);
            }

            Console.WriteLine("-------");

            Console.WriteLine("INTEGER NUMBERS:");

            string intPattern = @"\d+";
            MatchCollection intMatches = Regex.Matches(text, intPattern);

            List<int> numbers = new List<int>();

            foreach (Match item in intMatches)
            {
                numbers.Add(int.Parse(item.Value));
            }

            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine("----------------");
            Console.WriteLine("COUNT: " + numbers.Count);
        }
    }
}
