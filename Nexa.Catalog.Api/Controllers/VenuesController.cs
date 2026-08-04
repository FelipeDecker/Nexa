using Microsoft.AspNetCore.Mvc;
using Nexa.Catalog.Api.Models.Venues;
using Nexa.Catalog.Api.Services;

namespace Nexa.Catalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VenuesController : ControllerBase
    {
        private readonly IVenueService _venueService;

        public VenuesController(IVenueService venueService)
        {
            _venueService = venueService;
        }

        /// <summary>Retorna todos os locais (venues) cadastrados.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<VenueResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<VenueResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var venues = await _venueService.GetAllAsync(cancellationToken);
            return Ok(venues);
        }

        /// <summary>Retorna um local (venue) pelo identificador.</summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(VenueResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VenueResponse>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var venue = await _venueService.GetByIdAsync(id, cancellationToken);
            return venue is null ? NotFound() : Ok(venue);
        }

        /// <summary>Cria um novo local (venue).</summary>
        [HttpPost]
        [ProducesResponseType(typeof(VenueResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<VenueResponse>> Create(CreateVenueRequest request, CancellationToken cancellationToken)
        {
            var venue = await _venueService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = venue.Id }, venue);
        }

        /// <summary>Atualiza um local (venue) existente.</summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, UpdateVenueRequest request, CancellationToken cancellationToken)
        {
            var updated = await _venueService.UpdateAsync(id, request, cancellationToken);
            return updated ? NoContent() : NotFound();
        }

        /// <summary>Remove um local (venue) existente.</summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _venueService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }
}
