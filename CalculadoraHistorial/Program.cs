using System;
using CalculadoraHistorial;

Calculadora calc = new Calculadora();
int opcion = 0;

do
{
    Console.WriteLine($"\n==========================================");
    Console.WriteLine($"   CALCULADORA CON HISTORIAL (Valor: {calc.Resultado})");
    Console.WriteLine($"==========================================");
    Console.WriteLine("1. Sumar");
    Console.WriteLine("2. Restar");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Limpiar valor");
    Console.WriteLine("6. Ver Historial Completo");
    Console.WriteLine("7. Salir");
    Console.WriteLine("==========================================");
    Console.Write("Elija una opción (1-7): ");

    if (int.TryParse(Console.ReadLine(), out opcion))
    {
        double valorInput = 0;

        // Si elige del 1 al 4, le pedimos el número con el que quiere operar
        if (opcion >= 1 && opcion <= 4)
        {
            Console.Write("Ingrese el número para operar: ");
            while (!double.TryParse(Console.ReadLine(), out valorInput))
            {
                Console.Write("Ingrese un número válido: ");
            }
        }

        switch (opcion)
        {
            case 1:
                calc.Sumar(valorInput);
                break;
            case 2:
                calc.Restar(valorInput);
                break;
            case 3:
                calc.Multiplicar(valorInput);
                break;
            case 4:
                calc.Dividir(valorInput);
                break;
            case 5:
                calc.Limpiar();
                Console.WriteLine("Calculadora reseteada a 0.");
                break;
            case 6:
                calc.MostrarHistorial();
                Console.WriteLine("\nPresione ENTER para continuar...");
                Console.ReadLine();
                break;
            case 7:
                Console.WriteLine("Saliendo de la calculadora...");
                break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
    else
    {
        Console.WriteLine("Por favor, ingrese un número entero.");
    }

} while (opcion != 7);
