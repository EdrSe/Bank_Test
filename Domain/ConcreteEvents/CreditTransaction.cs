using Domain.Contracts;

namespace Domain.ConcreteEvents
{
    public record CreditTransaction(Guid Id, Guid ClientId, DateTime DateTime, decimal Amount) : ITransaction;
}
