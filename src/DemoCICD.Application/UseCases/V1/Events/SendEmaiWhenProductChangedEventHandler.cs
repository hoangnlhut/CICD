using DemoCICD.Contract.Abstractions.Message;
using DemoCICD.Contract.Services.V1.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoCICD.Application.UseCases.V1.Events
{
    public class SendEmaiWhenProductChangedEventHandler : IDomainHandler<DomainEvent.ProductCreated>,
        IDomainHandler<DomainEvent.ProductUpdated>,
        IDomainHandler<DomainEvent.ProductDeleted>
    {
        public Task Handle(DomainEvent.ProductCreated notification, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task Handle(DomainEvent.ProductUpdated notification, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task Handle(DomainEvent.ProductDeleted notification, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
