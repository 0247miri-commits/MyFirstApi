using AutoMapper;
using Entities;
using Repository;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Zxcvbn;
using static Service.DTOs.StoreDTOs;


namespace Service
{
    public class UserService : IUserService
    {
        private readonly IMapper _mapper;

        private readonly IUserRepository _repository;
        // יצירת מופע של UserRepository עם IUserRepository
        public UserService(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<UserDTO?> GetUser(int id)
        {

            User user =  await _repository.GetUserFromDb(id);
            return _mapper.Map<UserDTO?>(user);

        }

        public bool VaildPassword(string password)
        {
            var result = Core.EvaluatePassword(password);

            if (result.Score < 3)
                return false;
            return true;
        }



        public async Task<bool> UniqueUser(string email)
        {

            if (!await _repository.UniqueEmail(email))
                return    false;
            return true;

        }
        public async Task<int> InsertUser(RegisterDTO user)
        {

            int userId =  await _repository.InsertUserToDb(_mapper.Map<User>(user));
            return userId;
           

        }
        public PasswordStrengthResult PasswordStrong(string password)
        {
            var result = Core.EvaluatePassword(password);
            if (result.Score < 3)
                return new PasswordStrengthResult
                {
                    Score = result.Score,
                    Massage = "Your password is too easy",
                    Warning = result.Feedback.Warning,
                    Suggestions = result.Feedback.Suggestions

                };

            return new PasswordStrengthResult
            {
                Score = result.Score,
                Massage = "Good Password",
                Warning = result.Feedback.Warning,
                Suggestions = result.Feedback.Suggestions
            };

        }
        public async Task<int> UserExistsInSystem(LoginDTO user)
        {
            int res = await _repository.UserExistsInDb(_mapper.Map<LoginDetails>(user));
            if (res == default(int))
                return -1;


            else
                return await _repository.UserExistsInDb(_mapper.Map<LoginDetails>(user));
        }
        public async Task UpdateUserInSystem(int id, RegisterDTO userToUpdate)
        {
            await _repository.UpdateUserInDb(id, _mapper.Map<User>(userToUpdate));
        }
    }
}
