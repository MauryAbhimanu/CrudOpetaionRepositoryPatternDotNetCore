
using CrudOpetaionRepositoryPattern.Controllers;
using CrudOpetaionRepositoryPattern.Models;

namespace CrudOpetaionRepositoryPattern.Services
{
    public interface IEmployeeService
    {
        Task AddAsync(Employee employee);
        Task DeleteAsync(int id);
        Task<Employee> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task UpdateAsync(Employee emp);
    }
}
