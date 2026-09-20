using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class OrdersController : ApiBaseController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderReturnDto>> CreateOrder(OrderDto orderDto, CancellationToken ct)
        {
            return ToActionResult(await _orderService.CreateOrderAsync(orderDto, GetEmailFromToken(), ct));
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderReturnDto>>> GetAllOrders(CancellationToken ct)
        {
            return ToActionResult(await _orderService.GetAllOrdersForUsersAsync(GetEmailFromToken(), ct));
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderReturnDto>> GetOrderById(Guid id, CancellationToken ct)
        {
            return ToActionResult(await _orderService.GetOrderByIdAndEmailForUserAsync(id, GetEmailFromToken(), ct));
        }

        [AllowAnonymous]
        [HttpGet("DeliveryMethod")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethod(CancellationToken ct)
        {
            return ToActionResult(await _orderService.GetDeliveryMethodAsync(ct));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/all")]
        public async Task<ActionResult<IReadOnlyList<OrderReturnDto>>> GetAllOrdersForAdmin(CancellationToken ct)
        {
            return ToActionResult(await _orderService.GetAllOrdersAsync(ct));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("admin/{id:guid}/status")]
        public async Task<ActionResult<OrderReturnDto>> UpdateOrderStatus(Guid id, [FromBody] string status, CancellationToken ct)
        {
            return ToActionResult(await _orderService.UpdateOrderStatusAsync(id, status, ct));
        }

    }
}
