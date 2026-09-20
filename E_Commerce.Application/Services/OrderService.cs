using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Orders;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using System.Net;

namespace E_Commerce.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(
            IBasketRepository basketRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<OrderReturnDto>> CreateOrderAsync(
            OrderDto orderDto,
            string email,
            CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAsync(
                orderDto.BasketId,
                ct);

            if (basket == null)
                return Error.NotFound(
                    "Basket not found",
                    $"Basket {orderDto.BasketId} not found");

            if (basket.Items.Count == 0)
                return Error.Validation(
                    "Basket is empty",
                    "Cannot create order with an empty basket");


            var exOrder = await _unitOfWork.GeteRpository<Order, Guid>()
                .GetByIdAsync(new PaymentIntentSpec(basket.PaymentIntentId));

            if(exOrder != null)
            {
                _unitOfWork.GeteRpository<Order, Guid>().Delete(exOrder);
            }


            


            var orderItems = new List<OrderItem>(basket.Items.Count);

            var productsIds = basket.Items
                .Select(i => i.Id)
                .ToHashSet();

            var products = (await _unitOfWork
                .GeteRpository<Product, int>()
                .GetAllAsync(
                    new ProductWithIdSpecifications(productsIds),
                    ct))
                .ToDictionary(p => p.Id);

            foreach (var item in basket.Items)
            {
                if (!products.TryGetValue(item.Id, out var product))
                    return Error.NotFound(
                        "Product not found",
                        $"Product {item.Id} not found");

                orderItems.Add(new OrderItem
                {
                    Price = product.Price,
                    Quantity = item.Quantity,
                    Product = new ProductItemOrder
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        PictureUrl = product.PictureUrl
                    }
                });
            }

            var orderAddress = _mapper.Map<OrderAddress>(
                orderDto.ShipToAddress);

            var deliveryMethod = await _unitOfWork
                .GeteRpository<DeliveryMethod, int>()
                .GetByIdAsync(
                    orderDto.DeliveryMethodId,
                    ct);

            if (deliveryMethod == null)
                return Error.NotFound(
                    "Delivery method not found",
                    $"Delivery method {orderDto.DeliveryMethodId} not found");

            var subTotal = orderItems.Sum(
                i => i.Price * i.Quantity);

            var order = new Order(
                email,
                orderAddress,
                orderItems,
                deliveryMethod,
                subTotal,
                basket.PaymentIntentId!
            );

            _unitOfWork.GeteRpository<Order, Guid>().Add(order);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if(result == 0)
            {
                return Error.Failure(
                    "Order creation failed",
                    "Failed to create order");
            }
            else
            {
               await _basketRepository.DeleteBasketAsync(orderDto.BasketId, ct);
               return _mapper.Map<OrderReturnDto>(order);
            }
        }

        public async Task<Result<IReadOnlyList<OrderReturnDto>>> GetAllOrdersAsync(CancellationToken ct = default)
        {
            var orders = await _unitOfWork.GeteRpository<Order, Guid>().GetAllAsync(ct);

            if (orders.Any())
            {
                return Result<IReadOnlyList<OrderReturnDto>>.Ok(_mapper.Map<IReadOnlyList<OrderReturnDto>>(orders));
            }
            else
            {
                return Error.NotFound("Orders Not Found", "No orders exist yet");
            }
        }

        public async Task<Result<IReadOnlyList<OrderReturnDto>>> GetAllOrdersForUsersAsync(string email, CancellationToken ct = default)
        {
            var orders = await _unitOfWork.GeteRpository<Order, Guid>().GetAllAsync(new OrderSpecifications(email), ct);
            if (orders.Any())
            {
                return Result<IReadOnlyList<OrderReturnDto>>.Ok(_mapper.Map<IReadOnlyList<OrderReturnDto>>(orders));
            }
            else
            {
                return Error.NotFound("Orders Not Found", $"No Orders Found For User With Email {email}");
            }
        }

        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodAsync(CancellationToken ct = default)
        {
            var deliveryMethods = await _unitOfWork.GeteRpository<DeliveryMethod, int>().GetAllAsync(ct);
            if (deliveryMethods.Any())
                return Result<IReadOnlyList<DeliveryMethodDto>>
                    .Ok(_mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethods));
            else
                return Error.NotFound("No Delivery Methods Found");
            
        }

        public async Task<Result<OrderReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email, CancellationToken ct = default)
        {
            var order = await _unitOfWork.GeteRpository<Order, Guid>().GetByIdAsync(new OrderSpecifications(id, email), ct);
            if(order == null)
            {
                return Error.NotFound("Order Is Not Found", $"Order With Id {id} Is Not Found");
            }
            else
            {
                return _mapper.Map<OrderReturnDto>(order);
            }
        }
        public async Task<Result<OrderReturnDto>> UpdateOrderStatusAsync(Guid id, string status, CancellationToken ct = default)
        {
            if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsedStatus))
            {
                return Error.Validation(
                    "Invalid status",
                    $"'{status}' is not a valid order status");
            }

            var repository = _unitOfWork.GeteRpository<Order, Guid>();
            var order = await repository.GetByIdAsync(id, ct);

            if (order is null)
            {
                return Error.NotFound("Order Is Not Found", $"Order With Id {id} Is Not Found");
            }

            order.Status = parsedStatus;
            repository.Update(order);
            await _unitOfWork.SaveChangesAsync(ct);

            return _mapper.Map<OrderReturnDto>(order);
        }
    }
}