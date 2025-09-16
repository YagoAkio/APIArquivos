using APIArquivos.DTOs.Cidades;
using ArquivosLibrary.Entidades;
using ArquivosLibrary.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIArquivos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]

    public class CIdadesController : ControllerBase
    {
        private readonly CidadesService _cidadesService;

        public CIdadesController(CidadesService cidadesService)
        {
            _cidadesService = cidadesService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AdicionarCidade([FromBody] DTOs.Cidades.CidadeCriarRequest request)
        {
            try
            {
                using var reader = new StreamReader(request.File.OpenReadStream());
                var linhas = new List<string>();
                while (!reader.EndOfStream)
                {
                    linhas.Add(await reader.ReadLineAsync());
                }
                foreach (var linha in linhas.Skip(1)) // Pula o cabeçalho
                {
                    var colunas = linha.Split(',');
                    if (colunas.Length != 6)
                        throw new ArgumentException("Formato de arquivo inválido.");
                    Cidade cidade = new Cidade
                    {
                        id = int.Parse(colunas[0]),
                        nome = colunas[1],
                        sigla = colunas[2],
                        ibge_municipio = int.Parse(colunas[3]),
                        latitude = float.Parse(colunas[4]),
                        longitude = float.Parse(colunas[5])
                    };
                    await _cidadesService.AdicionarCidadeAsync(cidade);
                }
                // Supondo que você queira retornar o número de cidades adicionadas
                return Ok(linhas.Count - 1);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
    }
}
