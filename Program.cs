using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
class Program
{
    static string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", 
                                "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };

    static void Main()
    {
            
        
        bool isRunning = true;
        while (isRunning)
        {
            
            PrintMenu();

            if (!int.TryParse(Console.ReadLine(), out int userInput))
            {
                Console.WriteLine("Ошибка: введите число!");
                continue;
            }

            switch (userInput)
            {
                case 1:
                    double salary = EvaluateSalary();
                    break;
                case 2:
                    History.View();
                    break;
                case 3:
                    History.Analyze();
                    break;
                case 4:
                    string searchMonth = ReadMonth();
                    History.FindByMonth(searchMonth);
                    break;
                case 5:
                    isRunning = Exit();
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine("1. Рассчитать зарплату");
        Console.WriteLine("2. Посмотреть историю");
        Console.WriteLine("3. Анализ зарплат");
        Console.WriteLine("4. Поиск зарплаты");
        Console.WriteLine("5. Выход");
        
    }

    static bool Exit()
    {
        Console.WriteLine("Вы уверены? (д/н)");
        string input = Console.ReadLine()?.ToLower();
        
        return input != "д"; 
    }



    static int ParsingInt(string text)
    {
        int result;
        do
        {
            Console.Write($"{text}: ");
        } while (!int.TryParse(Console.ReadLine(), out result));

        return result;
    }

    static double ParsingDouble(string text)
    {
        double result;
        do
        {
            Console.Write($"{text}: ");
        } while (!double.TryParse(Console.ReadLine(), out result));

        return result;
    }


    static void ApplyBonuses(ref double salary, int expirience, int nightWatches, int overworkedHours, int overWorkedHoursPayment)
    {
        if (expirience > 10)
        {
            salary = salary + (0.2 * salary);
        }
        else if (expirience > 5)
        {
            salary = salary + (0.1 * salary);
        }

        double nightWatchesSalary = 0.2 * salary * nightWatches;
        double overworkedHoursSalary = overworkedHours * overWorkedHoursPayment;

        salary = Math.Round(salary + nightWatchesSalary + overworkedHoursSalary, 2);

    }

    static string ReadMonth()
    {
        string input;
        while (true)
        {
            Console.Write("Введите месяц: ");
            input = Console.ReadLine()?.Trim(); 

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Ошибка: ввод не может быть пустым!");
                continue;
            }

            bool isOnlyLetters = true;
            foreach (char c in input)
            {
                if (!char.IsLetter(c))
                {
                    isOnlyLetters = false;
                    break;
                }
            }
            if (!isOnlyLetters)
            {
                Console.WriteLine("Ошибка: используйте только буквы!");
                continue;
            }

            bool exists = false;
            foreach (string m in months)
            {
                if (string.Equals(m, input, StringComparison.OrdinalIgnoreCase))
                {
                    exists = true;
                    input = m; 
                    break;
                }
            }
            if (!exists)
            {
                Console.WriteLine("Ошибка: такого месяца нет!");
                continue;
            }

            return input;
        }
    }


    static void ApplyPenalties(int finesCount, ref double salary)
    {
        if (finesCount > 0)
        {
            salary = salary - (0.15 * salary);
        }
    }

    static double CalculateTax(double taxes)
    {
        return taxes * 100;
    }
    static double EvaluateSalary()
    {
        double salary = ParsingDouble("Зарплата");
        int expirience = ParsingInt("Стаж");
        int totalWorkingDays = ParsingInt("Количество отработанных дней");
        int nightWatches = ParsingInt("Количество ночных смен");
        int overworkedHours = ParsingInt("Количество сверхурочных часов");
        int finesCount = ParsingInt("Количество штрафов");

        const int overWorkedHoursPayment = 300;
        const double taxes = 0.13;

        // Сохраняем исходную зарплату для расчётов
        double baseSalary = salary;

        // Показываем надбавки
        Console.WriteLine($"\nНадбавка за ночные смены = {Math.Round(baseSalary * 0.2 * nightWatches, 2)}");
        Console.WriteLine($"Надбавка за сверхурочные часы = {overWorkedHoursPayment * overworkedHours}");

        
        ApplyBonuses(ref salary, expirience, nightWatches, overworkedHours, overWorkedHoursPayment);
        
        Console.WriteLine($"Зарплата с надбавками: {salary}");

        
        ApplyPenalties(finesCount, ref salary);
        
        if (finesCount > 0)
        {
            Console.WriteLine($"Количество штрафов: {finesCount}, зарплата уменьшена на 15%");
        }
        
        double finalSalary = salary - (salary * taxes);

        Console.WriteLine($"Итоговый процент налога: {taxes * 100}%");
        
        Console.WriteLine($"Итоговая зарплата (после вычета налога): {Math.Round(finalSalary, 2)}\n");

        Console.WriteLine("\n");
        
        
        string month = ReadMonth();
        

        History.Add(finalSalary, month);

        return finalSalary;
    }

}