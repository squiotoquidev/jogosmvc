using JogosMVC.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JogosMVC.Controllers
{
    public class ContaController : Controller
    {
        //injetar o controle no bcd
        private readonly AppDbContext _context;
        
        public ContaController(AppDbContext context)
        {
            _context = context;
        }

        //exibe o form de login do sistema
        [HttpGet]
        public IActionResult Login()
        {
            //login para sem sessão
            if (HttpContext.Session.GetInt32("UsuarioId") != null)
            {
                return RedirectToAction("Index", "Jogos");
            }

            return View();
        }

        //ação recebe usuário e senha, válida no bcd
        //se tudo corretp, grava os dados da session do usuário

        [HttpPost]
        public async Task<IActionResult> Login (string email, string senha)
        {
            //vamos verficar se email e senha foram preenchidos
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                ViewBag.Erro = "Preencha e-mail e senha.";
                return View();
            }

            //encontrar email e senha no bcd
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(
                u => u.Email == email.Trim()
                && u.Senha == senha);

            //caso nao exista usuário ou senha no bcd
            if (usuario == null)
            {
                ViewBag.Erro = "E-mail ou senha inválido.";
                return View();
            }

            //se localizou o usuário e senha
            //vai registrar a sessão do usuário
            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("UsuarioEmail", usuario.Email);

            //redirecionaremos o usuário para a página Index
            //da HomeController
            return RedirectToAction("Index", "Home");
        }

        //encerra a session do usuário (sair / logout)
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
