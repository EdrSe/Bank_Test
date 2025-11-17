using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Behaviour
{
    public class ValidationBeh<TReq, TRes>(IEnumerable<IValidator<TReq>> _validators) : IPipelineBehavior<TReq, TRes> 
    {
        public async Task<TRes> Handle(TReq request, RequestHandlerDelegate<TRes> next, CancellationToken cancellationToken)
        {
            if (_validators.Any())
            {
                var ctx = new ValidationContext<TReq>(request);

                var fails = _validators.Select(val => val.Validate(ctx)).SelectMany(res => res.Errors).Where(f => f != null).ToList();

                if(fails.Count != 0)
                {
                    throw new ValidationException(fails);
                }

            }
            return await next();
        }
    }
}
