using WebAPIAuth.Dto;
namespace WebAPIAuth.IService
{
    public interface IJsonPlaceholderService
    {
        Task<JsonPlaceholderUserDto?> GetUserAsync(int id);
    }
}
