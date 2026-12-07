using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using завдання2.Dtos;
using завдання2.Models;
using завдання2.Services;

namespace завдання2.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _events;
        private readonly ITicketTierService _tiers;
        private readonly IOrderService _orders;

        public EventsController(IEventService events, ITicketTierService tiers, IOrderService orders)
        {
            _events = events;
            _tiers = tiers;
            _orders = orders;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventResponseDto>>> GetAll()
        {
            return Ok(await _events.GetAllAsync());
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<EventResponseDto>> GetById(string id)
        {
            return Ok(await _events.GetByIdAsync(id));
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost]
        public async Task<ActionResult<EventResponseDto>> Create([FromBody] CreateEventDto request)
        {
            var created = await _events.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPut("{id}")]
        public async Task<ActionResult<EventResponseDto>> Update(string id, [FromBody] UpdateEventDto request)
        {
            return Ok(await _events.UpdateAsync(id, request));
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _events.DeleteAsync(id);
            return NoContent();
        }

        [AllowAnonymous]
        [HttpGet("{id}/tiers")]
        public async Task<ActionResult<IEnumerable<TicketTierResponseDto>>> GetTiers(string id)
        {
            return Ok(await _tiers.GetByEventIdAsync(id));
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPut("{id}/status")]
        public async Task<ActionResult<EventResponseDto>> UpdateStatus(string id, [FromBody] UpdateEventStatusRequest request)
        {
            return Ok(await _events.UpdateStatusAsync(id, request.EventStatus));
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost("{id}/refund-all")]
        public async Task<ActionResult<IEnumerable<TicketOrderResponseDto>>> RefundAll(string id)
        {
            return Ok(await _orders.RefundOrdersByEventAsync(id));
        }
    }
}
