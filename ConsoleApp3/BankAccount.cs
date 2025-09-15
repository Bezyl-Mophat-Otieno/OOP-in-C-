namespace ConsoleApp3;

public class BankAccount
{
    public string Owner { get; init; }
    
    public int Balance { get; private set; }

    public BankAccount(string owner, int initial)
    {
        if (initial <= 0) throw new ArgumentException("Kindly provide the initial balance > 0");
        Balance = initial;
        Owner = owner;
    }

    public bool Deposit(int amount)
    {
        if (amount <= 0) throw new ArgumentException("Kindly  provide an amount greater than 0");
        Balance += amount;
        return true;

    }

    public bool Widthraw(int amount)
    {
        if (amount <= 0 || Balance < amount) return false;
        Balance -= amount;
        return true;
        
    }
    
    
}