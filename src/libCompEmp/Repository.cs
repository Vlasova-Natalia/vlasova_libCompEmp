using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp
{
    public class Repository : IRepository
    {
        private CEFactory? _factory;
        public ApplicationContext Context { get; }

        public Repository(ApplicationContext context)
        {
            if (context is null)
                throw new ArgumentNullException(nameof(context));
            Context = context;
        }

        public void FactoryRegistration(CEFactory factory)
        {
            _factory = factory;
        }

        //Компании
        public Company? AddCompany(string companyName)
        {
            if (_factory == null)
                return null;
            return _factory.CreateCompany(companyName);
        }

        public int AddCompanies(List<Company> companieslist)
        {
            if (companieslist is null)
                throw new ArgumentNullException(nameof(companieslist));
            Context.Companies.Clear();
            foreach (var company in companieslist)
            {
                Context.Companies.Add(company);
            }
            return Context.Companies.Count;
        }

        public Company? UpdateCompany(Company company)
        {
            if (company is null)
                throw new ArgumentNullException(nameof(company));
            if (string.IsNullOrWhiteSpace(company.Name))
                throw new ArgumentException("Название компании не может быть пустым.", nameof(company));
            var existingCompany = GetCompany(company.Id);
            if (existingCompany is null)
                return null;
            existingCompany.Name = company.Name;
            return existingCompany;
        }

        public void RemoveCompany(Company company)
        {
            if (company is null)
                return;
            var existingCompany = GetCompany(company.Id);
            if (existingCompany is null)
                return;
            foreach (var employee in existingCompany.Employees)
            {
                employee.Company = null;
            }
            existingCompany.Employees.Clear();
            Context.Companies.Remove(existingCompany);
        }

        public IEnumerable<Company> GetCompanies()
        {
            return Context.Companies.ToList();
        }

        public Company? GetCompany(int id)
        {
            if (id <= 0)
                return null;
            return Context.Companies.FirstOrDefault(company => company.Id == id);
        }

        //Сотрудники
        public Employee? AddEmployee(string employeeName, Company company)
        {
            if (_factory is null)
                return null;
            if (company is null)
                return null;
            if (string.IsNullOrWhiteSpace(employeeName))
                return null;
            if (GetCompany(company.Id) is null)
                return null;
            return _factory.CreateEmployee(employeeName, company);
        }

        public Employee? AddEmployee(string employeeName, int companyId)
        {
            if (_factory is null)
                return null;
            var company = GetCompany(companyId);
            if (company is null)
                return null;
            return AddEmployee(employeeName, company);
        }

        public int AddEmployees(List<Employee> emplist, Company company)
        {
            if (company is null)
                throw new ArgumentNullException(nameof(company));
            if (emplist is null)
                throw new ArgumentNullException(nameof(emplist));
            company.Employees.Clear();
            foreach (var employee in emplist)
            {
                company.Employees.Add(employee);
            }
            return company.Employees.Count;
        }

        public Employee? UpdateEmployee(Employee employee, Company company)
        {
            if (employee is null)
                throw new ArgumentNullException(nameof(employee));
            if (company is null)
                throw new ArgumentNullException(nameof(company));
            var existingEmployee = GetEmployee(employee.Id, company.Id);
            if (existingEmployee is null)
                return null;
            existingEmployee.Name = employee.Name;
            return existingEmployee;
        }

        public void RemoveEmployee(Employee employee, Company company)
        {
            if (employee is null || company is null)
                return;
            var existingEmployee = company.Employees.FirstOrDefault(e => e.Id == employee.Id);
            if (existingEmployee is not null)
                company.Employees.Remove(existingEmployee);
        }

        public IEnumerable<Employee> GetEmployees(Company company)
        {
            if (company is null)
                return Array.Empty<Employee>();
            return company.Employees.ToList();
        }

        public Employee? GetEmployee(int employeeId, int companyId)
        {
            if (employeeId <= 0 || companyId <= 0)
                return null;
            var company = GetCompany(companyId);
            if (company is null)
                return null;
            return company.Employees.FirstOrDefault(e => e.Id == employeeId);
        }
    }
}
