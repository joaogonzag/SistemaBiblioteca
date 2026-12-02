using BibliotecaEntidades;


namespace BibliotecaData.Contrato
{
    public interface ILivroRepositorio
    {
        Task<List<Livro>> Listar();
        Task<Livro> Buscar(int IdLivro);
        Task<string> Salvar(Livro objeto);
        Task<string> Editar(Livro objeto);
        Task<int> Excluir(int IdLivro);
    }
}
