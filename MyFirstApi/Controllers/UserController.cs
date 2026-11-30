using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Zxcvbn;
using Entities;
using Service;
using static Service.DTOs.StoreDTOs;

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
            UserDTO user = await _service.GetUser(id);
            if (user!=null)
                return Ok(user);
            return NotFound("A user hadn't found");

        }
        [HttpPost("register")]
        //The assignment asks all functions to use async/await and return Task<T>: check the signature of Post and the other methods
        public async Task<ActionResult<UserDTO>> Post([FromBody] RegisterDTO userDetails)
        {
            if (!ModelState.IsValid) // Check if the validation checks passed
            {
                return BadRequest(ModelState);
            }
            //חוזק הסיסמא
           //Where is the password strength check done for the update? The assignment asks PUT with a weak password to return 400
           if (!_service.VaildPassword(userDetails.password))
                return BadRequest("Check your password strength");

            // נבצע בדיקה שהמייל אינו קיים במערכת עדיין
            if (!await _service.UniqueUser(userDetails.email))
                return BadRequest("Your Email is inside the system already");
            int userId =await _service.InsertUser(userDetails);
           
            return CreatedAtAction(nameof(Get), new { id = userId }, userDetails);




        }
        [HttpPost("passwordStrength")]
        //The assignment asks all functions to use async/await and return Task<T>: this method is not async
        public IActionResult Post([FromBody] PasswordToCheck userPassword)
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
            int id = await _service.UserExistsInSystem(loginDetails);
           if (id==-1)
            return NotFound("User Details don't exist");
          UserDTO user = await _service.GetUser(id);
           return Ok(user);

        }

        // עדכון פרטים למשתמש
        [HttpPut("{id}")]
        //The assignment asks PUT to return Ok(): change Task to Task<IActionResult> and return Ok() at the end
        public async Task Put(int id,[FromBody] RegisterDTO userToUpdate)
        {
            await _service.UpdateUserInSystem(id, userToUpdate);
           
        }
    }
}
