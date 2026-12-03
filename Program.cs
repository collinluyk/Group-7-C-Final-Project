using System;

public class Program
{
    public static void Main(string[] args)
    {
        Library library = new Library();
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine("     LIBRARY MANAGEMENT SYSTEM");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Add a Book");
            Console.WriteLine("2. View All Books");
            Console.WriteLine("3. Search for a Book");
            Console.WriteLine("4. Update a Book");
            Console.WriteLine("5. Delete a Book");
            Console.WriteLine("6. Borrow a Book");
            Console.WriteLine("7. Return a Book");
            Console.WriteLine("8. Exit");
            Console.WriteLine("====================================");

            try
            {
                Console.Write("Enter your choice: ");
                int choice = int.Parse(Console.ReadLine() ?? "");

                switch (choice)
                {
                    case 1:
                        int id = ReadId();

                        string title = ReadText("Enter book title: ");
                        string author = ReadText("Enter author: ");
                        string genre = ReadText("Enter genre: ");

                        Book book = new Book(id, title, author, genre);
                        library.AddBook(book);
                        break;

                    case 2:
                        library.ViewBooks();
                        break;

                    case 3:
                        library.SearchBook(ReadId());
                        break;

                    case 4:
                        int updateId = ReadId();

                        if (library.FindBook(updateId) == null)
                        {
                            Console.WriteLine("Book not found.");
                            break;
                        }

                        string newTitle = ReadText("Enter new title: ");
                        string newAuthor = ReadText("Enter new author: ");
                        string newGenre = ReadText("Enter new genre: ");

                        library.UpdateBook(updateId, newTitle,
                                           newAuthor, newGenre);
                        break;

                    case 5:
                        library.DeleteBook(ReadId());
                        break;

                    case 6:
                        library.BorrowBook(ReadId());
                        break;

                    case 7:
                        library.ReturnBook(ReadId());
                        break;

                    case 8:
                        running = false;
                        Console.WriteLine("Thank you for using the library!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Select 1-8.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter a number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("The number entered is too large or small.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            if (running)
            {
                Console.WriteLine();
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    // Read and validate a book ID
    public static int ReadId()
    {
        Console.Write("Enter book ID: ");
        int id = int.Parse(Console.ReadLine() ?? "");

        if (id <= 0)
        {
            throw new ArgumentException("Book ID must be positive.");
        }

        return id;
    }

    // Read and validate text input
    public static string ReadText(string message)
    {
        Console.Write(message);
        string input = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException("Input cannot be empty.");
        }

        if (input.Contains('|'))
        {
            throw new ArgumentException("Input cannot contain '|'.");
        }

        return input.Trim();
    }
}
