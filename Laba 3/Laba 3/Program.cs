using System.Diagnostics;
using System;
using System.Collections.Generic;

class Program
{
    static Random random = new Random();

    static void Main()
    {
        bool exitProg = false;
        while (!exitProg)
        {
            Console.WriteLine("Меню выбора действий:");
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка Массива");
            Console.WriteLine("4. Игра");
            Console.WriteLine("5. Выход");

            int menu = ReadInt("Введите число: ", -1000);
            Console.WriteLine();

            switch (menu)
            {
                case 1:
                    double a = ReadDouble("Введите число a: ", -1000);
                    double b = ReadDouble("Введите число b: ", 0);

                    double result = functionValue(a, b);

                    SuggestionGame(result);
                    break;

                case 2:
                    AboutAuthor();
                    break;

                case 3:
                    int n = ReadInt("Введите длину массива: ", 0);

                    int[] originalArray = CreateArray(n);
                    int[] gnomeArray = CopyArray(originalArray);
                    int[] selectionArray = CopyArray(originalArray);

                    Stopwatch stopwatch = new Stopwatch();

                    stopwatch.Start();
                    GnomeSort(gnomeArray);
                    stopwatch.Stop();
                    double gnomeTime = stopwatch.Elapsed.TotalMilliseconds;

                    stopwatch.Restart();
                    SelectionSort(selectionArray);
                    stopwatch.Stop();
                    double selectionTime = stopwatch.Elapsed.TotalMilliseconds;

                    PrintArray(originalArray, "Исходный массив: ");

                    PrintArray(gnomeArray, "Отсортированный массив методом Гномьей сортировки: ");
                    Console.WriteLine($"Массив был отсортирован за {gnomeTime} мс.");

                    PrintArray(selectionArray, "Отсортированный массив методом Сортировки выбором: ");
                    Console.WriteLine($"Массив был отсортирован за {selectionTime} мс.");

                    if (selectionTime > gnomeTime)
                    {
                        Console.WriteLine($"Гномья сортировка выполнилась быстрее Сортировки выбором на {selectionTime - gnomeTime} мс.");
                    }
                    else if (gnomeTime > selectionTime)
                    {
                        Console.WriteLine($"Сортировка выбором выполнилась быстрее Гномьей сортировки на {gnomeTime - selectionTime} мс.");
                    }
                    else
                    {
                        Console.WriteLine($"Сортировка выбором и Гномья сортировка были выполнены за одно и то же время.");
                    }

                    Console.WriteLine();
                    break;

                case 4:
                    bool playAgain = true;

                    while (playAgain)
                    {
                        PlaySnake();

                        Console.Write("Хотите начать новую игру? (д/н): ");
                        string snakeChoice = Console.ReadLine();

                        while (snakeChoice != "д" && snakeChoice != "Д"
                            && snakeChoice != "н" && snakeChoice != "Н")
                        {
                            Console.Write("Неверно введённый символ, повторите попытку: ");
                            snakeChoice = Console.ReadLine();
                        }

                        if (snakeChoice == "н" || snakeChoice == "Н")
                        {
                            playAgain = false;
                        }

                        Console.WriteLine();
                    }
                    break;

                case 5:
                    exitProg = ExitChoice();
                    break;

                default:
                    Console.WriteLine("Такого пункта в меню нет. Повторите попытку.");
                    Console.WriteLine();
                    break;
            }
        }
    }

    static int ReadInt(string message, int minValue)
    {
        int value;
        Console.Write(message);

        while (!int.TryParse(Console.ReadLine(), out value) || value <= minValue)
        {
            if (value <= minValue)
            {
                Console.Write("Число меньше 0! Пожалуйста, повторите попытку: ");
            }
            else
            {
                Console.Write("Вы ввели не число! Пожалуйста, повторите попытку: ");
            }
        }

        return value;
    }

    static double ReadDouble(string message, double minValue)
    {
        double value;
        Console.Write(message);

        while (!double.TryParse(Console.ReadLine(), out value) || value <= minValue)
        {
            if (value <= minValue)
            {
                Console.Write("Число меньше 0! Пожалуйста, повторите попытку: ");
            }
            else
            {
                Console.Write("Вы ввели не число! Пожалуйста, повторите попытку: ");
            }
        }

        return value;
    }

