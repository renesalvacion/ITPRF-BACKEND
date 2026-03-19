using ITPRFBACKEND.DTO;
using ITPRFBACKEND.UserModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ITPRFBACKEND.Services
{
    public class UserServices : IUserServices
    {
        public readonly CrudDbContext _userContext;
        public UserServices(CrudDbContext userContext) 
        {
            _userContext = userContext;
        }
        public async Task<(Crud? User, string Message, bool Success)> LoginServices(UserLoginDto dto)
        {
            var user = await _userContext.Cruds.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return (null, "User doesn't exist! Please input login again.", false);

            var passwordHasher = new PasswordHasher<Crud>();
            var result = passwordHasher.VerifyHashedPassword(user, user.Password, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                return (null, "Invalid password! Please try again.", false);

            return (user, "Login Successful", true);
        }
    }
}
