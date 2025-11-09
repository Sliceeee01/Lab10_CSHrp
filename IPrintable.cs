namespace lab10.Interfaces
{
    public interface IPrintable
    {
        void PrintInfo();
    }
    public class PrintableBook : IPrintable
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";

        public void PrintInfo()
        {
            Console.WriteLine($"Книга: '{Title}', автор: {Author}");
        }
    }

    public class PrintableMagazine : IPrintable
    {
        public string Title { get; set; } = "";
        public int IssueNumber { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"Журнал: '{Title}', номер: {IssueNumber}");
        }
    }
}