using Template.Domain.Dtos;
using Template.Domain.Repositories;
using Template.Domain.Services;

namespace Template.Application.Services
{
    public class MedicoService : IMedicoService
    {
        private readonly IMedicoRepostory _medicoRepository;

        public MedicoService(IMedicoRepostory medicoRepository)
        {
            _medicoRepository = medicoRepository;
        }

        public async Task<IEnumerable<MedicoDto>> ObterMedicosAsync(CancellationToken cancellationToken)
        {
            var medicos = await _medicoRepository.ObterDadosMedicoAsync(cancellationToken);
            return medicos.Select(x => (MedicoDto)x);
        }
    }
}
