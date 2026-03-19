using System;

namespace UnidadII_Actividad1
{
    class Program
    {
        static void Main(string[] args)
        {
            int cantidadPersonas = ObtenerCantidadPersonas();

            string[] nombres = new string[cantidadPersonas];
            int[] edades = new int[cantidadPersonas];

            for (int i = 0; i < cantidadPersonas; i++)
            {
                Console.WriteLine($"\nPersona #{i + 1}");

                Console.Write("Nombre: ");
                nombres[i] = Console.ReadLine();

                edades[i] = ObtenerEdad();
            }

            MostrarResultados(nombres, edades);
        }

        static int ObtenerCantidadPersonas()
        {
            int cantidad;

            while (true)
            {
                Console.Write("Ingrese la cantidad de personas (mínimo 1): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out cantidad) && cantidad >= 1)
                {
                    return cantidad;
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Debe ser un número entero mayor o igual a 1.\n");
                }
            }
        }

        static int ObtenerEdad()
        {
            int edad;

            while (true)
            {
                Console.Write("Edad: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out edad) && edad >= 0)
                {
                    return edad;
                }
                else
                {
                    Console.WriteLine("Edad inválida. Ingrese un número entero válido.");
                }
            }
        }

        static void MostrarResultados(string[] nombres, int[] edades)
        {
            Console.WriteLine("\n==============================");

            if (nombres.Length == 1)
            {
                Console.WriteLine("\nResultado:");
                Console.WriteLine($"Nombre: {nombres[0]}");

                if (edades[0] >= 18)
                {
                    Console.WriteLine("Es mayor de edad.");
                }
                else
                {
                    Console.WriteLine("Es menor de edad.");
                }
            }
            else
            {
                Console.WriteLine("\nLista General:");
                for (int i = 0; i < nombres.Length; i++)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }

                Console.WriteLine("\nMayores de edad:");
                for (int i = 0; i < nombres.Length; i++)
                {
                    if (edades[i] >= 18)
                        Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }

                Console.WriteLine("\nMenores de edad:");
                for (int i = 0; i < nombres.Length; i++)
                {
                    if (edades[i] < 18)
                        Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }

            Console.WriteLine("\nPrograma finalizado.");
        }
    }
}