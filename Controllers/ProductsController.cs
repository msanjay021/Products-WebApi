using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAwesomeApi.Data;
using MyAwesomeApi.Models;
using MyAwesomeApi.Models.Entities;
using System.Threading.Tasks;

namespace MyAwesomeApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProductsController : ControllerBase
	{
		private readonly AppDbContext _context;
		private readonly IMapper _mapper;

		public ProductsController(AppDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}

		[AllowAnonymous]
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Product>>> ReadAll()
		{
			if (ModelState.IsValid)
			{
				throw new Exception("Database exploded!");
				var products = await _context.Products.ToListAsync();
				var productReadDto = _mapper.Map<IEnumerable<ProductReadDto>>(products);
				return Ok(productReadDto);
			}
			return BadRequest();
		}

		[HttpGet("{id:int}")]
		public async Task<ActionResult<Product>> Read(int id)
		{
			if (ModelState.IsValid)
			{
				var product = await _context.Products.FindAsync(id);
				if (product == null)
				{
					return NotFound();
				}
				var productReadDto = _mapper.Map<ProductReadDto>(product);
				return Ok(productReadDto);
			}
			return BadRequest();
		}

		[Authorize]
		[HttpPost]
		public async Task<ActionResult> Create(ProductCreateDto productDto)
		{
			if (ModelState.IsValid)
			{
				// Map DTO -> Entity
				var product = _mapper.Map<Product>(productDto);

				// Adds the new product to the tracker
				_context.Products.Add(product);

				// Persists the changes to the SQLite app.db file
				await _context.SaveChangesAsync();

				var readDto = _mapper.Map<ProductReadDto>(product);

				// Returns a 201 Created status and the location of the new resource
				return CreatedAtAction(nameof(Read), new { id = readDto.Id }, readDto);
			}
			return BadRequest();
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> Update(int id, Product product)
		{
			if (id != product.Id)
			{
				return BadRequest("ID mismatch");
			}

			// Tells EF Core that this object already exists but has been modified
			_context.Entry(product).State = EntityState.Modified;

			try
			{
				await _context.SaveChangesAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				throw;
			}

			return NoContent(); // 204 No Content is the standard response for a successful PUT
		}

		// DELETE: api/products/5
		[HttpDelete("{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			var product = await _context.Products.FindAsync(id);
			if (product == null)
			{
				return NotFound();
			}

			_context.Products.Remove(product);
			await _context.SaveChangesAsync();

			return NoContent();
		}
	}
}
