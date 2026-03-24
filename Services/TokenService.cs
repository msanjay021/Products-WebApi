using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MyAwesomeApi.Services
{
	public interface ITokenService
	{
		string CreateToken(string username, string role);
	}

	public class TokenService : ITokenService
	{
		private readonly IConfiguration _config;
		private readonly SymmetricSecurityKey _key;

		public TokenService(IConfiguration config)
		{
			_config = config;
			// Grab the secret key we put in appsettings.json
			_key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
		}

		public string CreateToken(string username, string role)
		{
			// 1. Define the Claims (User info inside the token)
			var claims = new List<Claim> {
			new Claim(JwtRegisteredClaimNames.NameId, username),
			new Claim(ClaimTypes.Role, role)
		};

			// 2. Define the Signing Credentials (Our secret signature)
			var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);

			// 3. Create the Token Descriptor
			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(claims),
				Expires = DateTime.Now.AddDays(7),
				SigningCredentials = creds,
				Issuer = _config["Jwt:Issuer"],
				Audience = _config["Jwt:Audience"]
			};

			// 4. Generate the string
			var tokenHandler = new JwtSecurityTokenHandler();
			var token = tokenHandler.CreateToken(tokenDescriptor);

			return tokenHandler.WriteToken(token);
		}
	}
}
