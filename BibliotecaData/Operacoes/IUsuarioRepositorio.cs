using BibliotecaEntidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaData.Contrato
{
    public interface IUsuarioRepositorio
    {
        Task<List<Usuario>> Listar();
        Task<Usuario> Buscar(int IdUsuario);
        Task<Usuario> Login(string NomeUsuario, string Senha);
        Task<string> Salvar(Usuario objeto);
        Task<string> Editar(Usuario objeto);
        Task<int> Excluir(int IdUsuario);
    }
}
