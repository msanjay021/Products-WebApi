using AutoMapper;
using MyAwesomeApi.Models;
using MyAwesomeApi.Models.Entities;

namespace MyAwesomeApi.Services
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
			CreateMap<Product, ProductReadDto>();
			CreateMap<ProductCreateDto, Product>();
		}
	}
}
