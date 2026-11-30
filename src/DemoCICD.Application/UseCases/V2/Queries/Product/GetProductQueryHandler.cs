using AutoMapper;
using DemoCICD.Contract.Abstractions.Message;
using DemoCICD.Contract.Services.V2.Product;
using DemoCICD.Contract.Shared;
using DemoCICD.Domain.Abstractions.Dappers;
using DemoCICD.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Printing;
using static DemoCICD.Contract.Services.V2.Product.Response;

namespace DemoCICD.Application.UseCases.V2.Queries.Product
{
    public sealed class GetProductQueryHandler : IQueryHandler<Query.GetProductsQuery, PagedResult<ProductResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetProductQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        public async Task<ResultT<PagedResult<ProductResponse>>> Handle(Query.GetProductsQuery request, CancellationToken cancellationToken)
        {
            var newRequest = request with
            {
                pageIndex = request.pageIndex <= 0 ? PagedResult<Domain.Entities.Product>.DefaultPageIndex : request.pageIndex,
                pageSize = request.pageSize <= 0
                ? PagedResult<Domain.Entities.Product>.DefaultPageSize
                : request.pageSize > PagedResult<Domain.Entities.Product>.UpperPageSize
                ? PagedResult<Domain.Entities.Product>.UpperPageSize : request.pageSize
            };

            var getAllProducts = await _unitOfWork.ProductRepository.GetAllAsync(newRequest);

            var totalCount = await _unitOfWork.ProductRepository.GetAllAsync();

            var productPagedResult = PagedResult<Domain.Entities.Product>.Create(getAllProducts.ToList(),
                newRequest.pageIndex,
                newRequest.pageSize,
                totalCount.Count);

            var result = _mapper.Map<PagedResult<ProductResponse>>(productPagedResult);

            return Result.Success(result);
        }
    }
}
