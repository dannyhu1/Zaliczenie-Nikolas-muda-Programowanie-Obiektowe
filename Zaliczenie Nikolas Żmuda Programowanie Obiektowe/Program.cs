using LibraryApp.Models;
using LibraryApp.Services;

var library = new LibraryService();

bool running = true;

while (running)
{
    Console.WriteLine("\n==== BIBLIOTEKA ====");
    Console.WriteLine("1. Dodaj książkę");
    Console.WriteLine("2. Pokaż książki");
    Console.WriteLine("3. Dodaj użytkownika");
    Console.WriteLine("4. Pokaż użytkowników");
    Console.WriteLine("5. Wypożycz książkę");
    Console.WriteLine("6. Zwróć książkę");
    Console.WriteLine("7. Zapisz dane");
    Console.WriteLine("0. Wyjście");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Tytuł: ");
            var title = Console.ReadLine();
            Console.Write("Autor: ");
            var author = Console.ReadLine();
            library.AddBook(title, author);
            break;

        case "2":
            library.ShowBooks();
            break;

        case "3":
            Console.Write("Imię użytkownika: ");
            var name = Console.ReadLine();
            library.AddUser(name);
            break;

        case "4":
            library.ShowUsers();
            break;

        case "5":
            Console.Write("ID użytkownika: ");
            int uid = int.Parse(Console.ReadLine());
            Console.Write("ID książki: ");
            int bid = int.Parse(Console.ReadLine());
            library.BorrowBook(uid, bid);
            break;

        case "6":
            Console.Write("ID użytkownika: ");
            int uidReturn = int.Parse(Console.ReadLine());
            Console.Write("ID książki: ");
            int bidReturn = int.Parse(Console.ReadLine());
            library.ReturnBook(uidReturn, bidReturn);
            break;

        case "7":
            library.Save();
            break;

        case "0":
            running = false;
            library.Save();
            break;

        default:
            Console.WriteLine("Nieprawidłowy wybór.");
            break;
    }
}
