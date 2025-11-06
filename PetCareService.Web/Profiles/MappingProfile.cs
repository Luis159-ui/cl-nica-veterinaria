using AutoMapper;
using PetCareService.Domain.Entities;
using PetCareService.Web.DTOs;

namespace PetCareService.Web.Profiles;

public class MappingProfile : Profile
{
 public MappingProfile()
 {
 CreateMap<Servicio, ServicioDto>().ReverseMap();
 }
}
