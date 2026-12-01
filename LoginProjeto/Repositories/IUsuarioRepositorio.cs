using LoginProjeto.Models;

namespace LoginProjeto.Repositories
{
    public interface IUsuarioRepositorio
    {
        Task<bool> Cadastrar(UsuarioModel usuario, string Senha);
        Task<UsuarioModel> BuscarEmail(string email);
    }
}
