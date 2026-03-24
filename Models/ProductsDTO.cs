using System.ComponentModel.DataAnnotations;

namespace MyAwesomeApi.Models
{
	public class ProductCreateDto
	{
		[Required]
		[StringLength(100)]
		public string Name { get; set; } = string.Empty;

		[Range(0.01, 10000)]
		public decimal Price { get; set; }
	}

	public class ProductReadDto
	{
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public decimal Price { get; set; }
		// We could hide sensitive fields here if we had them
	}
}
