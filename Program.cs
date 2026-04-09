using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, Operacion> operaciones = new Dictionary<string, Operacion>()
        {
            { "1", Operaciones.Sumar },
            { "2", Operaciones.Restar },
            { "3", Operaciones.Multiplicar },
            { "4", Operaciones.Dividir }
        };

        Console.WriteLine("Seleccione una operación:");
        Console.WriteLine("1. Sumar");
        Console.WriteLine("2. Restar");
        Console.WriteLine("3. Multiplicar");
        Console.WriteLine("4. Dividir");

        Console.Write("Opción: ");
        string opcion = Console.ReadLine();

        Console.Write("Ingrese el primer número: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        int b = int.Parse(Console.ReadLine());

        if (operaciones.ContainsKey(opcion))
        {
            Operacion op = operaciones[opcion];
            double resultado = op(a, b);

            Console.WriteLine($"Resultado: {resultado}");
        }
        else
        {
            Console.WriteLine("Opción inválida");
        }
    }
}
