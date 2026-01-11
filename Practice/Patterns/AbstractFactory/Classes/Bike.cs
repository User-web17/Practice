using Practice.Patterns.AbstractFactory.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Practice.Patterns.AbstractFactory.Classes
{
    public class Bike : IVehicle
    {
            public void Drive()
            {
                Console.WriteLine("Riding a bike!");
            }
    }
}
