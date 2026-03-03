using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_clases_abstractas_y_sobreescrituda.Clases
// 1 Clase Circulo
{
    public class Circulo : Figura
{
    public double Radio { get; private set; }

    public Circulo(string color, double radio) : base(color)
    {
        if (radio <= 0) throw new ArgumentException("El radio debe ser mayor a 0.");
        Radio = radio;
    }

    public override double CalcularArea()
    {
        return Math.PI * Radio * Radio;
    }

    public override double CalcularPerimetro()
    {
        return 2 * Math.PI * Radio;
    }
}

// 2 Clase Rectangulo
public class Rectangulo : Figura
{
    public double Base { get; private set; }
    public double Altura { get; private set; }

    public Rectangulo(string color, double @base, double altura) : base(color)
    {
        if (@base <= 0) throw new ArgumentException("La base debe ser mayor a 0.");
        if (altura <= 0) throw new ArgumentException("La altura debe ser mayor a 0.");

        Base = @base;
        Altura = altura;
    }

    public override double CalcularArea()
    {
        return Base * Altura;
    }

    public override double CalcularPerimetro()
    {
        return 2 * (Base + Altura);
    }
}

// 3 Clase TrianguloRectangulo
public class TrianguloRectangulo : Figura
{
    public double CatetoA { get; private set; }
    public double CatetoB { get; private set; }

    public TrianguloRectangulo(string color, double catetoA, double catetoB) : base(color)
    {
        if (catetoA <= 0) throw new ArgumentException("El catetoA debe ser mayor a 0.");
        if (catetoB <= 0) throw new ArgumentException("El catetoB debe ser mayor a 0.");

        CatetoA = catetoA;
        CatetoB = catetoB;
    }

    private double CalcularHipotenusa()
    {
        return Math.Sqrt((CatetoA * CatetoA) + (CatetoB * CatetoB));
    }

    public override double CalcularArea()
    {
        return (CatetoA * CatetoB) / 2.0;
    }

    public override double CalcularPerimetro()
    {
        return CatetoA + CatetoB + CalcularHipotenusa();
    }
  }
}
