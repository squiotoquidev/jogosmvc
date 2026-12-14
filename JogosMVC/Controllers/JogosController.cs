using JogosMVC.Context;
using JogosMVC.Filter;
using JogosMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JogosMVC.Controllers
{
    [SessaoObrigatoria]
    public class JogosController : Controller
    {
        //injetar no bcd
        private readonly AppDbContext _context;

        public JogosController(AppDbContext context)
        {
            _context = context;
        }

        //lista os jogos cadastrados (área administrativa)
        public async Task<IActionResult> Index()
        {
            var jogos = await _context.Jogos
                .AsNoTracking()
                .OrderBy(j => j.Nome)
                .ToListAsync();

            return View(jogos);
        }

        //exibe os detalhes de um jogo
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var jogo = await _context.Jogos
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Id == id);

            if (jogo == null) return NotFound();

            return View(jogo);
        }

        //exibe o formulário de cadastro de jogo
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //grava o novo jogo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Plataforma")] Jogo jogo)
        {
            jogo.Nome = (jogo.Nome ?? string.Empty).Trim();
            jogo.Plataforma = (jogo.Plataforma ?? string.Empty).Trim();

            if (!ModelState.IsValid)
            {
                return View(jogo);
            }

            _context.Jogos.Add(jogo);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Jogo cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        //exibe o formulário de edição
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var jogo = await _context.Jogos
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Id == id);

            if (jogo == null) return NotFound();

            return View(jogo);
        }

        //grava as alterações do jogo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Plataforma")] Jogo jogo)
        {
            if (id != jogo.Id) return NotFound();

            var existente = await _context.Jogos.FirstOrDefaultAsync(j => j.Id == id);
            if (existente == null) return NotFound();

            jogo.Nome = (jogo.Nome ?? string.Empty).Trim();
            jogo.Plataforma = (jogo.Plataforma ?? string.Empty).Trim();

            if (!ModelState.IsValid)
            {
                return View(jogo);
            }

            existente.Nome = jogo.Nome;
            existente.Plataforma = jogo.Plataforma;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Jogo atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        //tela de confirmação de exclusão
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var jogo = await _context.Jogos
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Id == id);

            if (jogo == null) return NotFound();

            return View(jogo);
        }

        //exclui o jogo
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jogo = await _context.Jogos.FindAsync(id);
            if (jogo != null)
            {
                _context.Jogos.Remove(jogo);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Jogo excluído com sucesso.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
