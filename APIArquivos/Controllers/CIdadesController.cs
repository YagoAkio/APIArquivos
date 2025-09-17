using APIArquivos.DTOs.Alunos;
using APIArquivos.DTOs.Cidades;
using ArquivosLibrary.Entidades;
using ArquivosLibrary.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace APIArquivos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]

    public class CidadesController : ControllerBase
    {
        private readonly CidadesService _cidadesService;

        public CidadesController(CidadesService cidadesService)
        {
            _cidadesService = cidadesService;
        }

        [HttpPost("importar")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AdicionarCidade([FromForm] CidadeCriarRequest request)
        {
            try
            {
                if (request.File == null || request.File.Length == 0)
                    return BadRequest("Nenhum arquivo foi enviado.");

                using var reader = new StreamReader(request.File.OpenReadStream());
                await reader.ReadLineAsync();

                while (!reader.EndOfStream)
                {
                    var linha = await reader.ReadLineAsync();
                    var colunas = linha.Contains(';') ? linha.Split(';') : linha.Split(',');
                    Cidade cidade = new Cidade
                    {
                        id = int.Parse(colunas[0]),
                        nome = colunas[1],
                        sigla = colunas[2],
                        ibge_municipio = int.Parse(colunas[3]),
                        latitude = double.Parse(colunas[4], CultureInfo.InvariantCulture),
                        longitude = double.Parse(colunas[5], CultureInfo.InvariantCulture)
                    };
                    await _cidadesService.AdicionarCidadeAsync(cidade);
                }

                return Ok();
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

        [HttpGet]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ObterTodasAsCidade()
        {
            try
            {
                var cidades = await _cidadesService.ObeterTodasCidadesAsync();
                if (cidades == null)
                    return NotFound("Cidades não encontradas.");

                List<CidadeObterResponse> cidadeResponse = new List<CidadeObterResponse>();
                foreach (var cidade in cidades)
                {
                    cidadeResponse.Add(new CidadeObterResponse
                    {
                        id = cidade.id,
                        nome = cidade.nome,
                        sigla = cidade.sigla,
                        ibge_municipio = cidade.ibge_municipio,
                        latitude = cidade.latitude,
                        longitude = cidade.longitude
                    });
                }

                return Ok(cidadeResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ObeterCidadePorId(int id)
        {
            try
            {
                var cidade = await _cidadesService.BuscarCidadePorIdAsync(id);
                if (cidade == null)
                    return NotFound("Cidade não encontrada.");

                CidadeObterResponse cidadeResponse = new()
                {
                    id = cidade.id,
                    nome = cidade.nome,
                    sigla = cidade.sigla,
                    ibge_municipio = cidade.ibge_municipio,
                    latitude = cidade.latitude,
                    longitude = cidade.longitude
                };

                return Ok(cidadeResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpGet("estados")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ObterTodosOsEstados()
        {
            try
            {
                var estados = await _cidadesService.ObeterTodosOsEstadosAsync();
                if (estados == null)
                    return NotFound("Estados não encontrada.");

                List<EstadosObterResponse> estadosResponse = new List<EstadosObterResponse>();
                foreach (String estado in estados)
                {
                    estadosResponse.Add(new EstadosObterResponse
                    {
                        sigla = estado
                    });
                }

                return Ok(estadosResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpGet("estados/{sigla}")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ObterCidadesPorEstado(String sigla)
        {
            try
            {
                var cidades = await _cidadesService.BuscarTodasAsCidadesPorEstadoAsync(sigla);
                if (cidades == null)
                    return NotFound("Estados não encontrada.");

                List<CidadeObterResponse> cidadeResponse = new List<CidadeObterResponse>();
                foreach (var cidade in cidades)
                {
                    cidadeResponse.Add(new CidadeObterResponse
                    {
                        id = cidade.id,
                        nome = cidade.nome,
                        sigla = cidade.sigla,
                        ibge_municipio = cidade.ibge_municipio,
                        latitude = cidade.latitude,
                        longitude = cidade.longitude
                    });
                }


                return Ok(cidadeResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
    }
}
