using EF_C4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_C4.Services
{
    public interface ICompanyService
    {


        IEnumerable<string> GetEmployeeNames();
        IEnumerable<Employee> GetEmployeesOlderThan30();
        IEnumerable<Employee> GetEmployeesSortedByAge();
        IEnumerable<Employee> GetDevelopers();
        IEnumerable<string> GetEmployeeCompanyPairs();
        IEnumerable<string> GetCompanyEmployeeCount();
        IEnumerable<Employee> GetEmployeesFromGoogle();
        IEnumerable<Company> GetCompaniesWithEmployeesOlderThan35();
        IEnumerable<string> GetEmployeeCompanyPosition();
        IEnumerable<Employee> GetEmployeesByCompanyName(string name);
        IEnumerable<Company> GetCompaniesWithSoftwareEngineer();
        IEnumerable<string> GetCompanyAverageAge();
        IEnumerable<Company> GetCompaniesWithEmployeesOlderThan25();
        IEnumerable<Employee> GetEmployeesWithoutCompany();
        IEnumerable<Company> GetCompaniesWithoutEmployees();
        IEnumerable<string> GetEmployeesWithBirthDate();
        IEnumerable<Employee> GetEmployeesFromCompaniesStartingWithA();
        IEnumerable<string> GetEmployeeCountByCompany();
        IEnumerable<string> GetOldestEmployeeByCompany();
        IEnumerable<string> GetYoungestEmployeeByCompany();
        Company GetCompanyWithMostEmployees();
        Company GetCompanyWithHighestAverageAge();
        IEnumerable<string> GetCompanyAgeStats();
        IEnumerable<Company> GetCompaniesWithAverageAgeAbove30();
        IEnumerable<Employee> GetEmployeesAboveCompanyAverage();
        IEnumerable<Employee> GetTop3OldestPerCompany();
        IEnumerable<string> GetOldestEmployeeNamesPerCompany();
        IEnumerable<Employee> GetEmployeesSameCompanyAsJohn();
        IEnumerable<Company> GetCompaniesWithSameAgeEmployees();
        IEnumerable<Employee> GetEmployeesWithSamePositionInCompany();
        IEnumerable<string> GetDistinctPositionsCount();
        IEnumerable<Company> GetCompaniesWhereAllAbove25();
        IEnumerable<Company> GetCompaniesWithUnder18();
        IEnumerable<Employee> GetEmployeesFromBigCompanies();
        IEnumerable<string> GetEmployeesFromCompaniesMoreThan2();
        IEnumerable<Employee> GetEmployeesFromCompaniesAvgAbove30();
        IEnumerable<Company> GetAllCompaniesLeftJoin();
        IEnumerable<string> GetCompanyEmployeeOrNone();
        IEnumerable<Company> GetCompaniesWithoutEmployeesLeftJoin();
        IEnumerable<Employee> GetEmployeesWithoutCompanyLeftJoin();
        IEnumerable<string> GetLongestNameEmployeePerCompany();
        IEnumerable<Company> GetCompaniesWithUniquePositions();
        IEnumerable<Employee> GetEmployeesWithSameBirthDate();
        IEnumerable<string> GetEmployeesOlderThan30Count();
        IEnumerable<Company> GetCompaniesWithAgeDifferenceAbove15();
    }
    public class CompanyService : ICompanyService
    {
        private readonly CompanyDbContext _context;
        public CompanyService(CompanyDbContext context)
        {
            _context = context;
        }

        public Employee CreateEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return employee;
        }

        public Company CreateCompany(Company company)
        {
            _context.Companies.Add(company);
            _context.SaveChanges();
            return company;
        }

        public Company DeleteCompany(int id)
        {
            var company = _context.Companies
                .Include(c => c.Employees)
                .FirstOrDefault(c => c.Id == id);
            if (company == null) return null;
            _context.Employees.RemoveRange(company.Employees);
            _context.Companies.Remove(company);
            _context.SaveChanges();
            return company;
        }

        public Employee DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null) return null;
            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return employee;
        }

        public IEnumerable<Employee> GetEmployees()
        {
            return _context.Employees.ToList();
        }

        public IEnumerable<Company> GetCompanies()
        {
            return _context.Companies.ToList();
        }

        public Employee GetEmployeeById(int id)
        {
            return _context.Employees.FirstOrDefault(e => e.Id == id);
        }

        public Company GetCompanyById(int id)
        {
            return _context.Companies.FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Company> GetCompaniesWithEmployees()
        {
            return _context.Companies.Include(c => c.Employees).ToList();
        }

        public Employee GetEmployeeWithCompany(int id)
        {
            return _context.Employees
                .Include(e => e.Company)
                .FirstOrDefault(e => e.Id == id);
        }

        public void ReadEmployeesWithCompany()
        {
            var employees = _context.Employees.Include(e => e.Company);
            foreach (var emp in employees)
            {
                Console.WriteLine(emp);
                Console.WriteLine(emp.Company);
            }
        }

        public void ReadCompaniesWithEmployees()
        {
            var companies = _context.Companies.Include(c => c.Employees);
            foreach (var comp in companies)
            {
                Console.WriteLine(comp);
                foreach(var emp in comp.Employees)
                {
                    Console.WriteLine(emp);
                }
            }
        }

        public Employee UpdateEmployee(int id, Employee employee)
        {
            var existing = _context.Employees.Find(id);
            if (existing == null) return null;
            existing.Name = employee.Name;
            existing.CompanyId = employee.CompanyId;
            _context.SaveChanges();
            return existing;
        }

        public Company UpdateCompany(int id, Company company)
        {
            var existing = _context.Companies.Find(id);
            if (existing == null) return null;
            existing.Name = company.Name;
            _context.SaveChanges();
            return existing;
        }

        public IEnumerable<string> GetEmployeeNames()
        {
            return _context.Employees.Select(emp => emp.Name).ToList();
        }

        public IEnumerable<Employee> GetEmployeesOlderThan30()
        {
            return _context.Employees.Where(emp => emp.Age > 30).ToList();
        }

        public IEnumerable<Employee> GetDevelopers()
        {
            return _context.Employees.Where(emp => emp.Position == "Developer").ToList();
        }

        public IEnumerable<Employee> GetEmployeesSortedByAge()
        {
            return _context.Employees.OrderBy(emp => emp.Age).ToList();
        }

        public IEnumerable<string> GetCompanyEmployeeCount()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Select(comp => $"{comp.Name} - {comp.Employees.Count}")
                .ToList();
        }

        public IEnumerable<string> GetEmployeeCompanyPairs()
        {
            return _context.Employees
                .Include(emp => emp.Company)
                .Select(emp => $"{emp.Name} - {emp.Company.Name}")
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithEmployeesOlderThan35()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => comp.Employees.Any(emp => emp.Age > 35))
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesFromGoogle()
        {
            return _context.Employees
                .Include(emp => emp.Company)
                .Where(emp => emp.Company.Name == "Google")
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesByCompanyName(string name)
        {
            return _context.Employees
                .Include(emp => emp.Company)
                .Where(emp => emp.Company.Name == name)
                .ToList();
        }

        public IEnumerable<string> GetEmployeeCompanyPosition()
        {
            return _context.Employees
                .Include(emp => emp.Company)
                .Select(emp => $"{emp.Name} - {emp.Company.Name} - {emp.Position}")
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithSoftwareEngineer()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => comp.Employees.Any(emp => emp.Position == "Software Engineer"))
                .ToList();
        }

        public IEnumerable<string> GetCompanyAverageAge()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Select(comp => $"{comp.Name} - {comp.Employees.Average(emp => emp.Age)}")
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithEmployeesOlderThan25()
        {
            return _context.Companies
                .Include(comp => comp.Employees.Where(emp => emp.Age > 25))
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithoutEmployees()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => !comp.Employees.Any())
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesWithoutCompany()
        {
            return _context.Employees
                .Where(emp => emp.CompanyId == null)
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesFromCompaniesStartingWithA()
        {
            return _context.Employees
                .Include(emp => emp.Company)
                .Where(emp => emp.Company.Name.StartsWith("A"))
                .ToList();
        }

        public IEnumerable<string> GetEmployeesWithBirthDate()
        {
            return _context.Employees
                .Where(emp => emp.BirthDate != null)
                .Include(emp => emp.Company)
                .Select(emp => $"{emp.Name} - {emp.Company.Name} - {emp.BirthDate}")
                .ToList();
        }

        public IEnumerable<string> GetEmployeeCountByCompany()
        {
            return _context.Employees
                .GroupBy(emp => emp.Company.Name)
                .Select(grp => $"{grp.Key} - {grp.Count()}")
                .ToList();
        }

        public IEnumerable<string> GetYoungestEmployeeByCompany()
        {
            return _context.Employees
                .GroupBy(emp => emp.Company.Name)
                .Select(grp => $"{grp.Key} - {grp.OrderBy(emp => emp.Age).First().Name}")
                .ToList();
        }

        public IEnumerable<string> GetOldestEmployeeByCompany()
        {
            return _context.Employees
                .GroupBy(emp => emp.Company.Name)
                .Select(grp => $"{grp.Key} - {grp.OrderByDescending(emp => emp.Age).First().Name}")
                .ToList();
        }

        public Company GetCompanyWithMostEmployees()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .OrderByDescending(comp => comp.Employees.Count)
                .FirstOrDefault();
        }

        public Company GetCompanyWithHighestAverageAge()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .OrderByDescending(comp => comp.Employees.Average(emp => emp.Age))
                .FirstOrDefault();
        }

        public IEnumerable<string> GetCompanyAgeStats()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Select(comp => $"{comp.Name} - {comp.Employees.Max(emp => emp.Age)} - {comp.Employees.Min(emp => emp.Age)}")
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithAverageAgeAbove30()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => comp.Employees.Average(emp => emp.Age) > 30)
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesAboveCompanyAverage()
        {
            return _context.Employees
                .Where(emp => emp.Age > _context.Employees
                .Where(item => item.CompanyId == emp.CompanyId)
                .Average(item => item.Age))
                .ToList();
        }

        public IEnumerable<Employee> GetTop3OldestPerCompany()
        {
            return _context.Employees
                .GroupBy(emp => emp.CompanyId)
                .SelectMany(grp => grp.OrderByDescending(emp => emp.Age).Take(3))
                .ToList();
        }

        public IEnumerable<string> GetOldestEmployeeNamesPerCompany()
        {
            return _context.Employees
                .GroupBy(emp => emp.Company.Name)
                .Select(grp => $"{grp.Key} - {grp.OrderByDescending(emp => emp.Age).First().Name}")
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesSameCompanyAsJohn()
        {
            var companyIds = _context.Employees
                .Where(emp => emp.Name == "John Smith")
                .Select(emp => emp.CompanyId);
            return _context.Employees
                .Where(emp => companyIds.Contains(emp.CompanyId))
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithSameAgeEmployees()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => comp.Employees
                .GroupBy(emp => emp.Age)
                .Any(grp => grp.Count() > 1))
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesWithSamePositionInCompany()
        {
            return _context.Employees
                .GroupBy(emp => new { emp.CompanyId, emp.Position })
                .Where(grp => grp.Count() > 1)
                .SelectMany(grp => grp)
                .ToList();
        }

        public IEnumerable<string> GetDistinctPositionsCount()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Select(comp => $"{comp.Name} - {comp.Employees.Select(emp => emp.Position).Distinct().Count()}")
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWhereAllAbove25()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => comp.Employees.All(emp => emp.Age > 25))
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithUnder18()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => comp.Employees.Any(emp => emp.Age < 18))
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesFromBigCompanies()
        {
            return _context.Employees
                .Where(emp => _context.Employees
                .Count(item => item.CompanyId == emp.CompanyId) > 3)
                .ToList();
        }

        public IEnumerable<string> GetEmployeesFromCompaniesMoreThan2()
        {
            return _context.Employees
                .Include(emp => emp.Company)
                .Where(emp => emp.Company.Employees.Count > 2)
                .Select(emp => $"{emp.Name} - {emp.Company.Name}")
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesFromCompaniesAvgAbove30()
        {
            return _context.Employees
                .Where(emp => _context.Employees
                .Where(item => item.CompanyId == emp.CompanyId)
                .Average(item => item.Age) > 30)
                .ToList();
        }

        public IEnumerable<Company> GetAllCompaniesLeftJoin()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .ToList();
        }

        public IEnumerable<string> GetCompanyEmployeeOrNone()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .SelectMany(
                    comp => comp.Employees.DefaultIfEmpty(),
                    (comp, emp) => $"{comp.Name} - {(emp != null ? emp.Name : "No Employees")}"
                )
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithoutEmployeesLeftJoin()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => !comp.Employees.Any())
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesWithoutCompanyLeftJoin()
        {
            return _context.Employees
                .Where(emp => emp.CompanyId == null)
                .ToList();
        }

        public IEnumerable<string> GetLongestNameEmployeePerCompany()
        {
            return _context.Employees
                .GroupBy(emp => emp.Company.Name)
                .Select(grp => $"{grp.Key} - {grp.OrderByDescending(emp => emp.Name.Length).First().Name}")
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithUniquePositions()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => comp.Employees
                    .GroupBy(emp => emp.Position)
                    .All(grp => grp.Count() == 1))
                .ToList();
        }

        public IEnumerable<Employee> GetEmployeesWithSameBirthDate()
        {
            return _context.Employees
                .AsEnumerable()
                .GroupBy(emp => emp.BirthDate)
                .Where(grp => grp.Count() > 1)
                .SelectMany(grp => grp)
                .ToList();
        }

        public IEnumerable<string> GetEmployeesOlderThan30Count()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Select(comp => $"{comp.Name} - {comp.Employees.Count(emp => emp.Age > 30)}")
                .ToList();
        }

        public IEnumerable<Company> GetCompaniesWithAgeDifferenceAbove15()
        {
            return _context.Companies
                .Include(comp => comp.Employees)
                .Where(comp => comp.Employees.Any() && (comp.Employees.Max(emp => emp.Age) - comp.Employees.Min(emp => emp.Age)) > 15)
                .ToList();
        }
    }
}
