using System;

namespace StarLifeCycleSimulator
{
    public class Star
    {
        public string name;
        public string type;
        public int ageInBillions;
        public double brightness;

        public Star(string name, string type)
        {
            this.name = name;
            this.type = type;
            this.ageInBillions = 0;
            this.brightness = 1.0;
        }

        public Star(string name)
            : this(name, "unknown")
        {
            Console.WriteLine("Star type set to default: unknown");
        }

        void Shine()
        {
            Console.WriteLine($"Star {this.name} is shining with brightness {this.brightness}");
        }

        void GrowOlder()
        {
            this.ageInBillions += 1;
            this.brightness -= this.brightness * 0.10;
        }
    }
}
