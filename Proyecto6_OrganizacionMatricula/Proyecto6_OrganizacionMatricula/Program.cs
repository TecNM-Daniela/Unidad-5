using System;

class Programa
{
    static void Main()
    {
        bool repetir = true;

        while (repetir)
        {
            int n = LeerEntero(
                "Cantidad de matrículas (mínimo 15): ", 15, 500);

            int[] matriculas = new int[n];

            Capturar(matriculas);

            Mostrar("Matrículas originales", matriculas);

            int comparaciones = 0;
            int movimientos = 0;

            ShellSort(matriculas, ref comparaciones, ref movimientos);

            Mostrar("Matrículas ordenadas", matriculas);

            Console.WriteLine("\nComparaciones: " + comparaciones);
            Console.WriteLine("Movimientos: " + movimientos);

            repetir = LeerSiNo(
                "¿Desea ordenar otra secuencia? (S/N): ");
        }
    }

    // Captura las matrículas
    static void Capturar(int[] a)
    {
        for (int i = 0; i < a.Length; i++)
        {
            a[i] = LeerEntero(
                "Matrícula " + (i + 1) + ": ", 0, int.MaxValue);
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

    // Valida que el usuario escriba solamente S o N
    static bool LeerSiNo(string mensaje)
    {
        Console.Write(mensaje);

        string respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();

        while (respuesta != "S" && respuesta != "N")
        {
            Console.Write("Escriba solamente S o N: ");
            respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();
        }

        return respuesta == "S";
    }

    // Ordenamiento ShellSort
    static void ShellSort(int[] a, ref int comp, ref int mov)
    {
        for (int gap = a.Length / 2; gap > 0; gap /= 2)
        {
            for (int i = gap; i < a.Length; i++)
            {
                int temp = a[i];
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

    static void Mostrar(string titulo, int[] a)
    {
        Console.WriteLine("\n" + titulo + ": " +
                          string.Join(", ", a));
    }
}