🧾 Домашнее задание: "Система управления библиотекой" (Library Management System)
🎯 Цель:
Применить ООП-концепции: инкапсуляция, взаимодействие между объектами, коллекции, базовые CRUD-операции через консоль.

📦 Условия задачи:
Реализуй консольное приложение для управления библиотекой. Система должна позволять:

1. Добавлять книги
2. Регистрировать читателей
3. Давать книги читателям и возвращать их
4. Смотреть список доступных/выданных книг
5. Смотреть книги, выданные конкретному читателю

🔧 Структура классов:

📚 Book.cs

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public bool IsBorrowed { get; set; }
}
```

👤Reader.cs

```csharp
public class Reader
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public List<Book> BorrowedBooks { get; set; } = new List<Book>();

    public void BorrowBook(Book book)
    {
        if (!book.IsBorrowed)
        {
            book.IsBorrowed = true;
            BorrowedBooks.Add(book);
        }
    }

    public void ReturnBook(Book book)
    {
        if (BorrowedBooks.Contains(book))
        {
            book.IsBorrowed = false;
            BorrowedBooks.Remove(book);
        }
    }
}
```


🏛️ Library.cs
```csharp
public class Library
{
    public List<Book> Books { get; set; } = new();
    public List<Reader> Readers { get; set; } = new();

    public void AddBook(Book book) { ... }
    public void RegisterReader(Reader reader) { ... }
    public void ShowAllBooks() { ... }
    public void ShowAvailableBooks() { ... }
    public void ShowReaderBooks(int readerId) { ... }
    public void LendBook(int bookId, int readerId) { ... }
    public void ReturnBook(int bookId, int readerId) { ... }
}
```

🖥️ Пример меню:

```markdown
1. Добавить книгу
2. Зарегистрировать читателя
3. Показать все книги
4. Показать доступные книги
5. Выдать книгу читателю
6. Принять книгу обратно
7. Показать книги конкретного читателя
8. Выход
```

✅ Пример взаимодействия:
```markdown
1. Добавить книгу
Введите название: Война и мир
Введите автора: Лев Толстой

2. Зарегистрировать читателя
Введите ФИО: Иванов Иван

5. Выдать книгу
ID книги: 1
ID читателя: 1

7. Показать книги читателя
Иванов Иван:
[1] Война и мир
```

✨ Усложнение (по желанию):
- Уникальные ID через автоинкремент
- Сохранение в файл и загрузка
- Уведомление, если книга уже выдана