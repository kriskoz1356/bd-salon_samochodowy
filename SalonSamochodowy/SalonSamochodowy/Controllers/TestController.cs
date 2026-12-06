
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonSamochodowy.Models;
using SalonSamochodowy.Data;

public class TestController : Controller
{
    private readonly SalonContext _context;

    public TestController(SalonContext context)
    {
        _context = context;
    }

    // GET: KLIENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Klient.ToListAsync());
    }

    // GET: KLIENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var klient = await _context.Klient
            .FirstOrDefaultAsync(m => m.Id == id);
        if (klient == null)
        {
            return NotFound();
        }

        return View(klient);
    }

    // GET: KLIENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: KLIENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Imie,Nazwisko,Telefon,Email")] Klient klient)
    {
        if (ModelState.IsValid)
        {
            _context.Add(klient);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(klient);
    }

    // GET: KLIENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var klient = await _context.Klient.FindAsync(id);
        if (klient == null)
        {
            return NotFound();
        }
        return View(klient);
    }

    // POST: KLIENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Imie,Nazwisko,Telefon,Email")] Klient klient)
    {
        if (id != klient.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(klient);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KlientExists(klient.Id))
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
        return View(klient);
    }

    // GET: KLIENTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var klient = await _context.Klient
            .FirstOrDefaultAsync(m => m.Id == id);
        if (klient == null)
        {
            return NotFound();
        }

        return View(klient);
    }

    // POST: KLIENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var klient = await _context.Klient.FindAsync(id);
        if (klient != null)
        {
            _context.Klient.Remove(klient);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool KlientExists(int? id)
    {
        return _context.Klient.Any(e => e.Id == id);
    }
}
