using Dapper;
using Npgsql;
using System.Data;

namespace Discount.API.Infrastructure
{
    public static class DatabaseInitializer
    {
        public static void Initialize(string connectionString)
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            var sql = @"
                CREATE TABLE IF NOT EXISTS Discounts (
                    id SERIAL PRIMARY KEY,
                    catalog_id INT NOT NULL,
                    amount DOUBLE PRECISION NOT NULL
                );

                INSERT INTO Discounts (catalog_id, amount) 
                SELECT 1, 15 
                WHERE NOT EXISTS (SELECT 1 FROM Discounts WHERE catalog_id = 1);
            ";

            connection.Execute(sql);
            connection.Close();
        }
    }
}