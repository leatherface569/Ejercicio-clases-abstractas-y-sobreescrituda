using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_clases_abstractas_y_sobreescrituda.Clases
// Clase Abstracta
{
    public abstract class Figura
{
    public string Color { get; private set; }

    protected Figura(string color)
    {
        Color = color;
    }

    // Métodos abstractos
    public abstract double CalcularArea();
    public abstract double CalcularPerimetro();

    // Métodos concretos 
    public void MostrarInformacion()
    {
        Console.WriteLine($"Figura: {GetType().Name}");
        Console.WriteLine($"Color: {Color}");
        Console.WriteLine($"Área: {CalcularArea():0.00}");
        Console.WriteLine($"Perímetro: {CalcularPerimetro():0.00}");
    }

    public void CambiarColor(string nuevoColor)
    {
        if (string.IsNullOrWhiteSpace(nuevoColor))
            throw new ArgumentException("El color no puede estar vacío.");

        Color = nuevoColor.Trim();
    }
  }
}
