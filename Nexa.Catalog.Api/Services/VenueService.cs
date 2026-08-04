using Nexa.Catalog.Api.Entities;
using Nexa.Catalog.Api.Models.Venues;
using Nexa.Catalog.Api.Repositories;

namespace Nexa.Catalog.Api.Services
{
    public sealed class VenueService : IVenueService
    {
        private readonly IGenericRepository<Venue> _repository;

        public VenueService(IGenericRepository<Venue> repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<VenueResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            var venues = await _repository.GetAllAsync(cancellationToken);
            return venues.Select(ToResponse).ToList();
        }

        public async Task<VenueResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var venue = await _repository.GetByIdAsync(id, cancellationToken);
            return venue is null ? null : ToResponse(venue);
        }

        public async Task<VenueResponse> CreateAsync(CreateVenueRequest request, CancellationToken cancellationToken)
        {
            var venue = new Venue
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome,
                Endereco = request.Endereco,
                CapacidadeMaxima = request.CapacidadeMaxima
            };

            await _repository.AddAsync(venue, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return ToResponse(venue);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateVenueRequest request, CancellationToken cancellationToken)
        {
            var venue = await _repository.GetByIdAsync(id, cancellationToken);
            if (venue is null)
            {
                return false;
            }

            venue.Nome = request.Nome;
            venue.Endereco = request.Endereco;
            venue.CapacidadeMaxima = request.CapacidadeMaxima;

            _repository.Update(venue);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var venue = await _repository.GetByIdAsync(id, cancellationToken);
            if (venue is null)
            {
                return false;
            }

            _repository.Remove(venue);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        private static VenueResponse ToResponse(Venue venue)
        {
            return new VenueResponse(venue.Id, venue.Nome, venue.Endereco, venue.CapacidadeMaxima);
        }
    }
}
