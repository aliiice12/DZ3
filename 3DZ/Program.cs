using System;
using System.Collections.Specialized;
using _3DZ.enumm;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#1
            Console.WriteLine("#1");
            int[] numbers = new int[10];
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Число {i + 1}: ");
                string input = Console.ReadLine();
                int.TryParse(input, out numbers[i]);
            }
            for (int l = 0; l < numbers.Length - 1; l++)
            {
                if (numbers[l] >= numbers[l + 1])
                {
                        Console.WriteLine($"Последовательность обрывается на  {l + 1} элементе ");
                        break;
                }  
            }
            Console.WriteLine("Последовательность упорядочена");

            //#2
            Console.WriteLine("#2");
            Console.Write("Введите номер карты:");
            string number = Console.ReadLine();
            int k;

            try
            {
                string[] cards = new string[15];
                cards[6] = "шестёрка";
                cards[7] = "семёрка";
                cards[8] = "восьмёрка";
                cards[9] = "девятка";
                cards[10] = "десятка";
                cards[11] = "валет";
                cards[12] = "дама";
                cards[13] = "король";
                cards[14] = "туз";
                if (int.TryParse(number, out k))
                {
                    if (k < 6 || k > 14) 
                    {
                        throw new IndexOutOfRangeException("Число выходит за рамки номеров карт");//встроенное исключение, которые выходит за рамки массива 

                    }

                    if (k >= 6 && k <= 14) 
                    {
                        Console.WriteLine($"Карат под номером {k} - это {cards[k]}") ;
                    }
                }
                else
                {
                    throw new FormatException("Введите корректное число."); 
                }
            }
            catch (Exception ex) //будет содержать информацию об исключении
            {
                Console.WriteLine(ex.Message ); //содержит сообщение о том, что произошло не так
            }
            finally
            {
                Console.WriteLine("Конец");
            }

            //#3
            Console.WriteLine("#3");
            Console.WriteLine("Введите слово:");
            string word = Console.ReadLine().ToLower();// нижний регистр 
            string[] drinks = { "jabroni", "school counselor", "programmer", "bike gang member", "politician", "rapper" };
            string[] results = { "parton tequlla", "anything with alcohol", "hipster craft beer", "moonshine", "your tax dollars", "cristal" };
            string result = "beer"; // значение по умолчанию
            try
            {
                bool flag = false; // проверка найдётся слово или нет
                for (int i = 0; i < drinks.Length; i++)
                {
                    if (drinks[i] == word)
                    {
                        result = results[i];
                        flag = true;
                        break;
                    }
                    else
                    {
                        flag = false;
                    }
                }
            }
            catch (Exception ex) //будет содержать информацию об исключении
            {
                Console.WriteLine($"Ошибка {ex.Message}"); //содержит сообщение о том, что произошло не так
            }
            finally
            {
                Console.WriteLine(result);
            }

            //#4
            Console.WriteLine("#4");
            Console.WriteLine("Введите число:");

            if (int.TryParse(Console.ReadLine(), out int dayNumber ))
            {
                if (dayNumber > 0 && dayNumber < 8)
                {
                    Enumm.Week day = (Enumm.Week)dayNumber;
                    Console.WriteLine($"День недели: {day}");
                }
                else
                {
                    Console.WriteLine("Ошибка");
                }
            }
            else
            {
                Console.WriteLine("Введено некорректное значение");
            }

            //#5
            Console.WriteLine("#5");
            string[] dolls = { "Hello Kitty", "Barbie doll", "Action Figure", "Teddy Bear", "Barbie doll", "Hello Kitty" };
            int summDolls = 0;
            foreach (string toy in dolls)
            {
                if (toy == "Hello Kitty" || toy == "Barbie doll")
                {
                    summDolls++;
                }
            }
            Console.WriteLine($"Количество кукол в сумке: {summDolls}");
        }
    }
}
