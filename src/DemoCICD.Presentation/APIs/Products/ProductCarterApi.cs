using Carter;
using DemoCICD.Contract.Extensions;
using DemoCICD.Contract.Shared;
using DemoCICD.Presentation.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Version1 = DemoCICD.Contract.Services.V1.Product;
using Version2 = DemoCICD.Contract.Services.V2.Product;

namespace DemoCICD.Presentation.APIs.Products
{
    // this is a carter endpoint, is a better than product api V1 and product api V2, because it is more minimal and show on swagger
    public class ProductCarterApi : ApiEndpoint, ICarterModule
    {
        private const string BaseUrl = "/api/carter/v{version:apiVersion}/products";

        public void AddRoutes(IEndpointRouteBuilder app)
        {
            var group1 = app.NewVersionedApi("products-carter-on-swagger").MapGroup(BaseUrl).HasApiVersion(1);

            group1.MapGet(string.Empty, GetProductsV1)
                .Produces<ResultT<PagedResult<Version1.Response.ProductResponse>>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest);

            group1.MapGet("{id}", GetProductByIdV1)
               .Produces<ResultT<Version1.Response.ProductResponse>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest);

            //================================================================

            var group2 = app.NewVersionedApi("products-carter-on-swagger").MapGroup(BaseUrl).HasApiVersion(2);

            group2.MapPost(string.Empty, CreateProductV2)
               .Produces(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest);

            group2.MapGet(string.Empty, GetProductsV2)
                .Produces<ResultT<PagedResult<Version2.Response.ProductResponse>>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest);

            group2.MapGet("{id}", GetProductByIdV2)
               .Produces<ResultT<Version2.Response.ProductResponse>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest);

            group2.MapPut("{id}", UpdateProductV2)
                .Produces<Result>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest);

            group2.MapDelete("{id}", DeleteProductV2)
                .Produces<Result>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest);
        }

        #region ============ Version 1 - using Ef ===============
        public static async Task<IResult> GetProductsV1(ISender sender, string? serchTerm = null,
           string? sortColumn = null,
           string? sortOrder = null,
           string? sortColumnAndOrder = null,
           int pageIndex = 1,
           int pageSize = 10)
        {
            var result = await sender.Send(new Version1.Query.GetProductsQuery(serchTerm, sortColumn,
                SortOrderExtension.ConvertStringToSortOrder(sortOrder),
                SortOrderExtension.ConvertStringToSortOrderV2(sortColumnAndOrder),
                pageIndex,
                pageSize));
            return Results.Ok(result);
        }

        public static async Task<IResult> GetProductByIdV1(ISender sender, Guid productId)
        {
            var query = new Version1.Query.GetProductByIdQuery(productId);
            var result = await sender.Send(query);
            return Results.Ok(result);
        }
        #endregion

        #region ============ Version 2 - using Dapper===============
        public static async Task<IResult> GetProductsV2(ISender sender, string? serchTerm = null, string? sortColumn = null, string? sortOrder = null, string? sortColumnAndOrder = null, int pageIndex = 1, int pageSize = 10)
        {
            var result = await sender.Send(new Version2.Query.GetProductsQuery(serchTerm, sortColumn,
                SortOrderExtension.ConvertStringToSortOrder(sortOrder),
                SortOrderExtension.ConvertStringToSortOrderV2(sortColumnAndOrder),
                pageIndex,
                pageSize));

            return Results.Ok(result);
        }

        public static async Task<IResult> GetProductByIdV2(ISender sender, Guid id)
        {
            var query = new Version2.Query.GetProductByIdQuery(id);
            var result = await sender.Send(query);
            return Results.Ok(result);
        }

        public static async Task<IResult> CreateProductV2(ISender sender, [FromBody] Version2.Command.CreateProductCommand request)
        {
            var result = await sender.Send(request);

            if (result.IsFailure)
            {
                return HandlerFailure(result);
            }

            return Results.Ok(result);
        }


        public static async Task<IResult> UpdateProductV2(ISender sender, Guid id, [FromBody] Version2.Command.UpdateProductCommand request)
        {
            var updateProductCommand = new Version2.Command.UpdateProductCommand(id, request.Name, request.Price, request.Description);

            var result = await sender.Send(updateProductCommand);
            return Results.Ok(result);
        }

        public static async Task<IResult> DeleteProductV2(ISender sender, Guid id)
        {
            var command = new Version2.Command.DeleteProductCommand(id);
            var result = await sender.Send(command);
            return Results.Ok(result);
        }
        #endregion
    }
}
