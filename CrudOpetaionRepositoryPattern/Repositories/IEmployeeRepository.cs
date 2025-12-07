
using CrudOpetaionRepositoryPattern.Models;

namespace CrudOpetaionRepositoryPattern.Repositories
{
    public interface IEmployeeRepository
    {
        Task AddAsync(Employee employee);
         Task  DeleteAsync(int id);
        Task<Employee> GetAllAsync();
        Task<Employee> GetByIdAsync(int id);
        Task UpdateAsync(Employee emp);
    }
}
