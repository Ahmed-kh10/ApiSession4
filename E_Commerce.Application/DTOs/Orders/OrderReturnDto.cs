using E_Commerce.Application.DTOs.Identity;
using System.Globalization;

namespace E_Commerce.Application.DTOs.Orders
{
    public class OrderReturnDto
    {
        public Guid Id { get; set; }
        public string BuyerEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; }
        public AddressDto ShipToAddress { get; set; } = default!;
        public string DeliveryMethod { get; set; } = default!;
        public string Status { get; set; } = default!;
        public decimal Subtotal { get; set; }
        public decimal DeliveryMethodCost { get; set; }
        public decimal Total { get; set; }
        public ICollection<OrderItemDto> Items { get; set; }
    }
}
