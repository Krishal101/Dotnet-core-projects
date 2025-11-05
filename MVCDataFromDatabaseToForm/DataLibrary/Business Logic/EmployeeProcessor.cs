using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLibrary.Business_Logic
{
    public static class EmployeeProcessor
    {
        public static int CreateEmployee(int employeeId, string firstName, string lastName, string emailAddress)
        {
            Models.EmployeeModel data = new Models.EmployeeModel
            {
                EmployeeId = employeeId,
                FirstName = firstName,
                LastName = lastName,
                EmailAddress = emailAddress
            };
            string sql = @"insert into dbo.Employee (EmployeeId, FirstName, LastName, EmailAddress)
                           values (@EmployeeId, @FirstName, @LastName, @EmailAddress);";
            return DataAccess.SqlDataAccess.SaveData(sql, data);
        }
        public static List<Models.EmployeeModel> LoadEmployees()
        {
            string sql = "select Id, EmployeeId, FirstName, LastName, EmailAddress from dbo.Employee;";
            return DataAccess.SqlDataAccess.LoadData<Models.EmployeeModel>(sql);
        }
    }

}
