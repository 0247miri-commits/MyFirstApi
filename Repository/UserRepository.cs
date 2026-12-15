using Entities;
using System.Text.Json;


using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
namespace Repository
{
    public class UserRepository : IUserRepository
    {

        private readonly storeDBContext _context;
        private readonly ILogger<UserRepository> _logger;
        public UserRepository(storeDBContext context, ILogger<UserRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
      

        public async Task<User?> GetUserFromDb(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> UniqueEmail(string email)
        {
            return !await _context.Users.AnyAsync(u => u.Email == email);
        }
      
        async public Task<int> InsertUserToDb(User user)
        {
            _context.Users.Add(user);

            await _context.SaveChangesAsync();
            _logger.LogInformation("User {UserId} registered", user.Id);
            return user.Id;
        }

        // התאמה בין מייל לתז
        public async Task<int>   UserExistsInDb(LoginDetails loginDetails)
        {
            return await _context.Users
                  .Where(u => u.Email == loginDetails.Email && u.Password == loginDetails.Password)
                  .Select(u => u.Id)
                  .FirstOrDefaultAsync();
        }



        public async Task UpdateUserInDb(int id, User userToUpdate)
        {
            User? existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (existingUser is null)
            {
                _logger.LogWarning("Update skipped: user {UserId} was not found", id);
                return;
            }

            existingUser.First_name = userToUpdate.First_name;
            existingUser.Last_name = userToUpdate.Last_name;
            existingUser.Email = userToUpdate.Email;
            existingUser.Password = userToUpdate.Password;

            await _context.SaveChangesAsync();
            _logger.LogInformation("User {UserId} updated their details", id);
        }

    
    }
}

