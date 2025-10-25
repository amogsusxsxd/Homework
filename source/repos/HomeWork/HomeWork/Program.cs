using System;

class SimpleCalculator
{
    static void Main()
    {
        Console.WriteLine("=== ПРОСТОЙ КАЛЬКУЛЯТОР ===");
        Console.WriteLine("Доступные операции:");
        Console.WriteLine("+ - сложение");
        Console.WriteLine("- - вычитание");
        Console.WriteLine("* - умножение");
        Console.WriteLine("/ - деление");
        Console.WriteLine("% - остаток от деления");
        Console.WriteLine("++ - инкремент");
        Console.WriteLine("-- - декремент");
        Console.WriteLine("q - выход");
        Console.WriteLine();

        while (true)
        {
            try
            {
                Console.Write("Выберите операцию (+, -, *, /, %, ++, --, q): ");
                string operation = Console.ReadLine();

                if (operation.ToLower() == "q")
                {
                    Console.WriteLine("Выход из калькулятора. До свидания!");
                    break;
                }

                double result = 0;
                double num1, num2;

                switch (operation)
                {
                    case "++":
                    case "--":

                        Console.Write("Введите число: ");
                        num1 = GetNumberFromUser();
                        result = PerformUnaryOperation(operation, num1);
                        Console.WriteLine($"Результат {operation}{num1} = {result}");
                        break;

                    case "+":
                    case "-":
                    case "*":
                    case "/":
                    case "%":

                        Console.Write("Введите первое число: ");
                        num1 = GetNumberFromUser();
                        Console.Write("Введите второе число: ");
                        num2 = GetNumberFromUser();
                        result = PerformBinaryOperation(operation, num1, num2);
                        Console.WriteLine($"Результат: {num1} {operation} {num2} = {result}");
                        break;

                    default:
                        Console.WriteLine("Ошибка: неизвестная операция!");
                        break;
                }

                Console.WriteLine(new string('-', 40));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.WriteLine(new string('-', 40));
            }
        }
    }

    static double GetNumberFromUser()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if (double.TryParse(input, out double number))
            {
                return number;
            }
            else
            {
                Console.Write("Ошибка ввода! Введите корректное число: ");
            }
        }
    }

    static double PerformBinaryOperation(string operation, double num1, double num2)
    {
        switch (operation)
        {
            case "+":
                return num1 + num2;
            case "-":
                return num1 - num2;
            case "*":
                return num1 * num2;
            case "/":
                if (num2 == 0)
                    throw new DivideByZeroException("Деление на ноль невозможно!");
                return num1 / num2;
            case "%":
                if (num2 == 0)
                    throw new DivideByZeroException("Остаток от деления на ноль невозможен!");
                return num1 % num2;
            default:
                throw new ArgumentException("Неизвестная бинарная операция");
        }
    }

    static double PerformUnaryOperation(string operation, double num)
    {
        switch (operation)
        {
            case "++":
                return num + 1;
            case "--":
                return num - 1;
            default:
                throw new ArgumentException("Неизвестная унарная операция");
        }
    }
}
