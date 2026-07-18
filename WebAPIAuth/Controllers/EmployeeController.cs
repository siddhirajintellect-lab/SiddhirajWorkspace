using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebAPIAuth.Dto;
using WebAPIAuth.Filters;
using WebAPIAuth.GenericResponses;
using WebAPIAuth.IService;
using WebAPIAuth.Services;
namespace WebAPIAuth.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [EnableRateLimiting("PerUserPolicy")]
    [ApiController]
    public class EmployeeController(IEmployeeServices _employeeServices) : ControllerBase
    {
        [HttpGet("GetEmployees")]
        [LoggingActionFilter]
        public async Task<IActionResult> GetEmployees()
        {

            var result = await _employeeServices.GetEmployees();
            if (!result.Item2.Any())
            {
                return Ok(ResponseResult<string>.Failure(null, "No employees found"));
            }
            return Ok(ResponseResult<List<EmployeeDto>>.Success(result.Item2, "Employees retrieved successfully"));


        }

        [HttpPost("CreateEmployee")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeDto employeeDto)
        {

            var result = await _employeeServices.CreateEmployee(employeeDto);
            if (result.Item1 == 0)
            {
                return Ok(ResponseResult<string>.Failure(null, result.Item2));
            }
            return Ok(ResponseResult<string>.Success(null, result.Item2));


        }

        [HttpPut("UpdateEmployee")]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeDto employeeDto)
        {

            var result = await _employeeServices.UpdateEmployee(employeeDto);
            if (result.Item1 == 0)
            {
                return Ok(ResponseResult<string>.Failure(null, result.Item2));
            }
            return Ok(ResponseResult<string>.Success(null, result.Item2));

        }

        [HttpDelete("DeleteEmployee")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            var result = await _employeeServices.DeleteEmployee(id);

            if (result.Item1 == 0)
            {
                return Ok(ResponseResult<string>.Failure(null, result.Item2));
            }
            return Ok(ResponseResult<string>.Success(null, result.Item2));


        }

        [HttpGet("GetEmployeeById/{id}")]
        public async Task<IActionResult> GetEmployeeById([FromRoute] Guid id)
        {

            var result = await _employeeServices.GetEmployeeById(id);
            if (result.Item1 == 0)
            {
                return Ok(ResponseResult<string>.Failure(null, "Data Not Found"));
            }

            return Ok(ResponseResult<EmployeeDto>.Success(result.Item2, "Employee fetched successfully"));

        }
    }
}
