using System;

class Programa
{
    static void Main()
    {
        int n = LeerEntero("Cantidad de tiempos: ", 1, 200);

        double[] tiempos = new double[n];

        Capturar(tiempos);

        Mostrar("Tiempos originales", tiempos);

        int comparaciones = 0;
        int movimientos = 0;

        ShellSort(tiempos, ref comparaciones, ref movimientos);

        Mostrar("Tiempos ordenados", tiempos);

        Console.WriteLine("\nComparaciones: " + comparaciones);
        Console.WriteLine("Movimientos: " + movimientos);
    }

    // Captura los tiempos
    static void Capturar(double[] tiempos)
    {
        for (int i = 0; i < tiempos.Length; i++)
        {
            double valor;

            Console.Write("Tiempo " + (i + 1) + ": ");

            while (!double.TryParse(Console.ReadLine(), out valor) ||
                   double.IsNaN(valor) ||
                   double.IsInfinity(valor) ||
                   valor < 0)
            {
                Console.Write("Ingrese un tiempo válido no negativo: ");
            }

            tiempos[i] = valor;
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

    // Algoritmo ShellSort
    static void ShellSort(double[] a, ref int comp, ref int mov)
    {
        for (int gap = a.Length / 2; gap > 0; gap /= 2)
        {
            // Se comparan elementos separados por gap
            for (int i = gap; i < a.Length; i++)
            {
                double temp = a[i];
                int j = i;

                while (j >= gap)
                {
                    comp++;

                    if (a[j - gap] > temp)
                    {
                        a[j] = a[j - gap];
                        mov++;
                        j -= gap;
                    }
                    else
                    {
                        break;
                    }
                }

                a[j] = temp;
                mov++;
            }
        }
    }

    static void Mostrar(string titulo, double[] a)
    {
        Console.WriteLine("\n" + titulo + ": " +
                          string.Join(", ", a));
    }
}