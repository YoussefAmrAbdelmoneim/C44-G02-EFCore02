using Assignment_2_EFCore.DbContexts;
using Assignment_2_EFCore.Models;

namespace Assignment_2_EFCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyDbContext dbContext = new CompanyDbContext();
            Employee employee = new Employee()
            {
                EmpName="Omar",
                Age=25,
                Email="OmarTarek@gmail.com",
                Password="P@ss0rd",
                PhoneNumber="012345678",
                Salary=6000
            };
            var employeeState=dbContext.Entry<Employee>(employee).State;
            dbContext.Employees.Add(employee);
            dbContext.SaveChanges();
             employeeState = dbContext.Entry<Employee>(employee).State;
            employee.EmpName = "Youssef";
            dbContext.SaveChanges();
            employeeState = dbContext.Entry<Employee>(employee).State;
            dbContext.Remove(employee);
            dbContext.SaveChanges();
            employeeState = dbContext.Entry<Employee>(employee).State;
        }
    }
}
