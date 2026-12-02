using BibliotecaData.Contrato;
using BibliotecaEntidades;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaData.Configuracion;
using Microsoft.Extensions.Options;

namespace BibliotecaData.Implementacion
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly ConnectionStrings con;
        public UsuarioRepositorio(IOptions<ConnectionStrings> options)
        {
            con = options.Value;
        }

        public async Task<string> Editar(Usuario objeto)
        {
            string resposta = "";
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_editarUsuario", conexion);
                cmd.Parameters.AddWithValue("@IdUsuario", objeto.IdUsuario);
                cmd.Parameters.AddWithValue("@NomeCompleto", objeto.NomeCompleto);
                cmd.Parameters.AddWithValue("@NomeUsuario", objeto.NomeUsuario);
                cmd.Parameters.AddWithValue("@Senha", objeto.Senha);
                cmd.Parameters.Add("@msgError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    resposta = Convert.ToString(cmd.Parameters["@msgError"].Value)!;
                }
                catch
                {
                    resposta = "Erro ao editar o usuário";
                }

            }
            return resposta;
        }

        public async Task<int> Excluir(int IdUsuario)
        {
            int resposta = 1; // Sucesso
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                using (SqlCommand cmd = new SqlCommand("sp_excluirUsuario", conexion))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Adiciona o parâmetro de entrada
                    cmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    // Adiciona o parâmetro de saída
                    SqlParameter msgErrorParam = new SqlParameter("@msgerror", SqlDbType.VarChar, 100);
                    msgErrorParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(msgErrorParam);

                    try
                    {
                        await cmd.ExecuteNonQueryAsync();

                        // Captura a mensagem de erro ou sucesso do procedimento armazenado
                        string msgerror = (string)cmd.Parameters["@msgerror"].Value;

                        // Verifica a mensagem de erro e define a resposta adequada
                        if (!msgerror.Equals("Usuário excluído com sucesso."))
                        {
                            resposta = 0; // Falha
                        }
                    }
                    catch (Exception ex) 
                    {
                        // Captura qualquer exceção que ocorra durante a execução do comando
                        resposta = 0; // Falha
                    }
                }
            }
            return resposta;
        }

        public async Task<string> Salvar(Usuario objeto)
        {
            string resposta = "";
            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_salvarUsuario", conexion);
                cmd.Parameters.AddWithValue("@NomeCompleto", objeto.NomeCompleto);
                cmd.Parameters.AddWithValue("@NomeUsuario", objeto.NomeUsuario);
                cmd.Parameters.AddWithValue("@Senha", objeto.Senha);
                cmd.Parameters.Add("@msgError", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    await cmd.ExecuteNonQueryAsync();
                    resposta = Convert.ToString(cmd.Parameters["@msgError"].Value)!;
                }
                catch
                {
                    resposta = "Erro ao salvar o usuário";
                }

            }
            return resposta;
        }

        public async Task<List<Usuario>> Listar()
        {
            List<Usuario> listar = new List<Usuario>();

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listarUsuario", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        listar.Add(new Usuario()
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            NomeCompleto = dr["NomeCompleto"].ToString()!,
                            NomeUsuario = dr["NomeUsuario"].ToString()!,
                            Senha = dr["Senha"].ToString()!,
                            DataCriacao = dr["DataCriacao"].ToString()!
                        });
                    }
                }
            }
            return listar;
        }

        public async Task<Usuario> Login(string NomeUsuario, string Senha)
        {
            Usuario objeto = null!;

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_loginUsuario", conexion);
                cmd.Parameters.AddWithValue("@NomeUsuario", NomeUsuario);
                cmd.Parameters.AddWithValue("@Senha", Senha);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        objeto = new Usuario()
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            NomeCompleto = dr["NomeCompleto"].ToString()!,
                            NomeUsuario = dr["NomeUsuario"].ToString()!,
                            Senha = dr["Senha"].ToString()!,
                            DataCriacao = dr["DataCriacao"].ToString()!
                        };
                    }
                }
            }
            return objeto;
        }

        public async Task<Usuario> Buscar(int IdUsuario)
        {
            Usuario objeto = null!;

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listarUsuario", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        objeto = new Usuario()
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            NomeCompleto = dr["NomeCompleto"].ToString()!,
                            NomeUsuario = dr["NomeUsuario"].ToString()!,
                            Senha = dr["Senha"].ToString()!,
                            DataCriacao = dr["DataCriacao"].ToString()!
                        };
                    }
                }
            }
            return objeto;
        }
    }
}
