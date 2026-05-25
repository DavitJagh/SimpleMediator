using SimpleMediator.Application;

namespace SimpleMatiatorProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddSingleton<SimpleMediator.Domain.Abstraction.IOrderRepository, SimpleMediator.Infrastructure.DataAccess.OrderRepository>();
            builder.Services.AddSingleton<SimpleMediator.Domain.Abstraction.IProductRepository, SimpleMediator.Infrastructure.DataAccess.ProductRepository>();

            // Register Application Layer Services (Mediator, Behaviors, Validators)
            builder.Services.AddApplication();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.MapGet("/api/minimal/products", async (Mediator.IMediator mediator, CancellationToken ct) => 
            {
                var result = await mediator.Send(new SimpleMediator.Application.Products.Queries.GetProductsQuery(), ct);
                return Microsoft.AspNetCore.Http.Results.Ok(result.Data);
            })
            .WithName("GetProductsMinimal");

            app.Run();
        }
    }
}
