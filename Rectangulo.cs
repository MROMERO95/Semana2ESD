

using System;

namespace Semana2ESD
{
    // Clase Rectangulo que encapsula base y altura
    public class Rectangulo
    {
        private double baseRectangulo;
        private double altura;

        // Constructor que recibe base y altura
        public Rectangulo(double baseRectangulo, double altura)
        {
            this.baseRectangulo = baseRectangulo;
            this.altura = altura;
        }

        // Área: base * altura
        public double CalcularArea()
        {
            return baseRectangulo * altura;
        }

        // Perímetro: 2 * (base + altura)
        public double CalcularPerimetro()
        {
            return 2 * (baseRectangulo + altura);
        }
    }
}
