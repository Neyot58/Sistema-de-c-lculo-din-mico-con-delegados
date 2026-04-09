using System;

public delegate double Operacion(int a, int b);

public static class Operaciones
{
    public static double Sumar(int a, int b)
    {
        return a + b;
    }

    public static double Restar(int a, int b)
    {
        return a - b;
    }

    public static double Multiplicar(int a, int b)
    {
        return a * b;
    }

    public static double Dividir(int a, int b)
    {
        if (b == 0)
        {
            Console.WriteLine("No se puede dividir entre cero.");
            return 0;
        }
        return (double)a / b;
    }
}
