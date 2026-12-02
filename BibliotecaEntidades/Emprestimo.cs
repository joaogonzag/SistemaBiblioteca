
namespace BibliotecaEntidades
{
    public class Emprestimo
    {
        public int IdEmprestimo { get; set; }
        public Leitor oLeitor { get; set; } = null!;
        public Livro oLivro { get; set; } = null!;
        public string DataEmprestimo { get; set; } = null!;
        public string DataDevolucao { get; set; } = null!;
        public string EstadoEmprestimo { get; set; } = null!;
    }
}
