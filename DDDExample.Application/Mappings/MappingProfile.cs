using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using DDDExample.Application.DTOs;
using DDDExample.Domain.Entities;
namespace DDDExample.Application.Mappings
{public class MappingProfile : Profile
  {
      public MappingProfile()
      {
                   CreateMap<Product, ProductDto>().ReverseMap();
                   CreateMap<Inventory, InventoryDto>().ReverseMap();
CreateMap<Inventory, InventoryDto>().ReverseMap();


          // Configuraciones de mapeo adicionales
      }
  }
}