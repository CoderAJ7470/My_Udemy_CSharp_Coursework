namespace MainCoursework.Flyables
{
    // The convention for naming interfaces - all of them begin with "I"
    public interface IFlyable
    {
        void Fly();
    }

    public class Bird : IFlyable
    {
        public void Tweet() => Console.WriteLine("Tweet, tweet!");

        public void Fly() => Console.WriteLine("Flies using its wings");
    }
    
    public class Kite : IFlyable
    {
        public void Fly() => Console.WriteLine("Flies being held up by the wind");
    }

    public interface IFuelable
    {
        void Fuel();
    }
    
    public class Plane : IFlyable, IFuelable
    {
        public void Fly() => Console.WriteLine("Heavier than air but is powered by engines and also has wings.");

        public void Fuel() => Console.WriteLine("Filling the tanks with jet fuel.");
    }
}
