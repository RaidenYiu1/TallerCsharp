using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_de_Csharp
    //definir
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir un mensaje
            Console.WriteLine("Bienvenido a C#");

            //-- Definir Variables --
            int a, b, producto;

            //-- Entrada de datos --
            Console.WriteLine("Ingrese Primer Numero:");
            //Guardar valor de la consola
            a = Convert.ToInt32(Console.ReadLine());
            //a = int.TryParse(Console.ReadLine()); //Boolean true o false

            Console.WriteLine("Ingrese Segundo Numero:");
            //Guardar valor de la consola
            b = Convert.ToInt32(Console.ReadLine());
            //a = int.TryParse(Console.ReadLine()); //Boolean true o false

            //-- Proceso --
            producto = a * b;

            //-- Salida Datos --
            Console.WriteLine("EL producto es: " + producto);
            Console.WriteLine($"El producto de {a} * {b} = {producto}");

            //Delete pantalla para mortral el resultado
            Console.ReadKey();
        }
    }
}
