using Nexa.Catalog.Api.Entities;
using Nexa.Catalog.Api.Models.Shows;
using Nexa.Catalog.Api.Repositories;

namespace Nexa.Catalog.Api.Services
{
    public sealed class ShowService : IShowService
    {
        private readonly IGenericRepository<Show> _repository;

        public ShowService(IGenericRepository<Show> repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<ShowResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            var shows = await _repository.GetAllAsync(cancellationToken);
            return shows.Select(ToResponse).ToList();
        }

        public async Task<ShowResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var show = await _repository.GetByIdAsync(id, cancellationToken);
            return show is null ? null : ToResponse(show);
        }

        public async Task<ShowResponse> CreateAsync(CreateShowRequest request, CancellationToken cancellationToken)
        {
            var show = new Show
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome,
                Descricao = request.Descricao ?? string.Empty,
                DataHora = request.DataHora.UtcDateTime,
                LocalId = request.LocalId
            };

            await _repository.AddAsync(show, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return ToResponse(show);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateShowRequest request, CancellationToken cancellationToken)
        {
            var show = await _repository.GetByIdAsync(id, cancellationToken);
            if (show is null)
            {
                return false;
            }

            show.Nome = request.Nome;
            show.Descricao = request.Descricao ?? string.Empty;
            show.DataHora = request.DataHora.UtcDateTime;
            show.LocalId = request.LocalId;

            _repository.Update(show);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var show = await _repository.GetByIdAsync(id, cancellationToken);
            if (show is null)
            {
                return false;
            }

            _repository.Remove(show);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        private static ShowResponse ToResponse(Show show)
        {
            return new ShowResponse(
                show.Id,
                show.Nome,
                show.Descricao,
                new DateTimeOffset(DateTime.SpecifyKind(show.DataHora, DateTimeKind.Utc)),
                show.LocalId);
        }
    }
}
