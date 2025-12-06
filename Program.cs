

using System;

namespace Semana2ESD
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Cálculo de Figuras Geométricas ===\n");

            // Crear un objeto círculo con radio 5
            Circulo circulo = new Circulo(5);
            Console.WriteLine("Círculo con radio 5:");
            Console.WriteLine($"Área: {circulo.CalcularArea()}");
            Console.WriteLine($"Perímetro: {circulo.CalcularPerimetro()}\n");

            // Crear un objeto rectángulo con base 4 y altura 6
            Rectangulo rectangulo = new Rectangulo(4, 6);
            Console.WriteLine("Rectángulo 4x6:");
            Console.WriteLine($"Área: {rectangulo.CalcularArea()}");
            Console.WriteLine($"Perímetro: {rectangulo.CalcularPerimetro()}");
        }
    }
}

