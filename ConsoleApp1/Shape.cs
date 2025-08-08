using System;

class Shape
{
    public virtual double GetArea()
    {
        return 0;
    }
}


class Circle : Shape
{
    private double @base;
    private double height;

    public Circle(double @base, double height)
    {
        this.@base = @base;
        this.height = height;
    }

    public override double GetArea()
    {
        return 1 / 2 * @base * height;
    }
}


class Reactangle : Shape
{
    public double Width;
    public double Height;

    public Reactangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double GetArea()
    {
        return Width * Height;
    }
}




