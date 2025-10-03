using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Add meg az első számot: ");
            int elsoSzam = int.Parse(Console.ReadLine());
            Console.Write("Add meg a második számot: ");
            int masodikSzam = int.Parse(Console.ReadLine());
            Console.WriteLine($"Első szám: {elsoSzam}");
            Console.WriteLine($"Második szám: {masodikSzam}");
            Console.WriteLine($"{elsoSzam}:{masodikSzam}={elsoSzam/masodikSzam}, maradék: {elsoSzam%masodikSzam}");



            Console.ReadKey();
        }
    }
}
