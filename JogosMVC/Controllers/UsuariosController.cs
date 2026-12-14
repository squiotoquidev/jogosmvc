using JogosMVC.Context;
using JogosMVC.Filter;
using JogosMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JogosMVC.Controllers
{
    [SessaoObrigatoria]
    public class UsuariosController : Controller
    {
        //injetar no bcd
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        //carregar os usuários cadastrados
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .ToListAsync();

            return View(usuarios);
        }

        //exibe os detalhes de um usuário
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return NotFound();

            return View(usuario);
        }

        //exibir formulário de cadastro de novos usuários
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //verifica o e-mail é o único cadastro novo usuário no bcd
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Email,Senha")] Usuario usuario)
        {
            //retirando espaços do Email
            usuario.Email = (usuario.Email ?? string.Empty).Trim();

            //e-mail não pode se repetir
            if (await _context.Usuarios.AnyAsync(u => u.Email == usuario.Email))
            {
                ModelState.AddModelError(nameof(Usuario.Email),
                    "Já existe um usuário cadastrado com este e-mail.");
            }

            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Usuário cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        //exibe o formulário de edição
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return NotFound();

            //a senha atual nunca é enviada para a tela
            usuario.Senha = string.Empty;

            return View(usuario);
        }

        //grava as alterações do usuário
        //senha em branco = mantém a senha atual
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Email,Senha")] Usuario usuario)
        {
            if (id != usuario.Id) return NotFound();

            var existente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
            if (existente == null) return NotFound();

            usuario.Email = (usuario.Email ?? string.Empty).Trim();

            bool trocarSenha = !string.IsNullOrWhiteSpace(usuario.Senha);
            if (!trocarSenha)
            {
                ModelState.Remove(nameof(Usuario.Senha));
            }

            //e-mail não pode se repetir em outro usuário
            if (await _context.Usuarios.AnyAsync(u => u.Email == usuario.Email && u.Id != id))
            {
                ModelState.AddModelError(nameof(Usuario.Email),
                    "Já existe outro usuário cadastrado com este e-mail.");
            }

            if (!ModelState.IsValid)
            {
                return View(usuario);
            }

            existente.Email = usuario.Email;
            if (trocarSenha)
            {
                existente.Senha = usuario.Senha;
            }

            await _context.SaveChangesAsync();

            //se o usuário editou a si mesmo, atualiza o e-mail exibido na sessão
            if (HttpContext.Session.GetInt32("UsuarioId") == existente.Id)
            {
                HttpContext.Session.SetString("UsuarioEmail", existente.Email);
            }

            TempData["Sucesso"] = "Usuário atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        //tela de confirmação de exclusão
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null) return NotFound();

            ViewBag.EhUsuarioLogado = HttpContext.Session.GetInt32("UsuarioId") == usuario.Id;

            return View(usuario);
        }

        //exclui o usuário (não permite excluir o próprio usuário logado)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == id)
            {
                TempData["Erro"] = "Você não pode excluir o usuário com o qual está logado.";
                return RedirectToAction(nameof(Index));
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Usuário excluído com sucesso.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
