using System;

namespace StarLifeCycleSimulator
{
    public class Star
    {
        public string name;
        public string type;
        public int age;
        public double brightness;

        public Star(string name, string type)
        {
            this.name = name;
            this.type = type;
            this.age = 0;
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

        
    }
}
