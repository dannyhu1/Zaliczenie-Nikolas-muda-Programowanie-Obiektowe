
namespace LibraryApp.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }

    private List<int> borrowedBooks = new();

    public IReadOnlyList<int> BorrowedBooks => borrowedBooks;

    public User() { }

    public User(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void Borrow(int bookId)
    {
        borrowedBooks.Add(bookId);
    }

    // Zmiana nazwy metody, aby nie kolidowała z return
    public void ReturnBookByUser(int bookId)
    {
        borrowedBooks.Remove(bookId);
    }

    internal void Return(int bookId)
    {
        throw new NotImplementedException();
    }
}
