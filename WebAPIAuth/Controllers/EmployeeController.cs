using Microsoft.AspNetCore.Mvc;
using WebAPIAuth.Dto;
using WebAPIAuth.GenericResponses;
using WebAPIAuth.IService;
using WebAPIAuth.Services;
namespace WebAPIAuth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeServices _employeeServices) : ControllerBase
    {
        [HttpGet("GetEmployees")]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                var result = await _employeeServices.GetEmployees();
                if (!result.Item2.Any())
                {
                    return Ok(ResponseResult<string>.Failure(null, "No employees found"));
                }
                return Ok(ResponseResult<List<EmployeeDto>>.Success(result.Item2, "Employees retrieved successfully"));
            }
            catch
            {
                throw;
            }

        }

        [HttpPost("CreateEmployee")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeDto employeeDto)
        {
            try
            {
                var result = await _employeeServices.CreateEmployee(employeeDto);
                if (result.Item1 == 0)
                {
                    return Ok(ResponseResult<string>.Failure(null, result.Item2));
                }
                return Ok(ResponseResult<string>.Success(null, result.Item2));
            }
            catch
            {
                throw;
            }
            
        }

        [HttpPut("UpdateEmployee")]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeDto employeeDto)
        {
            try
            {
                var result = await _employeeServices.UpdateEmployee(employeeDto);
                if (result.Item1 == 0)
                {
                    return Ok(ResponseResult<string>.Failure(null, result.Item2));
                }
                return Ok(ResponseResult<string>.Success(null, result.Item2));
            }
            catch
            {
                throw;
            }
        }

        [HttpDelete("DeleteEmployee")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            try
            {
                var result = await _employeeServices.DeleteEmployee(id);

                if (result.Item1 == 0)
                {
                    return Ok(ResponseResult<string>.Failure(null, result.Item2));
                }
                return Ok(ResponseResult<string>.Success(null, result.Item2));
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet("GetEmployeeById/{id}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute] Guid id)
        {
            try
            {
                var result = await _employeeServices.GetEmployeeById(id);
                if (result.Item1 == 0)
                {
                    return Ok(ResponseResult<string>.Failure(null, "Data Not Found"));
                }

                return Ok(ResponseResult<EmployeeDto>.Success(result.Item2, "Employee fetched successfully"));
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
