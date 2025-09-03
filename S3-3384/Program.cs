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
            //solicitar e imprimir el numero , lña edad 
            //y la estatura de un alumno 
            //ademas mostar en que año nacio 
            //ENTRADA (declarar varibles)
            String NOMBRE; //nombre   : juam perez 
            int EDAD;     //edad      : 20 
            float ESTATURA;//estatura : 1.78
            int anioDEnacimiento;//
            //float:12332.123456789 
            //double:123.123456789123456789
            //deciaml:10.123456789123456789123456789123456789

            //PROCESO (logica)
            Console.WriteLine("ingrese su nombre: ");
            NOMBRE = Console.ReadLine();//leer ingresando x teclado
            Console.Beep(1000, 1000);
            Console.WriteLine("ingrese su edad: ");
            EDAD = int.Parse(Console.ReadLine());
            Console.Beep(1000, 700);
            Console.WriteLine("ingrese su estatura: ");
            ESTATURA =float.Parse(Console.ReadLine());
            Console.Beep(1000, 1000);

            anioDEnacimiento = 2025-EDAD;
            //SALIDA (mostrar los resultados)
            Console.WriteLine("Bienvenido!!");
            Console.WriteLine(NOMBRE + "tu edad es; " + EDAD);
            Console.WriteLine("tu naciste el año: " +anioDEnacimiento);

        }
    }
}
