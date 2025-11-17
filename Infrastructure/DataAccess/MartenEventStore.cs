using Domain;
using Domain.ConcreteEvents;
using Domain.Contracts;
using Domain.CustomExceptions;
using Domain.Data.Repositories;
using Domain.Models;
using Marten;

namespace Infrastructure.DataAccess
{
    public class MartenEventStore(IDocumentSession _eventstore) : IEventStore
    {
        public async Task<TransactionResponse> AddNewTransaction(ITransaction trans)
        {
            _eventstore.Events.Append(trans.ClientId, trans);
            await _eventstore.SaveChangesAsync();

            ClientEntity? client = await _eventstore.Events.AggregateStreamAsync<ClientEntity>(trans.ClientId);
            if (client == null)
            {
                throw new NotFoundException();
            } 

            return new TransactionResponse(trans.DateTime,client.Balance);

        }
        public async Task<TransactionResponse> RevertTransaction(Guid transId)
        {
            

            ITransaction? orig = (ITransaction?)await _eventstore.Query<CreditTransaction>()
                 .Where(x => x.Id == transId)
                 .SingleOrDefaultAsync()
                 ?? (ITransaction?)await _eventstore.Query<DebitTransaction>()
                 .Where(x => x.Id == transId)
                 .SingleOrDefaultAsync();


            if (orig == null)
            {
                throw new NotFoundException();
            }

            ClientEntity client = await GetClient(orig.ClientId);

            
            ITransaction reverted = client.RevertTransaction(orig,true);
            _eventstore.Events.Append(client.ClientId,reverted);
            await _eventstore.SaveChangesAsync();

            ClientEntity UpdatedClient = await GetClient(orig.ClientId);

            return new TransactionResponse(DateTime.UtcNow,UpdatedClient.Balance);
        }

        public async Task<ClientEntity> GetClient(Guid clientId)
        {
            ClientEntity? client = await _eventstore.Events.AggregateStreamAsync<ClientEntity>(clientId);

            return client ?? throw new NotFoundException();
          
        }

       
    }
}
