using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp.Tests.Tests
{
    public class EmployeeTests
    {
        [Fact]
        public void AddEmployee_WithoutFactory()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var company = new Company("C", 1);
            context.Companies.Add(company);
            // Act
            var result = repo.AddEmployee("Ivan", company);
            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void AddEmployee_ByCompanyObject()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("C")!;
            // Act
            var employee = repo.AddEmployee("Ivan", company);
            // Assert
            Assert.NotNull(employee);
            Assert.Equal(company.Id, employee.CompanyId);
            Assert.Equal(company, employee.Company); // Ссылка на компанию
            Assert.Contains(employee, company.Employees); // Добавлен в коллекцию компании
        }

        [Fact]
        public void AddEmployee_ByCompanyId()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("C")!;
            // Act
            var employee = repo.AddEmployee("Petrov", company.Id);
            // Assert
            Assert.NotNull(employee);
            Assert.Equal(company.Id, employee.CompanyId);
            Assert.Equal(company, employee.Company);
            Assert.Contains(employee, company.Employees);
        }

        [Fact]
        public void AddMultipleEmployees()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("C")!;
            // Act
            var emp1 = repo.AddEmployee("Ivan", company)!;
            var emp2 = repo.AddEmployee("Petr", company)!;
            // Assert
            Assert.Equal(1, emp1.Id);
            Assert.Equal(2, emp2.Id);
        }

        [Fact]
        public void GetEmployees_ReturnsCorrectCount()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("C")!;
            repo.AddEmployee("E1", company);
            repo.AddEmployee("E2", company);
            // Act
            var employees = repo.GetEmployees(company);
            // Assert
            Assert.Equal(2, employees.Count());
        }

        [Fact]
        public void GetEmployee_ById()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("C")!;
            var emp = repo.AddEmployee("Ivan", company)!;
            // Act
            var result = repo.GetEmployee(emp.Id, company.Id);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(emp.Id, result.Id);
        }

        [Fact]
        public void GetEmployee_ByInvalidId()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("C")!;
            var emp = repo.AddEmployee("Ivan", company)!;
            // Act
            var result1 = repo.GetEmployee(0, company.Id);
            var result2 = repo.GetEmployee(emp.Id, 0);
            var result3 = repo.GetEmployee(-1, -1);
            // Assert
            Assert.Null(result1);
            Assert.Null(result2);
            Assert.Null(result3);
        }

        [Fact]
        public void UpdateEmployee_KeepsId()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("C")!;
            var emp = repo.AddEmployee("Old Name", company)!;
            var updateObj = new Employee("New Name", emp.Id, company);
            // Act
            var updated = repo.UpdateEmployee(updateObj, company);
            // Assert
            Assert.NotNull(updated);
            Assert.Equal("New Name", updated.Name);
            Assert.Equal(emp.Id, updated.Id);
        }

        [Fact]
        public void RemoveEmployeeFromCompanyCollection()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("C")!;
            var emp = repo.AddEmployee("Ivan", company)!;
            // Act
            repo.RemoveEmployee(emp, company);
            // Assert
            Assert.DoesNotContain(emp, company.Employees);
        }
    }
}
