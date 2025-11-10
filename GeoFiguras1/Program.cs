using System;
using System.Collections.Generic;

// Requisito técnico de abstracción
abstract class Figuras
{
    public abstract double CalcularArea();
    public abstract double CalcularPerimetro();
    public abstract void MostrarDatos();
}
// Requisito técnico de herencia
class Circulo : Figuras
{
    // Requisito funcional - Propiedad no automática
    private double _radio;

    // Requisito de calidad: no valores negativos
    public double Radio
    {
        get => _radio;
        set => _radio = value > 0 ? value : 1.0;
    }

    public double Area { get => Math.PI * Math.Pow(Radio, 2); }
    public double Perimetro { get => 2 * Math.PI * Radio; }
    // Polimorfismo
    public override double CalcularArea()
    {
        return Area;
    }
    public override double CalcularPerimetro()
    {
        return Perimetro;
    }
    public override void MostrarDatos()
    {
        Console.WriteLine($"Círculo --> Radio: {Radio:F2} | Área: {CalcularArea():F2} | Perímetro: {CalcularPerimetro():F2}");
    }
}
// Requisito técnico de herencia
class Rectangulo : Figuras
{
    private double _base;
    private double _altura;

    public double Base
    {
        get => _base;
        set => _base = value > 0 ? value : 1.0;
    }

    public double Altura
    {
        get => _altura;
        set => _altura = value > 0 ? value : 1.0;
    }
    public double Area { get => Base * Altura; }
    public double Perimetro { get => 2 * (Base + Altura); }

    public override double CalcularArea()
    {
        return Area;
    }
    public override double CalcularPerimetro()
    {
        return Perimetro;
    }

    public override void MostrarDatos()
    {
        Console.WriteLine($"Rectángulo --> Base: {Base:F2} | Altura: {Altura:F2} | Área: {CalcularArea():F2} | Perímetro: {CalcularPerimetro():F2}");
    }
}
// Requisito técnico de herencia
class Rombo : Figuras
{
    private double _diagonalMayor;
    private double _diagonalMenor;

    public double DiagonalMayor
    {
        get => _diagonalMayor;
        set => _diagonalMayor = value > 0 ? value : 1.0;
    }
    public double DiagonalMenor
    {
        get => _diagonalMenor;
        set => _diagonalMenor = value > 0 ? value : 1.0;
    }
    public double Area { get => (DiagonalMayor * DiagonalMenor) / 2; }
    public double Perimetro { get => 2 * (Math.Sqrt(Math.Pow(DiagonalMayor / 2, 2) + Math.Pow(DiagonalMenor / 2, 2))); }
    public override double CalcularArea()
    {
        return Area;
    }
    public override double CalcularPerimetro()
    {
        return Perimetro;
    }
    public override void MostrarDatos()
    {
        Console.WriteLine($"Rombo --> Diagonal Mayor: {DiagonalMayor:F2} | Diagonal Menor: {DiagonalMenor:F2} | Área: {CalcularArea():F2} | Perímetro: {CalcularPerimetro():F2}");
    }
}
class Program
{
    static List<Figuras> figuras = new List<Figuras>();

    static void Main(string[] args)
    {
        int opcion;

        do
        {
            Console.WriteLine("\nMenú de opciones:");
            Console.WriteLine("1. Crear figura");
            Console.WriteLine("2. Ver colección de figuras");
            Console.WriteLine("3. Calcular área total");
            Console.WriteLine("4. Calcular perímetro total");
            Console.WriteLine("5. Salir");

            opcion = LeerOpcion();

            switch (opcion)
            {
                case 1: CrearFigura(); break;
                case 2: VerColeccion(); break;
                case 3: CalcularAreaTotal(); break;
                case 4: CalcularPerimetroTotal(); break;
                case 5: Console.WriteLine("Saliendo del programa..."); break;
                default: Console.WriteLine("Opción no válida."); break;
            }

        } while (opcion != 5);
    }
    static int LeerOpcion()
    {
        while (true)
        {
            Console.Write("Seleccione una opción (1 - 5): ");
            if (int.TryParse(Console.ReadLine(), out int numero) && numero >= 1 && numero <= 5)
                return numero;

            Console.WriteLine("Entrada inválida. Intente nuevamente.");
        }
    }
    static void CrearFigura()
    {
        Console.WriteLine("\nSeleccione el tipo de figura a crear:");
        Console.WriteLine("1. Círculo");
        Console.WriteLine("2. Rectángulo");
        Console.WriteLine("3. Rombo");

        int tipo = 0;
        while (true)
        {
            Console.Write("Opción (1-3): ");
            if (int.TryParse(Console.ReadLine(), out tipo) && tipo >= 1 && tipo <= 3)
                break;
            Console.WriteLine("Entrada inválida. Intente nuevamente.");
        }

        switch (tipo)
        {
            case 1:
                double radio = LeerDoublePositivo("Ingrese el radio del círculo: ");
                figuras.Add(new Circulo { Radio = radio });
                Console.WriteLine("Círculo creado correctamente.");
                break;

            case 2:
                double baseR = LeerDoublePositivo("Ingrese la base del rectángulo: ");
                double altura = LeerDoublePositivo("Ingrese la altura del rectángulo: ");
                figuras.Add(new Rectangulo { Base = baseR, Altura = altura });
                Console.WriteLine("Rectángulo creado correctamente.");
                break;

            case 3:
                double dMayor = LeerDoublePositivo("Ingrese la diagonal mayor del rombo: ");
                double dMenor = LeerDoublePositivo("Ingrese la diagonal menor del rombo: ");
                figuras.Add(new Rombo { DiagonalMayor = dMayor, DiagonalMenor = dMenor });
                Console.WriteLine("Rombo creado correctamente.");
                break;
        }
    }
    static double LeerDoublePositivo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (double.TryParse(Console.ReadLine(), out double valor) && valor > 0)
                return valor;
            Console.WriteLine("Valor inválido. Debe ser un número positivo.");
        }
    }
    static void VerColeccion()
    {
        Console.WriteLine();
        if (figuras.Count == 0)
        {
            Console.WriteLine("No hay figuras creadas.");
        }
        else
        {
            Console.WriteLine("Colección de figuras:");
            int i = 1;
            foreach (Figuras f in figuras)
            {
                Console.Write($"{i}. ");
                f.MostrarDatos();
                i++;
            }
        }
    }
    static void CalcularAreaTotal()
    {
        double total = 0;
        foreach (Figuras f in figuras)
            total += f.CalcularArea();

        Console.WriteLine($"Área total: {total:F2}");
    }
    static void CalcularPerimetroTotal()
    {
        double total = 0;
        foreach (Figuras f in figuras)
            total += f.CalcularPerimetro();

        Console.WriteLine($"Perímetro total: {total:F2}");
    }
}
