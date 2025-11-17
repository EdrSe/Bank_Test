using Domain.Contracts;
using Domain.Models;

namespace Domain.Data.Repositories
{
    public interface IEventStore
    {
        Task<TransactionResponse> AddNewTransaction(ITransaction trans);
        Task<TransactionResponse> RevertTransaction(Guid transId);
        Task<ClientEntity> GetClient(Guid clientId);
    }
}
