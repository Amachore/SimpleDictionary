using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dictionary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> capitals = new Dictionary<string, string>();
            capitals.Add("USA", "Washington, D.C.");
            capitals.Add("France", "Paris");
            capitals.Add("Japan", "Tokyo");
            capitals.Add("India", "New Delhi");
            Console.WriteLine(capitals["France"]);
            Console.WriteLine("Capitals in the dictionary:");
            foreach (var pair in capitals)
            {
                Console.WriteLine($"The capital of {pair.Key} is {pair.Value}");
            }
            Console.WriteLine("\nEnter a country to find its capital:");
            string country = Console.ReadLine();
            if (capitals.TryGetValue(country, out string capital))
            {
                Console.WriteLine($"The capital of {country} is {capital}");
            }
            else
            {
                Console.WriteLine($"Sorry, the capital of {country} is not in the dictionary.");
            }
        }
    }
}
