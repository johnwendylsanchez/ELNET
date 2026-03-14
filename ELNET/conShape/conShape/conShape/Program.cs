using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conShape
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=----------= SELECT AN OPTION =---------=");
            Console.WriteLine("1. Shape");
            Console.WriteLine("2. Square");
            Console.WriteLine("3. Rectangle");
            Console.WriteLine("4. Circle");
            Console.WriteLine("=---------------------------------------=");
            Console.Write("Select an Option: ");
            int option = int.Parse(Console.ReadLine());
            Shape sh;

            switch (option)
            {
                case 1:
                    Console.WriteLine();
                    Console.WriteLine("======= SHAPE =======");
                    Console.Write("Enter Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Enter Color: ");
                    string color = Console.ReadLine();
                    Console.Write("No. of Side: ");
                    int noSide = int.Parse(Console.ReadLine());
                    sh = new Shape("Shape", color, noSide);
                    Console.WriteLine(sh);
                    break;
                case 2:
                    Console.WriteLine();
                    Console.WriteLine("====== SQUARE =======");
                    Console.Write("Enter Color: ");
                    string color2 = Console.ReadLine();
                    Console.Write("Enter Side Length: ");
                    double sideLength = double.Parse(Console.ReadLine());
                    sh = new Square("Square",color2, 4, sideLength);
                    Console.WriteLine(sh);
                    break;
                case 3:
                    Console.WriteLine();
                    Console.WriteLine("===== RECTANGLE ======");
                    Console.Write("Enter Color: ");
                    string color3 = Console.ReadLine();
                    Console.Write("Enter Width: ");
                    double width = double.Parse(Console.ReadLine());
                    Console.Write("Enter Height: ");
                    double height = double.Parse(Console.ReadLine());
                    sh = new Rectangle("Rectangle", color3, 4, width, height);
                    Console.WriteLine(sh);
                    break;
                case 4:
                    Console.WriteLine();
                    Console.WriteLine("======= CIRCLE =======");
                    Console.Write("Enter Color: ");
                    string color4 = Console.ReadLine();
                    Console.Write("Enter Radius: ");
                    double radius = double.Parse(Console.ReadLine());
                    sh = new Circle ("Circle", color4, 0, radius);
                    Console.WriteLine(sh);
                    break;
                default:
                    Console.WriteLine("Invalid Option please try again.");
                    break;

            }
            Console.ReadKey();
        }
    }
}
