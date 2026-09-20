using E_Commerce.Domain.Entities.Orders;
using System.Linq.Expressions;

namespace E_Commerce.Application.Specifications
{
    internal class PaymentIntentSpec : BaseSpecifications<Order, Guid>
    {
        public PaymentIntentSpec(string paymentIntentId) : base(o => o.PaymentIntentId == paymentIntentId)
        {

        }
    }
}
