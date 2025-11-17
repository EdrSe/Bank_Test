using Domain.Contracts;


namespace Domain.ConcreteEvents
{
    public record DebitTransaction(Guid Id, Guid ClientId, DateTime DateTime, decimal Amount) : ITransaction;
}
