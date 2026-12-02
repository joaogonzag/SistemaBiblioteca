using BibliotecaEntidades;

namespace BibliotecaData.Contrato
{
    public interface ILeitorRepositorio
    {
        Task<List<Leitor>> Listar();
        Task<Leitor> Buscar(int IdLeitor);
        Task<string> Salvar(Leitor objeto);
        Task<string> Editar(Leitor objeto);
        Task<int> Excluir(int IdLeitor);
    }
}
