using System;


enum BankAccountType
{
    текущий,
    сберегательный
}

struct BankAccount
{
    public int number;
    public BankAccountType type;
    public double balance;
}

class Program
{
    static void Main()
    {
        BankAccount account;

        account.number = 123456;
        account.type = BankAccountType.текущий;
        account.balance = 1000000.00;

        Console.WriteLine(account.number);
        Console.WriteLine(account.type);
        Console.WriteLine(account.balance);
    }
        }