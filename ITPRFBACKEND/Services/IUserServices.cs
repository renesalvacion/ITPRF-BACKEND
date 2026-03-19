using ITPRFBACKEND.DTO;
using ITPRFBACKEND.UserModels;

namespace ITPRFBACKEND.Services
{
    public interface IUserServices
    {
        Task<(Crud? User, string Message, bool Success)> LoginServices(UserLoginDto dto);
    }
}
