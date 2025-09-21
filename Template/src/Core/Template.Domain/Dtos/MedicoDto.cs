using Template.Domain.Entities.Medico;
using Template.Domain.Extensions;

namespace Template.Domain.Dtos
{
    public class MedicoDto
    {
        public Guid Id { get; set; }
        public required string Nome { get; set; }
        public required string Especializacao { get; set; }
        public required string TipoContrato { get; set; }
        public required string CRM { get; set; }

        public static implicit operator MedicoDto(Medico medico)
            =>
            new()
            { 
                Id = medico.Id,
                Nome = medico.Nome,
                Especializacao = medico.Especializacao,
                TipoContrato = medico.TipoContrato.GetEnumDescription(),
                CRM = medico.CRM
            };
    }
}
