using Practice.Patterns.AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.Patterns.AbstractFactory.Classes
{
    public abstract class VehicleFactory
    {
        public abstract IVehicle CreateVehicle();
    }
}
