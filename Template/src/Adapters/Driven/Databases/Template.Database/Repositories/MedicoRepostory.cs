using Dapper;
using System.Data;
using System.Threading;
using Template.Domain.Entities.Medico;
using Template.Domain.Repositories;

namespace Template.Database.Repositories
{
    public class MedicoRepostory : IMedicoRepostory
    {
        private readonly IDbConnection _connection;

        public MedicoRepostory(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Medico>> ObterDadosMedicoAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var template = @"SELECT * FROM MEDICOS";

            return await _connection.QueryAsync<Medico>(template);
        }
    }
}
