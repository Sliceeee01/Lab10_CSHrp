using System;

namespace lab10.Models
{
    public class Person
    {
        public string Name { get; set; } = ""; 

        public virtual void SayHello()
        {
            Console.WriteLine($"Hello my name is {Name}");
        }
    }
}