using Application.Behaviour;
using Domain.ConcreteEvents;
using Domain.Data.Repositories;
using Domain.Models;
using FluentValidation;
using Infrastructure.DataAccess;
using MediatR;


namespace Application.Commands
{
    public record DebitCommand(Guid id, Guid clientId, DateTime dateTime, decimal amount): PostCommand<TransactionResponse>(id);
    public class DebitCommandHandler(IEventStore _storageDB) : IRequestHandler<DebitCommand, TransactionResponse>
    {
        public async Task<TransactionResponse> Handle(DebitCommand request, CancellationToken cancellationToken)
        {
            DebitTransaction debit = new DebitTransaction(request.id,request.clientId,request.dateTime.ToUniversalTime(),request.amount);
            TransactionResponse response = await _storageDB.AddNewTransaction(debit);
            return response;
        }
    }


    public class DebitCommandValidator : AbstractValidator<DebitCommand>
    {
      

        public DebitCommandValidator()
        { 
            //sum >0 && sum < balance, data<now,
            RuleFor(c => c.amount).GreaterThan(0);
            RuleFor(c => c.dateTime).LessThanOrEqualTo(DateTime.UtcNow).WithMessage("no future date allowed");
        }
       
    }

}
