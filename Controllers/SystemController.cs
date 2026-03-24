using Microsoft.AspNetCore.Mvc;
using MyAwesomeApi.Services;

namespace MyAwesomeApi.Controllers
{
    [ApiController]
	[Route("api/[controller]")]
	public class SystemController : ControllerBase
	{
		private readonly ISystemStatusService _statusService;

		// Constructor Injection
		public SystemController(ISystemStatusService statusService)
		{
			_statusService = statusService;
		}

		[HttpGet("ping/{id:int}")]
		public IActionResult Ping(int id)
		{
			return Ok(_statusService.GetStatusMessage(id));
		}
	}
}
