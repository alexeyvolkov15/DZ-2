using System;


enum vus
{
    КГУ,
    КАИ,
    КХТИ
}

struct worker
{
    public string name;
    public vus VUS;
}

class Program
{
    static void Main()
    {
        worker worker;

        worker.name = "Алексей";
        worker.VUS = vus.КГУ;

        Console.WriteLine(worker.name);
        Console.WriteLine(worker.VUS);
    }
        }