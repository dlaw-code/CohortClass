using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TestedApi.Data;
using TestedApi.Dtos;
using TestedApi.Repository.IRepository;

namespace TestedApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repository;
        private readonly AppDbContext _dbContext;
        public EmployeeController(AppDbContext dbContext, IEmployeeRepository repository)
        {
            _dbContext = dbContext;
            _repository = repository;
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> CreateEmployee([FromBody] EmployeeDto request)
        {
            if (request == null)
            {
                return BadRequest("Employee data is required.");
            }

            var newEmployeeId = await _repository.AddEmployeeAsync(request);
            var createdEmployee = await _dbContext.Employees.Where(e => e.Id == newEmployeeId).Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Phone = e.Phone,
                Address = e.Address,
                City = e.City
            }).FirstOrDefaultAsync();
            //Console.WriteLine($"Created Employee: {createdEmployee.Name} with ID: {createdEmployee.Id}");

            return Created("", createdEmployee);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployeeById(int id)
        {
            var employee = await _repository.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }
            return Ok(employee);



        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEmployee(int id)
        {
            var success = await _repository.DeleteEmployeeAsync(id);
            if (!success)
            {
                return NotFound($"Employee with ID {id} not found.");
            }
            return NoContent();
        }
    }
}
