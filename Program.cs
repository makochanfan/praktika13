var manager = new Manager("Леонид", 50000, DateTime.Now, 5);
var developer = new Developer("Алексей", 40000, DateTime.Now, "C#");
var director = new Director("Вовчик", 100000, DateTime.Now, 50, "отдел финансов");

manager.Work();
developer.WriteCode();
director.ApproveBudget();
Console.WriteLine("\n");



CheckingAccount checking = new CheckingAccount("CHK001", "Иван Иванов", 1000, 500);
checking.Withdraw(1200); 
checking.GetAccountInfo();


SavingsAccount savings = new SavingsAccount("SAV001", "Петр Петров", 5000, 5.0m);
savings.ApplyInterest(); 
savings.GetAccountInfo();


CreditAccount credit = new CreditAccount("CRD001", "Сергей Сергеев", 10000, DateTime.Now.AddYears(5));
credit.Deposit(3000); 
Console.WriteLine($"Просрочен: {credit.IsOverdue()}");
credit.GetAccountInfo();

Console.WriteLine("\n");


Book book = new Book("алиса в стране чудес", "не помню", 988, 20, "111-123456898987");
book.DisplayInfo();

DVD dvd = new DVD("фильм", "режисер", 1999, 180, "PG-13");
dvd.DisplayInfo();

Console.WriteLine("\n");



VideoCourse video = new VideoCourse("видео", "видео", "видео", 6000000, 20, 720);
video.StartLearning();

TextCourse text = new TextCourse("баобаб", "растение", "иван ", 350, 12, 350);
text.StartLearning();


Console.WriteLine("\n");


Mammal volk = new Mammal("волк", 5, "лес", "заяц", "короткая шерсть", 3);
lion.MakeSound();
lion.Feed();

Bird malinovka = new Bird("малиновка", 3, "малина", "ягоды", 2.1, "полюшко");
eagle.Fly();
