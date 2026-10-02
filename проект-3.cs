using System;
using System.Threading;

class Program
{

    struct Drinks
            {
                public string namealc;
                public double alcoholPercent;
            }

    struct Student
            {
                public string surname;
                public string name;
                public int id;
                public DateTime dateOfBirth;
                public char alcoholic;
                public double volume;
                public Drinks drink;
            }

    static void Main()
    {
        Console.WriteLine("Выберите номер задания (число от 1 до 6):");
        string task = Console.ReadLine();
        
        
        
        
        
        if (task == "1")
        {
            Console.WriteLine("НОМЕР 1.");
            Console.WriteLine("Максимальное и минимальное значение типов данных");

            Thread.Sleep(2000);

            Console.WriteLine("\nsbyte: " + sbyte.MinValue + " - " + sbyte.MaxValue);
            Console.WriteLine("byte: " + byte.MinValue + " - " + byte.MaxValue);
            Console.WriteLine("short: " + short.MinValue + " - " + short.MaxValue);
            Console.WriteLine("ushort: " + ushort.MinValue + " - " + ushort.MaxValue);
            Console.WriteLine("int: " + int.MinValue + " - " + int.MaxValue);
            Console.WriteLine("uint: " + uint.MinValue + " - " + uint.MaxValue);
            Console.WriteLine("long: " + long.MinValue + " - " + long.MaxValue);
            Console.WriteLine("ulong: " + ulong.MinValue + " - " + ulong.MaxValue);
            Console.WriteLine("float: " + float.MinValue + " - " + float.MaxValue);
            Console.WriteLine("double: " + double.MinValue + " - " + double.MaxValue);
            Console.WriteLine("decimal: " + decimal.MinValue + " - " + decimal.MaxValue);
        }





        else if (task == "2")
        {
            Console.WriteLine("НОМЕР 2.");
            Console.WriteLine("Данные пользователя (имя, город, возраст, пин-код)");

            Thread.Sleep(2000);

            Console.WriteLine("Введите ваше имя: ");
            string name = Console.ReadLine();
            Console.WriteLine("Введите ваш город: ");
            string city = Console.ReadLine();
            Console.WriteLine("Введите ваш возраст: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите ваш пин-код: ");
            int pinCode = int.Parse(Console.ReadLine());

            Thread.Sleep(2000);

            Console.WriteLine("\nДанные пользователя:");
            Console.WriteLine("Имя: " + name);
            Console.WriteLine("Город: " + city);
            Console.WriteLine("Возраст: " + age);
            Console.WriteLine("Пин-код: " + pinCode);
        }





        else if (task == "3")
        {
            Console.WriteLine("НОМЕР 3.");
            Console.WriteLine("Изменение регистра текста");

            Thread.Sleep(2000);

            Console.WriteLine("Введите текст: ");
            string text = Console.ReadLine();

            string result = "";

            foreach (char c in text)
        {
            if (char.IsLower(c))
                result += char.ToUpper(c);
            else if (char.IsUpper(c))
                result += char.ToLower(c);
            else
                result += c;
        }

        Console.WriteLine("\nРезультат: " + result);

        }





        else if (task == "4")
        {
            Console.WriteLine("НОМЕР 4.");
            Console.WriteLine("Количество подстроки в строке");

            Thread.Sleep(2000);

            Console.WriteLine("Введите строку: ");
            string line = Console.ReadLine();
            Console.WriteLine("Введите подстроку: ");
            string halfline = Console.ReadLine();

            int count = 0;
            int index = 0;
            while ((index = line.IndexOf(halfline, index)) != -1)
            {
                count = count + 1;
                index += halfline.Length;
            }
            
            Thread.Sleep(2000);

            Console.WriteLine("\nКоличество подстроки в строке: " + count);
        }





        else if (task == "5")
        {
            Console.WriteLine("НОМЕР 5.");
            Console.WriteLine("Бутылки в дьюти фри");

            Thread.Sleep(2000);

            Console.WriteLine("Введите цену: ");
            int normPrice = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите скидку: ");
            double salePrice = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите стоимость отпуска: ");
            int holidayPrice = int.Parse(Console.ReadLine());

            double saleper1 = normPrice * (salePrice / 100);
            double total = holidayPrice / saleper1;

            Thread.Sleep(2000);

            Console.WriteLine("\nКоличество бутылок для достижения отпуска: " + Math.Round(total));  
        }





        else if (task == "6")
        {
            Console.WriteLine("НОМЕР 6.");
            Console.WriteLine("студенты алкоголики");

            Thread.Sleep(2000);

            double totalVolume = 0;
            double totalAlcohol = 0;

            Drinks beer = new Drinks();
            beer.namealc = "Пиво";
            beer.alcoholPercent = 5;

            Drinks wine = new Drinks();
            wine.namealc = "Вино";
            wine.alcoholPercent = 12;

            Drinks vodka = new Drinks();
            vodka.namealc = "Водка";
            vodka.alcoholPercent = 40;

            Drinks whiskey = new Drinks();
            whiskey.namealc = "Виски";
            whiskey.alcoholPercent = 40;

            Drinks tincture = new Drinks();
            tincture.namealc = "Настойка";
            tincture.alcoholPercent = 25;





            Student student1 = new Student();
            student1.surname = "Иванов";
            student1.name = "Иван";
            student1.id = 111;
            student1.dateOfBirth = new DateTime(2006, 5, 10);
            student1.alcoholic = 'a';
            student1.volume = 5;
            student1.drink = beer;

            Student student2 = new Student();
            student2.surname = "Петров";
            student2.name = "Петр";
            student2.id = 222;
            student2.dateOfBirth = new DateTime(2007, 2, 27);
            student2.alcoholic = 'b';
            student2.volume = 3;
            student2.drink = wine;

            Student student3 = new Student();
            student3.surname = "Сидоров";
            student3.name = "Алексей";
            student3.id = 333;
            student3.dateOfBirth = new DateTime(2008, 9, 2);
            student3.alcoholic = 'c';
            student3.volume = 1;
            student3.drink = vodka;

            Student student4 = new Student();
            student4.surname = "Кузнеов";
            student4.name = "Дмитрий";
            student4.id = 444;
            student4.dateOfBirth = new DateTime(2005, 7, 3);
            student4.alcoholic = 'd';
            student4.volume = 1;
            student4.drink = whiskey;

            Student student5 = new Student();
            student5.surname = "Сммирнов";
            student5.name = "Егор";
            student5.id = 555;
            student5.dateOfBirth = new DateTime(2004, 12, 28);
            student5.alcoholic = 'd';
            student5.volume = 2;
            student5.drink = tincture;



            Student[] group =
            {
                student1, 
                student2,
                student3, 
                student4, 
                student5
            };


            for (int i = 0; i < 5; i++)
            {
            totalVolume += group[i].volume;
            double alcohol = group[i].volume * group[i].drink.alcoholPercent / 100;
            totalAlcohol += alcohol;
            }

            Console.WriteLine("\nИнформация о студентх:");

            Thread.Sleep(2000);

            for (int i = 0; i < 5; i++)
            {
                Student student = group[i];

                double alcoholVolume = student.volume * student.drink.alcoholPercent / 100;

                double volumePercent = student.volume / totalVolume * 100;

                double alcoholPercent = alcoholVolume/ totalAlcohol * 100;

            Thread.Sleep(2000);

            Console.WriteLine("\nФамилия: " + student.surname);
            Console.WriteLine("Имя: " + student.name);
            Console.WriteLine("ID: " + student.id);
            Console.WriteLine("Дата рождения: " + student.dateOfBirth);
            Console.WriteLine("Категория: " + student.alcoholic);
            Console.WriteLine("Напиток: " + student.drink.namealc);
            Console.WriteLine("Крепость: " + student.drink.alcoholPercent + "%");
            Console.WriteLine("Объем: " + student.volume + "л");
            Console.WriteLine("Чистого спирта: " + Math.Round(alcoholVolume, 2) + "л");
            Console.WriteLine("Процент от общего объема жидкости: " + Math.Round(volumePercent, 2) + "%");
            Console.WriteLine("Процент от общего объема алкоголя: " + Math.Round(alcoholPercent) + "%");
            }

            Thread.Sleep(2000);

            Console.WriteLine("\nИТОГИ:");
            Console.WriteLine($"Общий объем жидкости: " + Math.Round(totalVolume, 2) + "л");
            Console.WriteLine($"Общий объем чистого спирта:" + Math.Round(totalAlcohol, 2) + "л");

        }





        else
        {
            Console.WriteLine("Неправильно, выберите число от 1 до 6");
        }





    }
}