class BankAccount
{
    public int AccountNumber { get; set; }
    public int Balance { get; set; }
    public AccountType Type { get; set; }

    public BankAccount(int accountN, int balance, AccountType accountType)
    {
        AccountNumber = accountN;
        Balance = balance;
        Type = accountType;
    }

    public void Withdraw(decimal amount)
    {
        try
        {
            if (amount > Balance)
            {
                System.Console.WriteLine("Withdrawal successful");
            }
            else
            {
                System.Console.WriteLine("Insufficient funds");
            }
        }
        catch
        {

            System.Console.WriteLine("Insufficient funds");
        }
    }
}