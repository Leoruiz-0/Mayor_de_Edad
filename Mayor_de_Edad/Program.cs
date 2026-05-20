using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mayor_de_Edad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Por favor ingrese su edad: ");

            int edad =int.Parse(Console.ReadLine());

            if (edad >= 18) 
            {
                Console.Write("Eres mayor de edad puedes pasar");
            }
            else
            {
                Console.WriteLine("Eres menor de edad, vayase para su casa");
            }
        }
    }
}
