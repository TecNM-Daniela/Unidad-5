using System;

class Programa
{
    static void Main()
    {
        int n = LeerEntero(
            "Cantidad de identificadores: ", 1, 500);

        int[] identificadores = new int[n];

        Capturar(identificadores);

        Mostrar("Identificadores originales", identificadores);

        int pasadas = 0;
        int movimientos = 0;

        RadixSort(identificadores, ref pasadas, ref movimientos);

        Mostrar("Identificadores ordenados", identificadores);

        Console.WriteLine("\nPasadas realizadas: " + pasadas);
        Console.WriteLine("Movimientos: " + movimientos);
    }

    // Captura los identificadores
    static void Capturar(int[] a)
    {
        for (int i = 0; i < a.Length; i++)
        {
            a[i] = LeerEntero(
                "Identificador " + (i + 1) + ": ", 0, int.MaxValue);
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

    // Algoritmo Radix Sort
    static void RadixSort(int[] a, ref int pasadas, ref int mov)
    {
        if (a.Length == 0)
            return;

        int mayor = a[0];

        // Buscar el número mayor
        for (int i = 1; i < a.Length; i++)
        {
            if (a[i] > mayor)
                mayor = a[i];
        }

        int[] salida = new int[a.Length];

        // Ordenar por unidades, decenas, centenas, etc.
        for (long exp = 1; mayor / exp > 0; exp *= 10)
        {
            pasadas++;

            int[] conteo = new int[10];

            // Contar la frecuencia de cada dígito
            for (int i = 0; i < a.Length; i++)
            {
                int digito = (int)((a[i] / exp) % 10);
                conteo[digito]++;
            }

            // Acumular las posiciones
            for (int i = 1; i < 10; i++)
            {
                conteo[i] += conteo[i - 1];
            }

            // Distribuir los números en el arreglo auxiliar
            for (int i = a.Length - 1; i >= 0; i--)
            {
                int digito = (int)((a[i] / exp) % 10);

                salida[--conteo[digito]] = a[i];
                mov++;
            }

            // Copiar los resultados al arreglo original
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = salida[i];
                mov++;
            }

            // Evitar desbordamiento
            if (exp > long.MaxValue / 10)
                break;
        }
    }

    static void Mostrar(string titulo, int[] a)
    {
        Console.WriteLine("\n" + titulo + ": " +
                          string.Join(", ", a));
    }
}