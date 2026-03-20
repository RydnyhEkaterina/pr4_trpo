using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShape;

public class Triangle : Shape
{
    private double _sideA;
    private double _sideB;
    private double _sideC;

    public double SideA
    {
        get => _sideA;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Сторона должна быть положительной.");
            _sideA = value;
        }
    }

    public double SideB
    {
        get => _sideB;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Сторона должна быть положительной.");
            _sideB = value;
        }
    }

    public double SideC
    {
        get => _sideC;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Сторона должна быть положительной.");
            _sideC = value;
        }
    }

    public Triangle(double sideA, double sideB, double sideC)
    {
        // Проверка неравенства треугольника
        if (sideA + sideB <= sideC || sideA + sideC <= sideB || sideB + sideC <= sideA)
            throw new ArgumentException("Некорректные стороны треугольника. Сумма любых двух сторон должна быть больше третьей.");

        SideA = sideA;
        SideB = sideB;
        SideC = sideC;
    }

    public override double Area()
    {
        double s = Perimeter() / 2;
        return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
    }

    public override double Perimeter() => SideA + SideB + SideC;
    public override string ToString() => $"Треугольник: СторонаA={SideA}, СторонаB={SideB}, СторонаC={SideC}";
}
