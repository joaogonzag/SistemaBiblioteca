using BibliotecaEntidades;

namespace BibliotecaData.Contrato
{
    public interface IEmprestimoRepositorio
    {
        Task<List<Emprestimo>> Listar();
        Task<List<Leitor>> PesquisarLeitor(string Pesquisar);
        Task<List<Livro>> PesquisarLivro(string Pesquisar);
        Task<string> Salvar(Emprestimo objeto);
        Task<int> Devolver(int IdEmprestimo);
        Task<int> Cancelar(int IdEmprestimo);
    }
}
