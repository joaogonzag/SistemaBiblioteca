using BibliotecaEntidades;


namespace BibliotecaData.Contrato
{
    public interface ICategoriaRepositorio
    {
        Task<List<Categoria>> Listar();
        Task<Categoria> Buscar(int IdCategoria);
        Task<string> Salvar(Categoria objeto);
        Task<string> Editar(Categoria objeto);
        Task<int> Excluir(int IdCategoria);
    }
}
