using Projeto360.Dominio.Entidades;
public interface IUsuarioRepositorio
{
    Task<int> Salvar(Usuario usuario);
    Task Atualizar(Usuario usuario);
    Task<IEnumerable<Usuario>> Obter(int UsuarioID);
    Task<IEnumerable<Usuario>> ObterPorEmail(string email);

    Task<IEnumerable<Usuario>> Listar(bool ativo);
}