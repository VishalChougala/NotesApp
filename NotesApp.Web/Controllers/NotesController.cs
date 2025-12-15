using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApp.Data;
using NotesApp.Data.Models;
using NotesApp.Web.Models;

namespace NotesApp.Web.Controllers
{
    public class NotesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public NotesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var notes = await _context.Notes
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
            return View(notes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(NoteViewModel model)
        {
            if (ModelState.IsValid)
            {
                var note = new Note
                {
                    Title = model.Title,
                    Content = model.Content,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Add(note);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var note = await _context.Notes.FindAsync(id);
            if (note == null) return NotFound();
            var model = new NoteViewModel { Id = note.Id, Title = note.Title, Content = note.Content };
            return View(model);
        }

     
        public async Task<IActionResult> Edit(int id, NoteViewModel model)
        {
            if (id != model.Id) return NotFound();
            if (ModelState.IsValid)
            {
                var note = await _context.Notes.FindAsync(id);
                if (note == null) return NotFound();
                note.Title = model.Title;
                note.Content = model.Content;
                note.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note != null)
            {
                _context.Notes.Remove(note);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
