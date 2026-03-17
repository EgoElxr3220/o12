using System;
using System.Collections.Generic;
using System.Text;

namespace o12
{
    internal class Garage
    {
        public List<Car> Cars = new List<Car>();


        public void AddCar(Car car)
        {
            Cars.Add(car); 
        }
        public void DisplayCars()
        {
            foreach (Car car in Cars)
            {
                Console.WriteLine(car.Model);
            }
        }
    }
}
