using E_Commerce.Domain.Entities.Orders;

namespace E_Commerce.Application.Specifications
{
    internal class OrderSpecifications : BaseSpecifications<Order, Guid>
    {
        public OrderSpecifications(string email):base(x => x.BuyerEmail == email)
        {
            AddInclude(x => x.DeliveryMethod);
            AddInclude(x => x.Items);
            AddOrderByDescending(o => o.OrderDate);
        }

        public OrderSpecifications(Guid id, string email) : base(x => x.BuyerEmail == email && x.Id == id)
        {
            AddInclude(x => x.DeliveryMethod);
            AddInclude(x => x.Items);
        }
    }
}
