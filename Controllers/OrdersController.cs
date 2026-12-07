using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using завдання2.Dtos;
using завдання2.Exceptions;
using завдання2.Models;
using завдання2.Services;

namespace завдання2.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orders;

        public OrdersController(IOrderService orders)
        {
            _orders = orders;
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketOrderResponseDto>>> GetAll()
        {
            return Ok(await _orders.GetAllAsync());
        }

        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<TicketOrderResponseDto>>> GetMyOrders()
        {
            return Ok(await _orders.GetMyOrdersAsync(GetCurrentUserId()));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketOrderResponseDto>> GetById(string id)
        {
            return Ok(await _orders.GetByIdAsync(id, GetCurrentUserId(), IsAdmin()));
        }

        [HttpPost("reserve")]
        public async Task<ActionResult<TicketOrderResponseDto>> Reserve([FromBody] ReserveOrderRequest request)
        {
            string userId = GetCurrentUserId();
            string display = User.FindFirstValue(ClaimTypes.Name)
                ?? User.FindFirstValue(ClaimTypes.Email)
                ?? userId;

            var created = await _orders.ReserveTicketsAsync(request, userId, display);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPost("{id}/pay")]
        public async Task<ActionResult<TicketOrderResponseDto>> Pay(string id, [FromBody] PayOrderRequest request)
        {
            return Ok(await _orders.PayOrderAsync(id, request, GetCurrentUserId(), IsAdmin()));
        }

        [HttpPost("{id}/refund")]
        public async Task<ActionResult<TicketOrderResponseDto>> Refund(string id)
        {
            return Ok(await _orders.RefundOrderAsync(id, GetCurrentUserId(), IsAdmin()));
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _orders.DeleteAsync(id);
            return NoContent();
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedException("Токен не містить ідентифікатора користувача.");
        }

        private bool IsAdmin() => User.IsInRole(nameof(UserRole.Admin));
    }
}
