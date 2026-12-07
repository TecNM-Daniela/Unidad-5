using System;

class Programa
{
    static int comparaciones = 0;
    static int intercambios = 0;

    static void Main()
    {
        int n = LeerEntero("Número de participantes: ", 1, 100);

        string[] nombres = new string[n];
        int[] puntos = new int[n];

        Capturar(nombres, puntos);

        Mostrar("Ranking original", nombres, puntos);

        QuickSort(nombres, puntos, 0, n - 1);

        Mostrar("Ranking final", nombres, puntos);

        Console.WriteLine("\nComparaciones: " + comparaciones);
        Console.WriteLine("Intercambios: " + intercambios);
    }

    // Captura participantes y puntuaciones
    static void Capturar(string[] nombres, int[] puntos)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            do
            {
                Console.Write("Participante " + (i + 1) + ": ");
                nombres[i] = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombres[i]))
                    Console.WriteLine("Nombre obligatorio.");

            } while (string.IsNullOrWhiteSpace(nombres[i]));

            puntos[i] = LeerEntero("Puntuación: ", 0, 1000000);
        }
    }

    static int LeerEntero(string mensaje, int min, int max)
    {
        int valor;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out valor) ||
               valor < min || valor > max)
        {
            Console.Write("Valor inválido. " + mensaje);
        }

        return valor;
    }

    // QuickSort ordena de mayor a menor
    static void QuickSort(string[] nombres, int[] puntos,
                          int inicio, int fin)
    {
        if (inicio < fin)
        {
            int p = Particionar(nombres, puntos, inicio, fin);

            QuickSort(nombres, puntos, inicio, p - 1);
            QuickSort(nombres, puntos, p + 1, fin);
        }
    }

    static int Particionar(string[] nombres, int[] puntos,
                           int inicio, int fin)
    {
        int pivote = puntos[fin];
        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            comparaciones++;

            if (puntos[j] >= pivote)
            {
                i++;
                Intercambiar(nombres, puntos, i, j);
            }
        }

        Intercambiar(nombres, puntos, i + 1, fin);

        return i + 1;
    }

    // Intercambia los nombres y sus puntuaciones juntos
    static void Intercambiar(string[] nombres, int[] puntos,
                             int i, int j)
    {
        if (i == j)
            return;

        string nombre = nombres[i];
        nombres[i] = nombres[j];
        nombres[j] = nombre;

        int punto = puntos[i];
        puntos[i] = puntos[j];
        puntos[j] = punto;

        intercambios++;
    }

    static void Mostrar(string titulo, string[] nombres, int[] puntos)
    {
        Console.WriteLine("\n" + titulo);

        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + nombres[i] +
                              " - " + puntos[i] + " puntos");
        }
    }
}