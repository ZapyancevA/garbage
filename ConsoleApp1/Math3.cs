using System;

namespace Math3
{
    public class Calculations
    {
        public double Add(double a, double b)
        {
            return a + b;
        }

        public double Subtract(double a, double b)
        {
            return a - b;
        }

        public double Multiply(double a, double b)
        {
            return a * b;
        }

        public double Square(double a)
        {
            return a * a;
        }

        public double Cube(double a)
        {
            return a * a * a;
        }

        public double Divide(double a, double b)
        {
            //if (b == 0)
            //{
            //    Console.WriteLine("Ошибка: деление на ноль!");
            //    return 0;
            //}
            return a / b;
        }

        public double SquareRoot(double a)
        {
            return Math.Sqrt(a);
        }

        public double CubeRoot(double a)
        {
            return Math.Cbrt(a);
        }

        public double Percentage(double a, double b)
        {
            return (a * b) / 100.0;
        }

        public double Factorial(double a)
        {
            if (a < 0)
            {
                Console.WriteLine("Ошибка: число должно быть неотрицательным!");
                return 0;
            }

            double result = 1;
            for (int i = 1; i <= a; i++)
            {
                result = result * i;
            }
            return result;
        }

        public double Sum(int[] numbers)
        {
            int result = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                result = result + numbers[i];
            }
            return result;
        }

        public double Count(int[] numbers)
        {
            return numbers.Length;
        }

        public double Max(int[] numbers)
        {
            if (numbers.Length == 0) return 0;

            int result = numbers[0];
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > result)
                {
                    result = numbers[i];
                }
            }
            return result;
        }

        public double Min(int[] numbers)
        {
            if (numbers.Length == 0) return 0;

            int result = numbers[0];
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] < result)
                {
                    result = numbers[i];
                }
            }
            return result;
        }

        
        public int[] SortAscending(int[] numbers)
        {
            int[] sorted = new int[numbers.Length];
            for (int i = 0; i < numbers.Length; i++)
            {
                sorted[i] = numbers[i];
            }

            for (int i = 0; i < sorted.Length - 1; i++)
            {
                for (int j = 0; j < sorted.Length - 1 - i; j++)
                {
                    if (sorted[j] > sorted[j + 1])
                    {
                        int temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }
            return sorted;
        }

        
        public int[] SortDescending(int[] numbers)
        {
            int[] sorted = new int[numbers.Length];
            for (int i = 0; i < numbers.Length; i++)
            {
                sorted[i] = numbers[i];
            }

            for (int i = 0; i < sorted.Length - 1; i++)
            {
                for (int j = 0; j < sorted.Length - 1 - i; j++)
                {
                    if (sorted[j] < sorted[j + 1])
                    {
                        int temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }
            return sorted;
        }
    }
}