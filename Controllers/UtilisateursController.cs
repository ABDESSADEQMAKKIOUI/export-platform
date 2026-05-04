using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PlateformeExport.Data;
using PlateformeExport.Helpers;
using PlateformeExport.Models;

namespace PlateformeExport.Controllers;

[Authorize(Roles = "Admin")]
public class UtilisateursController : Controller
{
    private readonly AppDbContext _context;

    public UtilisateursController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Utilisateurs.Include(u => u.Role).ToListAsync();
        return View(users);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "Nom");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Utilisateur model, string MotDePassePlain)
    {
        if (string.IsNullOrWhiteSpace(MotDePassePlain))
            ModelState.AddModelError("MotDePasse", "Le mot de passe est requis.");

        if (ModelState.IsValid)
        {
            model.MotDePasse = PasswordHelper.Hash(MotDePassePlain);
            _context.Utilisateurs.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "Nom", model.RoleId);
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var user = await _context.Utilisateurs.FindAsync(id);
        if (user == null) return NotFound();
        ViewBag.Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleId", "Nom", user.RoleId);
        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Utilisateur model, string? MotDePassePlain)
    {
        if (id != model.UtilisateurId) return NotFound();

        var existing = await _context.Utilisateurs.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Nom = model.Nom;
        existing.Prenom = model.Prenom;
        existing.Email = model.Email;
        existing.RoleId = model.RoleId;
        if (!string.IsNullOrWhiteSpace(MotDePassePlain))
            existing.MotDePasse = PasswordHelper.Hash(MotDePassePlain);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Utilisateurs.Include(u => u.Role).FirstOrDefaultAsync(u => u.UtilisateurId == id);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var user = await _context.Utilisateurs.FindAsync(id);
        if (user != null)
        {
            _context.Utilisateurs.Remove(user);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
