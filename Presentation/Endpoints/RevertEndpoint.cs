using Application.Commands;
using Carter;
using Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;


namespace Presentation.Endpoints
{
    public class RevertEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/revert", async (string id, IMediator mediatr) =>
            {
                Guid.TryParse(id, out Guid trId);

                TransactionResponse res = await mediatr.Send(new RevertCommand(trId));
                return Results.Ok(res);
            });
        }
    }
}
