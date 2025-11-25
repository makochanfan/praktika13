public abstract class Course
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }

    protected Course(string title, string description, string author, decimal price)
    {
        Title = title;
        Description = description;
        Author = author;
        Price = price;
    }

    public abstract void StartLearning();

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"{Title} - {Author} ({Price} руб)");
    }
}

public class VideoCourse : Course
{
    public int VideoCount { get; set; }
    public int TotalDuration { get; set; }

    public VideoCourse(string title, string description, string author, decimal price, int videos, int duration)
        : base(title, description, author, price)
    {
        VideoCount = videos;
        TotalDuration = duration;
    }

    public override void StartLearning()
    {
        Console.WriteLine($"Запуск видеокурса: {VideoCount} видео, {TotalDuration} минут");
    }
}

public class TextCourse : Course
{
    public int Chapters { get; set; }
    public int TextVolume { get; set; }

    public TextCourse(string title, string description, string author, decimal price, int chapters, int volume)
        : base(title, description, author, price)
    {
        Chapters = chapters;
        TextVolume = volume;
    }

    public override void StartLearning()
    {
        Console.WriteLine($"Чтение текстового курса: {Chapters} глав, {TextVolume} стр.");
    }
}

public class InteractiveCourse : Course
{
    public int Exercises { get; set; }
    public string CheckSystem { get; set; }

    public InteractiveCourse(string title, string description, string author, decimal price, int exercises, string system)
        : base(title, description, author, price)
    {
        Exercises = exercises;
        CheckSystem = system;
    }

    public override void StartLearning()
    {
        Console.WriteLine($"Начало интерактивного курса: {Exercises} упражнений");
    }
}