using AutoMapper;
using Version1 = DemoCICD.Contract.Services.V1.Product;
using Version2= DemoCICD.Contract.Services.V2.Product;
using DemoCICD.Contract.Shared;

namespace DemoCICD.Application.Mappers
{
    public class ServiceProfile : Profile
    {
        public ServiceProfile()
        {
            #region version 1
            CreateMap<Domain.Entities.Product, Version1.Response.ProductResponse>().ReverseMap();
            CreateMap<Version1.Command.CreateProductCommand, Domain.Entities.Product>().ReverseMap();
            CreateMap<Version1.Command.UpdateProductCommand, Domain.Entities.Product>().ReverseMap();
            CreateMap<PagedResult<Domain.Entities.Product>, PagedResult<Version1.Response.ProductResponse>>().ReverseMap();
            #endregion

            #region version 2
            CreateMap<Domain.Entities.Product, Version2.Response.ProductResponse>().ReverseMap();
            CreateMap<Version2.Command.CreateProductCommand, Domain.Entities.Product>().ReverseMap();
            CreateMap<Version2.Command.UpdateProductCommand, Domain.Entities.Product>().ReverseMap();
            CreateMap<PagedResult<Domain.Entities.Product>, PagedResult<Version2.Response.ProductResponse>>().ReverseMap();
            #endregion
        }
    }
}
