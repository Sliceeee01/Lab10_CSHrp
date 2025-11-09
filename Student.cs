using System;

namespace lab10.Models
{
    public class Student : Person
    {
        public string University { get; set; } = ""; 

        public override void SayHello()
        {
            Console.WriteLine($"Hello. I am {Name}. I study in {University}");
        }
    }

    public class StudentWithBase : Person
    {
        public string University { get; set; } = ""; 

        public override void SayHello()
        {
            base.SayHello();
            Console.WriteLine($"I study in {University}.");
        }
    }
}