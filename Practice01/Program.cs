using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice01
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Hola, ¿Cuál es tu nombre?");
            String nombre = Console.ReadLine();

            Console.Write("¿Cuál es tu edad?");
            int edad = Convert.ToInt32 (Console.ReadLine());

            Console.Write("¿Cuál es tu estatura?");
            decimal estatura = Convert.ToDecimal(Console.ReadLine());

            Console.Write($"Mi nombre es {nombre}, mi edad es {edad} y mi estatura es {estatura:N2}");

        }
    }
}
