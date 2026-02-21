namespace COMP003A.Assignment6;

/* Models a book, tracking completion status */
public class Book
{
    public string Title;
    public int PageCount;
    public bool Complete;
    
    /* Class constructor */
    public Book(string title, int pageCount, bool complete)
    {
        Title = title;
        PageCount = pageCount;
        Complete = complete;
    }

    /* Display in human-readable format */
    public string Format()
    {
        return $"Title={Title}, Pages={PageCount}, Completed={Complete}";
    }

    /* Update completion status (toggle between true/false) */
    public void Update()
    {
        Complete = !Complete;
    }
}