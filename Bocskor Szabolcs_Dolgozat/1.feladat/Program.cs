using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Egy kg alma ára: ");
            int almaAr = int.Parse(Console.ReadLine());
            Console.WriteLine("Hány kiló almát veszel?: ");
            int almaKg = int.Parse(Console.ReadLine());
            int Db = almaKg * almaAr;
            Console.WriteLine($"Ennyi alma ára {Db} korona");

            Console.ReadKey();
        }
    }
}
