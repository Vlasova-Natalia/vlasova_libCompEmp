using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp.Tests.Tests
{
    public class CompanyTests
    {
        [Fact]
        public void AddCompany_WithoutFactory()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            // Act
            var result = repo.AddCompany("Test");
            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void AddCompany_WithFactory()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            // Act
            var company = repo.AddCompany("Test");
            // Assert
            Assert.NotNull(company);
            Assert.Equal(1, company.Id);
            Assert.Single(context.Companies);
        }

        [Fact]
        public void AddCompanies_WithCorrectIds()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            // Act
            var company1 = repo.AddCompany("A");
            var company2 = repo.AddCompany("B");
            var company3 = repo.AddCompany("C");
            // Assert
            Assert.NotNull(company1);
            Assert.NotNull(company2);
            Assert.NotNull(company3);

            Assert.Equal(1, company1.Id);
            Assert.Equal(2, company2.Id);
            Assert.Equal(3, company3.Id);

            Assert.Equal(3, context.Companies.Count);
        }

        [Fact]
        public void GetCompanies_ReturnsNotEmptyCollection()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            repo.AddCompany("A");
            repo.AddCompany("B");
            // Act
            var companies = repo.GetCompanies();
            // Assert
            Assert.NotEmpty(companies);
            Assert.Equal(2, companies.Count());
        }

        [Fact]
        public void GetCompany_ById()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("Test");
            // Act
            var result = repo.GetCompany(company!.Id);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(company.Id, result.Id);
            Assert.Equal(company.Name, result.Name);
        }

        [Fact]
        public void GetCompany_ByInvalidId()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            // Act
            var result1 = repo.GetCompany(0);
            var result2 = repo.GetCompany(-1);
            // Assert
            Assert.Null(result1);
            Assert.Null(result2);
        }

        [Fact]
        public void UpdateCompany_KeepsId()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("Old Name")!;
            var updateObj = new Company("New Name", company.Id);
            // Act
            var updated = repo.UpdateCompany(updateObj);
            // Assert
            Assert.NotNull(updated);
            Assert.Equal("New Name", updated.Name);
            Assert.Equal(company.Id, updated.Id); // ID остался прежним
        }

        [Fact]
        public void RemoveCompanyAndDisconnectsEmployees()
        {
            // Arrange
            var context = new ApplicationContext();
            var repo = new Repository(context);
            var factory = new CEFactory(repo);
            repo.FactoryRegistration(factory);
            var company = repo.AddCompany("Test")!;
            var emp1 = repo.AddEmployee("Ivan", company)!;
            var emp2 = repo.AddEmployee("Petr", company)!;
            // Act
            repo.RemoveCompany(company);
            // Assert
            Assert.Null(repo.GetCompany(company.Id)); // Компания удалена
            Assert.Null(emp1.Company);
            Assert.Null(emp2.Company); // Связь сотрудников с компанией разорвана
        }
    }
}
