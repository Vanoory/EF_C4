using EF_C4.Models;
using EF_C4.Services;

namespace EF_C4
{
    public class Program
    {
        static void Main(string[] args)
        {
            using (var db = new CompanyDbContext())
            {
                var service = new CompanyService(db);

                Console.WriteLine("CREATING COMPANY");
                var newCompany = service.CreateCompany(new Company { Name = "Tesla" });
                Console.WriteLine(newCompany);

                Console.WriteLine("\nCREATING EMPLOYEE");
                var newEmployee = service.CreateEmployee(new Employee
                {
                    Name = "Elon Musk",
                    Age = 50,
                    BirthDate = new DateTime(1971, 6, 28),
                    Position = "CEO",
                    CompanyId = newCompany.Id
                });
                Console.WriteLine(newEmployee);

                Console.WriteLine("\nALL COMPANIES");
                foreach (var c in service.GetCompanies())
                {
                    Console.WriteLine(c);
                }

                Console.WriteLine("\nALL EMPLOYEES");
                foreach (var e in service.GetEmployees())
                {
                    Console.WriteLine(e);
                }

                Console.WriteLine("\nCOMPANIES WITH EMPLOYEES");
                service.ReadCompaniesWithEmployees();

                Console.WriteLine("\nEMPLOYEE WITH COMPANY (ID = 1)");
                var empWithCompany = service.GetEmployeeWithCompany(1);
                Console.WriteLine(empWithCompany);
                Console.WriteLine(empWithCompany?.Company);

                Console.WriteLine("\nUPDATING EMPLOYEE");
                var updated = service.UpdateEmployee(newEmployee.Id, new Employee
                {
                    Name = "Elon Reeve Musk",
                    Age = 50,
                    BirthDate = new DateTime(1971, 6, 28),
                    Position = "CEO",
                    CompanyId = newCompany.Id
                });
                Console.WriteLine(updated);

                Console.WriteLine("\nEMPLOYEE NAMES");
                foreach (var e in service.GetEmployeeNames())
                    Console.WriteLine(e);

                Console.WriteLine("\nOLDER THAN 30");
                foreach (var e in service.GetEmployeesOlderThan30())
                    Console.WriteLine(e);

                Console.WriteLine("\nSORTED BY AGE");
                foreach (var e in service.GetEmployeesSortedByAge())
                    Console.WriteLine(e);

                Console.WriteLine("\nDEVELOPERS");
                foreach (var e in service.GetDevelopers())
                    Console.WriteLine(e);

                Console.WriteLine("\nEMPLOYEE - COMPANY");
                foreach (var e in service.GetEmployeeCompanyPairs())
                    Console.WriteLine(e);

                Console.WriteLine("\nCOMPANY - COUNT");
                foreach (var c in service.GetCompanyEmployeeCount())
                    Console.WriteLine(c);

                Console.WriteLine("\nGOOGLE EMPLOYEES");
                foreach (var e in service.GetEmployeesFromGoogle())
                    Console.WriteLine(e);

                Console.WriteLine("\nCOMPANIES WITH 35+");
                foreach (var c in service.GetCompaniesWithEmployeesOlderThan35())
                    Console.WriteLine(c);

                Console.WriteLine("\nEMPLOYEE - COMPANY - POSITION");
                foreach (var e in service.GetEmployeeCompanyPosition())
                    Console.WriteLine(e);

                Console.WriteLine("\nEMPLOYEES BY COMPANY (Microsoft)");
                foreach (var e in service.GetEmployeesByCompanyName("Microsoft"))
                    Console.WriteLine(e);

                Console.WriteLine("\nSOFTWARE ENGINEER COMPANIES");
                foreach (var c in service.GetCompaniesWithSoftwareEngineer())
                    Console.WriteLine(c);

                Console.WriteLine("\nAVERAGE AGE");
                foreach (var c in service.GetCompanyAverageAge())
                    Console.WriteLine(c);

                Console.WriteLine("\nEMPLOYEES WITHOUT COMPANY");
                foreach (var e in service.GetEmployeesWithoutCompany())
                    Console.WriteLine(e);

                Console.WriteLine("\nEMPTY COMPANIES");
                foreach (var c in service.GetCompaniesWithoutEmployees())
                    Console.WriteLine(c);

                Console.WriteLine("\nLEFT JOIN ALL COMPANIES");
                foreach (var c in service.GetAllCompaniesLeftJoin())
                    Console.WriteLine(c);

                Console.WriteLine("\nCOMPANY - EMPLOYEE OR NONE");
                foreach (var c in service.GetCompanyEmployeeOrNone())
                    Console.WriteLine(c);

                Console.WriteLine("\nCOMPANIES WITHOUT EMPLOYEES");
                foreach (var c in service.GetCompaniesWithoutEmployeesLeftJoin())
                    Console.WriteLine(c);

                Console.WriteLine("\nEMPLOYEES WITHOUT COMPANY");
                foreach (var e in service.GetEmployeesWithoutCompanyLeftJoin())
                    Console.WriteLine(e);

                Console.WriteLine("\nLONGEST NAME PER COMPANY");
                foreach (var e in service.GetLongestNameEmployeePerCompany())
                    Console.WriteLine(e);

                Console.WriteLine("\nUNIQUE POSITIONS COMPANIES");
                foreach (var c in service.GetCompaniesWithUniquePositions())
                    Console.WriteLine(c);

                Console.WriteLine("\nSAME BIRTHDATE");
                foreach (var e in service.GetEmployeesWithSameBirthDate())
                    Console.WriteLine(e);

                Console.WriteLine("\nOLDER THAN 30 COUNT");
                foreach (var c in service.GetEmployeesOlderThan30Count())
                    Console.WriteLine(c);

                Console.WriteLine("\nAGE DIFF > 15");
                foreach (var c in service.GetCompaniesWithAgeDifferenceAbove15())
                    Console.WriteLine(c);

                Console.WriteLine("\nDELETING EMPLOYEE");
                service.DeleteEmployee(newEmployee.Id);

                Console.WriteLine("\nDELETING COMPANY");
                service.DeleteCompany(newCompany.Id);
            }

            Console.ReadLine();
        }
    }
}
