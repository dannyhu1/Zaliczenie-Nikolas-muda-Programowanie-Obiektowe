using LibraryApp.Models;

namespace LibraryApp.Services;

public class LibraryService
{
    private List<Book> books;
    private List<User> users;

    private int nextBookId = 1;
    private int nextUserId = 1;

    public LibraryService()
    {
        books = JsonService.Load<List<Book>>("books.json") ?? new List<Book>();
        users = JsonService.Load<List<User>>("users.json") ?? new List<User>();

        if (books.Any()) nextBookId = books.Max(b => b.Id) + 1;
        if (users.Any()) nextUserId = users.Max(u => u.Id) + 1;
    }

    public void AddBook(string title, string author)
    {
        books.Add(new Book(nextBookId++, title, author));
        Console.WriteLine("Dodano książkę!");
    }

    public void AddUser(string name)
    {
        users.Add(new User(nextUserId++, name));
        Console.WriteLine("Dodano użytkownika!");
    }

    public void ShowBooks()
    {
        foreach (var book in books)
            Console.WriteLine(book.GetDescription());
    }

    public void BorrowBook(int userId, int bookId)
    {
        var user = users.FirstOrDefault(u => u.Id == userId);
        var book = books.FirstOrDefault(b => b.Id == bookId);

        if (user == null || book == null)
        {
            Console.WriteLine("Nie znaleziono danych!");
            return;
        }

        if (!book.IsAvailable)
        {
            Console.WriteLine("Książka już wypożyczona!");
            return;
        }

        book.IsAvailable = false;
        user.Borrow(bookId);

        Console.WriteLine("Wypożyczono książkę!");
    }

    public void Save()
    {
        JsonService.Save("books.json", books);
        JsonService.Save("users.json", users);
        Console.WriteLine("Dane zapisane do JSON!");
    }

    public void ShowUsers()
    {
        if (!users.Any())
        {
            Console.WriteLine("Brak użytkowników.");
            return;
        }

        foreach (var user in users)
        {
            Console.WriteLine($"{user.Id} | {user.Name}");
        }
    }

public void ReturnBook(int userId, int bookId)
    {
        var user = users.FirstOrDefault(u => u.Id == userId);
        var book = books.FirstOrDefault(b => b.Id == bookId);

        if (user == null || book == null)
        {
            Console.WriteLine("Nie znaleziono użytkownika lub książki!");
            return;
        }

        if (!user.BorrowedBooks.Contains(bookId))
        {
            Console.WriteLine("Użytkownik nie ma tej książki!");
            return;
        }

        book.IsAvailable = true;

        
        var borrowedList = user.BorrowedBooks.ToList(); 
        borrowedList.Remove(bookId);

       
        user.Return(bookId);

        Console.WriteLine("Książka została zwrócona!");
    }
}