    static bool ExitChoice()
    {
        bool exit = false;
        Console.Write("Вы уверены, что хотите выйти из программы? (д/н): ");
        string exitChoice = Console.ReadLine();

        while (exitChoice != "д" && exitChoice != "н" && exitChoice != "Д" && exitChoice != "Н")
        {
            Console.Write("Неверно введённый символ. Повторите попытку: ");
            exitChoice = Console.ReadLine();
        }

        if (exitChoice == "д" || exitChoice == "Д")
        {
            Console.WriteLine("Программа завершена.");
            exit = true;
        }

        Console.WriteLine();

        return exit;
    }

    static double functionValue(double a, double b)
    {
        while (b + 2 <= 0 || b <= 0)
        {
            Console.WriteLine("Ошибка: логарифм или корень не определены. Введите данные заново.");
            a = ReadDouble("Введите число a: ", -1000);
            b = ReadDouble("Введите число b: ", 0);
        }

        double logValue = Math.Log(b + 2);
        double root = Math.Sqrt(b);
        double sinValue = Math.Sin(3 * a);
        double powValue = Math.Pow(sinValue, 3);
        double digit1 = -4 * powValue;
        double digit2 = root / logValue;
        double result = digit1 + digit2;

        return result;
    }

    static void SuggestionGame(double result)
    {
        bool exitCount = false;

        for (int count = 0; count < 3 && exitCount == false; count++)
        {
            Console.Write($"У вас осталось {3 - count} попытки. ");

            double suggest = ReadDouble("Предположите результат: ", -1000);

            double roundedResult = Math.Round(result, 2);
            double roundedSuggest = Math.Round(suggest, 2);

            if (roundedResult == roundedSuggest)
            {
                Console.WriteLine("Поздравляем! Вы выиграли!");
                exitCount = true;
            }
            else if (count < 2)
            {
                Console.WriteLine("Неверный ответ!");
            }
            else
            {
                Console.WriteLine("Попытки закончились.");
                Console.WriteLine($"Правильный результат: {result:F2}");
            }

            Console.WriteLine();
        }
    }

    static void AboutAuthor()
    {
        Console.WriteLine("Автор: Курсаков Илья, 6105-090301D");
        Console.WriteLine();
    }

    static int[] CreateArray(int n)
    {
        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            arr[i] = random.Next(-100, 101);
        }

