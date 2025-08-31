using System.Threading.Tasks;
using NestStore.API.DTOs;
namespace NestStore.API.Services
{
    public interface IAuthService
    {
        Task<UserDTO> RegisterAsync(UserCreateDTO dto);
        Task<string> LoginAsync(UserLoginDTO dto);
        Task<UserDTO?> GetByIdAsync(int userId);
    }
}
