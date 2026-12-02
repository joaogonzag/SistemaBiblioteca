using BibliotecaData.Configuracion;
using BibliotecaEntidades;
using Microsoft.Extensions.Options;
using System.Data.SqlClient;
using System.Data;
using BibliotecaData.Contrato;

namespace BibliotecaData.Implementacion
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly ConnectionStrings con;
        public CategoriaRepositorio(IOptions<ConnectionStrings> options)
        {
            con = options.Value;
        }

        public async Task<string> Salvar(Categoria objeto)
        {
            string resposta = "";
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_salvarCategoria", conexion);
                cmd.Parameters.AddWithValue("@Nome", objeto.Nome);
                cmd.Parameters.Add("@msgError", SqlDbType.VarChar,100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    resposta = Convert.ToString(cmd.Parameters["@msgError"].Value)!;
                }
                catch
                {
                    resposta = "Erro ao salvar a categoria";
                }

            }
            return resposta;
        }
        public async Task<string> Editar(Categoria objeto)
        {
            string resposta = "";
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_editarCategoria", conexion);
                cmd.Parameters.AddWithValue("@IdCategoria", objeto.IdCategoria);
                cmd.Parameters.AddWithValue("@Nome", objeto.Nome);
                cmd.Parameters.Add("@msgError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    resposta = Convert.ToString(cmd.Parameters["@msgError"].Value)!;
                }
                catch
                {
                    resposta = "Erro ao editar a categoria";
                }
                
            }
            return resposta;
        }

        public async Task<int> Excluir(int IdCategoria)
        {
            int resposta = 1;
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_excluirCategoria", conexion);
                cmd.Parameters.AddWithValue("@IdCategoria",IdCategoria);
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

        public async Task<List<Categoria>> Listar()
        {
            List<Categoria> listar = new List<Categoria>();

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listarCategorias", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        listar.Add(new Categoria()
                        {
                            IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                            Nome = dr["Nome"].ToString()!,
                            DataCriacao = dr["DataCriacao"].ToString()!
                        });
                    }
                }
            }
            return listar;
        }

        public async Task<Categoria> Buscar(int IdCategoria)
        {
            Categoria objeto = null!;

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_buscarCategoria", conexion);
                cmd.Parameters.AddWithValue("@IdCategoria", IdCategoria);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        objeto = new Categoria()
                        {
                            IdCategoria = Convert.ToInt32(dr["IdCategoria"]),
                            Nome = dr["Nome"].ToString()!,
                            DataCriacao = dr["DataCriacao"].ToString()!
                        };
                    }
                }
            }
            return objeto;
        }
    }
}
