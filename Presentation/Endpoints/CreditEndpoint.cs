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
    public class CreditEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("credit", async ([FromBody] CreditCommand comm, IMediator mediatr) =>
            {
                TransactionResponse res = await mediatr.Send(comm);
                return Results.Ok(res);
            });
        }
    }
}
