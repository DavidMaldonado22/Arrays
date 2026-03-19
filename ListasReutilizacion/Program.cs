using System;
using System.Collections.Generic;

namespace UnidadII_Actividad1
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> nombres = new List<string>();
            List<int> edades = new List<int>();

            int cantidadPersonas = ObtenerCantidadPersonas();
            RegistrarPersonas(nombres, edades, cantidadPersonas);

            // Preguntar si desea agregar más personas
            while (PreguntarSiAgregar())
            {
                int cantidadExtra = ObtenerCantidadPersonas();
                RegistrarPersonas(nombres, edades, cantidadExtra);
            }

            MostrarResultados(nombres, edades);
        }

        static void RegistrarPersonas(List<string> nombres, List<int> edades, int cantidad)
        {
            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\nPersona #{nombres.Count + 1}");

                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();
                nombres.Add(nombre);

                int edad = ObtenerEdad();
                edades.Add(edad);
            }
        }

        static bool PreguntarSiAgregar()
        {
            Console.Write("\n¿Desea registrar más personas? (s/n): ");
            string respuesta = Console.ReadLine().ToLower();
            return respuesta == "s";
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
                    Console.WriteLine("Es mayor de edad.");
                else
                    Console.WriteLine("Es menor de edad.");
            }
            else
            {
                Console.WriteLine("\nLista General:");
                for (int i = 0; i < nombres.Count; i++)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }

                Console.WriteLine("\nMayores de edad:");
                for (int i = 0; i < nombres.Count; i++)
                {
                    if (edades[i] >= 18)
                        Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }

                Console.WriteLine("\nMenores de edad:");
                for (int i = 0; i < nombres.Count; i++)
                {
                    if (edades[i] < 18)
                        Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }

            Console.WriteLine("\nPrograma finalizado.");
        }
    }
}