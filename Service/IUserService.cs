using Entities;
using static Service.DTOs.StoreDTOs;

namespace Service
{
    public interface IUserService
    {
        Task<UserDTO?> GetUser(int id);
        Task<int> InsertUser(RegisterDTO user);
        PasswordStrengthResult PasswordStrong(string password);
        Task<bool> UniqueUser(string email);
        Task UpdateUserInSystem(int id, RegisterDTO userToUpdate);
        Task<int> UserExistsInSystem(LoginDTO user);
        //The assignment asks all functions to use async/await and return Task<T>: is this method still needed as bool?
        bool VaildPassword(string password);
    }
}