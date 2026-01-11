using Practice.Patterns.AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.Patterns.AbstractFactory.Classes
{
    public class CarFactory : VehicleFactory
    {
        public override IVehicle CreateVehicle()
        {
            Car newCar = new Car();
            return newCar;
        }
    }
}
