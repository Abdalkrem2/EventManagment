using AutoMapper;
using EventManagement.API.DTOs;
using EventManagement.API.DTOs.Category;
using EventManagement.API.Models;


namespace EventManagement.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
           
            CreateMap<Category, CategoryResponse>();
           
        }
    }
}