namespace sess12_advanced_csharp_concepts
{
    /// <summary>
    /// This program demonstrates the use of LINQ to query date from an in-memory list.
    /// </summary>
    public class DemoCarLinq
    {
        static void Main(string[] args)
        {
            // Declare and instantiate Car objects 
            Car car1 = new Car("VW", "Golf", 270952);
            Car car2 = new Car("Opel", "Astra", 56079);
            Car car3 = new Car("Audi", "A4", 52493);
            Car car4 = new Car("Ford", "Focus", 51667);
            Car car5 = new Car("Nissan", "Fairlady", 95243);
            Car car6 = new Car("Mazda", "RX-8", 42125);
            Car car7 = new Car("VW", "Passat", 97586);
            Car car8 = new Car("VW", "Polo", 67549);
            Car car9 = new Car("Ford", "Shelby-500GT", 28000);

            // create alist of cars and the above cars
            List<Car> list = new List<Car> { car1, car2, car3, car4, car5, car6, car7, car8, car9 };

            // list the Volkswagen("VW") cars
            var vwCars = from car in list
                         where car.Make.Contains("VW")
                         select car;
            Console.WriteLine(vwCars.ToString());

            //List the cars with more than 50,0000 unit sold
            var carsWith50KSales = from car in list
                                   where car.UnitsSold > 50000
                                   orderby car.UnitsSold descending
                                   select car;
            Console.WriteLine("\nCars with over 50,000 units sold");
            foreach (Car carSold in carsWith50KSales)
                Console.WriteLine(carSold);

            // TODO: use linq to get the total of all units sold
            double totalUnitsSold = list.Sum(car => car.UnitsSold);
            Console.WriteLine($"\nTotal units sold: {totalUnitsSold}");

        }
    }
}
