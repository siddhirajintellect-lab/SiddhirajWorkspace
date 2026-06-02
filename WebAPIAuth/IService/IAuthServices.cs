using WebAPIAuth.Dto;

namespace WebAPIAuth.IService
{
    public interface IAuthServices
    {
        Task<Tuple<int, string>> RegisterUser(UserDto dto);
    }
}
