using Lab_Assignment3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Assignment3
{
    abstract class Shape
    {
        public abstract double CalculateArea(); 
    }
}
class Circle : Shape
{
    private double radius;
    public Circle(double radius)
    {
        this.radius = radius;
    }
    public override double CalculateArea()
    {
        return Math.PI * radius * radius;
    }
}
class Rectangle : Shape
{
    private double length;
    private double width;

    public Rectangle(double length, double width)
    {
        this.length = length;
        this.width = width;
    }
    public override double CalculateArea()
    {
        return length * width;
    }
}
class Program2
{
    static void run(string[] args)
    {
        Shape circle = new Circle(2.5);
        Shape rectangle = new Rectangle(5, 6);
        Console.WriteLine("Circle Area " + circle.CalculateArea());
        Console.WriteLine("Rectangle Area " + rectangle.CalculateArea());
    }
}
