using BibliotecaData.Configuracion;
using BibliotecaData.Contrato;
using BibliotecaEntidades;
using BibliotecaEntidades.DTOs;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaData.Implementacion
{
    public class DashboardRepositorio : IDashboardRepositorio
    {
        private readonly ConnectionStrings con;
        public DashboardRepositorio(IOptions<ConnectionStrings> options)
        {
            con = options.Value;
        }

        public async Task<DashboardDTO> Buscar()
        {
            DashboardDTO objeto = null!;

            using (var conexion = new SqlConnection(con.StringConexaoSQL))
            {
                await conexion.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_buscarDashboard", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        objeto = new DashboardDTO()
                        {
                            TotalLivro = Convert.ToInt32(dr["TotalLivros"]),
                            TotalLeitor = Convert.ToInt32(dr["TotalLeitor"]),
                            TotalEmprestimos = Convert.ToInt32(dr["TotalEmprestimos"]),
                            TotalDevolvido = Convert.ToInt32(dr["TotalDevolvido"])
                        };
                    }
                }
            }
            return objeto;
        }
    }
}
