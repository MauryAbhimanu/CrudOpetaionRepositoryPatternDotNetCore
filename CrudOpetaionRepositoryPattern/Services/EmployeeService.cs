using CrudOpetaionRepositoryPattern.Controllers;
using CrudOpetaionRepositoryPattern.Models;
using CrudOpetaionRepositoryPattern.Repositories;

namespace CrudOpetaionRepositoryPattern.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        public EmployeeService(IEmployeeRepository repository)
        { 
            _repository = repository;
        }

        public  async Task AddAsync(Employee employee)
        {
             await _repository.AddAsync(employee);
        }

        public  async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        // public Task<Employee> GetAllAsync() => _repository.GetAllAsync();
        /// <summary>
        /// or
        /// </summary>
        /// <returns></returns>
        /// 
        public async Task<Employee> GetAllAsync()
        {
           return await _repository.GetAllAsync();
        }

        public async Task<Employee> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Employee emp)
        {
            await _repository.UpdateAsync(emp);
        }
    }
}
