using Application.Commands;
using Domain;
using Domain.ConcreteEvents;
using Domain.Models;
using FluentAssertions;
using JasperFx.Events;
using Marten;
using System.Threading.Tasks;
using Testcontainers.PostgreSql;

namespace Application_tests
{
    public class HandlersTests_Marten:IAsyncLifetime
    {
        private PostgreSqlContainer _fakeDB;
        IDocumentStore _store = default!;
        Domain.Data.Repositories.IEventStore _eventStore = default!;
        public HandlersTests_Marten()
        {
            _fakeDB = new PostgreSqlBuilder().WithDatabase("db").WithUsername("postgres").WithPassword("postgres").Build();
        }

        public async Task DisposeAsync()
        {
          await _fakeDB.StopAsync();
        }

        public async Task InitializeAsync()
        {
            await _fakeDB.StartAsync();
            _store = DocumentStore.For(opts =>
            {
                opts.Connection(_fakeDB.GetConnectionString());
                opts.Events.AddEventType(typeof(CreditTransaction));
                opts.Events.AddEventType(typeof(DebitTransaction));
                opts.Events.StreamIdentity = StreamIdentity.AsGuid;

                opts.Schema.For<CreditTransaction>().Index(x => x.Id);
                opts.Schema.For<DebitTransaction>().Index(x => x.Id);
            });
            _eventStore = new Infrastructure.DataAccess.MartenEventStore(_store.LightweightSession());
        }

        [Fact]
        public async Task RevertHandler_ValidId_OkResult()
        {
            Guid clId= Guid.NewGuid();
            Guid transId= Guid.NewGuid();
            CreditTransaction origtrans = new CreditTransaction(transId, clId, DateTime.UtcNow.AddDays(-3), 100);

            await _eventStore.AddNewTransaction(origtrans);

            RevertCommandHandler handler = new RevertCommandHandler(_eventStore);
            TransactionResponse response = await handler.Handle(new RevertCommand(transId),default);

            response.Should().NotBeNull();
            response.clientBalance.Should().Be(0);

            ClientEntity client = await _eventStore.GetClient(clId);
            client.transactions[0].Should().Be(origtrans);
            client.transactions[1].Should().BeOfType<DebitTransaction>();
        }
    }
}
