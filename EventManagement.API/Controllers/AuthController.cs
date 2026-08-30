using EventManagement.API.DTOs.Auth;
using EventManagement.API.Helpers;
using EventManagement.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

    
        private readonly JwtHelper _jwtHelper;

        public AuthController(UserManager<ApplicationUser> userManager, IConfiguration configuration, JwtHelper jwtHelper)
        {
            _userManager = userManager;
           
            _jwtHelper = jwtHelper;
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponse>> Register([FromBody] RegisterRequest request) 
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null) {
                return BadRequest(new { Message = "This email is already registered" });
            }
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber
            };
            var res= await _userManager.CreateAsync(user, request.Password);//its will return identity result
                //That have these two propirtes
            //       public bool Succeeded { get; }                       
            //public IEnumerable<IdentityError> Errors { get; }

            if (!res.Succeeded)
            {
                return BadRequest(res.Errors);
            }
            return Ok(new RegisterResponse
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName

            });


        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var user=await _userManager.FindByEmailAsync(request.Email);
            if (user == null) 
            {
                return Unauthorized(new { Message = "Invalid email or password" });
            }
            var isValidPass=await _userManager.CheckPasswordAsync(user,request.Password);
            if (!isValidPass)
            {
                return Unauthorized(new { Message = "Invalid email or password" });

            }
            var roles = await _userManager.GetRolesAsync(user);
            var (token, expiresAt) = _jwtHelper.GenerateToken(user, roles);
            return Ok( new LoginResponse
            {
                Token = token,
                FullName = user.FullName,
                Email=user.Email!,
                ExpiresAt= expiresAt,
                Roles= roles


            });

        }


    }
}
