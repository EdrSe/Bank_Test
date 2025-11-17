using Application.Queries;
using Carter;
using Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;


namespace Presentation.Endpoints
{
    public class BalanceEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/balance", async (string id, IMediator mediatr) =>
            {
                Guid.TryParse(id, out Guid userId);

                TransactionResponse res = await mediatr.Send(new BalanceQuery(userId));
                return Results.Ok(res);
            });
        }
    }
}
