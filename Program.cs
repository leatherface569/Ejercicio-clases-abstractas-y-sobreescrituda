using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ejercicio_clases_abstractas_y_sobreescrituda.Clases;

namespace Ejercicio_clases_abstractas_y_sobreescrituda
{
    /// <summary>
    /// JMB - 03/03/2026
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear objetos de cada figura con datos diferentes
            Figura f1 = new Circulo("Rojo", 5.5);
            Figura f2 = new Rectangulo("Azul", 10, 4.2);
            Figura f3 = new TrianguloRectangulo("Verde", 3, 4);

            // Guardarlos en una lista 
            List<Figura> figuras = new List<Figura> { f1, f2, f3 };

            // Mostrar la información de cada figura
            Console.WriteLine("INFORMACIÓN DE FIGURAS:");
            foreach (Figura fig in figuras)
            {
                fig.MostrarInformacion();
            }

            // Demostrar cambio de color
            Console.WriteLine("CAMBIO DE COLOR:");
            Console.WriteLine($"Antes: {f2.GetType().Name} - Color = {((Rectangulo)f2).Color}");
            f2.CambiarColor("Amarillo");
            Console.WriteLine($"Después: {f2.GetType().Name} - Color = {((Rectangulo)f2).Color}");

            // Calcular y mostrar el área total
            double areaTotal = 0;
            foreach (Figura fig in figuras)
            {
                areaTotal += fig.CalcularArea();
            }

            Console.WriteLine($"ÁREA TOTAL DE TODAS LAS FIGURAS: {areaTotal:0.00}");
            Console.ReadKey();
        }
    }
}

