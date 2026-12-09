using Catalog.API.Infrastructure;
using Discount.Grpc;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Application.Queries.GetCatalogItems
{
    public class GetCatalogItemsQueryHandler : IRequestHandler<GetCatalogItemsQuery, List<CatalogItemDto>>
    {
        private readonly CatalogContext _context;
        private readonly DiscountService.DiscountServiceClient _discountClient;

        public GetCatalogItemsQueryHandler(CatalogContext context, DiscountService.DiscountServiceClient discountClient)
        {
            _context = context;
            _discountClient = discountClient;
        }

        public async Task<List<CatalogItemDto>> Handle(GetCatalogItemsQuery request, CancellationToken cancellationToken)
        {
            var items = await _context.CatalogItems
                .Select(x => new CatalogItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Price = x.Price,
                    AvailableStock = x.AvailableStock
                })
                .ToListAsync(cancellationToken);

            // تماس با سرویس Discount برای هر محصول
            foreach (var item in items)
            {
                try
                {
                    var discount = await _discountClient.GetDiscountAsync(new GetDiscountRequest { CatalogId = item.Id });
                    item.DiscountAmount = discount.Amount;
                }
                catch (Exception)
                {
                    item.DiscountAmount = 0; // اگر خطایی رخ داد، تخفیف صفر در نظر گرفته شود
                }
            }

            return items;
        }
    }
}