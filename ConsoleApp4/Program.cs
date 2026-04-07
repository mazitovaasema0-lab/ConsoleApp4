// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    public static void Main()
    {
        Rectangle rect = new Rectangle();
        rect.Height = 2;
        rect.Width = 3;
        rect.Show();
        double p = rect.Perimetr();
        Console.WriteLine($"Периметр прямоугольника = {p}.");
        Console.ReadKey();
    }
}

class Rectangle
{
    public int Height;
    public int Width;
    public void Show()
    {
        Console.WriteLine($"Прямоугольник: высота = {Height}, ширина = {Width}");
    }
    public double Perimetr()
    {
        return 2 * Height + 2 * Width;
    }
}