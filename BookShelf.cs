using System;
using System.Collections.Generic;
using System.IO;

public class BookShelf
{
    private readonly string filePath;

    public BookShelf(string filePath)
    {
        this.filePath = filePath;
    }

    // Write every book to the file, replacing what was there
    public void Save(List<Book> books)
    {
        List<string> lines = new List<string>();

        foreach (Book book in books)
        {
            string line = book.Id + "|" + book.Title + "|" + book.Author + "|" + book.Genre + "|" + book.IsBorrowed;

            lines.Add(line);
        }

        File.WriteAllLines(filePath, lines);
    }

    // Reads from the file is it exists.
    public List<Book> Load()
    {
        List<Book> books = new List<Book>();

        if (!File.Exists(filePath))
        {
            return books;
        }

        string[] lines = File.ReadAllLines(filePath);

        for (int i = 0; i < lines.Length; i++)
        {
            // Skips empty lines
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            string[] parts = lines[i].Split('|');

            // Checks for 5 fields with an int id and True/False for the borrowed status
            if (parts.Length != 5 || !int.TryParse(parts[0], out int id) || !bool.TryParse(parts[4], out bool isBorrowed))
            {
                Console.WriteLine("Skipped invalid line " + (i + 1) + " in " + filePath + ".");
                continue;
            }

            Book book = new Book(id, parts[1], parts[2], parts[3]);

            if (isBorrowed)
            {
                book.Borrow();
            }

            books.Add(book);
        }

        return books;
    }
}