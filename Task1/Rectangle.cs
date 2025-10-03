class Rectangle : Shape
{
    public double Width;
    public double Height;

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override void Area()
    {
        System.Console.WriteLine($"The area of rectangle is: {Width * Height}");
    }
}