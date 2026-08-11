namespace sess05_inheritance_and_polymorphism
{
    /// <summary>
    /// The Bat class derives/inherits from the Mammal class and will be used to create Bat objects/instances
    /// </summary>
    public class Bat : Mammal
    {
        //declare instance constant fields
        protected const byte Wings = 2;
        protected const byte Legs = 2;
        protected const byte Ears = 2;
        public override void Eat(string diet)
        {
            Console.WriteLine($"The bat eats: {diet}");
        }
        public void DisplayBatBehaviour()
        {
            Console.WriteLine($"\nThe bat flies");
        }
    }
}