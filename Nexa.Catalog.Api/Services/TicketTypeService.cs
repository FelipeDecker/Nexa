using Nexa.Catalog.Api.Entities;
using Nexa.Catalog.Api.Models.TicketTypes;
using Nexa.Catalog.Api.Repositories;

namespace Nexa.Catalog.Api.Services
{
    public sealed class TicketTypeService : ITicketTypeService
    {
        private readonly IGenericRepository<TicketType> _repository;

        public TicketTypeService(IGenericRepository<TicketType> repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<TicketTypeResponse>> GetAllAsync(CancellationToken cancellationToken)
        {
            var ticketTypes = await _repository.GetAllAsync(cancellationToken);
            return ticketTypes.Select(ToResponse).ToList();
        }

        public async Task<TicketTypeResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var ticketType = await _repository.GetByIdAsync(id, cancellationToken);
            return ticketType is null ? null : ToResponse(ticketType);
        }

        public async Task<TicketTypeResponse> CreateAsync(CreateTicketTypeRequest request, CancellationToken cancellationToken)
        {
            var ticketType = new TicketType
            {
                Id = Guid.NewGuid(),
                ShowId = request.ShowId,
                Nome = request.Nome,
                Preco = request.Preco,
                QuantidadeTotal = request.QuantidadeTotal,
                QuantidadeDisponivel = request.QuantidadeTotal
            };

            await _repository.AddAsync(ticketType, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return ToResponse(ticketType);
        }

        public async Task<bool> UpdateAsync(Guid id, UpdateTicketTypeRequest request, CancellationToken cancellationToken)
        {
            var ticketType = await _repository.GetByIdAsync(id, cancellationToken);
            if (ticketType is null)
            {
                return false;
            }

            ticketType.Nome = request.Nome;
            ticketType.Preco = request.Preco;
            ticketType.QuantidadeTotal = request.QuantidadeTotal;
            ticketType.QuantidadeDisponivel = request.QuantidadeDisponivel;

            _repository.Update(ticketType);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var ticketType = await _repository.GetByIdAsync(id, cancellationToken);
            if (ticketType is null)
            {
                return false;
            }

            _repository.Remove(ticketType);
            await _repository.SaveChangesAsync(cancellationToken);

            return true;
        }

        private static TicketTypeResponse ToResponse(TicketType ticketType)
        {
            return new TicketTypeResponse(
                ticketType.Id,
                ticketType.ShowId,
                ticketType.Nome,
                ticketType.Preco,
                ticketType.QuantidadeTotal,
                ticketType.QuantidadeDisponivel);
        }
    }
}
