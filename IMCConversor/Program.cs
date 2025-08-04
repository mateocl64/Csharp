using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese su nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Ingrese su edad: ");
        int edad = int.Parse(Console.ReadLine());

        Console.Write("Ingrese su peso (kg): ");
        double peso = double.Parse(Console.ReadLine());

        Console.Write("Ingrese su altura (m): ");
        double altura = double.Parse(Console.ReadLine());

        double imc = CalcularIMC(peso, altura);
        Console.WriteLine($"\n{nombre}, tu IMC es: {imc:F2}");

        Console.Write("\nIngrese una cantidad en pesos colombianos (COP): ");
        double cop = double.Parse(Console.ReadLine());

        ConvertirCOP(nombre, cop);
    }

    /// <summary>
    /// Calcula el IMC usando la fórmula peso / (altura^2)
    /// </summary>
    static double CalcularIMC(double peso, double altura)
    {
        return peso / (altura * altura);
    }

    /// <summary>
    /// Convierte COP a USD, EUR y JPY e imprime los resultados
    /// </summary>
    static void ConvertirCOP(string nombre, double cop)
    {
        double tasaUSD = 4000;
        double tasaEUR = 4400;
        double tasaJPY = 27;

        double usd = cop / tasaUSD;
        double eur = cop / tasaEUR;
        double jpy = cop / tasaJPY;

        Console.WriteLine($"\n{nombre}, {cop} COP equivalen a:");
        Console.WriteLine($"- USD: {usd:F2}");
        Console.WriteLine($"- EUR: {eur:F2}");
        Console.WriteLine($"- JPY: {jpy:F2}");
    }
}

