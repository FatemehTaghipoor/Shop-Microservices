namespace Discount.API.Events
{
    public class DiscountCreatedEvent
    {
        public int CatalogId { get; set; }
        public double Amount { get; set; }
    }
}