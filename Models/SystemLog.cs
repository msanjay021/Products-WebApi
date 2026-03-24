namespace MyAwesomeApi.Models
{
	public class SystemLog
	{
		public int Id { get; set; }
		public string Message { get; set; }
		public string Severity { get; set; } // e.g., "High", "Low"
	}
}
