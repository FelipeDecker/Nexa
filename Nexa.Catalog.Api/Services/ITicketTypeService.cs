using Nexa.Catalog.Api.Models.TicketTypes;

namespace Nexa.Catalog.Api.Services
{
    public interface ITicketTypeService
    {
        Task<IReadOnlyList<TicketTypeResponse>> GetAllAsync(CancellationToken cancellationToken);

        Task<TicketTypeResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        Task<TicketTypeResponse> CreateAsync(CreateTicketTypeRequest request, CancellationToken cancellationToken);

        Task<bool> UpdateAsync(Guid id, UpdateTicketTypeRequest request, CancellationToken cancellationToken);

        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
