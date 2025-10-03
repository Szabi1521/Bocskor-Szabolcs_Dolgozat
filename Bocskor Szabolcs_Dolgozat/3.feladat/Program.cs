using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.feladat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Add meg a nevedet: ");
            string nev = Console.ReadLine();
            Console.WriteLine("Add meg az életkorodat: ");
            int eletkor = int.Parse(Console.ReadLine());
            if (eletkor<18)
            {
                Console.WriteLine("Kiskorú");
            }
            else
            {
                Console.WriteLine("Nagykorú");
            }
            



            Console.ReadKey();
        }
    }
}
