using ArquivosLibrary.Entidades;
using ArquivosLibrary.Repository;

namespace ArquivosLibrary.Services
{
    public class CidadesService
    {
        private readonly CidadesRepository _cidadesRepository;

        public CidadesService(CidadesRepository cidadesRepository)
        {
            _cidadesRepository = cidadesRepository;
        }

        public async Task<bool> AdicionarCidadeAsync(Cidade cidade)
        {
            // Exemplo de validação simples
            if (string.IsNullOrWhiteSpace(cidade.nome))
                throw new ArgumentException("Nome da cidade é obrigatório.");
            return await _cidadesRepository.AdicionarAsync(cidade);
        }

        public async Task<bool> ExcluirCidadeAsync(int id)
        {
            var cidade = await _cidadesRepository.BuscarPorIdAnsync(id);
            if (cidade == null)
                throw new ArgumentException("Cidade não encontrada.");
            return await _cidadesRepository.ExcluirAsync(id);
        }

        public async Task<Cidade?> BuscarCidadePorIdAsync(int id)
        {
            return await _cidadesRepository.BuscarPorIdAnsync(id);
        }

        public async Task<IEnumerable<Cidade>> ObeterTodasCidadesAsync()
        {
            return await _cidadesRepository.ObterTodosAsync();
        }

        public async Task<IEnumerable<String>> ObeterTodosOsEstadosAsync()
        {
            return await _cidadesRepository.ObterTodosEstadoAsync();
        }

        public async Task<IEnumerable<Cidade>> BuscarTodasAsCidadesPorEstadoAsync(String sigla)
        {
            return await _cidadesRepository.BuscarCidadesPorEstadoAsync(sigla);
        }
    }
}
