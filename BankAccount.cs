
public abstract class BankAccount
{
    protected string accountNumber;
    protected decimal balance;
    protected string owner;

    public string AccountNumber
    {
        get => accountNumber;
        set => accountNumber = value;
    }

    public decimal Balance
    {
        get => balance;
        protected set => balance = value;
    }

    public string Owner
    {
        get => owner;
        set => owner = value;
    }

    protected BankAccount(string accountNumber, string owner, decimal initialBalance)
    {
        this.accountNumber = accountNumber;
        this.owner = owner;
        this.balance = initialBalance;
    }

    public virtual void Deposit(decimal amount)
    {
        balance += amount;
    }

    public virtual bool Withdraw(decimal amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            return true;
        }
        return false;
    }

    public virtual void GetAccountInfo()
    {
        Console.WriteLine($"Счет: {accountNumber}, Владелец: {owner}, Баланс: {balance}");
    }
}


public class CheckingAccount : BankAccount
{
    private decimal overdraftLimit;

    public decimal OverdraftLimit
    {
        get => overdraftLimit;
        set => overdraftLimit = value;
    }

    public CheckingAccount(string accountNumber, string owner, decimal initialBalance, decimal overdraftLimit)
        : base(accountNumber, owner, initialBalance)
    {
        this.overdraftLimit = overdraftLimit;
    }

    public override bool Withdraw(decimal amount)
    {
        if (amount <= balance + overdraftLimit)
        {
            balance -= amount;
            return true;
        }
        return false;
    }
}


public class SavingsAccount : BankAccount
{
    private decimal interestRate;

    public decimal InterestRate
    {
        get => interestRate;
        set => interestRate = value;
    }

    public SavingsAccount(string accountNumber, string owner, decimal initialBalance, decimal interestRate)
        : base(accountNumber, owner, initialBalance)
    {
        this.interestRate = interestRate;
    }

    public void ApplyInterest()
    {
        balance += balance * interestRate / 100;
    }
}


public class CreditAccount : BankAccount
{
    private decimal creditLimit;
    private DateTime dueDate;

    public decimal CreditLimit
    {
        get => creditLimit;
        set => creditLimit = value;
    }

    public DateTime DueDate
    {
        get => dueDate;
        set => dueDate = value;
    }

    public CreditAccount(string accountNumber, string owner, decimal creditLimit, DateTime dueDate)
        : base(accountNumber, owner, -creditLimit)
    {
        this.creditLimit = creditLimit;
        this.dueDate = dueDate;
    }

    public bool IsOverdue()
    {
        return DateTime.Now > dueDate;
    }
}