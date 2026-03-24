namespace MyAwesomeApi.Services
{
	public interface ISystemStatusService
	{
		string GetStatusMessage(int id);
	}

	public class SystemStatusService : ISystemStatusService
	{
		public string GetStatusMessage(int id) => $"System Node {id} is Healthy";
	}
}
