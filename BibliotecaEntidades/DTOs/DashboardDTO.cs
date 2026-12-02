using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaEntidades.DTOs
{
    public class DashboardDTO
    {
        public int TotalLivro { get; set; }
        public int TotalLeitor { get; set; }
        public int TotalEmprestimos { get; set; }
        public int TotalDevolvido { get; set; }
    }
}
