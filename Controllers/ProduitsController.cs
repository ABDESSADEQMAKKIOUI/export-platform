using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

[Authorize(Roles = "Admin")]
public class ProduitsController : Controller
{
    private readonly AppDbContext _context;

    public ProduitsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Produits.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();
        return View(produit);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Produit model)
    {
        if (ModelState.IsValid)
        {
            _context.Produits.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();
        return View(produit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Produit model)
    {
        if (id != model.ProduitId) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();
        return View(produit);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit != null)
        {
            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
