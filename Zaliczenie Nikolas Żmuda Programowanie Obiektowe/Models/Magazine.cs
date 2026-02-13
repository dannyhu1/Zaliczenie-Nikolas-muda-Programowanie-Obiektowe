namespace LibraryApp.Models;

public class Magazine : LibraryItem
{
    public int IssueNumber { get; set; }

    public Magazine(int id, string title, int issue)
        : base(id, title)
    {
        IssueNumber = issue;
    }

    public override string GetDescription()
    {
        return $"Magazyn: {Title} nr {IssueNumber}";
    }
}
