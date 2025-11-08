using System;

class ProgramaFibonacci
{
    // --- Función recursiva para calcular Fibonacci ---
    static long Fibonacci(int n)
    {
        if (n <= 0) return 0;
        if (n == 1) return 1;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    // --- Función recursiva para imprimir la serie sin bucles ---
    static void MostrarFibonacciRec(int index, int n)
    {
        if (index >= n)
        {
            Console.WriteLine();
            return;
        }

        Console.Write(Fibonacci(index));
        if (index < n - 1) Console.Write(" ");
        MostrarFibonacciRec(index + 1, n);
    }

    static void MostrarSerieFibonacci(int n)
    {
        Console.WriteLine($"\nSerie Fibonacci hasta {n} términos:");
        MostrarFibonacciRec(0, n);
        Console.WriteLine();
    }

    // --- Función para preguntar si desea continuar ---
    static bool DeseaContinuar()
    {
        Console.Write("\n¿Desea continuar? (S/N): ");
        string respuesta = Console.ReadLine().Trim().ToUpper();
        return (respuesta == "S" || respuesta == "SI");
    }

    static void Main()
    {
        bool continuar = true;

        while (continuar)
        {
            Console.Clear();
            Console.WriteLine("Examen Final - 008 Algoritmo");
            Console.WriteLine("UMG 2025");
            Console.WriteLine("\nBienvenido al Sistema. Seleccione una opción:");
            Console.WriteLine("1. Mostrar nombre completo");
            Console.WriteLine("2. Mostrar carné");
            Console.WriteLine("3. Mostrar DPI");
            Console.WriteLine("4. Mostrar fecha de nacimiento");
            Console.WriteLine("5. Calcular serie de Fibonacci (recursiva, sin bucles)");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out int opcion))
            {
                Console.WriteLine("\nIngrese un número válido.");
                continuar = DeseaContinuar();
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("\nNombre completo: Laura Andrea Susana Cano Mejía");
                    break;
                case 2:
                    Console.WriteLine("\nCarné: 1790-25-1316");
                    break;
                case 3:
                    Console.WriteLine("\nDPI: 1234 56789 0101");
                    break;
                case 4:
                    Console.WriteLine("\nFecha de nacimiento: 17 de marzo de 2007");
                    break;
                case 5:
                    Console.Write("\nIngrese un número entero positivo: ");
                    if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
                    {
                        MostrarSerieFibonacci(n);
                    }
                    else
                    {
                        Console.WriteLine("Debe ingresar un número entero positivo.");
                    }
                    break;
                case 6:
                    Console.WriteLine("\nSaliendo del programa... ¡Hasta luego!");
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("\nOpción no válida.");
                    break;
            }

            if (opcion != 6) // Solo preguntar si desea continuar si no eligió salir
            {
                continuar = DeseaContinuar();
            }
        }
    }
}
