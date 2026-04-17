using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace valuta
{
    internal class Program
    {
        static void Main(string[] args)
        {



            Converter converter = new Converter();

            Console.WriteLine("=== VALUTAVÁLTÓ PROGRAM ===");
            Console.WriteLine("1 - HUF → EUR");
            Console.WriteLine("2 - HUF → USD");
            Console.WriteLine("3 - EUR → HUF");
            Console.WriteLine("4 - USD → HUF");
            Console.Write("Válassz műveletet: ");

            int choice = int.Parse(Console.ReadLine());

            Console.Write("Add meg az összeget: ");
            double amount = double.Parse(Console.ReadLine());

            double result = 0;

            switch (choice)
            {
                case 1:
                    result = converter.HufToEur(amount);
                    Console.WriteLine($"{amount} HUF = {result:F2} EUR");
                    break;

                case 2:
                    result = converter.HufToUsd(amount);
                    Console.WriteLine($"{amount} HUF = {result:F2} USD");
                    break;

                case 3:
                    result = converter.EurToHuf(amount);
                    Console.WriteLine($"{amount} EUR = {result:F0} HUF");
                    break;

                case 4:
                    result = converter.UsdToHuf(amount);
                    Console.WriteLine($"{amount} USD = {result:F0} HUF");
                    break;

                default:
                    Console.WriteLine("Érvénytelen választás!");
                    break;
            }

            Console.WriteLine("\nNyomj meg egy gombot a kilépéshez...");
            Console.ReadKey();



        }
    }
}
