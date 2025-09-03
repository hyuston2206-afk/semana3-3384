using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S3_3384
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //solicitar e imprimir el nombre,
            //la edad y la altura de un alumno Ademas que muestre en que año nacio
            //ENTRADA (declara variables)

            string nombre;//nombre: Juan perez
            int edad;//edad : 20
            float estatura;//estatura : 1.78
            int nacimineto; //año de nacimiento
            //Float: 12332.123456789
            //double: 123.12345678913456789
            //decimal: 10.123456789123456789123456789

            //PROCESO (logica)
            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();//leer ingresado x teclado
                 Console.Beep(800,500);

            Console.WriteLine("ingrese su edad");
            edad = int.Parse(Console.ReadLine());
            Console.Beep(1000, 700);

            Console.WriteLine("ingrese su estatura");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(1300, 1000);
            nacimineto = 2025 - edad;

            //SALIDA (mostar resultados)
            Console.WriteLine("bienvenido!!!");
            Console.WriteLine(nombre + " tu edad es: " + edad);
            Console.WriteLine("tu naciste en el año " + nacimineto);

        }
    }
}
