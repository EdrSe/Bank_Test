using Application.Behaviour;
using Domain.Data.Repositories;
using Domain.Models;
using MediatR;

namespace Application.Commands
{
    public record RevertCommand(Guid id) :PostCommand<TransactionResponse>(id);

    public class RevertCommandHandler(IEventStore _storeDB) : IRequestHandler<RevertCommand, TransactionResponse>
    {
        public async Task<TransactionResponse> Handle(RevertCommand request, CancellationToken cancellationToken)
        {
            TransactionResponse response=await _storeDB.RevertTransaction(request.id);
            return response;
        }
    }

}
