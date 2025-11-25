public abstract class LibraryItem
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public bool IsAvailable { get; set; }

    protected LibraryItem(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
        IsAvailable = true;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"{Title} ({Author}, {Year}) - {(IsAvailable ? "Доступно" : "Выдано")}");
    }
}

public class Book : LibraryItem
{
    public int Pages { get; set; }
    public string ISBN { get; set; }

    public Book(string title, string author, int year, int pages, string isbn)
        : base(title, author, year)
    {
        Pages = pages;
        ISBN = isbn;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Книга: {Title}, {Pages} стр., ISBN: {ISBN}");
    }
}

public class Magazine : LibraryItem
{
    public int IssueNumber { get; set; }
    public string Frequency { get; set; }

    public Magazine(string title, string author, int year, int issue, string frequency)
        : base(title, author, year)
    {
        IssueNumber = issue;
        Frequency = frequency;
    }
}

public class DVD : LibraryItem
{
    public int Duration { get; set; }
    public string Rating { get; set; }

    public DVD(string title, string author, int year, int duration, string rating)
        : base(title, author, year)
    {
        Duration = duration;
        Rating = rating;
    }
}

public class Audiobook : LibraryItem
{
    public int Duration { get; set; }
    public string Narrator { get; set; }

    public Audiobook(string title, string author, int year, int duration, string narrator)
        : base(title, author, year)
    {
        Duration = duration;
        Narrator = narrator;
    }
}