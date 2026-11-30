using System;
using System.Collections.Generic;
using System.Text;

using AutoMapper;
using VinylStore.Core.DTOs;
using VinylStore.Core.Entities;

namespace VinylStore.Infrastructure.Mappings
{
    public class InventoryProfile : Profile
    {
        public InventoryProfile()
        {
            // Entidad de movimiento a DTO de consulta
            CreateMap<Inventorymovement, InventorymovementDto>();

            // Entidad Vinyl a DTO de existencias
            CreateMap<Vinyl, InventoryStockDto>()
                .ForMember(
                    dest => dest.VinylId,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(
                    dest => dest.IsActive,
                    opt => opt.MapFrom(src => src.IsActive == true));
        }
    }
}