        return arr;
    }

    static int[] CopyArray(int[] arr)
    {
        int[] copy = new int[arr.Length];

        for (int i = 0; i < arr.Length; i++)
        {
            copy[i] = arr[i];
        }

        return copy;
    }

    static void PrintArray(int[] arr, string message)
    {
        Console.WriteLine(message);

        if (arr.Length == 0)
        {
            Console.WriteLine("(пусто)");
            Console.WriteLine();
            return;
        }

        if (arr.Length > 10)
        {
            Console.Write("Массив не может быть выведен на экран, так как длина массива больше 10!");
        }
        else
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                Console.Write(arr[i] + ", ");
            }
            Console.Write(arr[arr.Length - 1]);
        }

        Console.WriteLine();
    }

    private static int[] GnomeSort(int[] arr)
    {
        int i = 1;

        while (i < arr.Length)
        {
            if (i == 0 || arr[i] >= arr[i - 1])
            {
                i++;
            }
            else
            {
                int temp = arr[i];  
                arr[i] = arr[i - 1];
                arr[i - 1] = temp;
                i--;
            }
        }

        return arr;
    }

    static int[] SelectionSort(int[] arr)
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            int minIndex = i;

            for (int j = i + 1; j < arr.Length; j++)
            {
                if (arr[j] < arr[minIndex])
                {
                    minIndex = j;
                }
            }

            int temp = arr[i];
            arr[i] = arr[minIndex];
            arr[minIndex] = temp;
        }

        return arr;
    }

    static void PlaySnake()
    {
        const int size = 20;

        List<(int X, int Y)> snake = new List<(int X, int Y)>();
        snake.Add((10, 10));

        int dx = 1;
        int dy = 0;

        int score = 0;

        (int X, int Y) food = GenerateFood(size, snake);

        bool gameOver = false;
        bool win = false;

        ConsoleKeyInfo key;

        while (!gameOver && !win)
        {
            Console.Clear();
            char[,] field = InitializeField(size, snake, food);
            DisplayField(field, snake, score);

            if (Console.KeyAvailable)
            {
                key = Console.ReadKey(true);

                int newDx = dx, newDy = dy;
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        newDx = -1; newDy = 0;
                        break;
                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
                        newDx = 1; newDy = 0;
                        break;
                    case ConsoleKey.LeftArrow:
                    case ConsoleKey.A:
                        newDx = 0; newDy = -1;
                        break;
                    case ConsoleKey.RightArrow:
                    case ConsoleKey.D:
                        newDx = 0; newDy = 1;
                        break;
                    case ConsoleKey.Escape:
                        Console.WriteLine("Игра прервана.");
                        return;
                }

                if (!(newDx == -dx && newDy == -dy))
                {
                    dx = newDx;
                    dy = newDy;
                }
            }

            var head = snake[0];
            int newX = head.X + dx;
            int newY = head.Y + dy;

            if (newX < 0 || newX >= size || newY < 0 || newY >= size)
            {
                gameOver = true;
                break;
            }

            bool hitSelf = false;
            for (int i = 0; i < snake.Count - 1; i++)
            {
                if (snake[i].X == newX && snake[i].Y == newY)
                {
                    hitSelf = true;
                    break;
                }
            }
            if (hitSelf)
            {
                gameOver = true;
                break;
            }

            snake.Insert(0, (newX, newY));

            if (newX == food.X && newY == food.Y)
            {
                score += 10;

                if (snake.Count == size * size)
                {
                    win = true;
                    break;
                }

                food = GenerateFood(size, snake);
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }

            System.Threading.Thread.Sleep(150);
        }

        Console.Clear();
        char[,] finalField = InitializeField(size, snake, food);
        DisplayField(finalField, snake, score);

        if (win)
        {
            Console.WriteLine("ПОБЕДА! Вы заполнили всё поле!");
        }
        else
        {
            Console.WriteLine("ИГРА ОКОНЧЕНА!");
        }
        Console.WriteLine($"Ваш счёт: {score}");
        Console.WriteLine();
    }

    static char[,] InitializeField(int size, List<(int X, int Y)> snake, (int X, int Y) food)
    {
        char[,] field = new char[size, size];

        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                field[i, j] = ' ';
            }
        }

        if (food.X >= 0 && food.Y >= 0 && food.X < size && food.Y < size)
        {
            field[food.X, food.Y] = '*';
        }

        for (int i = 0; i < snake.Count; i++)
        {
            int x = snake[i].X;
            int y = snake[i].Y;

            if (x >= 0 && x < size && y >= 0 && y < size)
            {
                if (i == 0)
                {
                    field[x, y] = 'O';
                }
                else
                {
                    field[x, y] = 'o';
                }
            }
        }

        return field;
    }

    static (int X, int Y) GenerateFood(int size, List<(int X, int Y)> snake)
    {
        if (snake.Count == size * size)
        {
            return (-1, -1);
        }

        int x = 0;
        int y = 0;
        bool occupied = true;

        while (occupied)
        {
            x = random.Next(0, size);
            y = random.Next(0, size);
            occupied = false;

            for (int i = 0; i < snake.Count; i++)
            {
                if (snake[i].X == x && snake[i].Y == y)
                {
                    occupied = true;
                    break;
                }
            }
        }

        return (x, y);
    }

    static void DisplayField(char[,] field, List<(int X, int Y)> snake, int score)
    {
        int size = field.GetLength(0);

        Console.WriteLine("========== ЗМЕЙКА ==========");
        Console.WriteLine("Очки: " + score);
        Console.WriteLine("Длина змейки: " + snake.Count);
        Console.WriteLine("Управление: стрелки или WASD, Esc - выход");
        Console.WriteLine();

        Console.WriteLine("+" + new string('-', size) + "+");

        for (int i = 0; i < size; i++)
        {
            Console.Write("|");

            for (int j = 0; j < size; j++)
            {
                Console.Write(field[i, j]);
            }

            Console.WriteLine("|");
        }

        Console.WriteLine("+" + new string('-', size) + "+");

        Console.WriteLine("O - Голова змейки");
        Console.WriteLine("o - Тело змейки");
        Console.WriteLine("* - Еда");
    }
}