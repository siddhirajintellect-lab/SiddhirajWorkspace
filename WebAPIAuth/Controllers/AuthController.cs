using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebAPIAuth.Dto;
using WebAPIAuth.GenericResponses;
using WebAPIAuth.IService;
namespace WebAPIAuth.Controllers
{

    [Route("api/[Controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServices _authServices;
        public AuthController(IAuthServices authServices)
        {
            _authServices = authServices;
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult> Register([FromBody] UserDto UserData)
        {
            var result = await _authServices.RegisterUser(UserData);
            if (result.Item1 == 0)
            {
                return Ok(ResponseResult<string>.Failure(null, result.Item2));
            }
            var ResponseMessage = ResponseResult<string>.Success(null, result.Item2);
            return Ok(ResponseMessage);


        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] UserDto UserData)
        {
            var result = await _authServices.LoginUser(UserData);
            if (result.Item1 == 0)
            {
                return Ok(ResponseResult<TokenDto>.Failure(null, result.Item2.Message));
            }
            var ResponseMessage = ResponseResult<TokenDto>.Success(result.Item2, result.Item2.Message);
            return Ok(ResponseMessage);

        }
    }
}
