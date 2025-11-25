
public class Employee
{

    protected string name;
    protected string position;
    protected decimal salary;
    protected DateTime hireDate;

  
    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Значение не может быть пустым");
            }
            else
            {
                name = value;
            }
        }
    }

    public decimal Salary
    {
        get => salary;
        set
        {
            if (value >= 0)
            {
                salary = value;
            }
            else
            {
                throw new ArgumentException("Значение не может быть пустым");
            }
        }
    }

    public Employee(string name, string position, decimal salary, DateTime hireDate)
    {
        Name = name;
        this.position = position;
        Salary = salary;
        this.hireDate = hireDate;
    }

    public virtual void Work()
    {
        Console.WriteLine($"{name} Работает");
    }

   
    public void GetInfo()
    {
        Console.WriteLine($"Сотрудник: {name} \n Должность: {position} \n  Зарплата: {salary}");
    }
}


public class Manager : Employee
{
    private int teamSize;

    public int TeamSize
    {
        get => teamSize;
        set
        {
            if (value >= 0)
            {
                teamSize = value;
            }
            else
            {
                throw new ArgumentException("Значение не может быть пустым");
{

                };
            }
        }
    }

    public Manager(string name, decimal salary, DateTime hireDate, int teamSize)
        : base(name, "Менеджер", salary, hireDate)
    {
        TeamSize = teamSize;
    }

    public override void Work()
    {
        Console.WriteLine($"{name} управляет командой из {teamSize} человек");
    }

    public void ConductMeeting()
    {
        Console.WriteLine($"{name} проводит собрание");
    }
}


public class Developer : Employee
{
    public string ProgrammingLanguage { get; set; }

    public Developer(string name, decimal salary, DateTime hireDate, string language)
        : base(name, "Разработчик", salary, hireDate)
    {
        ProgrammingLanguage = language;
    }

    public override void Work()
    {
        Console.WriteLine($"{name} пишет код на {ProgrammingLanguage}");
    }

    public void WriteCode()
    {
        Console.WriteLine($"{name} разрабатывает новую функциональность");
    }
}

public sealed class Director : Manager  
{
    public string Department { get; set; }

    public Director(string name, decimal salary, DateTime hireDate, int teamSize, string department)
        : base(name, salary, hireDate, teamSize)
    {
        Department = department;
        position = "Директор";  
    }

   
    public sealed override void Work()
    {
        Console.WriteLine($"{name} управляет отделом {Department}");
    }

    public void ApproveBudget()
    {
        Console.WriteLine($"{name} утверждает бюджет отдела {Department}");
    }
}