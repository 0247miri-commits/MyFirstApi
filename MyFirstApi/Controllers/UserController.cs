using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Zxcvbn;
using Entities;
using Service;
using static Service.DTOs.StoreDTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace MyApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class UserController : ControllerBase
    {
        private readonly ILogger<UserController> _logger;

        private IUserService _service;
        public UserController(IUserService userService, ILogger<UserController> logger )
        {
            _service = userService;
            _logger = logger;
        }
        //Now it is read from the query string (api/User?id=5)
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> Get(int id)
        {
            UserDTO? user = await _service.GetUser(id);
            if (user != null)
                return Ok(user);
            _logger.LogInformation("User {UserId} was not found", id);
            return NotFound("A user hadn't found");

        }
        [HttpPost("register")]
        public async Task<ActionResult<UserDTO>> Post([FromBody] RegisterDTO userDetails)
        {
            if (!ModelState.IsValid) // Check if the validation checks passed
            {
                return BadRequest(ModelState);
            }
            //חוזק הסיסמא
            if (!_service.VaildPassword(userDetails.password))
            {
                _logger.LogWarning("Registration rejected: password is too weak");
                return BadRequest("Check your password strength");
            }

            // נבצע בדיקה שהמייל אינו קיים במערכת עדיין
            if (!await _service.UniqueUser(userDetails.email))
            {
                _logger.LogWarning("Registration rejected: email is already registered");
                return BadRequest("Your Email is inside the system already");
            }
            int userId = await _service.InsertUser(userDetails);
           
            return CreatedAtAction(nameof(Get), new { id = userId }, userDetails);




        }
        [HttpPost("passwordStrength")]
        //The assignment asks controller actions to use DTOs (for example PasswordToCheckDto), not the type PasswordToCheck from the Entities project
        public async Task<IActionResult> Post([FromBody] PasswordToCheck userPassword)
        {
            return Ok(_service.PasswordStrong(userPassword.Password));

            
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDTO>> Post([FromBody] LoginDTO loginDetails)
        {
            if (!ModelState.IsValid) //  Check if the validation checks passed
            {
                return BadRequest(ModelState);
            }
            int? userId = await _service.UserExistsInSystem(loginDetails);
            if (userId is null)
            {
                // לא כותבים את המייל או הסיסמא ללוג כדי לא לשמור פרטים אישיים
                _logger.LogWarning("Login failed: no user matches the given email and password");
                return NotFound("User Details don't exist");
            }
            _logger.LogInformation("User {UserId} logged in", userId);
            UserDTO? user = await _service.GetUser(userId.Value);
            return Ok(user);

        }

        // עדכון פרטים למשתמש
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id,[FromBody] RegisterDTO userToUpdate)
        {
            PasswordStrengthResult passwordStrength = _service.PasswordStrong(userToUpdate.password);
            //The assignment asks to keep the password strength parameter in appsettings and read it with IConfiguration, not to write the number in the code
            if (passwordStrength.Score < 3)
            {
                _logger.LogWarning("Update of user {UserId} rejected: password is too weak", id);
                return BadRequest(passwordStrength);
            }

            await _service.UpdateUserInSystem(id, userToUpdate);
            return Ok();
           
        }
    }
}
