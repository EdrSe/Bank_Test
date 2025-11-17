using Domain.ConcreteEvents;
using Infrastructure.DataAccess;
using Infrastructure.Database;
using JasperFx.Events;
using Marten;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Infrastructure
{
    public static class InfrastructureExtensions
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            string? connstr = config.GetConnectionString("connStr");
            string? reddis = config.GetConnectionString("reddis");
            if (string.IsNullOrWhiteSpace(connstr)|| string.IsNullOrWhiteSpace(reddis))
            {
                throw new Exception();
            }

            services.AddDbContext<TestAppContext>(options=>options.UseNpgsql(connstr));


            services.AddMarten(opts =>
            {
                opts.Connection(connstr);
                opts.Events.AddEventType(typeof(CreditTransaction));
                opts.Events.AddEventType(typeof(DebitTransaction));

                opts.Events.StreamIdentity = StreamIdentity.AsGuid;

                opts.Schema.For<CreditTransaction>().Index(x => x.Id);
                opts.Schema.For<DebitTransaction>().Index(x => x.Id);
            }).UseLightweightSessions();

            services.AddStackExchangeRedisCache(opts =>
            {
                opts.Configuration = reddis;
            });

            services.AddScoped<Domain.Data.Repositories.IEventStore,MartenEventStore>();

        }
    }
}
