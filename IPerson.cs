using System;

namespace lab10.Interfaces
{
    public interface IPerson
    {
        string Name { get; set; }
        int Age { get; set; }
        string GetDescription();
    }
    public class UniversityStudent : IPerson
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Major { get; set; } = "";

        public string GetDescription()
        {
            return $"Студент {Name}, {Age} лет, специальность: {Major}";
        }
    }

    public class UniversityTeacher : IPerson
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Department { get; set; } = "";

        public string GetDescription()
        {
            return $"Преподаватель {Name}, {Age} лет, кафедра: {Department}";
        }
    }
}