using MySql.Data.MySqlClient;
using ArquivosLibrary.Entidades;

namespace ArquivosLibrary.Repository
{
    public class AlunosRepository
    {
        private readonly DbContext _context;

        public AlunosRepository(DbContext context)
        {
            _context = context;
        }

        public async Task<bool> AdicionarAsync(Aluno aluno)
        {
            try
            {
                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "insert into Aluno (Nome, RA) values (@Nome, @RA)";
                cmd.Parameters.AddWithValue("@Nome", aluno.Nome);
                cmd.Parameters.AddWithValue("@RA", aluno.RA);
                await cmd.ExecuteNonQueryAsync();
                aluno.Id = (int)cmd.LastInsertedId;

                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            try
            {
                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "delete from Aluno where id = " + id;
                int qtdeLinhas = await cmd.ExecuteNonQueryAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Aluno?> ObterPorIdAsync(int alunoId)
        {
            try
            {
                Aluno? aluno = null;

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "select * from Aluno where id = " + alunoId;

                await using var dr = await cmd.ExecuteReaderAsync();

                if (await dr.ReadAsync())
                {
                    aluno = new Aluno();
                    aluno.Id = (int)dr["id"];
                    aluno.Nome = dr["Nome"].ToString();
                    aluno.RA = dr["RA"].ToString();
                }

                return aluno;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<IEnumerable<Aluno>> ObterTodosAsync()
        {
            try
            {
                List<Aluno> alunos = new List<Aluno>();

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "select * from Aluno";

                await using var dr = await cmd.ExecuteReaderAsync();

                while (await dr.ReadAsync())
                {
                    var aluno = new Aluno();
                    aluno.Id = (int)dr["id"];
                    aluno.Nome = dr["Nome"].ToString();
                    aluno.RA = dr["RA"].ToString();

                    alunos.Add(aluno);
                }

                return alunos;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<int> ContarAlunosAsync()
        {
            try
            {
                int conta = 0;

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "select count(*) from Aluno";

                var aux = await cmd.ExecuteScalarAsync();

                conta = Convert.ToInt32(aux);

                return conta;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<bool> AdicionarLoteAsync(List<Aluno> alunos)
        {
            try
            {
                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();

                cmd.CommandText = "insert into Aluno (Nome, RA) values (@Nome, @RA)";

                MySqlTransaction transaction = await con.BeginTransactionAsync();

                try
                {
                    foreach (var aluno in alunos)
                    {
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@Nome", aluno.Nome);
                        cmd.Parameters.AddWithValue("@RA", aluno.RA);

                        int qtdeLinhas = await cmd.ExecuteNonQueryAsync();
                        aluno.Id = (int)cmd.LastInsertedId;
                    }
                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> AdicionarImagem(string caminhoArquivo, string RA)
        {
            try
            {
                // lê o arquivo em bytes
                byte[] arquivoBytes = await File.ReadAllBytesAsync(caminhoArquivo);

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();

                cmd.CommandText = "INSERT INTO ImagemAluno(aluno_RA, arquivo) VALUES(@aluno_RA, @arquivo);";
                cmd.Parameters.AddWithValue("@aluno_RA", RA);
                cmd.Parameters.AddWithValue("@arquivo", arquivoBytes);

                int qtdeLinhas = await cmd.ExecuteNonQueryAsync();
                return qtdeLinhas > 0;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<List<string>> ObterImagensPorRAAsync(string RA)
        {
            try
            {
                var imagensBase64 = new List<string>();

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();

                cmd.CommandText = "SELECT arquivo FROM ImagemAluno WHERE aluno_RA = @RA";
                cmd.Parameters.AddWithValue("@RA", RA);

                await using var dr = await cmd.ExecuteReaderAsync();

                while (await dr.ReadAsync())
                {
                    // Pega os bytes da imagem
                    byte[] bytesImagem = (byte[])dr["arquivo"];

                    // Converte para Base64
                    string base64String = Convert.ToBase64String(bytesImagem);

                    imagensBase64.Add(base64String);
                }

                return imagensBase64;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
