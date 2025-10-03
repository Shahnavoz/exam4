class Car
{
    public string Brand;
    public string Model;
    public int Year;
    public Car(string brand, string model)
    {
        Brand = brand;
        Model = model;
    }

    public void Drive()
    {
        System.Console.WriteLine($"{Brand} {Model} is driving.");
    }

}