using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp
{
    public class CEFactory : IDisposable
    {
        private readonly Repository _repo;
        private bool _disposed;

        public CEFactory(Repository repository)
        {
            if (repository == null)
                throw new ArgumentNullException(nameof(repository));
            _repo = repository;
        }

        public Company CreateCompany(string companyName)
        {
            ThrowIfDisposed();
            int newId;
            if (_repo.Context.Companies.Count == 0)
                newId = 1;
            else newId = _repo.Context.Companies.Max(company => company.Id) + 1;

            var company = new Company(companyName, newId);
            _repo.Context.Companies.Add(company);
            return company;
        }

        public Employee? CreateEmployee(string employeeName, int companyId)
        {
            ThrowIfDisposed();
            var company = _repo.GetCompany(companyId);

            if (company is null)
                return null;

            int id;
            if (company.Employees.Count == 0)
                id = 1;
            else id = company.Employees.Max(employee => employee.Id) + 1;

            var employee = new Employee(employeeName, id, company);
            company.Employees.Add(employee);
            return employee;
        }

        public Employee? CreateEmployee(string employeeName, Company company)
        {
            ThrowIfDisposed();
            if (company is null)
                throw new ArgumentNullException(nameof(company));
            return CreateEmployee(employeeName, company.Id);
        }

        public void Dispose()
        {
            if (_disposed) 
                return;
            _disposed = true;
            GC.SuppressFinalize(this);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(CEFactory));
        }
    }
}
