using System;

class Program
{
    static void Main()
    {
        // Solicitar datos al usuario
        Console.WriteLine("Ingrese el salario por hora:");
        double salarioHora = double.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el número de horas trabajadas por semana:");
        double horasTrabajadas = double.Parse(Console.ReadLine());

        double sueldoTotal;

        // Condicional anidada para calcular el sueldo con horas extras
        if (horasTrabajadas <= 40)
        {
            // Si no hay horas extras
            sueldoTotal = salarioHora * horasTrabajadas;
        }
        else
        {
            // Si hay horas extras
            double horasExtras = horasTrabajadas - 40;
            double salarioExtra = salarioHora * 1.5; // Asumiendo que el pago por hora extra es 1.5 veces el salario por hora normal
            sueldoTotal = (salarioHora * 40) + (salarioExtra * horasExtras);
        }

        // Mostrar el resultado
        Console.WriteLine($"El sueldo total semanal es: S/{sueldoTotal}");
    }
}