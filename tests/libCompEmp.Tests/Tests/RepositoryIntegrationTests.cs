using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp.Tests.Tests
{
    public class RepositoryIntegrationTests
    {
        [Fact]
        public void FullScenario_ValidatesAllInteractions()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);

            // Act
            var c1 = repo.AddCompany("Company 1")!;
            var c2 = repo.AddCompany("Company 2")!;

            var e1 = repo.AddEmployee("Emp 1", c1)!;
            var e2 = repo.AddEmployee("Emp 2", c1)!;
            var e3 = repo.AddEmployee("Emp 3", c2)!;

            // Assert

            // Компании существуют в контексте
            Assert.Equal(2, context.Companies.Count);
            Assert.Contains(c1, context.Companies);
            Assert.Contains(c2, context.Companies);

            // Сотрудники принадлежат нужным компаниям
            Assert.Equal(c1, e1.Company);
            Assert.Equal(c1, e2.Company);
            Assert.Equal(c2, e3.Company);

            // Проверка коллекций сотрудников компаний
            Assert.Equal(2, c1.Employees.Count);
            Assert.Equal(1, c2.Employees.Count);

            // GetCompany возвращает компании
            Assert.Equal(c1.Id, repo.GetCompany(c1.Id)!.Id);
            Assert.Equal(c2.Id, repo.GetCompany(c2.Id)!.Id);

            // GetEmployee возвращает сотрудников
            Assert.Equal(e1.Id, repo.GetEmployee(e1.Id, c1.Id)!.Id);
            Assert.Equal(e2.Id, repo.GetEmployee(e2.Id, c1.Id)!.Id);
            Assert.Equal(e3.Id, repo.GetEmployee(e3.Id, c2.Id)!.Id);

            // GetEmployees возвращает нужные коллекции
            Assert.Equal(2, repo.GetEmployees(c1).Count());
            Assert.Equal(1, repo.GetEmployees(c2).Count());
        }

        [Fact]
        public void RemoveCompany_DisconnectsEmployees()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("CascadeCompany")!;
            var emp1 = repo.AddEmployee("Employee 1", company)!;
            var emp2 = repo.AddEmployee("Employee 2", company)!;
            // Act
            repo.RemoveCompany(company);
            // Assert
            // Компания удалена из контекста
            Assert.Null(repo.GetCompany(company.Id));

            // Сотрудники больше не находятся через репозиторий
            Assert.Null(repo.GetEmployee(emp1.Id, company.Id));

            // Связь с компанией разорвана (Company == null)
            Assert.Null(emp1.Company);
            Assert.Null(emp2.Company);
        }
    }
}
