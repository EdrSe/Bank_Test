using Application.Behaviour;
using Domain.ConcreteEvents;
using Domain.Data.Repositories;
using Domain.Models;
using FluentValidation;

using MediatR;

namespace Application.Commands
{
    public record CreditCommand(Guid id, Guid clientId, DateTime dateTime, decimal amount) : PostCommand<TransactionResponse>(id);
    internal class CreditCommandHandler(IEventStore _storageDB) : IRequestHandler<CreditCommand, TransactionResponse>
    {
        public async Task<TransactionResponse> Handle(CreditCommand request, CancellationToken cancellationToken)
        {
            CreditTransaction credit= new CreditTransaction(request.id, request.clientId, request.dateTime.ToUniversalTime(), request.amount);

            TransactionResponse response = await _storageDB.AddNewTransaction(credit);
            return response;
        }
    }

    public class CreditCommandValidator : AbstractValidator<CreditCommand>
    {
       
        public CreditCommandValidator()
        {
            //sum >0 && sum < balance, data<now,
            RuleFor(c => c.amount).GreaterThan(0).WithMessage("negative sum");
            RuleFor(c => c.dateTime).LessThanOrEqualTo(DateTime.UtcNow).WithMessage("no future date allowed");
        }
    }
}
