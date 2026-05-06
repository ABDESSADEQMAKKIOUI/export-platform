using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

[Authorize(Roles = "Admin,Logisticien")]
public class TransitairesController : Controller
{
    private readonly AppDbContext _context;

    public TransitairesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 8;
        var query = _context.Transitaires.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t =>
                t.Nom.Contains(search) ||
                t.Pays.Contains(search) ||
                t.Contact.Contains(search));

        ViewBag.Search     = search;
        ViewBag.Page       = page;
        ViewBag.TotalPages = (int)Math.Ceiling(await query.CountAsync() / (double)pageSize);

        return View(await query.OrderBy(t => t.Nom).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var t = await _context.Transitaires.FindAsync(id);
        if (t == null) return NotFound();
        return View(t);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Transitaire model)
    {
        if (ModelState.IsValid)
        {
            _context.Transitaires.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var t = await _context.Transitaires.FindAsync(id);
        if (t == null) return NotFound();
        return View(t);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Transitaire model)
    {
        if (id != model.TransitaireId) return NotFound();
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
        var t = await _context.Transitaires.FindAsync(id);
        if (t == null) return NotFound();
        return View(t);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var t = await _context.Transitaires.FindAsync(id);
        if (t != null)
        {
            _context.Transitaires.Remove(t);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
