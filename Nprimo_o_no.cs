using System;

class Program
{
    static void Main()
    {
        // Solicitar al usuario que ingrese un número
        Console.WriteLine("Ingrese un número:");
        int numero = int.Parse(Console.ReadLine());

        // Determinar si el número es primo
        bool esPrimo = true;

        // Validar si el número es menor o igual a 1
        if (numero <= 1)
        {
            esPrimo = false;
        }
        else
        {
            // Revisar si el número tiene divisores
            for (int i = 2; i <= Math.Sqrt(numero); i++)
            {
                if (numero % i == 0)
                {
                    esPrimo = false;
                    break;
                }
            }
        }

        // Mostrar el resultado
        if (esPrimo)
        {
            Console.WriteLine($"{numero} es un número primo.");
        }
        else
        {
            Console.WriteLine($"{numero} no es un número primo.");
        }
    }
}