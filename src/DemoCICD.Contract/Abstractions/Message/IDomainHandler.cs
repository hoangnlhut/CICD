using MediatR;

namespace DemoCICD.Contract.Abstractions.Message
{
    public interface IDomainHandler<TEvent> : INotificationHandler<TEvent>
        where TEvent : IDomainEvent
    {
    }
}
