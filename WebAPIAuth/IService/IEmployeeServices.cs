using System;
using System.Collections.Generic;
using WebAPIAuth.Dto;
namespace WebAPIAuth.IService
{
    public interface IEmployeeServices
    {
        Task<Tuple<int, List<EmployeeDto>>> GetEmployees();
        Task<Tuple<int, string>> CreateEmployee(EmployeeDto employee);
        Task<Tuple<int, string>> UpdateEmployee(EmployeeDto employee);
        Task<Tuple<int, string>> DeleteEmployee(Guid id);
        Task<Tuple<int, EmployeeDto>> GetEmployeeById(Guid id);

    }
}
