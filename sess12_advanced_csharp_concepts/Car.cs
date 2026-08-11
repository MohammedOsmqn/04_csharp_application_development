namespace sess12_advanced_csharp_concepts
{
    /// <summary>
    /// Represents a car with details such as make, model, units sold, and price.
    /// </summary>
    public class Car
    {
        /// <summary>
        /// Initialises a new instance of the <see cref="Car"/> class with specified make, model, and units sold.
        /// The price is set to 0.0 by default.
        /// </summary>
        /// <param name="make">The make of the car.</param>
        /// <param name="model">The model of the car.</param>
        /// <param name="unitsSold">The number of units sold.</param>
   
        public string Make { get; set; }
        public string Model { get; set; }
        public uint UnitsSold { get; set; }
        public double Price { get; set; }

        public Car()
        {
            /// <summary>
            /// Initialises a new instance of the <see cref="Car"/> class with specified make, model, units sold, and price.
            /// </summary>
            /// <param name="make">The make of the car.</param>
            /// <param name="model">The model of the car.</param>
            /// <param name="unitsSold">The number of units sold.</param>
            /// <param name="price">The price of the car in dollars.</param
            
            this.Make = string.Empty;
            this.Model = string.Empty;
            this.UnitsSold = 0;
            this.Price = 0.00;
        }

        public Car(string make, string model, uint unitssold)
        {
            this.Make = make;
            this.Model = model;
            this.UnitsSold = unitssold;
        }

        public Car(string make, string model, uint unitssold, double price)
        {
            this.Make = make;
            this.Model = model;
            this.UnitsSold = unitssold;
            this.Price = price;
        }

        /// <summary>
        /// Returns a string representation of the car's details.
        /// </summary>
        /// <returns>A formatted string containing the car's make, model, units sold, and price.</returns>

        public override string ToString()
        {
            return "CAR DETAILS" +
                   $"\nCar Make: {this.Make}" +
                   $"\nCar Model: {this.Model}" +
                   $"\nNumber of units sold: {this.UnitsSold}" +
                   $"\nPrice of car: {this.Price}";
        }
    }
}