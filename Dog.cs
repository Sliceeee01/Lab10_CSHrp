using System;
namespace lab10.Models
{
    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Гав!");
        }
    }
}