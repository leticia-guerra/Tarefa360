using Projeto360.Dominio.Entidades;
using Projeto360.Dominio.Enumeradores;


namespace Projeto360.Aplicacao
{
    public class UsuarioAplicacao : IUsuarioAplicacao
    {
        readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioAplicacao(IUsuarioRepositorio usuarioRepositorio)
        {
            _usuarioRepositorio = usuarioRepositorio;
        }

        public async Task<int> Criar(Usuario usuario)
        {
            if (usuario == null)
                throw new Exception("Usuario nao pode ser vazio");

            ValidarInformacoesUsuario(usuario);

            if (string.IsNullOrEmpty(usuario.Senha))
                throw new Exception("Senha do usuario nao pode ser vazia");


            return await _usuarioRepositorio.Salvar(usuario);
        }
        public async Task Atualizar(Usuario usuario)
        {
            var usuarioExistente = (await _usuarioRepositorio.Obter(usuario.ID)).FirstOrDefault();  

            if (usuarioExistente == null)
                throw new Exception("Usuario nao encontrado");

            ValidarInformacoesUsuario(usuario);

            usuarioExistente.Nome = usuario.Nome;
            usuarioExistente.Email = usuario.Email;

            await _usuarioRepositorio.Atualizar(usuarioExistente);
        }
        public async Task AlterarSenha(Usuario usuario, string senhaAntiga)
        {
            var usuarioExistente = (await _usuarioRepositorio.Obter(usuario.ID)).FirstOrDefault();  

            if (usuarioExistente == null)
                throw new Exception("Usuario nao encontrado");

            if (usuarioExistente.Senha != senhaAntiga)
                throw new Exception("Senha antiga incorreta");

            usuarioExistente.Senha = usuario.Senha;

            await _usuarioRepositorio.Atualizar(usuarioExistente);
        }
        public async Task<Usuario> Obter(int usuarioID)
        {
            var usuarioExistente = (await _usuarioRepositorio.Obter(usuarioID)).FirstOrDefault();

            if (usuarioExistente == null)
                throw new Exception("Usuario nao encontrado");

            return usuarioExistente;
        }
        public async Task<Usuario> ObterPorEmail(string email)
        {
            var usuarioexistente = (await _usuarioRepositorio.ObterPorEmail(email)).FirstOrDefault();

            if (usuarioexistente == null)
                throw new Exception("Usuario nao encontrado");

            return usuarioexistente;
        }
        public async Task Deletar(int usuarioID)
        {
            var usuarioExistente = (await _usuarioRepositorio.Obter(usuarioID)).FirstOrDefault();
            
            if (usuarioExistente == null)
                throw new Exception("Usuario nao encontrado");

            usuarioExistente.Deletar();

            await _usuarioRepositorio.Atualizar(usuarioExistente);
        }
        public async Task Restaurar(int usuarioID)
        {
            var usuarioExistente = (await _usuarioRepositorio.Obter(usuarioID)).FirstOrDefault();

            if (usuarioExistente == null)
                throw new Exception("Usuario nao encontrado");

            usuarioExistente.Restaurar();

            await _usuarioRepositorio.Atualizar(usuarioExistente);
        }
        public async Task<IEnumerable<Usuario>> Listar(bool ativo)
        {
            return await _usuarioRepositorio.Listar(ativo);
        }
        
        public async Task<IEnumerable<TipoUsuarioDto>> TiposUsuarios()
        {
            var tiposUsuarios = Enum.GetValues(typeof(TiposUsuario))
                                    .Cast<TiposUsuario>()
                                    .Select(t => new TipoUsuarioDto()
                                    {
                                        Id = (int)t,
                                        Nome = t.ToString()
                                    });

            return tiposUsuarios;
        }


        #region util
        private static void ValidarInformacoesUsuario(Usuario usuario)
        {

            if (string.IsNullOrEmpty(usuario.Nome))
                throw new Exception("Nome do usuario nao pode ser vazio");

            if (string.IsNullOrEmpty(usuario.Email))
                throw new Exception("Email do usuario nao pode ser vazio");
        }

        #endregion


    }
}
