namespace lec7
{
    //  Book 
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public bool IsAvailable { get; set; }

        public Book(string title, string author, string isbn)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            IsAvailable = true;
        }
    }

    // Library 
    class Library
    {
        private List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine("Book added successfully");
        }

        public Book SearchBook(string keyword)
        {
            foreach (Book book in books)
            {
                if (book.Title.Equals(keyword, StringComparison.OrdinalIgnoreCase) ||
                    book.Author.Equals(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    return book;
                }
            }
            return null;
        }

        public void BorrowBook(string title)
        {
            Book book = SearchBook(title);

            if (book == null)
            {
                Console.WriteLine("Book not found");
            }
            else if (!book.IsAvailable)
            {
                Console.WriteLine("Sorry, this book is already borrowed");
            }
            else
            {
                book.IsAvailable = false;
                Console.WriteLine("Book borrowed successfully");
            }
        }

        public void ReturnBook(string title)
        {
            Book book = SearchBook(title);

            if (book == null)
            {
                Console.WriteLine("Book not found");
            }
            else
            {
                book.IsAvailable = true;
                Console.WriteLine("Book returned successfully");
            }
        }

        public void DisplayBook(string keyword)
        {
            Book book = SearchBook(keyword);

            if (book == null)
            {
                Console.WriteLine("Book not found");
            }
            else
            {
                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Author: {book.Author}");
                Console.WriteLine($"ISBN: {book.ISBN}");
                Console.WriteLine($"Available: {book.IsAvailable}");
            }
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            // Initial books
            library.AddBook(new Book("Clean Code", "Robert C. Martin", "9780132350884"));
            library.AddBook(new Book("The Pragmatic Programmer", "Andrew Hunt & David Thomas", "9780201616224"));
            library.AddBook(new Book("Design Patterns", "Erich Gamma et al.", "9780201633610"));

            while (true)
            {
                Console.WriteLine("\n1. Add Book");
                Console.WriteLine("2. Search Book");
                Console.WriteLine("3. Borrow Book");
                Console.WriteLine("4. Return Book");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter title: ");
                        string title = Console.ReadLine();

                        Console.Write("Enter author: ");
                        string author = Console.ReadLine();

                        Console.Write("Enter ISBN: ");
                        string isbn = Console.ReadLine();

                        library.AddBook(new Book(title, author, isbn));
                        break;

                    case 2:
                        Console.Write("Enter title or author to search: ");
                        string keyword = Console.ReadLine();
                        library.DisplayBook(keyword);
                        break;

                    case 3:
                        Console.Write("Enter title to borrow: ");
                        title = Console.ReadLine();
                        library.BorrowBook(title);
                        break;

                    case 4:
                        Console.Write("Enter title to return: ");
                        title = Console.ReadLine();
                        library.ReturnBook(title);
                        break;

                    case 5:
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}