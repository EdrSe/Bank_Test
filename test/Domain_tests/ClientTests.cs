using Domain;
using Domain.ConcreteEvents;
using Domain.Contracts;

namespace Domain_tests
{
    public class ClientTests
    {
        public Guid clId;
        public List<ITransaction> transactions;
        public ClientTests()
        {
              clId = new Guid();

        transactions = new List<ITransaction>
            {
                new CreditTransaction(Guid.NewGuid(), clId, DateTime.UtcNow.AddDays(-3), 100),
                new DebitTransaction(Guid.NewGuid(),clId , DateTime.UtcNow.AddDays(-2), 50),
                new CreditTransaction(Guid.NewGuid(), clId, DateTime.UtcNow.AddDays(-4), 300)
            };
        }

        [Fact]
        public void Redo_wrongId_throwsError()
        {
            
            Guid otherId=Guid.NewGuid();
            transactions.Add(new DebitTransaction(Guid.NewGuid(), otherId, DateTime.UtcNow.AddDays(-2), 100));
         

            Assert.Throws<Exception>(()=>ClientEntity.Redo(transactions,clId));
        }
        [Fact]
        public void Redo_okId_okResult()
        {
            transactions.Add(new DebitTransaction(Guid.NewGuid(), clId, DateTime.UtcNow.AddDays(-2), 50));

            var client = ClientEntity.Redo(transactions, clId);

            Assert.Equal(100-50+300-50, client.Balance);
        }
    }
}
