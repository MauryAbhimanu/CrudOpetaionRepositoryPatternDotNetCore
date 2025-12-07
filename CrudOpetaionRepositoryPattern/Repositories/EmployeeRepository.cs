
using CrudOpetaionRepositoryPattern.Controllers;
using CrudOpetaionRepositoryPattern.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CrudOpetaionRepositoryPattern.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDBHelper _Dbhelper;
        public EmployeeRepository(IDBHelper dBHelper)
        {

            _Dbhelper = dBHelper;
        }

        public async Task AddAsync(Employee employee)
        {
            var parameters = new[]
           {
                new SqlParameter("@Name", employee.Name),
                new SqlParameter("@Department", employee.Department),
                new SqlParameter("@Salary", employee.Salary)
            };
            await _Dbhelper.ExecuteNonQueryAsync("sp_AddEmployee", parameters);
        }

        public async Task<Employee> GetAllAsync()
        {
            Employee obj = new Employee();
            DataTable dt = new DataTable();
            dt = await _Dbhelper.ExecuteDataTableAsync("sp_GetAllEmployees");
            if (dt != null && dt.Rows.Count > 0)
            {
                //				DateOfJoining
                
                var list = new List<Employee>(); ;
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Employee emp = new Employee();
                    emp.Name = Convert.ToString(dt.Rows[i]["Name"]);
                    emp.Salary = Convert.ToInt32(dt.Rows[i]["Salary"]);
                    emp.Department = Convert.ToString(dt.Rows[i]["Department"]);
                    emp.EmployeeId = Convert.ToInt32(dt.Rows[i]["EmployeeId"]);
                    list.Add(emp);
                }

                obj.ListEmployee = list;

            }
            return obj;

        }


        public async Task<Employee> GetByIdAsync(int id)
        {
            var parameters = new[] { new SqlParameter("@EmployeeId", id) };
            var dt = await _Dbhelper.ExecuteDataTableAsync("sp_GetEmployeeById", parameters);
            if (dt.Rows.Count == 0)
                return  null;

            var row = dt.Rows[0];
            return new Employee
            {
                EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                Name = row["Name"].ToString(),
                Department = row["Department"].ToString(),
                Salary = Convert.ToDecimal(row["Salary"])
            };
        }


        public async Task UpdateAsync(Employee emp)
        {
            var parameters = new[]
            {
                new SqlParameter("@EmployeeId", emp.EmployeeId),
                new SqlParameter("@Name", emp.Name),
                new SqlParameter("@Department", emp.Department),
                new SqlParameter("@Salary", emp.Salary)
            };
            await _Dbhelper.ExecuteNonQueryAsync("sp_UpdateEmployee", parameters);
        }

        public async Task DeleteAsync(int id)
        {
            var parameters = new[] { new SqlParameter("@EmployeeId", id) };
            await _Dbhelper.ExecuteNonQueryAsync("sp_DeleteEmployee", parameters);
        }


    }
    }
