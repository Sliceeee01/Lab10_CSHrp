using lab10.Interfaces;
using lab10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace lab10
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //Duck duck = new Duck();

            //((IFlier)duck).Fly();
            //((ISwimmer)duck).Swim();

            //List<ISound> sounds = new List<ISound>
            //{
            //    new Bird(),
            //    new Phone()
            //};
            //foreach (var sound in sounds)
            //{
            //    sound.MakeSound();
            //}

            //Animal[] animals =
            //{
            // new Dog { Name = "Sharik" },
            // new Cat { Name = "Taysik" }
            //};
            //foreach (var Animal in animals)
            //{
            //    Animal.Info();
            //    Animal.MakeSound();
            //}

            //Dog dog = new Dog { Name = "Sharik" };
            //Cat cat = new Cat { Name = "Taysik" };
            //dog.Info();
            //dog.MakeSound();

            //cat.Info();
            //cat.MakeSound();

            //var monster = new
            //{
            //    Name = "Dragon",
            //    Damage = 500,
            //    HP = 30_000,
            //    IsBoss = true,
            //    Description = "Old Dragon"
            //};

            //Console.WriteLine(monster.Name);

            //var products = new[]
            //{
            //    new {Name = "Moloko" , Price =100, Category = "Prodykti"}
            //};

            //Student student1 = new Student();
            //student1.Name = "Diana";
            //student1.University = "VF Volsu";
            //student1.SayHello();

            //Person student2 = new Person();
            //student2.Name = "Ivan";
            //student2.SayHello();

            //Button button = new Button();
            //button.OnClick += () => Console.WriteLine("Кнопка нажата!");
            //button.Click();

            //Book book = new Book { Name = "Война и мир" };
            //Console.WriteLine(book.Name);

            //Animal[] animals2 = {
            //    new Dog { Name = "Боба" },
            //    new Cat { Name = "Тасик" }
            //};
            //foreach (var animal in animals2)
            //{
            //    animal.Info();
            //    animal.MakeSound();
            //}



            //static async Task Step9()
            //{
            //    Console.WriteLine("1. Включили чайник...");
            //    Task boilTask = BoilWaterAsync();
            //    Task sliceTask = SliceLemonAsync();
            //    await Task.WhenAll(boilTask, sliceTask);
            //    Console.WriteLine("4. Завариваем чай с лимоном!");
            //}

            //static async Task BoilWaterAsync()
            //{
            //    Console.WriteLine("2. Кипятим воду (ждём 3 секунды)...");
            //    await Task.Delay(3000);
            //    Console.WriteLine("...вода закипела!");
            //}

            //static async Task SliceLemonAsync()
            //{
            //    Console.WriteLine("3. Режем лимон (ждём 2 секунды)...");
            //    await Task.Delay(2000);
            //    Console.WriteLine("...лимон порезан!");
            //}

            //static void Step11()
            //{
            //    List<int> numbers = new List<int> { 5, 2, 9, 4, 7, 3, 8, 23, 45, 12, 34, 13, 98, 67, 56, 99 };
            //    var result = numbers
            //        .Where(n => n % 2 == 0)
            //        .Select(n => n * 10)
            //        .OrderByDescending(n => n);

            //    Console.WriteLine("Результат (с LINQ):");
            //    foreach (var num in result)
            //    {
            //        Console.WriteLine(num);
            //    }
            //}

            //static async Task Step12()
            //{
            //    Console.WriteLine("Начинаем готовить ужин...");
            //    await CookDinnerAsync();
            //    Console.WriteLine("Ужин готов!");
            //}

            //static async Task CookDinnerAsync()
            //{
            //    Task<string> soupTask = MakeSoupAsync();
            //    Task<string> saladTask = MakeSaladAsync();
            //    string soup = await soupTask;
            //    string salad = await saladTask;
            //    Console.WriteLine($"Готово: {soup} и {salad}");
            //}

            //static async Task<string> MakeSoupAsync()
            //{
            //    Console.WriteLine("Начали варить суп...");
            //    await Task.Delay(3000);
            //    return "Суп";
            //}

            //static async Task<string> MakeSaladAsync()
            //{
            //    Console.WriteLine("Начали резать салат...");
            //    await Task.Delay(1000);
            //    return "Салат";
            //}

            //static void Step13()
            //{
            //    Func<int, int, int> sum = (a, b) => a + b;
            //    Console.WriteLine($"Сумма 3 и 7: {sum(3, 7)}");

            //    Func<int, string> numberToWord = num =>
            //    {
            //        switch (num)
            //        {
            //            case 1: return "один";
            //            case 2: return "два";
            //            default: return "много";
            //        }
            //    };
            //    Console.WriteLine($"Число 2: {numberToWord(2)}");
            //}

            //static void Step14()
            //{
            //    foreach (int number in GenerateNumbers())
            //    {
            //        Console.WriteLine($"Получено число: {number}");
            //    }
            //}

            //static IEnumerable<int> GenerateNumbers()
            //{
            //    Console.WriteLine("Начинаем генерацию...");
            //    yield return 1;
            //    Console.WriteLine("Пауза...");
            //    yield return 2;
            //    Console.WriteLine("И ещё раз...");
            //    yield return 3;
            //    Console.WriteLine("Готово!");
            //}



            //        Console.WriteLine("Мини-проект: Боевая Арена");

            //        Arena arena = new Arena();
            //        arena.AddUnit(new Warrior("Боромир"));
            //        arena.AddUnit(new Mage("Гендальф"));
            //        arena.AddUnit(new Archer("Леголас"));
            //        arena.StartBattle();
            //    }
            //}

            //delegate int MathOperation(int a, int b);
            //Задание 1  
            //            var student = new { Name = "Иван", Age = 18, Group = "ИСП-233" };
            //            Console.WriteLine($"Студент: {student.Name}, Возраст: {student.Age}, Группа: {student.Group}");

            //            var students = new[]
            //            {
            //    new { Name = "Иван", Age = 18, Group = "ИСП-233" },
            //    new { Name = "Диана", Age = 18, Group = "ИСП-233" },
            //    new { Name = "Вова", Age = 19, Group = "ИСП-233" },
            //    new { Name = "Паша", Age = 18, Group = "ИСП-233" },
            //    new { Name = "Тимофей", Age = 20, Group = "ИСП-233" }
            //};

            //            Console.WriteLine("\nСписок студентов:");
            //            Console.WriteLine("Имя\t\tВозраст\tГруппа");

            //            foreach (var s in students)
            //            {
            //                Console.WriteLine($"{s.Name}\t\t{s.Age}\t{s.Group}");

            //            }

            // Задание 2
            //List<int> numbers = Enumerable.Range(1, 20).ToList();

            //List<int> evenNumbers = numbers.FindAll(n => n % 2 == 0);
            //List<int> multiplesOf3 = numbers.FindAll(n => n % 3 == 0);

            //Console.WriteLine("Чётные числа: " + string.Join(", ", evenNumbers));
            //Console.WriteLine("Числа кратные 3: " + string.Join(", ", multiplesOf3));

            // Задание 3
            //            List<IPrintable> printables = new List<IPrintable>
            //{
            //    new PrintableBook { Title = "Преступление и наказание", Author = "Ф.М. Достоевский" },
            //    new PrintableMagazine { Title = "National Geographic", IssueNumber = 245 },
            //    new PrintableBook { Title = "Мастер и Маргарита", Author = "М.А. Булгаков" },
            //    new PrintableMagazine { Title = "Forbes", IssueNumber = 156 }
            //};
            //            foreach (var printable in printables)
            //            {
            //                printable.PrintInfo();
            //            }


            // Задание 4
            //string[] cities = { "Москва", "Санкт-Петербург", "Казань", "Краснодар", "Новосибирск", "Калининград", "Курск", "Владивосток" };
            //var citiesK = cities.Where(c => c.StartsWith("К"));
            //var citiesSortedByLength = citiesK.OrderBy(c => c.Length);
            //var longCities = cities.Where(c => c.Length > 6);

            //Console.WriteLine("Города на 'К': " + string.Join(", ", citiesK));
            //Console.WriteLine("Города на 'К' (отсорт. по длине): " + string.Join(", ", citiesSortedByLength));
            //Console.WriteLine("Города длиной > 6: " + string.Join(", ", longCities));



            // Задание 5    
            //Console.WriteLine("Ждём данные...");
            //async Task<int> LoadData()
            //{
            //    await Task.Delay(2000);
            //    return 123;
            //}

            //int result = await LoadData();
            //Console.WriteLine($"Данные получены: {result}!");

            // Задание 6
            await Task6_UniversityProject();
            static async Task Task6_UniversityProject()
            {
                List<IPerson> people = new List<IPerson>
    {
        new UniversityStudent { Name = "Анна", Age = 19, Major = "Информатика" },
        new UniversityStudent { Name = "Иван", Age = 21, Major = "Математика" },
        new UniversityTeacher { Name = "Петр Сергеевич", Age = 45, Department = "Информационные технологии" },
        new UniversityStudent { Name = "Мария", Age = 20, Major = "Физика" },
        new UniversityTeacher { Name = "Ольга Ивановна", Age = 38, Department = "Математика" },
        new UniversityStudent { Name = "Алексей", Age = 22, Major = "Информатика" }
    };
                Console.WriteLine("\n1. Студенты старше 20 лет:");
                var studentsOver20 = people.OfType<UniversityStudent>().Where(s => s.Age > 20);
                foreach (var student in studentsOver20)
                {
                    Console.WriteLine($"   - {student.GetDescription()}");
                }
                Console.WriteLine("\n2. Преподаватели кафедры 'Информационные технологии':");
                var itTeachers = people.OfType<UniversityTeacher>().Where(t => t.Department.Contains("Информационные"));
                foreach (var teacher in itTeachers)
                {
                    Console.WriteLine($"   - {teacher.GetDescription()}");
                }

                Console.WriteLine("\n3. Загружаем дополнительных студентов...");
                var loadedStudents = await LoadStudentsAsync();

                var sortedStudents = loadedStudents.OrderBy(s => s.Name);

                Console.WriteLine("Загруженные студенты (отсортировано по имени):");
                foreach (var student in sortedStudents)
                {
                    Console.WriteLine($"   - {student.GetDescription()}");
                }
                Console.WriteLine("\n4. Статистика университета:");
                Console.WriteLine($"   Всего людей: {people.Count}");
                Console.WriteLine($"   Студентов: {people.OfType<UniversityStudent>().Count()}");
                Console.WriteLine($"   Преподавателей: {people.OfType<UniversityTeacher>().Count()}");
                Console.WriteLine($"   Средний возраст студентов: {people.OfType<UniversityStudent>().Average(s => s.Age):F1}");
                Console.WriteLine($"   Средний возраст преподавателей: {people.OfType<UniversityTeacher>().Average(t => t.Age):F1}");
            }
            static async Task<List<UniversityStudent>> LoadStudentsAsync()
            {
                Console.WriteLine("   (Имитация загрузки данных...)");
                await Task.Delay(2500); 

                return new List<UniversityStudent>
    {
        new UniversityStudent { Name = "Денис", Age = 23, Major = "Программирование" },
        new UniversityStudent { Name = "Виктория", Age = 19, Major = "Дизайн" },
        new UniversityStudent { Name = "Артем", Age = 21, Major = "Сети" },
        new UniversityStudent { Name = "Елена", Age = 20, Major = "Базы данных" }
    };
            }

        }
        }
    }
