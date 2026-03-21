namespace Projeto360.Api.Models.Requisicao
{
    public class UsuarioAlterarSenha
    {
        public int ID { get; set; }
        public string SenhaAntiga { get; set; }
        public string SenhaNova { get; set; }

    }
}