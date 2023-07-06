using Microsoft.Win32.SafeHandles;
using System;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SamePinch
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("|||SAME PINCH|||");
            Console.WriteLine("RULES:");
            Console.WriteLine("\tYou would be given with a list of cards and in each turn you need to choose a card.\n\tThe chosen card should match with the Open Card.\n\t\t Matching value and color => 4 points\n\t\t Matching value => 3 points\n\t\t Matching group => 2 points\n\t\t Matching color => 1 point\n\t\t Choosing a JOKER card will fetch you 5 points irrespective of the Open Card\n\t\t Matching JOKER => 10 points\n");
            Game g = new Game();
            g.play();
        }
    }
}
