using System;

class Programa
{
    static void Main()
    {
        int n = LeerEntero("Cantidad de alumnos: ", 1, 100);

        string[] nombres = new string[n];
        double[] notas = new double[n];

        Capturar(nombres, notas);

        Mostrar("Datos originales", nombres, notas);

        Console.WriteLine("\n1. Ascendente");
        Console.WriteLine("2. Descendente");
        int sentido = LeerEntero("Seleccione: ", 1, 2);

        int comparaciones = 0;
        int intercambios = 0;

        Burbuja(nombres, notas, sentido,
                ref comparaciones, ref intercambios);

        Mostrar("Calificaciones ordenadas", nombres, notas);

        Console.WriteLine("\nComparaciones: " + comparaciones);
        Console.WriteLine("Intercambios: " + intercambios);
    }

    // Captura los nombres y las calificaciones
    static void Capturar(string[] nombres, double[] notas)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            do
            {
                Console.Write("Nombre del alumno " + (i + 1) + ": ");
                nombres[i] = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombres[i]))
                    Console.WriteLine("El nombre es obligatorio.");

            } while (string.IsNullOrWhiteSpace(nombres[i]));

            notas[i] = LeerDouble("Calificación (0 a 100): ", 0, 100);
        }
    }

    // Ordenamiento Burbuja
    static void Burbuja(string[] nombres, double[] notas,
        int sentido, ref int comp, ref int intercambios)
    {
        for (int i = 0; i < notas.Length - 1; i++)
        {
            bool cambio = false;

            for (int j = 0; j < notas.Length - 1 - i; j++)
            {
                comp++;

                bool ordenar = sentido == 1
                    ? notas[j] > notas[j + 1]
                    : notas[j] < notas[j + 1];

                if (ordenar)
                {
                    double aux = notas[j];
                    notas[j] = notas[j + 1];
                    notas[j + 1] = aux;

                    string nombre = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = nombre;

                    intercambios++;
                    cambio = true;
                }
            }

            if (!cambio)
                break;
        }
    }

    static int LeerEntero(string mensaje, int min, int max)
    {
        int valor;
        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out valor) ||
               valor < min || valor > max)
        {
            Console.Write("Dato inválido. " + mensaje);
        }

        return valor;
    }

    static double LeerDouble(string mensaje, double min, double max)
    {
        double valor;
        Console.Write(mensaje);

        while (!double.TryParse(Console.ReadLine(), out valor) ||
               double.IsNaN(valor) || double.IsInfinity(valor) ||
               valor < min || valor > max)
        {
            Console.Write("Dato inválido. " + mensaje);
        }

        return valor;
    }

    // Presenta los resultados
    static void Mostrar(string titulo, string[] nombres, double[] notas)
    {
        Console.WriteLine("\n" + titulo);

        for (int i = 0; i < nombres.Length; i++)
            Console.WriteLine(nombres[i] + " - " + notas[i]);
    }
}