using Practice.Patterns.AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.Patterns.AbstractFactory.Classes
{
    public class BikeFactory : VehicleFactory
    {
        public override IVehicle CreateVehicle()
        {
            Bike newBike = new Bike();
            return newBike;
        }
    }
}
