
class Program
{
    static void Main(string[] args)
    {

        while (true)
        {
            string menu = "\n1. Добавить книгу\n" +
                          "2. Зарегистрировать читателя\n" +
                          "3. Показать все книги\n" +
                          "4. Показать всех читателей\n" +
                          "5. Взять книгу\n" +
                          "6. Выход\n";

            Console.WriteLine(menu);

            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    Console.Write("Введите название: ");
                    string? title = Console.ReadLine();
                    Console.Write("Введите автора: ");
                    string? author = Console.ReadLine();
                    LibraryService.AddBook(title, author);
                    break;
                case "2":
                    Console.Write("Введите имя: ");
                    string? firstName = Console.ReadLine();
                    Console.Write("Введите фамилию: ");
                    string? lastName = Console.ReadLine();
                    LibraryService.AddUser(firstName, lastName);
                    break;
                case "3":
                    LibraryService.ListBooks();
                    break;
                case "4":
                    LibraryService.ListUsers();
                    break;
                case "5":
                    Console.Write("Введите ID читателя: ");
                    int userId = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Введите ID книги: ");
                    int bookId = Convert.ToInt32(Console.ReadLine());
                    LibraryService.BorrowBook(userId, bookId);
                    break;
                case "6":
                    return;
                default:
                    break;
            }
        }
    }
}