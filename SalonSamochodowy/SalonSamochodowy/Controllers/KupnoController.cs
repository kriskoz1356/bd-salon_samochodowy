using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonSamochodowy.Data;
using SalonSamochodowy.Models;

namespace SalonSamochodowy.Controllers
{
    public class KupnoController : Controller
    {
        private readonly SalonContext _context;

        public KupnoController(SalonContext context)
        {
            _context = context;
        }

        // GET: Kupno
        public async Task<IActionResult> Index()
        {
            var salonContext = _context.Samochody.Include(s => s.Model).Include(s => s.Silnik).Include(s => s.Status);
            return View(await salonContext.ToListAsync());
        }

        // GET: Kupno/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var samochod = await _context.Samochody
                .Include(s => s.Model)
                .Include(s => s.Silnik)
                .Include(s => s.Status)
                .FirstOrDefaultAsync(m => m.IdSamochodu == id);
            if (samochod == null)
            {
                return NotFound();
            }

            return View(samochod);
        }

        // GET: Kupno/Create
        public IActionResult Create()
        {
            ViewData["IdModelu"] = new SelectList(_context.Modele, "IdModelu", "Nazwa");
            ViewData["IdSilnika"] = new SelectList(_context.Silniki, "IdSilnika", "Paliwo");
            ViewData["IdStatusu"] = new SelectList(_context.Statusy, "IdStatusu", "Nazwa");
            return View();
        }

        // POST: Kupno/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdSamochodu,Vin,IdModelu,IdSilnika,IdStatusu,RokProdukcji,Kolor,Przebieg,Cena")] Samochod samochod)
        {
            if (ModelState.IsValid)
            {
                _context.Add(samochod);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdModelu"] = new SelectList(_context.Modele, "IdModelu", "Nazwa", samochod.IdModelu);
            ViewData["IdSilnika"] = new SelectList(_context.Silniki, "IdSilnika", "Paliwo", samochod.IdSilnika);
            ViewData["IdStatusu"] = new SelectList(_context.Statusy, "IdStatusu", "Nazwa", samochod.IdStatusu);
            return View(samochod);
        }

        // GET: Kupno/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var samochod = await _context.Samochody.FindAsync(id);
            if (samochod == null)
            {
                return NotFound();
            }
            ViewData["IdModelu"] = new SelectList(_context.Modele, "IdModelu", "Nazwa", samochod.IdModelu);
            ViewData["IdSilnika"] = new SelectList(_context.Silniki, "IdSilnika", "Paliwo", samochod.IdSilnika);
            ViewData["IdStatusu"] = new SelectList(_context.Statusy, "IdStatusu", "Nazwa", samochod.IdStatusu);
            return View(samochod);
        }

        // POST: Kupno/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdSamochodu,Vin,IdModelu,IdSilnika,IdStatusu,RokProdukcji,Kolor,Przebieg,Cena")] Samochod samochod)
        {
            if (id != samochod.IdSamochodu)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(samochod);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SamochodExists(samochod.IdSamochodu))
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
            ViewData["IdModelu"] = new SelectList(_context.Modele, "IdModelu", "Nazwa", samochod.IdModelu);
            ViewData["IdSilnika"] = new SelectList(_context.Silniki, "IdSilnika", "Paliwo", samochod.IdSilnika);
            ViewData["IdStatusu"] = new SelectList(_context.Statusy, "IdStatusu", "Nazwa", samochod.IdStatusu);
            return View(samochod);
        }

        // GET: Kupno/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var samochod = await _context.Samochody
                .Include(s => s.Model)
                .Include(s => s.Silnik)
                .Include(s => s.Status)
                .FirstOrDefaultAsync(m => m.IdSamochodu == id);
            if (samochod == null)
            {
                return NotFound();
            }

            return View(samochod);
        }

        // POST: Kupno/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var samochod = await _context.Samochody.FindAsync(id);
            if (samochod != null)
            {
                _context.Samochody.Remove(samochod);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SamochodExists(int id)
        {
            return _context.Samochody.Any(e => e.IdSamochodu == id);
        }
    }
}
