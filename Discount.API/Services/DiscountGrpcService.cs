using Dapper;
using Discount.Grpc;
using Grpc.Core;
using System.Data;

namespace Discount.API.Services
{
    public class DiscountGrpcService : DiscountService.DiscountServiceBase
    {
        private readonly IDbConnection _dbConnection;

        public DiscountGrpcService(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public override async Task<DiscountResponse> GetDiscount(GetDiscountRequest request, ServerCallContext context)
        {
            // کوئری به دیتابیس PostgreSQL
            var discount = await _dbConnection.QueryFirstOrDefaultAsync<DiscountResponse>(
                "SELECT id, catalog_id as catalogId, amount FROM Discounts WHERE catalog_id = @CatalogId",
                new { CatalogId = request.CatalogId });

            return discount ?? new DiscountResponse { Amount = 0 };
        }
    }
}