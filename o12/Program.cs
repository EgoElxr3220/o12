using o12;
internal class Program
{
    private static void Main(string[] args)
    {
        Garage garage = new Garage();
        Car car1 = new Car("Civic");
        Car car2 = new Car("200sx");

        garage.AddCar(car1);
        garage.AddCar(car2);
        garage.DisplayCars();
    }
}