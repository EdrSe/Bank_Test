using Application.Commands;
using Application.Queries;
using Domain.ConcreteEvents;
using Infrastructure.DataAccess;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Test_Task_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController(IMediator mediatr) : ControllerBase
    {
        [HttpPost("credit")]
        public async Task<IActionResult> Credit(CreditCommand comm)
        {
            var res = await mediatr.Send(comm);  
            return Ok(res);
        }
        [HttpPost("debit")]
        public async Task<IActionResult> Debit(DebitCommand comm)
        {
            var res = await mediatr.Send(comm);
            return Ok(res);
        }
        [HttpPost("revert")]
        public async Task<IActionResult> Revert(RevertCommand comm)
        {
            //05eb235c-4955-4c16-bcdd-34e8178228de
            var res = await mediatr.Send(comm);
            return Ok(res);
        }

        [HttpGet("balance")]
        public async Task<IActionResult> Balance(string id)
        {
            //cfaa0d3f-7fea-4423-9f69-ebff826e2f89 
            Guid.TryParse(id, out Guid resId);
            BalanceQuery query = new BalanceQuery(resId);
            var res = await mediatr.Send(query);
            return Ok(res);
        }
    }
}
