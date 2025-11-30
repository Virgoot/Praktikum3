using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices.Marshalling;

class History
{
    
    public static double[] salaryHistory = new double[6];
    public static string[] months = new string[6];


    public static void Add(double salary, string month)
    {
        salary = Math.Round(salary, 2);

        for (int i = 0; i < months.Length; i++)
        {
            if (string.Equals(months[i], month, StringComparison.OrdinalIgnoreCase))
            {
                salaryHistory[i] = salary; 
                return;
            }
        }

        for (int i = 0; i < months.Length; i++)
        {
            if (string.IsNullOrEmpty(months[i]))
            {
                months[i] = month;
                salaryHistory[i] = salary;
                return;
            }
        }

        for (int i = 0; i < salaryHistory.Length - 1; i++)
        {
            salaryHistory[i] = salaryHistory[i + 1];
            months[i] = months[i + 1];
        }

        salaryHistory[salaryHistory.Length - 1] = salary;
        months[months.Length - 1] = month;
    }


    public static void View()
    {
        Console.WriteLine("[");
        for (int i = 0; i < salaryHistory.Length; i++)
        {
            if (salaryHistory[i] != 0)
                Console.WriteLine($"  {months[i]}: {salaryHistory[i]:F2}");
            else
                Console.WriteLine($"{months[i]}: 0");
        }
        Console.WriteLine("]");
    }
    public static void FindByMonth(string month)
    {
        bool found = false;
        for (int i = 0; i < salaryHistory.Length; i++)
        {
            if (string.Equals(months[i], month, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"  {months[i]}: {salaryHistory[i]:F2}");
                found = true;
                break; 
            }
        }
        if (!found)
        {
            Console.WriteLine("Записи не существует");
        }
    }
    public static void Analyze()
    {
        Console.WriteLine($"Максимальная зарплата: {salaryHistory.Max()}");
        Console.WriteLine($"Минимальная зарплата: {salaryHistory.Min()}");

        double sum = 0;
        int count = 0;

        for (int i = 0; i < salaryHistory.Length; i++)
        {
            if (salaryHistory[i] != 0)
            {
                sum += salaryHistory[i];
                count++;
            }
        }

        double medianSalary = count > 0 ? Math.Round(sum / count, 2) : 0;
        Console.WriteLine($"Средняя зарплата: {medianSalary}");

        double last = 0, prev = 0;
        for (int i = salaryHistory.Length - 1; i >= 0; i--)
        {
            if (salaryHistory[i] != 0)
            {
                if (last == 0)
                    last = salaryHistory[i];
                else
                {
                    prev = salaryHistory[i];
                    break;
                }
            }
        }

        string val;
        if (prev != 0)
        {
            double salaryPercentageChange = Math.Round((last - prev) / prev, 2);
            if (salaryPercentageChange > 0)
                val = "+" + salaryPercentageChange * 100 + " %";
            else if (salaryPercentageChange < 0)
                val = "-" + Math.Abs(salaryPercentageChange * 100) + " %";
            else
                val = "0 %";
        }
        else
        {
            val = "Недостаточно данных";
        }

        Console.WriteLine($"Изменение двух последних зарплат: {val}");
    }
}