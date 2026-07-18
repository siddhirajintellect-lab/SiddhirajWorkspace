using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using WebAPIAuth.Data;
using WebAPIAuth.Dto;
using WebAPIAuth.Entities;
using WebAPIAuth.IService;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace WebAPIAuth.Services
{
    public class AuthServices : IAuthServices
    {
        private readonly ILogger<AuthServices> _logger;
        private readonly AppDbContext _context;
        public AuthServices(AppDbContext context, ILogger<AuthServices> logger) 
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Tuple<int, TokenDto>> LoginUser(UserDto dto)
        {
            try
            {
                _logger.LogInformation("LoginUser method called with email: {Email}", dto?.Email);
                var TokenDto = new TokenDto();
                if (dto ==null)
                {
                    TokenDto.Message = "Please fill all the data";
                    return new Tuple<int, TokenDto>(0, TokenDto);
                }
                
                var existingUser = await _context.AccountUsers.FirstOrDefaultAsync(x => x.Email == dto.Email);
                if (existingUser == null)
                {
                    TokenDto.Message = "This user is not exists, Please register first";
                    _logger.LogWarning("user with email: {Email} not found in the database", dto?.Email);
                    return new Tuple<int, TokenDto>(0, TokenDto);
                }

                var passwordHasher = new PasswordHasher<string>();
                
                var verifiedPassword = passwordHasher.VerifyHashedPassword(dto.Email, existingUser.Password, dto.Password); 
                
                if(verifiedPassword == PasswordVerificationResult.Failed)
                {
                    TokenDto.Message = "Invalid password, Please try again";
                    return new Tuple<int, TokenDto>(0, TokenDto);
                }

                var token = GetJwtToken(existingUser);

                TokenDto.Token = token;
                TokenDto.Message = "Login successful";

                _logger.LogInformation("Password stored successffully and jwt token generated for user: {Email}", dto?.Email);
                return new Tuple<int, TokenDto>(1, TokenDto);

            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "An error occurred while logging in user with email: {Email}", dto?.Email);
                throw new Exception("error occured" + ex);
            }
        }

        private string GetJwtToken(Entities.User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            };

            var key = new SymmetricSecurityKey(Convert.FromHexString("04b83dfe0e9dadbc32f4354525b521412f0527beff39812c0dcf602aa1b5a648"));
            //var encryptionCredentials = new EncryptingCredentials(key, SecurityAlgorithms.Aes256KW, SecurityAlgorithms.Aes256CbcHmacSha512);
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(2),
                Issuer = "Siddhiraj-client",
                Audience = "Siddhiraj-backend",
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature),
                //EncryptingCredentials = encryptionCredentials
            };

            var jwtHandler = new JwtSecurityTokenHandler();
            var token = jwtHandler.CreateToken(tokenDescriptor);
            return jwtHandler.WriteToken(token);

        }

        public async Task<Tuple<int,string>> RegisterUser(UserDto dto)
        {
            _logger.LogInformation("RegisterUser method called with email: {Email}", dto?.Email);
            var existingUser = await _context.AccountUsers.AnyAsync(x => x.Email == dto.Email); //return true or false
            if (existingUser)
            {
                _logger.LogWarning("User with email: {Email} already exists", dto?.Email);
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
            _logger.LogInformation("User with email: {Email} registered successfully", dto?.Email);
            return new Tuple<int, string>(1, "User Registered Succesffully!");
        }

        private string PasswordHashing(UserDto dto)
        {
            var passwordHasher = new PasswordHasher<string>();
            var hash = passwordHasher.HashPassword(dto.Email, dto.Password);
            _logger.LogInformation("Password hashed for user: {Email}", dto?.Email);
            return hash;
        }

    }
}
