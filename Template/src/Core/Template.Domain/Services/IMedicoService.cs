using Template.Domain.Dtos;

namespace Template.Domain.Services
{
    public interface IMedicoService
    {
        Task<IEnumerable<MedicoDto>> ObterMedicosAsync(CancellationToken cancellationToken);
    }
}
