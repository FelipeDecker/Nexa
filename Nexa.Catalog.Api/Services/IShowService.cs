using Nexa.Catalog.Api.Models.Shows;

namespace Nexa.Catalog.Api.Services
{
    public interface IShowService
    {
        Task<IReadOnlyList<ShowResponse>> GetAllAsync(CancellationToken cancellationToken);

        Task<ShowResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        Task<ShowResponse> CreateAsync(CreateShowRequest request, CancellationToken cancellationToken);

        Task<bool> UpdateAsync(Guid id, UpdateShowRequest request, CancellationToken cancellationToken);

        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
