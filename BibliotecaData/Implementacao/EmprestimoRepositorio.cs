using BibliotecaData.Configuracion;
using BibliotecaData.Contrato;
using BibliotecaEntidades;
using Microsoft.Extensions.Options;
using System.Data.SqlClient;
using System.Data;

namespace BibliotecaData.Implementacion
{
    public class EmprestimoRepositorio : IEmprestimoRepositorio
    {
        private readonly ConnectionStrings con;
        public EmprestimoRepositorio(IOptions<ConnectionStrings> options)
        {
            con = options.Value;
        }

        public async Task<int> Cancelar(int IdEmprestimo)
        {
            int resposta = 1;
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_cancelarEmprestimo", conexion);
                cmd.Parameters.AddWithValue("@IdEmprestimo", IdEmprestimo);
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

        public async Task<List<Leitor>> PesquisarLeitor(string Pesquisar)
        {
            List<Leitor> listar = new List<Leitor>();

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_pesquisarLeitor", conexion);
                cmd.Parameters.AddWithValue("@Pesquisar",Pesquisar);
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
                        });
                    }
                }
            }
            return listar;
        }

        public async Task<List<Livro>> PesquisarLivro(string Pesquisar)
        {
            List<Livro> listar = new List<Livro>();

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_pesquisarLivro", conexion);
                cmd.Parameters.AddWithValue("@Pesquisar", Pesquisar);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        listar.Add(new Livro()
                        {
                            IdLivro = Convert.ToInt32(dr["IdLivro"]),
                            Codigo = dr["Codigo"].ToString()!,
                            Titulo = dr["Titulo"].ToString()!
                        });
                    }
                }
            }
            return listar;
        }

        public async Task<int> Devolver(int IdEmprestimo)
        {
            int resposta = 1;
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_devolverEmprestimo", conexion);
                cmd.Parameters.AddWithValue("@IdEmprestimo", IdEmprestimo);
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

        public async Task<string> Salvar(Emprestimo objeto)
        {
            string resposta = "";
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_salvarEmprestimo", conexion);
                cmd.Parameters.AddWithValue("@IdLeitor", objeto.oLeitor.IdLeitor);
                cmd.Parameters.AddWithValue("@IdLivro", objeto.oLivro.IdLivro);
                cmd.Parameters.Add("@msgError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    resposta = Convert.ToString(cmd.Parameters["@msgError"].Value)!;
                }
                catch
                {
                    resposta = "Erro ao registrar o empréstimo";
                }

            }
            return resposta;
        }

        public async Task<List<Emprestimo>> Listar()
        {
            List<Emprestimo> listar = new List<Emprestimo>();

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listarEmprestimo", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        listar.Add(new Emprestimo()
                        {
                            IdEmprestimo = int.Parse(dr["IdEmprestimo"].ToString()!),
                            DataEmprestimo = dr["DataEmprestimo"].ToString()!,
                            oLeitor = new Leitor
                            {
                                Codigo = dr["CodigoLeitor"].ToString()!,
                                Nome = dr["Nome"].ToString()!,
                                Sobrenome = dr["Sobrenome"].ToString()!,
                            },
                            oLivro = new Livro
                            {
                                Codigo = dr["CodigoLivro"].ToString()!,
                                Titulo = dr["Titulo"].ToString()!,
                            },
                            DataDevolucao = dr["DataDevolucao"].ToString()!,
                            EstadoEmprestimo = dr["EstadoEmprestimo"].ToString()!
                        });
                    }
                }
            }
            return listar;
        }
    }
}
