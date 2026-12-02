using System;
using System.Collections.Generic;

public class Library
{
    private List<Book> books = new List<Book>();

    // Add a new book
    public void AddBook(Book book)
    {
        if (FindBook(book.Id) != null)
        {
            Console.WriteLine("A book with this ID already exists.");
            return;
        }

        books.Add(book);
        Console.WriteLine("Book added successfully!");
    }

    // Display all books
    public void ViewBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("There are no books in the library.");
            return;
        }

        foreach (Book book in books)
        {
            book.DisplayInfo();
        }
    }

    // Find a book by ID
    public Book? FindBook(int id)
    {
        foreach (Book book in books)
        {
            if (book.Id == id)
            {
                return book;
            }
        }

        return null;
    }

    // Search for a book
    public void SearchBook(int id)
    {
        Book? book = FindBook(id);

        if (book != null)
        {
            book.DisplayInfo();
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    // Update book information
    public void UpdateBook(int id, string title,
                           string author, string genre)
    {
        Book? book = FindBook(id);

        if (book != null)
        {
            book.Title = title;
            book.Author = author;
            book.Genre = genre;

            Console.WriteLine("Book updated successfully!");
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    // Delete a book
    public void DeleteBook(int id)
    {
        Book? book = FindBook(id);

        if (book != null)
        {
            books.Remove(book);
            Console.WriteLine("Book deleted successfully!");
        }
        else
        {
            Console.WriteLine("Book not found.");
        }
    }

    // Borrow a book
    public void BorrowBook(int id)
    {
        Book? book = FindBook(id);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
        }
        else if (book.IsBorrowed)
        {
            Console.WriteLine("This book is already borrowed.");
        }
        else
        {
            book.Borrow();
            Console.WriteLine("Book borrowed successfully!");
        }
    }

    // Return a book
    public void ReturnBook(int id)
    {
        Book? book = FindBook(id);

        if (book == null)
        {
            Console.WriteLine("Book not found.");
        }
        else if (!book.IsBorrowed)
        {
            Console.WriteLine("This book has not been borrowed.");
        }
        else
        {
            book.Return();
            Console.WriteLine("Book returned successfully!");
        }
    }
}
