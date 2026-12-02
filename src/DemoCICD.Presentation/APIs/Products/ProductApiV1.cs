using Asp.Versioning.Builder;
using DemoCICD.Contract.Extensions;
using DemoCICD.Contract.Services.V1.Product;
using DemoCICD.Contract.Shared;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static DemoCICD.Contract.Services.V1.Product.Response;

namespace DemoCICD.Presentation.APIs.Products
{
    public static class ProductApiV1
    {
        private const string BaseUrl = "/api/minimal/v{version:apiVersion}/products";

        public static IVersionedEndpointRouteBuilder MapProductApiV1(this IVersionedEndpointRouteBuilder builder)
        {
            var group = builder.MapGroup(BaseUrl).HasApiVersion(1);

            group.MapGet(string.Empty, GetProducts)
                .Produces<ResultT<PagedResult<ProductResponse>>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest);

            group.MapGet("{id}", GetProductById)
               .Produces<ResultT<ProductResponse>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest);

            return builder;
        }


        public static async Task<IResult> GetProducts(ISender sender, string? serchTerm = null,
           string? sortColumn = null,
           string? sortOrder = null,
           string? sortColumnAndOrder = null,
           int pageIndex = 1,
           int pageSize = 10)
        {
            var result = await sender.Send(new Query.GetProductsQuery(serchTerm, sortColumn,
                SortOrderExtension.ConvertStringToSortOrder(sortOrder),
                SortOrderExtension.ConvertStringToSortOrderV2(sortColumnAndOrder),
                pageIndex,
                pageSize));
            return Results.Ok(result);
        }

        public static async Task<IResult> GetProductById(ISender sender, Guid productId)
        {
            var query = new Query.GetProductByIdQuery(productId);
            var result = await sender.Send(query);
            return Results.Ok(result);
        }
    }
}
