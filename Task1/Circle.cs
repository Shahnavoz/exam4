class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius) => Radius = radius;

    public override void Area()
    {
        System.Console.WriteLine($"The area of the circle is {Math.PI * Math.Pow(Radius, 2)}");
    }
}