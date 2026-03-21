using Microsoft.AspNetCore.Mvc;
using Projeto360.Api.Models.Requisicao;
using Projeto360.Dominio.Entidades;
using Projeto360.Api.Models.Resposta;
using Projeto360.Aplicacao;

namespace Projeto360.Api
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController : ControllerBase
    {

        private readonly IUsuarioAplicacao _usuarioAplicacao;

        public UsuarioController(IUsuarioAplicacao usuarioAplicacao)
        {
            _usuarioAplicacao = usuarioAplicacao;
        }

        [HttpGet]
        [Route("Obter/{usuarioid}")]
        public async Task<ActionResult> Obter([FromRoute] int usuarioid)
        {
            try
            {
                var usuarioDominio = await _usuarioAplicacao.Obter(usuarioid);

                var usuarioReposta = new UsuarioResposta()
                {
                    Id = usuarioDominio.ID,
                    Nome = usuarioDominio.Nome,
                    Email = usuarioDominio.Email
                };
                return Ok(usuarioReposta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [Route("Criar")]
        public async Task<ActionResult> Criar([FromBody] UsuarioCriar usuarioCriar )
        {
            try
            {
                var usuarioDominio = new Usuario()
                {
                    Nome = usuarioCriar.Nome,
                    Email = usuarioCriar.Email,
                    Senha = usuarioCriar.Senha,
                    TipoUsuario = usuarioCriar.TipoUsuario
                };

                var usuarioID = await _usuarioAplicacao.Criar(usuarioDominio);
                return Ok($"Usuario criado com sucesso!\nId: {usuarioID}\nNome: {usuarioDominio.Nome}\nEmail: {usuarioDominio.Email}\nSenha: {usuarioDominio.Senha}\nTipoUsuario: {usuarioDominio.TipoUsuario}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("Atualizar")]
        public async Task<ActionResult> Atualizar([FromBody] UsuarioAtualizar usuario)
        {
            try
            {
                var usuarioDominio = new Usuario()
                {
                    ID = usuario.ID,
                    Nome = usuario.Nome,
                    Email = usuario.Email,
                };

                await _usuarioAplicacao.Atualizar(usuarioDominio);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("AlterarSenha")]
        public async Task<ActionResult> AlterarSenha([FromBody] UsuarioAlterarSenha usuario)
        {
            try
            {
                var usuarioDominio = new Usuario()
                {
                    ID = usuario.ID,
                    Senha = usuario.SenhaNova
                };

                await _usuarioAplicacao.AlterarSenha(usuarioDominio, usuario.SenhaAntiga);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        [Route("Deletar/{usuarioID}")]
        public async Task<ActionResult> Deletar([FromRoute] int usuarioID)
        {
            try
            {
                await _usuarioAplicacao.Deletar(usuarioID);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("Restaurar/{usuarioID}")]
        public async Task<ActionResult> Restaurar([FromRoute] int usuarioID)
        {
            try
            {
                await _usuarioAplicacao.Restaurar(usuarioID);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("Listar")]
        public async Task<ActionResult> List([FromQuery] bool ativos)
        {
            try
            {
                var usuariosDominio = await _usuarioAplicacao.Listar(ativos);

                var usuariosResposta = usuariosDominio.Select(usuario => new UsuarioResposta()
                {
                    Id = usuario.ID,
                    Nome = usuario.Nome,
                    Email = usuario.Email
                }).ToList();

                return Ok(usuariosResposta);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("ListarTiposUsuario")]
        public async Task<IActionResult> ListarTiposUsuario()
        {
            try
            {
                var tiposUsuarios = await _usuarioAplicacao.TiposUsuarios(); 
                return Ok(tiposUsuarios);
            }
            catch (Exception ex) 
            { 
                return BadRequest(new { erro = ex.Message }); 
            }
        }

    }
}