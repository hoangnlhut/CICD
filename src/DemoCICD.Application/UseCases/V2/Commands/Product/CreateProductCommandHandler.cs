using AutoMapper;
using DemoCICD.Contract.Abstractions.Message;
using DemoCICD.Contract.Services.V2.Product;
using DemoCICD.Contract.Shared;
using DemoCICD.Domain.Abstractions.Dappers;
using DemoCICD.Domain.Abstractions.Repositories;

namespace DemoCICD.Application.UseCases.V2.Commands.Product
{
    public sealed class CreateProductCommandHandler : ICommandHandler<Command.CreateProductCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result> Handle(Command.CreateProductCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Domain.Entities.Product>(request);
            entity.Id = Guid.CreateVersion7();

            var result = await _unitOfWork.ProductRepository.AddAsync(entity);

            return Result.Success(result);
        }
    }
}
