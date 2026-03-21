
using Projeto360.Dominio.Entidades;
using Projeto360.Dominio.Enumeradores;

namespace Projeto360.Aplicacao
{
    public interface IUsuarioAplicacao
    {
        Task<int> Criar(Usuario usuario);
        Task Atualizar(Usuario usuario);
        Task AlterarSenha(Usuario usuario, string senhaAntiga);
        Task Deletar(int usuarioID);
        Task Restaurar(int usuarioID);
        Task<IEnumerable<Usuario>> Listar(bool ativo);
        Task<Usuario> Obter(int usuarioID);
        Task<Usuario> ObterPorEmail(string email);
        Task<IEnumerable<TipoUsuarioDto>> TiposUsuarios();


    }
}