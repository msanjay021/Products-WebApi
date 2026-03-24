using Microsoft.AspNetCore.Mvc;
using MyAwesomeApi.Services;

namespace MyAwesomeApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly ITokenService _tokenService;

		public AuthController(ITokenService tokenService)
		{
			_tokenService = tokenService;
		}

		[HttpPost("login")]
		public IActionResult Login(string username, string password)
		{
			// IN REAL LIFE: Check database for user and verify hashed password
			if (username == "admin" && password == "password123")
			{
				var token = _tokenService.CreateToken(username, "Admin");
				return Ok(new { token });
			}

			return Unauthorized("Invalid credentials");
		}
	}
}
