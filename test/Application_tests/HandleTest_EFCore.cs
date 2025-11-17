


using Application.Commands;
using Domain;
using Domain.ConcreteEvents;
using Domain.Models;
using FluentAssertions;
using Infrastructure.DataAccess;
using Infrastructure.Database;
using Marten;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Application_tests
{
    public class HandleTest_EFCore : IAsyncLifetime
    {
        private PostgreSqlContainer _fakeDB;
        TestAppContext _dbContext;
        Domain.Data.Repositories.IEventStore _eventStore = default!;
        public HandleTest_EFCore()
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
            var opts = new DbContextOptionsBuilder<TestAppContext>()
                .UseNpgsql(_fakeDB.GetConnectionString())
                .Options;

            _dbContext = new TestAppContext(opts);
            await _dbContext.Database.EnsureCreatedAsync();
            _eventStore = new EventStore(_dbContext);
        }

        [Fact]
        public async Task RevertHandler_ValidId_OkResult()
        {
            Guid clId = Guid.NewGuid();
            Guid transId = Guid.NewGuid();
            CreditTransaction origtrans = new CreditTransaction(transId, clId, DateTime.UtcNow.AddDays(-3), 100);

            await _eventStore.AddNewTransaction(origtrans);

            RevertCommandHandler handler = new RevertCommandHandler(_eventStore);
            TransactionResponse response = await handler.Handle(new RevertCommand(transId), default);

            response.Should().NotBeNull();
            response.clientBalance.Should().Be(0);

            ClientEntity client = await _eventStore.GetClient(clId);
            client.transactions[0].Should().Be(origtrans);
            client.transactions[1].Should().BeOfType<DebitTransaction>();
        }
      }
}
