using Infrastructure;
using Application;
using Test_Task_API.Middleware;
using Carter;
using Serilog;


namespace Test_Task_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .CreateLogger();

            builder.Host.UseSerilog();

            
            builder.Services.AddAuthorization();
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen();
            //builder.Services.AddControllers();
            builder.Services.AddCarter();

            builder.Services.AddExceptionHandler<ErrorExceptionHandler>();
            builder.Services.AddProblemDetails();

            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddApplicationExtension();

            builder.Services.AddOpenApi();

            var app = builder.Build();
            app.MapCarter();
            app.UseExceptionHandler();


            //for better testability moved out from if statement
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            });

            //if (app.Environment.IsDevelopment())
            //{
               
            //}

            //app.UseHttpsRedirection();

            app.UseAuthorization();

            //app.MapControllers();



            app.Run();
        }
    }
}
