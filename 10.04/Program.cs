using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Program
{
    static void Main(string[] args)
    {
        int showHelp = 0;

        if (args.Length == 0)
        {
            showHelp = 1;
        }

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "sos")
            {
                showHelp = 1;
            }
        }

        if (showHelp == 1)
        {
            Console.WriteLine("Напишите в командную строку любой математический пример.");
        }

        if (showHelp == 0)
        {
            string input = string.Empty;

            for (int i = 0; i < args.Length; i++)
            {
                input = $"{input}{args[i]}";
            }

            string pattern = "0123456789.,+-*/^";
            string clean = string.Empty;

            for (int i = 0; i < input.Length; i++)
            {
                if (pattern.Contains(input[i]))
                {
                    clean = $"{clean}{input[i]}";
                }
            }

            Console.WriteLine("Вычисления...");
            Console.WriteLine(clean);

            List<double> nums = new List<double>();
            List<char> ops = new List<char>();

            string numbersPattern = "0123456789.,";
            string tempNum = string.Empty;

            for (int i = 0; i < clean.Length; i++)
            {
                int isNum = 0;

                if (numbersPattern.Contains(clean[i]))
                {
                    isNum = 1;

                    if (clean[i] == '.')
                    {
                        tempNum = $"{tempNum},";
                    }
                    if (clean[i] != '.')
                    {
                        tempNum = $"{tempNum}{clean[i]}";
                    }
                }

                if (isNum == 0)
                {
                    if (tempNum != string.Empty)
                    {
                        nums.Add(double.Parse(tempNum));
                        tempNum = string.Empty;
                    }

                    string opsPattern = "+-*/^";
                    if (opsPattern.Contains(clean[i]))
                    {
                        ops.Add(clean[i]);
                    }
                }
            }

            if (tempNum != string.Empty)
            {
                nums.Add(double.Parse(tempNum));
            }

            if (nums.Count > 0)
            {
                double result = nums[0];

                for (int i = 0; i < ops.Count; i++)
                {
                    if (ops[i] == '+') result = result + nums[i + 1];
                    if (ops[i] == '-') result = result - nums[i + 1];
                    if (ops[i] == '*') result = result * nums[i + 1];
                    if (ops[i] == '/') result = result / nums[i + 1];

                    if (ops[i] == '^')
                    {
                        double baseNum = result;
                        result = 1;
                        double power = nums[i + 1];

                        if (power > 0)
                        {
                            for (int k = 0; k < power; k++)
                            {
                                result = result * baseNum;
                            }
                        }
                        if (power < 0)
                        {
                            for (int k = 0; k < (power * -1); k++)
                            {
                                result = result * baseNum;
                            }
                            result = 1 / result;
                        }
                    }
                }

                Console.WriteLine("Результат: ");
                Console.WriteLine(result);
            }
        }
    }
}