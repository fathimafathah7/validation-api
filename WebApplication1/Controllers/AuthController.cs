using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.DTO;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public static List<User> Users = new List<User>();
        
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var user = new User
            {
                Id = Users.Count == 0 ? 1 : Users.Max(s => s.Id) + 1,
                Name=dto.Name,
                Email=dto.Email,
                Password=dto.Password

            };
            

            Users.Add(user);
            return Ok("succesfully registered");

        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = Users.FirstOrDefault(s => s.Email == dto.Email);
            if (user == null)
                return BadRequest("not registered");
            


            var result = Users.FirstOrDefault(s => s.Password == dto.Password);
            if (result == null)
                return BadRequest("wrong password or email");
            return Ok("loggedd in successsfully");

        }

    }
}
