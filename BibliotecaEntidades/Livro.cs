using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaEntidades
{
    public class Livro
    {
        public int IdLivro { get; set; }
        public Categoria oCategoria { get; set; } = null!;
        public string Codigo { get; set; } = null!;
        public string Titulo { get; set; } = null!;
        public string Autor { get; set; } = null!;
        public string DataPublicacao { get; set; } = null!;
        public int Quantidade { get; set; }
        public string DataCriacao { get; set; } = null!;
    }
}
