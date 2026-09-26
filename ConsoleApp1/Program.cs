using System;


enum BankAccount
{
    текущий,
    сберегательный 
}

class Program
{
    static void Main()
    {
        BankAccount account = BankAccount.текущий;

        Console.WriteLine(account);
    }
}