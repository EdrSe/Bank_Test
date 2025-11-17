using Domain;
using Domain.Data.Repositories;
using Domain.Models;
using MediatR;


namespace Application.Queries
{
    public record BalanceQuery(Guid id) : IRequest<TransactionResponse>;
    public class GetBalanceQueryHandler(IEventStore _ebentDB) : IRequestHandler<BalanceQuery, TransactionResponse>
    {
        public async Task<TransactionResponse> Handle(BalanceQuery request, CancellationToken cancellationToken)
        {
            ClientEntity client = await _ebentDB.GetClient(request.id);
            return new TransactionResponse(DateTime.UtcNow,client.Balance);
           
        }
    }
}
