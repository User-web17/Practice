using Practice.Patterns.AbstractFactory.Classes;
using Practice.Patterns.AbstractFactory.Interfaces;
using Practice.Patterns.HtmlBuilder;
using Practice.Patterns.Serialization;
using Practice.Patterns.Singleton;
using System.Diagnostics;

namespace Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            Logger logger1 = Logger.Instance;
            Logger logger2 = Logger.Instance;

            logger1.Log("Hello World!");
            Console.WriteLine(ReferenceEquals(logger1, logger2));

            // 2
            VehicleFactory carFactory = new CarFactory();
            IVehicle car = carFactory.CreateVehicle();
            car.Drive(); // Driving a car

            VehicleFactory bikeFactory = new BikeFactory();
            IVehicle bike = bikeFactory.CreateVehicle();
            bike.Drive(); // Riding a bike

            // 3
            HtmlBuilder builder = new HtmlBuilder();

            HtmlElement document = builder
                .SetTag("html")
                .AddChild("head", "")
                .AddChild("body", "")
                .Build();

            Console.WriteLine(document.ToString());
            document.GetChildren();

            // 4
            CsvDataProcessor csvProcessor = new CsvDataProcessor();
            JsonToCsvAdapter adapter = new JsonToCsvAdapter(csvProcessor);

            string jsonData = "{ \"Name\": \"John\", \"Age\": 30 }";
            string csv = adapter.ProcessJson(jsonData);

            Console.WriteLine(csv);
        }
    }
}
