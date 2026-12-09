using Dapper;
using Discount.API.Services;
using MassTransit;  
using Npgsql;
using System.Data;

namespace Discount.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. ثبت کنترلرها و Swagger
            builder.Services.AddControllers();
            builder.Services.AddGrpc();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // 2. ثبت اتصال Dapper به PostgreSQL
            builder.Services.AddTransient<IDbConnection>(sp =>
                new NpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

            // 3. ثبت MassTransit و RabbitMQ
            var rabbitHost = builder.Configuration["RabbitMq:Host"] ?? "localhost";
            builder.Services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(rabbitHost, "/", h =>
                    {
                        h.Username("guest");
                        h.Password("guest");
                    });
                });
            });


            var app = builder.Build();


            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            Discount.API.Infrastructure.DatabaseInitializer.Initialize(connectionString);


            //using (var scope = app.Services.CreateScope())
            //{
            //    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            //    using (var connection = new NpgsqlConnection(connectionString))
            //    {
            //        connection.Open();
            //        var sql = @"CREATE TABLE IF NOT EXISTS Discounts (
            //            id SERIAL PRIMARY KEY,
            //            catalog_id INT NOT NULL,
            //            amount DOUBLE PRECISION NOT NULL
            //        );";
            //        connection.Execute(sql);
            //        connection.Close();
            //    }
            //}
            // 4. تنظیمات Pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();
            app.MapControllers();
            app.MapGrpcService<DiscountGrpcService>();
            app.Run();
        }
    }
}