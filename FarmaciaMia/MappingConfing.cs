using FarmaciaMia.DTO;  
using AutoMapper;
using FarmaciaMia.Models;

namespace FarmaciaMia
{
    public class MappingConfing : Profile
    {
        public MappingConfing()
        {

            CreateMap<Cliente, ClienteDTO>().ReverseMap();
            CreateMap<Cliente, ClienteCreateDTO>().ReverseMap();
            CreateMap<Cliente, ClienteUpdateDTO>().ReverseMap();
        }
    }
}
