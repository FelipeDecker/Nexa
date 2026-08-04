using Microsoft.AspNetCore.Mvc;
using Nexa.Catalog.Api.Models.Shows;
using Nexa.Catalog.Api.Services;

namespace Nexa.Catalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShowsController : ControllerBase
    {
        private readonly IShowService _showService;

        public ShowsController(IShowService showService)
        {
            _showService = showService;
        }

        /// <summary>Retorna todos os shows cadastrados.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ShowResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<ShowResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var shows = await _showService.GetAllAsync(cancellationToken);
            return Ok(shows);
        }

        /// <summary>Retorna um show pelo identificador.</summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ShowResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ShowResponse>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var show = await _showService.GetByIdAsync(id, cancellationToken);
            return show is null ? NotFound() : Ok(show);
        }

        /// <summary>Cria um novo show.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ShowResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ShowResponse>> Create(CreateShowRequest request, CancellationToken cancellationToken)
        {
            var show = await _showService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = show.Id }, show);
        }

        /// <summary>Atualiza um show existente.</summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, UpdateShowRequest request, CancellationToken cancellationToken)
        {
            var updated = await _showService.UpdateAsync(id, request, cancellationToken);
            return updated ? NoContent() : NotFound();
        }

        /// <summary>Remove um show existente.</summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _showService.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
    }
}
