using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetShop.Data;
using PetShop.Models;

namespace PetShop.Controllers
{
    [Authorize]
    public class MovimentacaoEstoquesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovimentacaoEstoquesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MovimentacaoEstoques
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.movimentacaoEstoques.Include(m => m.Produto);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: MovimentacaoEstoques/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimentacaoEstoque = await _context.movimentacaoEstoques
                .Include(m => m.Produto)
                .FirstOrDefaultAsync(m => m.MovimentacaoEstoqueId == id);
            if (movimentacaoEstoque == null)
            {
                return NotFound();
            }

            return View(movimentacaoEstoque);
        }

        // GET: MovimentacaoEstoques/Create
        public IActionResult Create()
        {
            ViewData["ProdutoId"] = new SelectList(_context.Produtos, "ProdutoId", "ProdutoNome");
            return View();
        }

        // POST: MovimentacaoEstoques/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovimentacaoEstoqueId,TipoMovimentacao,DataMovimentacao,ProdutoId,Quantidade,ValorUnitario,UsuarioId")] MovimentacaoEstoque movimentacaoEstoque)
        {
            if (ModelState.IsValid)
            {
                movimentacaoEstoque.MovimentacaoEstoqueId = Guid.NewGuid();
                _context.Add(movimentacaoEstoque);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProdutoId"] = new SelectList(_context.Produtos, "ProdutoId", "ProdutoId", movimentacaoEstoque.ProdutoId);
            return View(movimentacaoEstoque);
        }

        // GET: MovimentacaoEstoques/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimentacaoEstoque = await _context.movimentacaoEstoques.FindAsync(id);
            if (movimentacaoEstoque == null)
            {
                return NotFound();
            }
            ViewData["ProdutoId"] = new SelectList(_context.Produtos, "ProdutoId", "ProdutoId", movimentacaoEstoque.ProdutoId);
            return View(movimentacaoEstoque);
        }

        // POST: MovimentacaoEstoques/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("MovimentacaoEstoqueId,TipoMovimentacao,DataMovimentacao,ProdutoId,Quantidade,ValorUnitario,UsuarioId")] MovimentacaoEstoque movimentacaoEstoque)
        {
            if (id != movimentacaoEstoque.MovimentacaoEstoqueId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movimentacaoEstoque);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovimentacaoEstoqueExists(movimentacaoEstoque.MovimentacaoEstoqueId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProdutoId"] = new SelectList(_context.Produtos, "ProdutoId", "ProdutoId", movimentacaoEstoque.ProdutoId);
            return View(movimentacaoEstoque);
        }

        // GET: MovimentacaoEstoques/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimentacaoEstoque = await _context.movimentacaoEstoques
                .Include(m => m.Produto)
                .FirstOrDefaultAsync(m => m.MovimentacaoEstoqueId == id);
            if (movimentacaoEstoque == null)
            {
                return NotFound();
            }

            return View(movimentacaoEstoque);
        }

        // POST: MovimentacaoEstoques/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var movimentacaoEstoque = await _context.movimentacaoEstoques.FindAsync(id);
            if (movimentacaoEstoque != null)
            {
                _context.movimentacaoEstoques.Remove(movimentacaoEstoque);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovimentacaoEstoqueExists(Guid id)
        {
            return _context.movimentacaoEstoques.Any(e => e.MovimentacaoEstoqueId == id);
        }
    }
}
