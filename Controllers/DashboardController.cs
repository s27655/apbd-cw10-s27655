using apbd_cw10_s27655.Data;
using apbd_cw10_s27655.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using apbd_cw10_s27655.Models;

namespace apbd_cw10_s27655.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        int userId = GetUserId();
        var notes = await _db.Notes
            .Where(n => n.AppUserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        ViewBag.AddNoteModel = new AddNoteViewModel();
        return View(notes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(AddNoteViewModel model)
    {
        if (!ModelState.IsValid)
        {
            int userId2 = GetUserId();
            var notes2 = await _db.Notes
                .Where(n => n.AppUserId == userId2)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
            ViewBag.AddNoteModel = model;
            return View("Index", notes2);
        }

        var note = new UserNote
        {
            AppUserId = GetUserId(),
            Title = model.Title,
            Content = model.Content
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
