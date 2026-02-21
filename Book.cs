namespace COMP003A.Assignment6;

public class Book
{
    public string Title;
    public int PageCount;
    public bool Complete;
    
    public Book(string title, int pageCount, bool complete)
    {
        Title = title;
        PageCount = pageCount;
        Complete = complete;
    }
}