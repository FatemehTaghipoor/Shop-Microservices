using Catalog.API.EventHandlers;
using Catalog.API.Infrastructure;
using Catalog.API.Services;
using Discount.Grpc;
using FluentValidation;
using MassTransit;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Extensions.Http;
using System.Data;

namespace CatalogAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. ثبت سرویس‌های پایه
            builder.Services.AddControllers();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
            builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
            builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(Catalog.API.Application.Behaviors.TransactionBehavior<,>));
            builder.Services.AddGrpc();

            // 2. دیتابیس
            builder.Services.AddDbContext<CatalogContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddTransient<IDbConnection>(sp =>
                new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 3. CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", policyBuilder =>
                {
                    policyBuilder.SetIsOriginAllowed(host => true)
                                 .AllowAnyMethod()
                                 .AllowAnyHeader()
                                 .AllowCredentials();
                });
            });

            // 4. Swagger (بدون JWT)
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title = "Catalog HTTP API",
                    Version = "v1",
                    Description = "The Catalog Microservice HTTP API."
                });
            });

            // 5. Polly (Retry و Circuit Breaker)
            var retryPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

            var circuitBreakerPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));

            // 6. gRPC Client (Discount)
            builder.Services.AddGrpcClient<DiscountService.DiscountServiceClient>(options =>
            {
                var discountUrl = builder.Configuration["DiscountGrpcUrl"] ?? "http://localhost:5001";
                options.Address = new Uri(discountUrl);
            })
            .AddPolicyHandler(retryPolicy)
            .AddPolicyHandler(circuitBreakerPolicy);

            // 7. MassTransit (RabbitMQ)
            var rabbitHost = builder.Configuration["RabbitMq:Host"] ?? "localhost";
            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<DiscountCreatedConsumer>();
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(rabbitHost, "/", h =>
                    {
                        h.Username("guest");
                        h.Password("guest");
                    });

                    cfg.ReceiveEndpoint("discount-created-queue", e =>
                    {
                        e.ConfigureConsumer<DiscountCreatedConsumer>(context);
                    });
                });
            });

            // 8. احراز هویت با API Key
            //builder.Services.AddScoped<Catalog.API.Controllers.ApiKeyAttribute>();

            var app = builder.Build();

            // اجرای خودکار Migrationها هنگام شروع برنامه
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<CatalogContext>();
                dbContext.Database.Migrate();
            }
            // اجرای خودکار Migrationها هنگام شروع برنامه
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<CatalogContext>();
                dbContext.Database.Migrate();
            }

            // 9. Middleware Pipeline
            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseCors("CorsPolicy");
            app.MapGrpcService<CatalogGrpcService>();
            app.MapControllers();

            app.Run();
        }
    }
}