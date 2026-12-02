using System;

public class Book : LibraryItem
{
    public string Author { get; set; }
    public string Genre { get; set; }
    public bool IsBorrowed { get; private set; }

    public Book(int id, string title, string author, string genre)
        : base(id, title)
    {
        Author = author;
        Genre = genre;
        IsBorrowed = false;
    }

    public void Borrow()
    {
        IsBorrowed = true;
    }

    public void Return()
    {
        IsBorrowed = false;
    }

    public void DisplayInfo()
    {
        Console.WriteLine("Book ID: " + Id);
        Console.WriteLine("Title: " + Title);
        Console.WriteLine("Author: " + Author);
        Console.WriteLine("Genre: " + Genre);
        Console.WriteLine("Status: " + 
            (IsBorrowed ? "Borrowed" : "Available"));
        Console.WriteLine("------------------------------");
    }
}
