using libCompEmp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole
{
    public class Menu
    {
        private ApplicationContext _ctx;
        private Repository _repo;
        public Menu()
        {
            // Получаем готовый репозиторий от инициализатора
            _repo = AppContextInitializer.CreateRepository();
            _ctx = _repo.Context;
        }

        public void Run()
        {
            while (true)
            {
                ViewUtils.PrintHeader("Главное меню");
                Console.WriteLine("1. Управление компаниями");
                Console.WriteLine("2. Управление сотрудниками");
                Console.WriteLine("3. Просмотр данных");
                Console.WriteLine("4. Очистка всех данных");
                Console.WriteLine("5. Выход");

                int choice = ConsoleInput.ReadInt("Выберите пункт: ");

                switch (choice)
                {
                    case 1: CompanyMenu(); break;
                    case 2: EmployeeMenu(); break;
                    case 3: ViewUtils.PrintAllData(_ctx); Console.ReadKey(); break;
                    case 4: ClearAll(); break;
                    case 5: return;
                    default:
                        ViewUtils.PrintError("Неверный пункт меню.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void CompanyMenu()
        {
            while (true)
            {
                ViewUtils.PrintHeader("Управление компаниями");
                Console.WriteLine("1. Добавить компанию");
                Console.WriteLine("2. Показать список компаний");
                Console.WriteLine("3. Обновить компанию");
                Console.WriteLine("4. Удалить компанию");
                Console.WriteLine("5. Назад");

                int choice = ConsoleInput.ReadInt("Выберите пункт: ");

                switch (choice)
                {
                    case 1:
                        AddCompany();
                        break;
                    case 2:
                        ShowCompanies();
                        break;
                    case 3:
                        UpdateCompany();
                        break;
                    case 4:
                        DeleteCompany();
                        break;
                    case 5:
                        return;
                    default:
                        ViewUtils.PrintError("Неверный пункт меню.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void EmployeeMenu()
        {
            while (true)
            {
                ViewUtils.PrintHeader("Управление сотрудниками");
                Console.WriteLine("1. Добавить сотрудника");
                Console.WriteLine("2. Показать сотрудников");
                Console.WriteLine("3. Обновить сотрудника");
                Console.WriteLine("4. Удалить сотрудника");
                Console.WriteLine("5. Назад");

                int choice = ConsoleInput.ReadInt("Выберите пункт: ");

                switch (choice)
                {
                    case 1:
                        AddEmployee();
                        break;
                    case 2:
                        ShowEmployees();
                        break;
                    case 3:
                        UpdateEmployee();
                        break;
                    case 4:
                        DeleteEmployee();
                        break;
                    case 5:
                        return;
                    default:
                        ViewUtils.PrintError("Неверный пункт меню.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        //Компании

        private void AddCompany()
        {
            ViewUtils.PrintHeader("Добавление компании");
            string? name = ConsoleInput.ReadString("Введите название компании: ");

            if (string.IsNullOrWhiteSpace(name))
            {
                ViewUtils.PrintError("Название не может быть пустым.");
                Console.ReadKey();
                return;
            }

            var company = _repo.AddCompany(name);
            if (company != null)
                ViewUtils.PrintMessage($"Компания успешно добавлена! ID: {company.Id}");
            else ViewUtils.PrintError("Ошибка создания компании.");
            Console.ReadKey();
        }

        private void ShowCompanies()
        {
            ViewUtils.PrintHeader("Список компаний");
            var companies = _repo.GetCompanies();

            if (!companies.Any())
                ViewUtils.PrintMessage("Список компаний пуст.");
            else
            {
                foreach (var c in companies)
                {
                    ViewUtils.PrintCompanyInfo(c);
                }
            }
            Console.ReadKey();
        }

        private void UpdateCompany()
        {
            ViewUtils.PrintHeader("Обновление компании");
            int id = ConsoleInput.ReadInt("Введите ID компании для обновления: ");
            var existing = _repo.GetCompany(id);

            if (existing == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }

            string? newName = ConsoleInput.ReadString($"Введите новое название (текущее: {existing.Name}): ");
            if (string.IsNullOrWhiteSpace(newName))
            {
                ViewUtils.PrintError("Название не может быть пустым. Обновление отменено.");
                Console.ReadKey();
                return;
            }

            // Создаем временный объект для передачи в репозиторий
            var updatedObj = new Company(newName, existing.Id);
            _repo.UpdateCompany(updatedObj);

            ViewUtils.PrintMessage("Компания успешно обновлена.");
            Console.ReadKey();
        }

        private void DeleteCompany()
        {
            ViewUtils.PrintHeader("Удаление компании");
            int id = ConsoleInput.ReadInt("Введите ID компании для удаления: ");
            var existing = _repo.GetCompany(id);

            if (existing == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }

            if (!ConsoleInput.Confirm($"Вы уверены, что хотите удалить компанию '{existing.Name}'?"))
            {
                ViewUtils.PrintMessage("Удаление отменено.");
                Console.ReadKey();
                return;
            }

            _repo.RemoveCompany(existing);
            ViewUtils.PrintMessage("Компания и все её сотрудники успешно удалены.");
            Console.ReadKey();
        }

        //Сотрудники

        private void AddEmployee()
        {
            ViewUtils.PrintHeader("Добавление сотрудника");
            int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(companyId);

            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }

            string? name = ConsoleInput.ReadString("Введите имя сотрудника: ");
            if (string.IsNullOrWhiteSpace(name))
            {
                ViewUtils.PrintError("Имя не может быть пустым.");
                Console.ReadKey();
                return;
            }

            var emp = _repo.AddEmployee(name, company);
            if (emp != null)
                ViewUtils.PrintMessage($"Сотрудник '{emp.Name}' успешно добавлен в '{company.Name}'. ID: {emp.Id}");
            else ViewUtils.PrintError("Ошибка добавления сотрудника.");
            Console.ReadKey();
        }

        private void ShowEmployees()
        {
            ViewUtils.PrintHeader("Сотрудники компании");
            int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(companyId);

            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }

            var employees = _repo.GetEmployees(company);
            if (!employees.Any())
                ViewUtils.PrintMessage("В этой компании нет сотрудников.");
            else
            {
                foreach (var emp in employees)
                {
                    ViewUtils.PrintEmployeeInfo(emp);
                }
            }
            Console.ReadKey();
        }

        private void UpdateEmployee()
        {
            ViewUtils.PrintHeader("Обновление сотрудника");
            int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(companyId);

            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }

            int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
            var emp = _repo.GetEmployee(empId, companyId);

            if (emp == null)
            {
                ViewUtils.PrintError("Сотрудник не найден.");
                Console.ReadKey();
                return;
            }

            string? newName = ConsoleInput.ReadString($"Введите новое имя (текущее: {emp.Name}): ");
            if (string.IsNullOrWhiteSpace(newName))
            {
                ViewUtils.PrintError("Имя не может быть пустым. Обновление отменено.");
                Console.ReadKey();
                return;
            }

            // Создаем объект для передачи в репозиторий
            var updatedEmp = new Employee(newName, emp.Id, company);
            _repo.UpdateEmployee(updatedEmp, company);

            ViewUtils.PrintMessage("Имя сотрудника успешно обновлено.");
            Console.ReadKey();
        }

        private void DeleteEmployee()
        {
            ViewUtils.PrintHeader("Удаление сотрудника");
            int companyId = ConsoleInput.ReadInt("Введите ID компании: ");
            var company = _repo.GetCompany(companyId);

            if (company == null)
            {
                ViewUtils.PrintError("Компания не найдена.");
                Console.ReadKey();
                return;
            }

            int empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
            var emp = _repo.GetEmployee(empId, companyId);

            if (emp == null)
            {
                ViewUtils.PrintError("Сотрудник не найден.");
                Console.ReadKey();
                return;
            }

            if (!ConsoleInput.Confirm($"Вы уверены, что хотите удалить сотрудника '{emp.Name}'?"))
            {
                ViewUtils.PrintMessage("Удаление отменено.");
                Console.ReadKey();
                return;
            }

            _repo.RemoveEmployee(emp, company);
            ViewUtils.PrintMessage("Сотрудник успешно удален.");
            Console.ReadKey();
        }

        // Очистка всех данных 

        private void ClearAll()
        {
            ViewUtils.PrintHeader("Очистка всех данных");

            if (!ConsoleInput.Confirm("Вы уверены, что хотите УДАЛИТЬ ВСЕ данные?"))
            {
                ViewUtils.PrintMessage("Очистка отменена.");
                Console.ReadKey();
                return;
            }

            _ctx.Companies.Clear();
            ViewUtils.PrintMessage("Все данные успешно очищены.");
            Console.ReadKey();
        }
    }
}
