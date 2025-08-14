class LibraryService
{
    public static List<Book> books = new List<Book>();
    public static List<User> users = new List<User>();

    public static void AddBook(string title, string author)
    {
        Book book = new Book(title, author);
        books.Add(book);
    }

    public static void AddUser(string firstName, string lastName)
    {
        users.Add(new User { FirstName = firstName, LastName = lastName, BorrowedBooks = [] });
    }

    public static void ListBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("No books in the library.");
            return;
        }

        foreach (var book in books)
        {
            Console.WriteLine($"{book.Id}, {book.Title} by {book.Author}. Borrowed: {book.IsBorrowed}");
        }
    }

    public static void ListUsers()
    {
        if (users.Count == 0)
        {
            Console.WriteLine("No users in the library.");
            return;
        }

        foreach (var user in users)
        {
            Console.WriteLine($"{user.Id} - {user.FirstName} {user.LastName}");
            foreach (var book in user.BorrowedBooks)
            {
                Console.WriteLine($"\t{book.Id} - {book.Title} by {book.Author}");
            }
        }
    }

    public static void BorrowBook(int userId, int bookId)
    {
        User userFound = null;
        
        foreach (var user in users)
        {
            if (user.Id == userId)
            {
                userFound = user;
            }
        }

        if (userFound == null)
        {
            Console.WriteLine("No user");
            return;
        }

        foreach (var book in books)
        {
            if (book.Id == bookId)
            {
                book.IsBorrowed = true;
                userFound.BorrowedBooks.Add(book);
            }
        }
    }
}