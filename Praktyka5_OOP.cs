using System;
public class Square
{
    private double side;
    public double Side
    {
        get { return side; }
        set
        {
            if (value > 0)
                side = value;
            else
                Console.WriteLine("Сторона квадрата повинна бути додатною");
        }
    }
    public bool Correct()
    {
        return side > 0;
    }
    public double Area()
    {
        return side * side;
    }
    public double Perimeter()
    {
        return 4 * side;
    }
    public void Print()
    {
        Console.WriteLine($"Сторона квадрата = {side}");
    }
}
class Praktyka5_OOP
{
    static void Main(string[] args)
    {
        double x;

        try
        {
            Console.Write("Введіть сторону квадрата: ");
            x = Convert.ToDouble(Console.ReadLine());
            Square s = new Square();
            s.Side = x;
            s.Print();
            if (s.Correct())
            {
                double area = s.Area();
                double perimeter = s.Perimeter();
                Console.WriteLine($"Площа = {area}");
                Console.WriteLine($"Периметр = {perimeter}");
            }
            else
            {
                Console.WriteLine("Такий квадрат не існує");
            }
        }
        catch
        {
            Console.WriteLine("Помилка введення!");
        }
        Console.ReadKey();
    }
}