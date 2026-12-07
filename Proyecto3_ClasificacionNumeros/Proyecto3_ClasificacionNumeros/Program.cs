using System;

class Programa
{
    static int comparaciones = 0;
    static int intercambios = 0;
    static int llamadas = 0;

    static void Main()
    {
        int[] numeros = new int[20];

        Capturar(numeros);

        Mostrar("Números originales", numeros);

        QuickSort(numeros, 0, numeros.Length - 1);

        Mostrar("Números ordenados", numeros);

        Console.WriteLine("\nComparaciones: " + comparaciones);
        Console.WriteLine("Intercambios: " + intercambios);
        Console.WriteLine("Llamadas recursivas: " + llamadas);
    }

    // Captura los 20 números enteros
    static void Capturar(int[] a)
    {
        for (int i = 0; i < a.Length; i++)
        {
            a[i] = LeerEntero("Número " + (i + 1) + ": ");
        }
    }

    static int LeerEntero(string mensaje)
    {
        int valor;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Ingrese un número entero: ");
        }

        return valor;
    }

    // Algoritmo QuickSort
    static void QuickSort(int[] a, int inicio, int fin)
    {
        llamadas++;

        if (inicio < fin)
        {
            int p = Particionar(a, inicio, fin);

            QuickSort(a, inicio, p - 1);
            QuickSort(a, p + 1, fin);
        }
    }

    // Divide los números tomando el último como pivote
    static int Particionar(int[] a, int inicio, int fin)
    {
        int pivote = a[fin];
        int i = inicio - 1;

        for (int j = inicio; j < fin; j++)
        {
            comparaciones++;

            if (a[j] <= pivote)
            {
                i++;
                Intercambiar(a, i, j);
            }
        }

        Intercambiar(a, i + 1, fin);

        return i + 1;
    }

    // Intercambia dos posiciones
    static void Intercambiar(int[] a, int i, int j)
    {
        if (i == j)
            return;

        int aux = a[i];
        a[i] = a[j];
        a[j] = aux;

        intercambios++;
    }

    static void Mostrar(string titulo, int[] a)
    {
        Console.WriteLine("\n" + titulo + ": " +
                          string.Join(", ", a));
    }
}