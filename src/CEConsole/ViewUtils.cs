using libCompEmp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole
{
    public class ViewUtils
    {
        public static void PrintHeader(string title)
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine($"  {title}");
            Console.WriteLine("═══════════════════════════════════════");
        }

        public static void PrintSeparator()
        {
            Console.WriteLine("---------------------------------------");
        }

        public static void PrintMessage(string message)
        {
            Console.WriteLine(message);
        }

        public static void PrintError(string message)
        {
            Console.WriteLine("ОШИБКА: " + message);
        }

        public static void PrintCompanyInfo(Company company)
        {
            Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
        }

        public static void PrintEmployeeInfo(Employee employee)
        {
            string companyName;
            if (employee.Company != null)
                companyName = employee.Company.Name;
            else companyName = "Не привязан";
            Console.WriteLine($"[Emp.ID: {employee.Id}] {employee.Name}  Компания: [{companyName}]");
        }

        // Метод для просмотра всех данных (как в примере вывода из методички)
        public static void PrintAllData(ApplicationContext context)
        {
            PrintHeader("Просмотр данных");
            Console.WriteLine($"Всего компаний: {context.Companies.Count}");

            if (context.Companies.Count == 0)
            {
                PrintMessage("Список компаний пуст.");
                return;
            }

            foreach (var company in context.Companies)
            {
                PrintCompanyInfo(company);
                foreach (var emp in company.Employees)
                {
                    Console.Write("   ");
                    PrintEmployeeInfo(emp);
                }
                PrintSeparator();
            }
        }
    }
}
