using AutoMapper;
using Darian.Service.Application.DTOs.Cars;
using Darian.Service.Domain.Entities.Cars;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Darian.Service.Infrastructure.Mappers.Cars
{
    public class CarsMapper : Profile
    {
        public CarsMapper()
        {
            CreateMap<Car, CarCreateDto>().ReverseMap();
            CreateMap<Car, CarUpdateDto>().ReverseMap();

            CreateMap<Car, CarsGetLines>()
                .ForMember(dest => dest.WorkerName,
                opt => opt.MapFrom(src => src.Worker != null ? src.Worker.Name : default));
        }
    }
}
