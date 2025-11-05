using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> Words = new Dictionary<string, string>();

            Words.Add("Apple", "A fruit that is usually red, green, or yellow.");
            Words.Add("Book", "A set of written, printed, or blank pages fastened together.");
            Words.Add("Car", "A road vehicle, typically with four wheels, powered by an internal combustion engine.");
            Words.Add("Dog", "A domesticated carnivorous mammal.");
            Words.Add("Elephant", "A large mammal with a trunk.");
            Words.Add("Flower", "The seed-bearing part of a plant.");
            Words.Add("Guitar", "A stringed musical instrument.");
            Words.Add("House", "A building for human habitation.");
            Words.Add("Ice", "Frozen water.");
            Words.Add("Jacket", "An outer garment extending either to the waist or the hips.");
            Words.Add("Kite", "A toy consisting of a light frame with thin material stretched over it.");
            Words.Add("Lion", "A large carnivorous feline mammal.");
            Words.Add("Mountain", "A large natural elevation of the earth's surface.");
            Words.Add("Notebook", "A small book with blank or ruled pages for writing notes.");
            Words.Add("Ocean", "A large body of salt water that covers most of the earth's surface.");
            Words.Add("Piano", "A large keyboard musical instrument.");
            Words.Add("Queen", "The female ruler of an independent state.");  
            Words.Add("River", "A large natural stream of water flowing in a channel to the sea, a lake, or another river.");
            Words.Add("Sun", "The star around which the earth orbits.");
            Words.Add("Tree", "A woody perennial plant, typically having a single stem or trunk.");
            Words.Add("Hotdog", "A sausage-like appearing food that is commonly red. The best brands are Tender juicy and New Yorker.");
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Welcome to the Dictionary App!");
            Console.ResetColor();
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Would you like to see all the available words or spontaneously look up the one that you desire? \n a.) Display all \n b.) Look up randomly");
            string Ainput = Console.ReadLine();
            Console.WriteLine(Ainput);
            if (Ainput.ToLower() == "a" || Ainput.ToLower() == "display all")
            {
                Console.WriteLine("Here are all the words in the dictionary:");
                foreach (var pair in Words)
                {
                    Console.WriteLine($"\t{pair.Key}");
                }
            }
            string option = Ainput;
            Console.WriteLine(option);
            Console.WriteLine("Please enter a word to look up its definition:");
            string input = Console.ReadLine();
            if (Words.TryGetValue(input, out string definition))
            {
                Console.WriteLine(definition);
            }
            else
            {
                Console.WriteLine($"Sorry, the word '{input}' is not in the dictionary.");
            }
            Console.WriteLine("Would you like to look up another word? (yes/no)");
            string response = Console.ReadLine();
            if (response.ToLower() == "yes")
            {
                Main(args); 
            }
            else
            {
                Console.WriteLine("Thank you for using the Dictionary App. Goodbye!");
            }
        }
    }
}
//Create an application that works as Dictionary in a text file containing 20 items. You should be able to search for the item and get the corresponding value. There should be an option to see all the words or search randomly //