using MediatR;
using Microsoft.Extensions.Logging;


namespace Application.Behaviour
{
    public class LoggingBeh<TReq, TResp>(ILogger<LoggingBeh<TReq, TResp>> _logger) : IPipelineBehavior<TReq, TResp>
    {
        public async Task<TResp> Handle(TReq request, RequestHandlerDelegate<TResp> next, CancellationToken cancellationToken)
        {
            string reqName = typeof(TReq).Name;

            _logger.LogInformation("{ReqName} with dataset: {@Req}", reqName, request);
            
            try
            {
                TResp resp= await next();
                _logger.LogInformation("Succes with req {Req}", reqName);
                return resp;
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error with handler: {Req}, input was {Input}, error message : {mess}", reqName,request, ex.Message);
                throw;
            }
        }
    }
}
