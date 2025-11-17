using Domain;
using Domain.ConcreteEvents;
using Domain.Contracts;
using Domain.Data;
using Domain.Data.Repositories;
using Domain.Models;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infrastructure.DataAccess
{
    public class EventStore(TestAppContext _context) :IEventStore
    {
       
        public async Task<TransactionResponse> AddNewTransaction(ITransaction trans)
        {
            StoredTransaction stored=await SaveTransaction(trans);

            ClientEntity client = await GetClient(stored.clId);

            return new TransactionResponse(stored.dateAdded,client.Balance);
        }

        public async Task<TransactionResponse> RevertTransaction(Guid transId)
        {
            StoredTransaction? trans = await _context.TransactionsTable.FirstOrDefaultAsync(x => x.transId == transId);
            if (trans == null)
            {
                throw new Exception();
            }
            ClientEntity client = await GetClient(trans.clId);

            var type = Type.GetType(trans.transType);
            ITransaction trn = (ITransaction)JsonSerializer.Deserialize(trans.transData, type);

            ITransaction reverted = client.RevertTransaction(trn);
            await SaveTransaction(reverted);
            return new TransactionResponse(reverted.DateTime, client.Balance);

        }

        public async Task<ClientEntity> GetClient(Guid clientId)
        {
            List<StoredTransaction> transactions = await _context.TransactionsTable.Where(x => x.clId == clientId).OrderBy(x=>x.dateAdded).ToListAsync();

            List<ITransaction> itrans = new();
            foreach (StoredTransaction trans in transactions)
            {
                var type = Type.GetType(trans.transType);
                ITransaction trn = (ITransaction)JsonSerializer.Deserialize(trans.transData,type);
                itrans.Add(trn);
            }
            ClientEntity client = ClientEntity.Redo(itrans,clientId);
            return client;
        }

        private async Task<StoredTransaction> SaveTransaction(ITransaction trans)
        {
            string json = JsonSerializer.Serialize(trans, trans.GetType());
            StoredTransaction trtoDb = new StoredTransaction(trans.Id, trans.ClientId, trans.DateTime, trans.GetType().AssemblyQualifiedName, json);
            _context.TransactionsTable.Add(trtoDb);
            await _context.SaveChangesAsync();
            return trtoDb;
        }
    }
}
