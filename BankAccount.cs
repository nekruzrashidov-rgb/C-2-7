namespace Main;

public class BankAccount
{
    public int AccountId { get; set; }
    public decimal _balance { get; set; }
    public string OwnerName { get; set; } = "";
    public bool _aisFrozen { get; set; }

    public BankAccount(int accountId, decimal balance, string ownerName)
    {
        AccountId = accountId;
        _balance = balance;
        OwnerName = ownerName;
    }

       public void Deposit(decimal amount)
    {
        if (amount <= 0 )
        {
            Console.WriteLine("Amount must be greater 0!");
            return;
        }

        if (_aisFrozen)
        {
        Console.WriteLine("Account is closed!");
        return;
        }
        _balance += amount;
        Console.WriteLine("Deposit successful!");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount must be greater 0!");
            return;
        }

        if (_aisFrozen)
        {
            Console.WriteLine("Account is frozen!");
            return;
        }

        if (amount > _balance)
        {
            Console.WriteLine("Mablagh kifoya nest!");
            return;
        }

        _balance -= amount;
        Console.WriteLine("Withdraw successful!");
    }

    public void FreezeAccount()
    {
        _aisFrozen = true;
        Console.WriteLine("Account frozen!");
    }

    public void UnfreezeAccount()
    {
        _aisFrozen = false;
        Console.WriteLine("Account unfrozen!");
    }

}
