using System;

class Programa
{
    static void Main()
    {
        const int N = 10;

        string[] productos = new string[N];
        decimal[] precios = new decimal[N];

        Capturar(productos, precios);

        Mostrar("Inventario original", productos, precios);

        int comparaciones = 0;
        int intercambios = 0;

        Burbuja(productos, precios,
                 ref comparaciones, ref intercambios);

        Mostrar("Inventario ordenado", productos, precios);

        Console.WriteLine("\nComparaciones: " + comparaciones);
        Console.WriteLine("Intercambios: " + intercambios);

        Console.WriteLine("Más barato: " + productos[0] +
                          " ($" + precios[0] + ")");

        Console.WriteLine("Más caro: " + productos[N - 1] +
                          " ($" + precios[N - 1] + ")");
    }

    // Captura los productos y sus precios
    static void Capturar(string[] productos, decimal[] precios)
    {
        for (int i = 0; i < productos.Length; i++)
        {
            do
            {
                Console.Write("Producto " + (i + 1) + ": ");
                productos[i] = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(productos[i]))
                    Console.WriteLine("Nombre obligatorio.");

            } while (string.IsNullOrWhiteSpace(productos[i]));

            precios[i] = LeerPrecio();
        }
    }

    static decimal LeerPrecio()
    {
        decimal precio;

        Console.Write("Precio: $");

        while (!decimal.TryParse(Console.ReadLine(), out precio) ||
               precio < 0)
        {
            Console.Write("Precio inválido. Ingrese nuevamente: $");
        }

        return precio;
    }

    // Ordenamiento Burbuja de menor a mayor
    static void Burbuja(string[] productos, decimal[] precios,
        ref int comp, ref int intercambios)
    {
        for (int i = 0; i < precios.Length - 1; i++)
        {
            bool cambio = false;

            for (int j = 0; j < precios.Length - 1 - i; j++)
            {
                comp++;

                if (precios[j] > precios[j + 1])
                {
                    decimal aux = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = aux;

                    string nombre = productos[j];
                    productos[j] = productos[j + 1];
                    productos[j + 1] = nombre;

                    intercambios++;
                    cambio = true;
                }
            }

            if (!cambio)
                break;
        }
    }

    static void Mostrar(string titulo, string[] productos, decimal[] precios)
    {
        Console.WriteLine("\n" + titulo);

        for (int i = 0; i < productos.Length; i++)
        {
            Console.WriteLine(productos[i] + " - $" + precios[i]);
        }
    }
}