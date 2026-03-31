using TestedApi.Dtos;

namespace TestedApi.Repository.IRepository
{
    public interface IEmployeeRepository
    {
        Task<int> AddEmployeeAsync(EmployeeDto employee);
        Task<EmployeeDto> GetEmployeeByIdAsync(int id);
        Task<bool> DeleteEmployeeAsync(int id);
    }
}
