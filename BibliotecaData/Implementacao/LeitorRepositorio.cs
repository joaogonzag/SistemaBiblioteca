using BibliotecaData.Configuracion;
using BibliotecaData.Contrato;
using BibliotecaEntidades;
using Microsoft.Extensions.Options;
using System.Data.SqlClient;
using System.Data;

namespace BibliotecaData.Implementacion
{
    public class LeitorRepositorio : ILeitorRepositorio
    {
        private readonly ConnectionStrings con;
        public LeitorRepositorio(IOptions<ConnectionStrings> options)
        {
            con = options.Value;
        }

        public async Task<string> Editar(Leitor objeto)
        {
            string resposta = "";
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_editarLeitor", conexion);
                cmd.Parameters.AddWithValue("@IdLeitor", objeto.IdLeitor);
                cmd.Parameters.AddWithValue("@Nome", objeto.Nome);
                cmd.Parameters.AddWithValue("@Sobrenome", objeto.Sobrenome);
                cmd.Parameters.Add("@msgError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    resposta = Convert.ToString(cmd.Parameters["@msgError"].Value)!;
                }
                catch
                {
                    resposta = "Erro ao salvar o leitor";
                }

            }
            return resposta;
        }

        public async Task<int> Excluir(int IdLeitor)
        {
            int resposta = 1;
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_excluirLeitor", conexion);
                cmd.Parameters.AddWithValue("@IdLeitor", IdLeitor);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                }
                catch
                {
                    resposta = 0;
                }

            }
            return resposta;
        }

        public async Task<string> Salvar(Leitor objeto)
        {
            string resposta = "";
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_salvarLeitor", conexion);
                cmd.Parameters.AddWithValue("@Nome", objeto.Nome);
                cmd.Parameters.AddWithValue("@Sobrenome", objeto.Sobrenome);
                cmd.Parameters.Add("@msgError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    resposta = Convert.ToString(cmd.Parameters["@msgError"].Value)!;
                }
                catch
                {
                    resposta = "Erro ao salvar o leitor";
                }

            }
            return resposta;
        }

        public async Task<List<Leitor>> Listar()
        {
            List<Leitor> listar = new List<Leitor>();

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listarLeitor", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        listar.Add(new Leitor()
                        {
                            IdLeitor = Convert.ToInt32(dr["IdLeitor"]),
                            Codigo = dr["Codigo"].ToString()!,
                            Nome = dr["Nome"].ToString()!,
                            Sobrenome = dr["Sobrenome"].ToString()!,
                            DataCriacao = dr["DataCriacao"].ToString()!
                        });
                    }
                }
            }
            return listar;
        }

        public async Task<Leitor> Buscar(int IdLeitor)
        {
            Leitor objeto = null!;

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_buscarLeitor", conexion);
                cmd.Parameters.AddWithValue("@IdLeitor",IdLeitor);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        objeto = new Leitor()
                        {
                            IdLeitor = Convert.ToInt32(dr["IdLeitor"]),
                            Codigo = dr["Codigo"].ToString()!,
                            Nome = dr["Nome"].ToString()!,
                            Sobrenome = dr["Sobrenome"].ToString()!,
                            DataCriacao = dr["DataCriacao"].ToString()!
                        };
                    }
                }
            }
            return objeto;
        }
    }
}
