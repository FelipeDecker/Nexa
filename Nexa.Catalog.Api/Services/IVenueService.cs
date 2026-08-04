using Nexa.Catalog.Api.Models.Venues;

namespace Nexa.Catalog.Api.Services
{
    public interface IVenueService
    {
        Task<IReadOnlyList<VenueResponse>> GetAllAsync(CancellationToken cancellationToken);

        Task<VenueResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        Task<VenueResponse> CreateAsync(CreateVenueRequest request, CancellationToken cancellationToken);

        Task<bool> UpdateAsync(Guid id, UpdateVenueRequest request, CancellationToken cancellationToken);

        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
