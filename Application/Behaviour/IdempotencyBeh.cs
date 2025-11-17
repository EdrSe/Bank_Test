using Domain;
using Domain.Data;
using Domain.Data.Repositories;
using Domain.Models;
using Infrastructure.Database;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Application.Behaviour
{

    public abstract record PostCommand<TResponse>(Guid id) : IRequest<TResponse>;

    public class IdempotencyBeh<TReq,TResp>(IDistributedCache _cache, TestAppContext _dbcontext, IEventStore _store)
        : IPipelineBehavior<TReq, TResp> where TReq : PostCommand<TResp>
    {
        public async Task<TResp> Handle(TReq request, RequestHandlerDelegate<TResp> next, CancellationToken cancellationToken)
        {
            Guid id = request.id;

            //found in cache
            var cachedReq = await _cache.GetStringAsync(id.ToString());

            if (!string.IsNullOrEmpty(cachedReq)&&cachedReq.StartsWith("Completed"))
            {
                string json = cachedReq.Substring("Completed:".Length);
                var d = JsonSerializer.Deserialize<TResp>(json)!;
                return d;
            }

            if (cachedReq=="InProgress")
            {
                for(int i = 0; i < 10; i++)
                {
                    await Task.Delay(100);
                    cachedReq = await _cache.GetStringAsync(id.ToString());
                    if (!string.IsNullOrEmpty(cachedReq) && cachedReq.StartsWith("Completed"))
                    {
                        string json = cachedReq.Substring("Completed:".Length);
                        return JsonSerializer.Deserialize<TResp>(json)!;
                    }
                }
                throw new Exception("time out");
            }


            // double check in db
            StoredTransaction trans = await _dbcontext.TransactionsTable.FirstOrDefaultAsync(t => t.transId == id);
            if (trans != null)
            {
                ClientEntity  client= await _store.GetClient(trans.clId);
                TransactionResponse trresp = new TransactionResponse(trans.dateAdded, client.Balance);
                string jsontransresponse= JsonSerializer.Serialize(trresp);
                TResp response = JsonSerializer.Deserialize<TResp>(jsontransresponse)!;
             

                string completedJson = "Completed:" + JsonSerializer.Serialize(response);

                await _cache.SetStringAsync(id.ToString(), completedJson,
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                    });

                return response;
            }

            // still nothing
            //for concurent 
            await _cache.SetStringAsync(id.ToString(), JsonSerializer.Serialize("InProgress"), new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(20)
            });

            //await Task.Delay(1000000);
            // go to next in pipeline
            var resp = await next();

            await _cache.SetStringAsync(id.ToString(),"Completed:"+JsonSerializer.Serialize(resp),
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                });
            return resp;
        }
    }

}
