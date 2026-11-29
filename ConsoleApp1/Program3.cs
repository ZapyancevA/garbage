using System;
using Math3;

namespace ConsoleCalculator
{
    class Program3
    {
        static void Main(string[] args)
        {
            Calculations calc = new Calculations(); 

            while (true)
            {
                Console.Clear();
                Console.Write("Выберите операцию:\n1 Сложение (+)\n2 Вычитание (-)\n3 Умножение (*)\n4 Деление (/)\n5 Возведение степень 2\n6 Возведения степень 3\n7 Квадратный корень\n8 Кубический корень\n9 Процент от числа\n10 Факториал\n11 Сумма массива\n12 Количество элементов в массиве\n13 Максимум в массиве\n14 Минимум в массиве\n15 Сортировка массива по возрастанию (от мин к макс)\n16 Сортировка массива по убыванию (от макс к мин)\n17 Выход\nВаш выбор (1-17): ");

                string choice = Console.ReadLine();

                if (choice == "17")
                {
                    Console.WriteLine("До свидания!");
                    break;
                }

                double num1 = 0;
                double num2 = 0;
                int[] arrayNumbers = null;

                
                if (choice is "11" or "12" or "13" or "14" or "15" or "16")
                {
                    Console.Write("Введите элементы массива через пробел: ");
                    string input = Console.ReadLine();

                    string[] tokens = input.Split(' ');
                    
                   
                    int count = 0;
                    for (int i = 0; i < tokens.Length; i++)
                    {
                        if (tokens[i] != "")
                        {
                            count++;
                        }
                    }

                    arrayNumbers = new int[count];
                    int index = 0;
                    for (int i = 0; i < tokens.Length; i++)
                    {
                        if (tokens[i] != "")
                        {
                            arrayNumbers[index] = int.Parse(tokens[i]);
                            index++;
                        }
                    }
                }
                else
                {
                    Console.Write("Введите первое число: ");
                    num1 = double.Parse(Console.ReadLine());

                    if (choice is "1" or "2" or "3" or "4" or "9")
                    {
                        Console.Write("Введите второе число: ");
                        num2 = double.Parse(Console.ReadLine());
                    }
                }

                double result = 0;
                int[] resultArray = null;
                string operationSign = "";

                switch (choice)
                {
                    case "1":
                        result = calc.Add(num1, num2);
                        operationSign = "+";
                        break;
                    case "2":
                        result = calc.Subtract(num1, num2);
                        operationSign = "-";
                        break;
                    case "3":
                        result = calc.Multiply(num1, num2);
                        operationSign = "*";
                        break;
                    case "4":
                        result = calc.Divide(num1, num2);
                        operationSign = "/";
                        break;
                    case "5":
                        result = calc.Square(num1);
                        operationSign = "**2";
                        break;
                    case "6":
                        result = calc.Cube(num1);
                        operationSign = "**3";
                        break;
                    case "7":
                        result = calc.SquareRoot(num1);
                        operationSign = "корень";
                        break;
                    case "8":
                        result = calc.CubeRoot(num1); 
                        operationSign = "корень куб.";
                        break;
                    case "9":
                        result = calc.Percentage(num1, num2);
                        operationSign = "%";
                        break;
                    case "10":
                        result = calc.Factorial(num1);
                        operationSign = "!";
                        break;
                    case "11":
                        result = calc.Sum(arrayNumbers);
                        operationSign = "сумма массива";
                        break;
                    case "12":
                        result = calc.Count(arrayNumbers);
                        operationSign = "размер массива";
                        break;
                    case "13":
                        result = calc.Max(arrayNumbers);
                        operationSign = "макс массива";
                        break;
                    case "14":
                        result = calc.Min(arrayNumbers);
                        operationSign = "мин массива";
                        break;
                    case "15":
                        resultArray = calc.SortAscending(arrayNumbers);
                        operationSign = "сортировка по возрастанию";
                        break;
                    case "16":
                        resultArray = calc.SortDescending(arrayNumbers);
                        operationSign = "сортировка по убыванию";
                        break;
                }

                if (choice is "15" or "16")
                {
                    Console.Write($"\nРезультат ({operationSign}): ");
                    for (int i = 0; i < resultArray.Length; i++)
                    {
                        Console.Write(resultArray[i] + " ");
                    }
                    Console.WriteLine();
                }
                else if (choice is "11" or "12" or "13" or "14")
                {
                    Console.WriteLine($"\nРезультат ({operationSign}): {result}");
                }
                else
                {
                    Console.WriteLine($"\nРезультат: {num1} {operationSign} {num2} = {result}");
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
    }
}