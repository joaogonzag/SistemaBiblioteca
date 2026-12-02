using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaEntidades
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NomeCompleto { get; set; } = null!;
        public string NomeUsuario { get; set; } = null!;
        public string Senha { get; set; } = null!;
        public string DataCriacao { get; set; } = null!;
    }
}
