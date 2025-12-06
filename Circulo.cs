
using System;

namespace Semana2ESD
{
    // Clase Circulo  usando el radio como dato encapsulado.
    public class Circulo
    {
        // radio es un dato primitivo private para aplicar encapsulamiento
        private double radio;

        // Constructor que recibe el radio al crear un objeto Circulo
        public Circulo(double radio)
        {
            this.radio = radio;
        }

        // Método que calcula el área del círculo: π * radio^2
        public double CalcularArea()
        {
            return Math.PI * radio * radio;
        }

        // Método que calcula el perímetro del círculo: 2πr
        public double CalcularPerimetro()
        {
            return 2 * Math.PI * radio;
        }
    }
}
