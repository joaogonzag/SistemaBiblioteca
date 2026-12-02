using BibliotecaData.Contrato;
using BibliotecaEntidades;
using System.Data.SqlClient;
using System.Data;
using BibliotecaData.Configuracion;
using Microsoft.Extensions.Options;

namespace BibliotecaData.Implementacion
{
    public class LivroRepositorio : ILivroRepositorio
    {
        private readonly ConnectionStrings con;
        public LivroRepositorio(IOptions<ConnectionStrings> options)
        {
            con = options.Value;
        }
        public async Task<string> Editar(Livro objeto)
        {
            string resposta = "";
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_editarLivro", conexion);
                cmd.Parameters.AddWithValue("@IdLivro", objeto.IdLivro);
                cmd.Parameters.AddWithValue("@IdCategoria", objeto.oCategoria.IdCategoria);
                cmd.Parameters.AddWithValue("@Titulo", objeto.Titulo);
                cmd.Parameters.AddWithValue("@Autor", objeto.Autor);
                cmd.Parameters.AddWithValue("@DataPublicacao", objeto.DataPublicacao);
                cmd.Parameters.AddWithValue("@Quantidade", objeto.Quantidade);
                cmd.Parameters.Add("@msgError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    resposta = Convert.ToString(cmd.Parameters["@msgError"].Value)!;
                }
                catch
                {
                    resposta = "Erro ao editar o livro";
                }

            }
            return resposta;
        }

        public async Task<int> Excluir(int IdLivro)
        {
            int resposta = 1;
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_excluirLivro", conexion);
                cmd.Parameters.AddWithValue("@IdLivro", IdLivro);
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

        public async Task<string> Salvar(Livro objeto)
        {
            string resposta = "";
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_salvarLivro", conexion);
                cmd.Parameters.AddWithValue("@IdCategoria", objeto.oCategoria.IdCategoria);
                cmd.Parameters.AddWithValue("@Titulo", objeto.Titulo);
                cmd.Parameters.AddWithValue("@Autor", objeto.Autor);
                cmd.Parameters.AddWithValue("@DataPublicacao", objeto.DataPublicacao);
                cmd.Parameters.AddWithValue("@Quantidade", objeto.Quantidade);
                cmd.Parameters.Add("@msgError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    resposta = Convert.ToString(cmd.Parameters["@msgError"].Value)!;
                }
                catch
                {
                    resposta = "Erro ao salvar o livro";
                }

            }
            return resposta;
        }

        public async Task<List<Livro>> Listar()
        {
            List<Livro> listar = new List<Livro>();

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listarLivros", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        listar.Add(new Livro()
                        {
                            IdLivro = Convert.ToInt32(dr["IdLivro"]),
                            oCategoria = new Categoria
                            {
                                Nome = dr["NomeCategoria"].ToString()!,
                            },
                            Codigo = dr["Codigo"].ToString()!,
                            Titulo = dr["Titulo"].ToString()!,
                            Autor = dr["Autor"].ToString()!,
                            DataPublicacao = dr["DataPublicacao"].ToString()!,
                            Quantidade = int.Parse(dr["Quantidade"].ToString()!),
                            DataCriacao = dr["DataCriacao"].ToString()!
                        });
                    }
                }
            }
            return listar;
        }

        public async Task<Livro> Buscar(int IdLivro)
        {

            Livro objeto = null!;

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_buscarLivro", conexion);
                cmd.Parameters.AddWithValue("@IdLivro", IdLivro);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        objeto = new Livro()
                        {
                            IdLivro = Convert.ToInt32(dr["IdLivro"]),
                            oCategoria = new Categoria
                            {
                                IdCategoria = Convert.ToInt32(dr["IdCategoria"].ToString())
                            },
                            Codigo = dr["Codigo"].ToString()!,
                            Titulo = dr["Titulo"].ToString()!,
                            Autor = dr["Autor"].ToString()!,
                            DataPublicacao = dr["DataPublicacao"].ToString()!,
                            Quantidade = int.Parse(dr["Quantidade"].ToString()!),
                            DataCriacao = dr["DataCriacao"].ToString()!
                        };
                    }
                }
            }
            return objeto;
        }
    }
}
