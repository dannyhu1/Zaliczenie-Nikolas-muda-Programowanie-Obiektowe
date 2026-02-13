namespace LibraryApp.Models;

public abstract class LibraryItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public bool IsAvailable { get; set; } = true;

    protected LibraryItem() { }

    protected LibraryItem(int id, string title)
    {
        Id = id;
        Title = title;
    }

    public abstract string GetDescription();
}
