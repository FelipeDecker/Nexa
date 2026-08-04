using Microsoft.AspNetCore.Mvc;
using Nexa.Catalog.Api.Models.TicketTypes;
using Nexa.Catalog.Api.Services;

namespace Nexa.Catalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketTypesController : ControllerBase
    {
        private readonly ITicketTypeService _ticketTypeService;

        public TicketTypesController(ITicketTypeService ticketTypeService)
        {
            _ticketTypeService = ticketTypeService;
        }

        /// <summary>Retorna todos os tipos de ingresso cadastrados.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<TicketTypeResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<TicketTypeResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var ticketTypes = await _ticketTypeService.GetAllAsync(cancellationToken);
            return Ok(ticketTypes);
        }

        /// <summary>Retorna um tipo de ingresso pelo identificador.</summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(TicketTypeResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TicketTypeResponse>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var ticketType = await _ticketTypeService.GetByIdAsync(id, cancellationToken);
            return ticketType is null ? NotFound() : Ok(ticketType);
        }

        /// <summary>Cria um novo tipo de ingresso.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(TicketTypeResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TicketTypeResponse>> Create(CreateTicketTypeRequest request, CancellationToken cancellationToken)
        {
            var ticketType = await _ticketTypeService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = ticketType.Id }, ticketType);
        }

        /// <summary>Atualiza um tipo de ingresso existente.</summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, UpdateTicketTypeRequest request, CancellationToken cancellationToken)
        {
            var updated = await _ticketTypeService.UpdateAsync(id, request, cancellationToken);
            return updated ? NoContent() : NotFound();
        }

        /// <summary>Remove um tipo de ingresso existente.</summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _ticketTypeService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }
}
