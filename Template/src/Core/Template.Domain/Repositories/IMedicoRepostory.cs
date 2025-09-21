using Template.Domain.Entities.Medico;

namespace Template.Domain.Repositories
{
    public interface IMedicoRepostory
    {
        Task<IEnumerable<Medico>> ObterDadosMedicoAsync(CancellationToken cancellationToken);
    }
}
