using AutoMapper;
using DemoCICD.Contract.Abstractions.Message;
using DemoCICD.Contract.Enumerations;
using DemoCICD.Contract.Services.V2.Product;
using DemoCICD.Contract.Shared;
using DemoCICD.Domain.Abstractions.Dappers;
using DemoCICD.Domain.Abstractions.Dappers.Repositories.Product;
using DemoCICD.Domain.Abstractions.Repositories;
using DemoCICD.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Linq.Expressions;
using static DemoCICD.Contract.Services.V2.Product.Response;

namespace DemoCICD.Application.UseCases.V2.Queries.Product
{
    public sealed class GetProductQueryHandler : IQueryHandler<Query.GetProductsQuery, List<ProductResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetProductQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        public async Task<ResultT<List<ProductResponse>>> Handle(Query.GetProductsQuery request, CancellationToken cancellationToken)
        {
            var getAllProducts = await _unitOfWork.ProductRepository.GetAllAsync();

            var result = _mapper.Map<List<ProductResponse>>(getAllProducts.ToList());

            return Result.Success(result);
        }
    }
}
