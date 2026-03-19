using System;
using System.Collections.Generic;

namespace UnidadII_Actividad1
{
    class Program
    {
        static void Main(string[] args)
        {
            int cantidadPersonas = ObtenerCantidadPersonas();

            List<string> nombres = new List<string>();
            List<int> edades = new List<int>();

            for (int i = 0; i < cantidadPersonas; i++)
            {
                Console.WriteLine($"\nPersona #{i + 1}");

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();
                nombres.Add(nombre);

                int edad = ObtenerEdad();
                edades.Add(edad);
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

        static void MostrarResultados(List<string> nombres, List<int> edades)
        {
            Console.WriteLine("\n==============================");

            if (nombres.Count == 1)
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
                for (int i = 0; i < nombres.Count; i++)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }

                List<string> mayores = new List<string>();
                List<string> menores = new List<string>();

                for (int i = 0; i < nombres.Count; i++)
                {
                    if (edades[i] >= 18)
                        mayores.Add($"{nombres[i]} - {edades[i]} años");
                    else
                        menores.Add($"{nombres[i]} - {edades[i]} años");
                }

                if (mayores.Count > 0)
                {
                    Console.WriteLine("\nMayores de edad:");
                    foreach (var persona in mayores)
                        Console.WriteLine(persona);
                }

                if (menores.Count > 0)
                {
                    Console.WriteLine("\nMenores de edad:");
                    foreach (var persona in menores)
                        Console.WriteLine(persona);
                }
            }

            Console.WriteLine("\nPrograma finalizado.");
        }
    }
}