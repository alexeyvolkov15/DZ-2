using System;

enum BankAccount
{
    Текущий,
    Сберегательный
}

class Program
{
    static void Main()
    {
        BankAccount account = BankAccount.Текущий;

        Console.WriteLine(account);
    }
}