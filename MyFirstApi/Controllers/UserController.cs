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
        //Why isn't the login logged? The assignment asks to write a log message with ILogger when a user logs in
        public UserController(IUserService userService, ILogger<UserController> logger )
        {
            _service = userService;
            _logger = logger;
        }
        //Now it is read from the query string (api/User?id=5)
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDTO>> Get(int id)
        {
            UserDTO user = await _service.GetUser(id);
            if (user!=null)
                return Ok(user);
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
                return BadRequest("Check your password strength");

            // נבצע בדיקה שהמייל אינו קיים במערכת עדיין
            if (!await _service.UniqueUser(userDetails.email))
                return BadRequest("Your Email is inside the system already");
            int userId =await _service.InsertUser(userDetails);
           
            return CreatedAtAction(nameof(Get), new { id = userId }, userDetails);




        }
        [HttpPost("passwordStrength")]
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
                return NotFound("User Details don't exist");
            UserDTO? user = await _service.GetUser(userId.Value);
            return Ok(user);

        }

        // עדכון פרטים למשתמש
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id,[FromBody] RegisterDTO userToUpdate)
        {
            //The assignment asks the strength threshold to be read from the config with IConfiguration, not written as a number in the code
            if ( _service.PasswordStrong(userToUpdate.password).Score<3)
                return BadRequest(_service.PasswordStrong(userToUpdate.password));

            await _service.UpdateUserInSystem(id, userToUpdate);
            return Ok();
           
        }
    }
}
