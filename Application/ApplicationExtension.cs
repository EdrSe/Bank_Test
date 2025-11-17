using Application.Behaviour;
using Application.Commands;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using Application.Queries;



namespace Application
{
    public static class ApplicationExtension
    {
        public static void AddApplicationExtension(this IServiceCollection services)
        {

            

            services.AddMediatR(config =>
            {
                config.RegisterServicesFromAssemblyContaining<DebitCommandHandler>();
                config.RegisterServicesFromAssemblyContaining<CreditCommandHandler>();
                config.RegisterServicesFromAssemblyContaining<RevertCommandHandler>();
                config.RegisterServicesFromAssemblyContaining<GetBalanceQueryHandler>();
                
            });

            services.AddTransient<IValidator<CreditCommand>, CreditCommandValidator>();
            services.AddTransient<IValidator<DebitCommand>, DebitCommandValidator>();

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBeh<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBeh<,>));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(IdempotencyBeh<,>));

            

           
        }
    }
}
