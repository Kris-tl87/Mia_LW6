using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using завдання2.Dtos;
using завдання2.Models;
using завдання2.Services;

namespace завдання2.Controllers
{
    [ApiController]
    [Route("api/ticket-tiers")]
    public class TicketTiersController : ControllerBase
    {
        private readonly ITicketTierService _tiers;

        public TicketTiersController(ITicketTierService tiers)
        {
            _tiers = tiers;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketTierResponseDto>>> GetAll()
        {
            return Ok(await _tiers.GetAllAsync());
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<TicketTierResponseDto>> GetById(string id)
        {
            return Ok(await _tiers.GetByIdAsync(id));
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPost]
        public async Task<ActionResult<TicketTierResponseDto>> Create([FromBody] CreateTicketTierDto request)
        {
            var created = await _tiers.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpPut("{id}")]
        public async Task<ActionResult<TicketTierResponseDto>> Update(string id, [FromBody] UpdateTicketTierDto request)
        {
            return Ok(await _tiers.UpdateAsync(id, request));
        }

        [Authorize(Roles = nameof(UserRole.Admin))]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await _tiers.DeleteAsync(id);
            return NoContent();
        }
    }
}
