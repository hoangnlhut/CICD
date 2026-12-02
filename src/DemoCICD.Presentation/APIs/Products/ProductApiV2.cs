using Asp.Versioning.Builder;
using DemoCICD.Contract.Extensions;
using DemoCICD.Contract.Services.V2.Product;
using DemoCICD.Contract.Shared;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static DemoCICD.Contract.Services.V2.Product.Response;

namespace DemoCICD.Presentation.APIs.Products
{
    public static class ProductApiV2
    {
        // in real project, we should remove minimal in this base url, and use /api/v{version:apiVersion}/products instead
        private const string BaseUrl = "/api/minimal/v{version:apiVersion}/products";

        public static IVersionedEndpointRouteBuilder MapProductApiV2(this IVersionedEndpointRouteBuilder builder)
        {
            var group = builder.MapGroup(BaseUrl).HasApiVersion(2);

            group.MapPost(string.Empty, CreateProduct)
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest);

            group.MapGet(string.Empty, GetProducts)
                .Produces<ResultT<PagedResult<ProductResponse>>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest);

            group.MapGet("{id}", GetProductById)
               .Produces<ResultT<ProductResponse>>(StatusCodes.Status200OK)
               .Produces(StatusCodes.Status400BadRequest);

            group.MapPut("{id}", UpdateProduct)
                .Produces<Result>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest);

            group.MapDelete("{id}", DeleteProduct)
                .Produces<Result>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest);

            return builder;
        }

     


        public static async Task<IResult> GetProducts(ISender sender, string? serchTerm = null, string? sortColumn = null, string? sortOrder = null, string? sortColumnAndOrder = null, int pageIndex = 1, int pageSize = 10)
        {
            var result = await sender.Send(new Query.GetProductsQuery(serchTerm, sortColumn,
                SortOrderExtension.ConvertStringToSortOrder(sortOrder),
                SortOrderExtension.ConvertStringToSortOrderV2(sortColumnAndOrder),
                pageIndex,
                pageSize));

            return Results.Ok(result);
        }

        public static async Task<IResult> GetProductById(ISender sender, Guid id)
        {
            var query = new Query.GetProductByIdQuery(id);
            var result = await sender.Send(query);
            return Results.Ok(result);
        }

        public static async Task<IResult> CreateProduct(ISender sender, [FromBody] Command.CreateProductCommand request)
        {
            var result = await sender.Send(request);

            if (result.IsFailure)
            {
                return HandlerFailure(result);
            }

            return Results.Ok(result);
        }


        public static async Task<IResult> UpdateProduct(ISender sender, Guid id, [FromBody] Command.UpdateProductCommand request)
        {
            var updateProductCommand = new Command.UpdateProductCommand(id, request.Name, request.Price, request.Description);

            var result = await sender.Send(updateProductCommand);
            return Results.Ok(result);
        }

        public static async Task<IResult> DeleteProduct(ISender sender, Guid id)
        {
            var command = new Command.DeleteProductCommand(id);
            var result = await sender.Send(command);
            return Results.Ok(result);
        }


        #region Private Methods

        private static IResult HandlerFailure(Result result) =>
          result switch
          {
              { IsSuccess: true } => throw new InvalidOperationException(),
              IValidationResult validationResult => Results.BadRequest(CreateProblemDetails("Validation Error", StatusCodes.Status400BadRequest, result.Error, validationResult.Errors)),
              _ => Results.BadRequest(CreateProblemDetails("Bab Request", StatusCodes.Status400BadRequest, result.Error))
          };

        private static ProblemDetails CreateProblemDetails(
            string title,
            int status,
            Error error,
            Error[]? errors = null) =>
            new()
            {
                Title = title,
                Type = error.Code,
                Detail = error.Message,
                Status = status,
                Extensions = { { nameof(errors), errors } }
            };

        #endregion
    }
}
