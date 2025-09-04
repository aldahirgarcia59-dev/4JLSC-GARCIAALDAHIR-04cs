using _4JLSC_GarciaAldahir_04cs;
using System;

namespace _4JLSC_GarciaAldahir_04cs
{
    abstract class FiguraGeometrica
    {

        public abstract string Descripcion();

        public abstract double Area();

    }

    class Cuadrilatero : FiguraGeometrica
    {
        private double baseCuadrilatero;
        private double altura;
        public Cuadrilatero(double baseCuadrilatero, double altura)
        {
            this.baseCuadrilatero = baseCuadrilatero;
            this.altura = altura;
        }
        public override string Descripcion()
        {
            return "Figura Geometrica Cuadrilatero";
            //throw new NotImplementedException();
        }
        public override double Area()
        {
            return baseCuadrilatero = altura;
        }
    }
    class Triangulo : FiguraGeometrica
    {
        private double baseTriangulo;
        private double Altura;

        public Triangulo(double baseTriangulo, double Altura)
        {
            this.baseTriangulo = baseTriangulo;
            this.Altura = Altura;
        }
        public override string Descripcion()
        {
            return "Figura geometrica Triangulo";
        }
        public override double Area()
        {
            return ((baseTriangulo * Altura) / 2);
            //throw new NotImplementedException();
        }

    }

}

class circulo : FiguraGeometrica
{

    private double radio;

    public circulo(double radio)
    {
        this.radio = radio;
    }

    public override string Descripcion()
    {
        return "figura geometrica circulo";
    }
    public override double Area()
    {
        return (radio * radio) * Math.PI;
    }

}
internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Seleccione una figura Geometrica");
        Console.WriteLine("1.Cuadrilatero");
        Console.WriteLine("2.Triangulo");
        Console.WriteLine("3.Circulo");
        Console.WriteLine("ingresa un numero entero del 1 al 3");
        string input = Console.ReadLine();
        int opcion;
        if (!int.TryParse(input, out opcion))
        {
            Console.WriteLine("Error: Debes ingresar un numero.");
            return;
        }
        else
        {
            FiguraGeometrica figura = null;
            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Ingresa la base del Cuadrilatero");
                    if (!double.TryParse(Console.ReadLine(), out double baseCuadrilatero))
                    {
                        Console.WriteLine("Error: Debe ingresar un numero para 1base del coadrilatero");
                        return;
                    }
                    Console.WriteLine("ingrese 1aAltura del cuadrilatero");
                    if (!double.TryParse(Console.ReadLine(), out double altura))
                    {
                        Console.WriteLine("Error: debe ingresar un numero para la altura del cuadrilatero.");
                        return;
                    }
                    figura = new Cuadrilatero(baseCuadrilatero, altura);
                    break;

                case 2:
                    Console.WriteLine("ingresa la base del triangulo:");
                    if (!double.TryParse(Console.ReadLine(), out double baseTri))
                    {
                        Console.WriteLine("Error: entrada invalida para la base");
                        return;
                    }

                    Console.WriteLine("ingresa la altura del triangulo:");
                    if (!double.TryParse(Console.ReadLine(), out double alturaTri))
                    {
                        Console.WriteLine("Error: entrada invalida para la altura");
                        return;
                    }
                    figura = new Triangulo(baseTri, alturaTri);
                    break;
                case 3:
                    Console.Write("ingresa el radio del circilo:");
                    if (!double.TryParse(Console.ReadLine(), out double radio))
                    {
                        Console.WriteLine("Error: Entrada invalida para el radio.");
                        return;
                    }
                    figura = new circulo(radio);
                    break;
                default:
                    Console.WriteLine("opcion no valida");
                    return;
            }
            Console.Write(figura.Descripcion());
            Console.Write($"El area es: {figura.Area():F2}");
            Console.ReadKey();



        }
    }
}