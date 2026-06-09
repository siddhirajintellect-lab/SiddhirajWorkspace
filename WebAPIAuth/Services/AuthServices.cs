using WebAPIAuth.IService;
using WebAPIAuth.Data;
using WebAPIAuth.Entities;
using WebAPIAuth.Dto;
using Microsoft.Identity.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace WebAPIAuth.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly AppDbContext _context;
        public AuthServices(AppDbContext context) 
        {
            _context = context;
        }

        public async Task<Tuple<int, TokenDto>> LoginUser(UserDto dto)
        {
            try
            {
                var TokenDto = new TokenDto();
                if (dto ==null)
                {
                    TokenDto.Message = "Please fill all the data";
                    return new Tuple<int, TokenDto>(0, TokenDto);
                }
                return new Tuple<int, TokenDto>(0, TokenDto);

            }
            catch (Exception ex) 
            {
                throw new Exception("error occured" + ex);
            }
        }

        public async Task<Tuple<int,string>> RegisterUser(UserDto dto)
        {
            var existingUser = await _context.AccountUsers.AnyAsync(x => x.Email == dto.Email); //return true or false
            if (existingUser)
            {
                return new Tuple<int, string>(0, "This user is already exists");
            }

            
            _context.AccountUsers.Add(new Entities.User
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email,
                Password = PasswordHashing(dto)

            });
            await _context.SaveChangesAsync();
            return new Tuple<int, string>(1, "User Registered Succesffully!");
        }

        private string PasswordHashing(UserDto dto)
        {
            var passwordHasher = new PasswordHasher<string>();
            var hash = passwordHasher.HashPassword(dto.Email, dto.Password);
            return hash;
        }

    }
}
