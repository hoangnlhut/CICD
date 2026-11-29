using AutoMapper;
using DemoCICD.Contract.Abstractions.Message;
using DemoCICD.Contract.Services.V2.Product;
using DemoCICD.Contract.Shared;
using DemoCICD.Domain.Abstractions.Dappers;
using DemoCICD.Domain.Abstractions.Repositories;
using static DemoCICD.Domain.Exceptions.ProductException;

namespace DemoCICD.Application.UseCases.V2.Commands.Product
{
    public sealed class UpdateProductCommandHandler : ICommandHandler<Command.UpdateProductCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result> Handle(Command.UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(request.Id);
            if (product == null)
            {
                throw new ProductNotFoundException(request.Id);
            }

            var entity = _mapper.Map<Domain.Entities.Product>(request);

            var result = await _unitOfWork.ProductRepository.UpdateAsync(entity);

            return Result.Success(result);
        }
    }
}
