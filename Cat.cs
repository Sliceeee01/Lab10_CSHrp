using System;
namespace lab10.Models
{
    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Мау!");
        }
    }
}