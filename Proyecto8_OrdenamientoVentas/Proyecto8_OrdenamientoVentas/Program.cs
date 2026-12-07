using System;

class Programa
{
    // Estructura para guardar la información de cada venta
    struct Venta
    {
        public int Folio;
        public string Producto;
        public int Cantidad;
    }

    static void Main()
    {
        Venta[] ventas = new Venta[10];

        GenerarVentas(ventas);

        Mostrar("Ventas originales", ventas);

        int pasadas = 0;
        int movimientos = 0;

        RadixSort(ventas, ref pasadas, ref movimientos);

        Mostrar("Ventas ordenadas por folio", ventas);

        Console.WriteLine("\nPasadas realizadas: " + pasadas);
        Console.WriteLine("Movimientos: " + movimientos);
    }

    // Genera los datos de las ventas
    static void GenerarVentas(Venta[] ventas)
    {
        string[] productos =
        {
            "Teclado", "Mouse", "Monitor", "Cable", "Memoria",
            "Bocina", "Camara", "USB", "Audifonos", "Cargador"
        };

        Random azar = new Random();

        for (int i = 0; i < ventas.Length; i++)
        {
            ventas[i].Folio = azar.Next(1000, 100000);
            ventas[i].Producto = productos[i];
            ventas[i].Cantidad = azar.Next(1, 21);
        }
    }

    // Algoritmo Radix Sort para ordenar por folio
    static void RadixSort(Venta[] a, ref int pasadas, ref int mov)
    {
        if (a.Length == 0)
            return;

        int mayor = a[0].Folio;

        // Buscar el folio mayor
        for (int i = 1; i < a.Length; i++)
        {
            if (a[i].Folio > mayor)
                mayor = a[i].Folio;
        }

        Venta[] auxiliar = new Venta[a.Length];

        // Ordenar cada posición decimal del folio
        for (long exp = 1; mayor / exp > 0; exp *= 10)
        {
            pasadas++;

            int[] conteo = new int[10];

            // Contar los dígitos
            for (int i = 0; i < a.Length; i++)
            {
                int digito = (int)((a[i].Folio / exp) % 10);
                conteo[digito]++;
            }

            // Acumular las posiciones
            for (int i = 1; i < 10; i++)
            {
                conteo[i] += conteo[i - 1];
            }

            // Distribuir las ventas en el arreglo auxiliar
            for (int i = a.Length - 1; i >= 0; i--)
            {
                int digito = (int)((a[i].Folio / exp) % 10);

                auxiliar[--conteo[digito]] = a[i];
                mov++;
            }

            // Copiar los registros completos
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = auxiliar[i];
                mov++;
            }

            // Evitar desbordamiento
            if (exp > long.MaxValue / 10)
                break;
        }
    }

    // Presenta los datos de cada venta
    static void Mostrar(string titulo, Venta[] ventas)
    {
        Console.WriteLine("\n" + titulo);

        foreach (Venta v in ventas)
        {
            Console.WriteLine(
                "Folio: " + v.Folio +
                " | Producto: " + v.Producto +
                " | Cantidad: " + v.Cantidad);
        }
    }
}