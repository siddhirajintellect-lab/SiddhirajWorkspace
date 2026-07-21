using System;
using System.Collections.Generic;
using System.Linq;
using WebAPIAuth.Dto;
using WebAPIAuth.IService;
using WebAPIAuth.Data;
using WebAPIAuth.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Security.Cryptography.Xml;
using Microsoft.Extensions.Caching.Memory;

namespace WebAPIAuth.Services
{
    public class EmployeeServices(AppDbContext _context, 
        IJsonPlaceholderService _jsonPlaceholderService, 
        IMemoryCache _cache) : IEmployeeServices
    {
        public async Task<Tuple<int, List<EmployeeDto>>> GetEmployees()
        {

            var data = await _context.Employees.AsNoTracking().Select(x => new EmployeeDto
            {
                Id = x.Id,
                Name = x.Name,
                CreatedDate = x.CreatedDate,
                LastModifiedDate = x.LastModifiedDate,
                DOB = x.Dob,
                Position = x.Position,
                Department = x.Department,
                EmailAddress = x.EmailAddress
            }).ToListAsync();

            return new Tuple<int, List<EmployeeDto>>(1, data);


        }

        public async Task<Tuple<int, string>> CreateEmployee(EmployeeDto employee)
        {

            if (employee == null)
            {
                return new Tuple<int, string>(0, "Employee data is null");
            }

            var user = await _jsonPlaceholderService.GetUserAsync(1);

            var existingEmployee = await _context.Employees.AnyAsync(e => e.EmailAddress == employee.EmailAddress);

            if (existingEmployee)
            {
                return new Tuple<int, string>(0, "tere nana ne 2 user ka same email rakha tha, naya email address de sale");
            }
            await _context.Employees.AddAsync(new Entities.Employee
            {
                Id = Guid.NewGuid(),
                Name = employee.Name,
                CreatedDate = DateTime.UtcNow,
                LastModifiedDate = null,
                Dob = employee.DOB,
                Position = employee.Position,
                Department = employee.Department,
                EmailAddress = employee.EmailAddress
            });
            await _context.SaveChangesAsync();
            return new Tuple<int, string>(1, "Employee created successfully");

        }

        public async Task<Tuple<int, string>> UpdateEmployee(EmployeeDto emploee)
        {
            if (emploee == null)
            {
                return new Tuple<int, string>(0, "Data kon tera nana bhejega, data bhej sale");
            }
            var existingEmployee = await _context.Employees.FirstOrDefaultAsync(e => e.EmailAddress == emploee.EmailAddress);
            if (existingEmployee == null)
            {
                return new Tuple<int, string>(0, "Jo DMAT database mai nahi hai usko edit kaise karega sale.....naya dmat bhej pehle....");
            }
            existingEmployee.Name = string.IsNullOrWhiteSpace(emploee.Name) ? existingEmployee.Name : emploee.Name;
            existingEmployee.Dob = emploee.DOB ?? existingEmployee.Dob;
            existingEmployee.Position = string.IsNullOrWhiteSpace(emploee.Position) ? existingEmployee.Position : emploee.Position;
            existingEmployee.Department = string.IsNullOrWhiteSpace(emploee.Department) ? existingEmployee.Department : emploee.Department;
            existingEmployee.EmailAddress = string.IsNullOrWhiteSpace(emploee.EmailAddress) ? existingEmployee.EmailAddress : emploee.EmailAddress;

            _context.Employees.Update(existingEmployee);

            await _context.SaveChangesAsync();

            _cache.Remove($"Employee_{emploee.Id}");

            return new Tuple<int, string>(1, "Data Updated SuccessFully");
        }

        public async Task<Tuple<int, string>> DeleteEmployee(Guid id)
        {
            var data = await _context.Employees.FirstOrDefaultAsync(x => x.Id == id);

            if (data == null)
            {
                return new Tuple<int, string>(0, "abe sale ID toh sahise bhej muje");
            }


            _context.Employees.Remove(data);
            await _context.SaveChangesAsync();

            return new Tuple<int, string>(1, "Employee Deleted Successfully!");
        }

        public async Task<Tuple<int, EmployeeDto>> GetEmployeeById(Guid id)
        {
            string cacheKey = $"Employee_{id}";
            // Step 1 : Check Cache
            if (_cache.TryGetValue(cacheKey, out EmployeeDto employee))
            {
                return new Tuple<int, EmployeeDto>(1, employee);
            }

            // Step 2 : Cache Miss -> Database
            var data = await _context.Employees.AsNoTracking().Where(x => x.Id == id).Select(x => new EmployeeDto
            {
                Id = x.Id,
                CreatedDate = x.CreatedDate,
                LastModifiedDate = x.LastModifiedDate,
                Department = x.Department,
                DOB = x.Dob,
                Name = x.Name,
                EmailAddress = x.EmailAddress,
                Position = x.Position

            }).FirstOrDefaultAsync();

            if (data == null)
            {
                return new Tuple<int, EmployeeDto>(0, null);
            }

            //adding of data to cache
            var casheOptions = new MemoryCacheEntryOptions()
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                SlidingExpiration = TimeSpan.FromMinutes(5)
            };

            _cache.Set(cacheKey, data, casheOptions);

            return new Tuple<int, EmployeeDto>(1, data);
        }
    }
}
