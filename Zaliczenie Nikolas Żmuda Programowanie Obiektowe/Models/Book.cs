namespace LibraryApp.Models;

public class Book : LibraryItem
{
    public string Author { get; set; }

    public Book() { }

    public Book(int id, string title, string author)
        : base(id, title)
    {
        Author = author;
    }

    public override string GetDescription()
    {
        string status = IsAvailable ? "Dostępna" : "Wypożyczona";
        return $"{Id} | {Title} | {Author} | {status}";
    }
}
