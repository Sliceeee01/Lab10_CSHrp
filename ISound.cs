using System;

namespace lab10
{
    public interface ISound
    {
        void MakeSound();
    }

    public class Bird : ISound
    {
        public void MakeSound()
        {
            Console.WriteLine("Чирик!");
        }
    }

    public class Phone : ISound
    {
        public void MakeSound()
        {
            Console.WriteLine("Дзынь-дзынь!");
        }
    }
}