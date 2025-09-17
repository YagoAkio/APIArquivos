using MySql.Data.MySqlClient;
using ArquivosLibrary.Entidades;

namespace ArquivosLibrary.Repository
{
    public class CidadesRepository
    {
        private readonly DbContext _context;

        public CidadesRepository(DbContext context)
        {
            _context = context;
        }

        public async Task<bool> AdicionarAsync(Cidade cidade)
        {
            try
            {
                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "insert into cidade ( nome, sigla, ibge_municipio, latitude, longitude) values ( @nome, @sigla, @ibge_municipio, @latitude, @longitude)";
                cmd.Parameters.AddWithValue("@nome", cidade.nome);
                cmd.Parameters.AddWithValue("@sigla", cidade.sigla);
                cmd.Parameters.AddWithValue("@ibge_municipio", cidade.ibge_municipio);
                cmd.Parameters.AddWithValue("@latitude", cidade.latitude);
                cmd.Parameters.AddWithValue("@longitude", cidade.longitude);
                await cmd.ExecuteNonQueryAsync();
                cidade.id = (int)cmd.LastInsertedId;

                return true;
            }
            catch (Exception ex)
            {
                {
                    throw;
                }

            }
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            try
            {
                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "delete from cidade where id = " + id;
                int qtdeLinhas = await cmd.ExecuteNonQueryAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Cidade?> BuscarPorIdAnsync(int id)
        {
            try
            {
                Cidade? cidade = null;
                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "select * from cidade where id = " + id;

                await using var dr = await cmd.ExecuteReaderAsync();

                if (await dr.ReadAsync())
                {
                    cidade = new Cidade();
                    cidade.id = (int)dr["id"];
                    cidade.nome = dr["nome"].ToString();
                    cidade.sigla = dr["sigla"].ToString();
                    cidade.ibge_municipio = (int)dr["ibge_municipio"];
                    cidade.latitude = Convert.ToDouble(dr["latitude"]);
                    cidade.longitude = Convert.ToDouble(dr["longitude"]);
                }

                return cidade;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<Cidade>> ObterTodosAsync()
        {
            try
            {
                //instancia a lista
                List<Cidade> cidades = new List<Cidade>();
                
                //conecta com o banco de dados
                await using var con = await _context.GetConnectionAsync();
                
                //começa uma chamada de comando para o BD
                await using var cmd = con.CreateCommand();
                
                //cria o comand do BD
                cmd.CommandText = "SELECT * FROM cidade";

                //executa o coando no BD
                await using var dr = await cmd.ExecuteReaderAsync();

                //dr contem o retorno do BD
                while(await dr.ReadAsync())
                {
                    //Cria uma variavel auxiliar para armazenar as linhas da tabela
                    var cidade = new Cidade();

                    //atribui os valores da linha para a variavel entidade auxiliar
                    cidade.id = (int)dr["id"];
                    cidade.nome = dr["nome"].ToString();
                    cidade.sigla = dr["sigla"].ToString();
                    cidade.ibge_municipio = (int)dr["ibge_municipio"];
                    cidade.latitude = Convert.ToDouble(dr["latitude"]);
                    cidade.longitude = Convert.ToDouble(dr["longitude"]);
                    //Adicaciona a entidade para a lista 
                    cidades.Add(cidade);
                }

                //retorna a lista de entidades cidades
                return cidades;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<String>> ObterTodosEstadoAsync()
        {
            try
            {
                List<String> estados = new List<String>();
                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "select distinct sigla from cidade";

                await using var dr = await cmd.ExecuteReaderAsync();

                while (await dr.ReadAsync())
                {
                    var estado = dr["sigla"].ToString();
                    estados.Add(estado);
                }

                return estados;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<Cidade>> BuscarCidadesPorEstadoAsync(String sigla)
        {
            try
            {
                List<Cidade> cidades = new List<Cidade>();

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "select * from cidade where sigla like '" + sigla + "'";

                await using var dr = await cmd.ExecuteReaderAsync();

                while(await dr.ReadAsync())
                {
                    var cidade = new Cidade();
                    cidade.id = (int)dr["id"];
                    cidade.nome = dr["nome"].ToString();
                    cidade.sigla = dr["sigla"].ToString();
                    cidade.ibge_municipio = (int)dr["ibge_municipio"];
                    cidade.latitude = Convert.ToDouble(dr["latitude"]);
                    cidade.longitude = Convert.ToDouble(dr["longitude"]);
                    cidades.Add(cidade);
                }

                return cidades;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
