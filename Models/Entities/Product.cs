namespace MyAwesomeApi.Models.Entities
{
	public class Product
	{
		public int Id { get; set; } // Primary Key
		public string Name { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	}
}
