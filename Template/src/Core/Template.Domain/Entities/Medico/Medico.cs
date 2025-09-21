using Template.Domain.Enums;

namespace Template.Domain.Entities.Medico
{
    public class Medico
    {
        public Guid Id { get; set; }
        public required string Nome { get; set; }
        public required DateTime DataNascimento { get; set; }
        public required string Especializacao { get; set; }
        public TipoContrato TipoContrato { get; set; }
        public required string CRM { get; set; }
    }
}
