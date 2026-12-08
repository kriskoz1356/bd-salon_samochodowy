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
    public class KonfiguracjeController : Controller
    {
        private readonly SalonContext _context;

        public KonfiguracjeController(SalonContext context)
        {
            _context = context;
        }

        // GET: Konfiguracje
        public async Task<IActionResult> Index()
        {
            var konfiguracje = await _context.Konfiguracje
                .Include(k => k.Klient)
                .Include(k => k.Model)
                .Include(k => k.Silnik)
                .Include(k => k.KonfiguracjaWyposazenia)
                    .ThenInclude(kw => kw.Wyposazenie)
                .OrderByDescending(k => k.DataUtworzenia)
                .ToListAsync();

            return View(konfiguracje);
        }

        // GET: Konfiguracje/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var konfiguracja = await _context.Konfiguracje
                .Include(k => k.Klient)
                .Include(k => k.Model)
                .Include(k => k.Silnik)
                .Include(k => k.KonfiguracjaWyposazenia)
                    .ThenInclude(kw => kw.Wyposazenie)
                        .ThenInclude(w => w.KategoriaWyposazenia)
                .FirstOrDefaultAsync(m => m.IdKonfiguracji == id);

            if (konfiguracja == null)
            {
                return NotFound();
            }

            return View(konfiguracja);
        }

        // GET: Konfiguracje/Create
        public async Task<IActionResult> Create(int? idModelu = null)
        {
            var pierwszyModelId = await _context.Modele
                .OrderBy(m => m.IdModelu)
                .Select(m => (int?)m.IdModelu)
                .FirstOrDefaultAsync();

            var wybranyModelId = idModelu ?? pierwszyModelId ?? 0;

            await UzupelnijListyWyboruAsync(wybranyModelId, null, null);
            await ZaladujWyposazenieDlaModeluAsync(wybranyModelId, Array.Empty<int>());

            return View(new Konfiguracja
            {
                IdModelu = wybranyModelId,
                DataUtworzenia = DateTime.UtcNow
            });
        }

        // POST: Konfiguracje/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("IdModelu,IdSilnika,IdKlienta,Kolor")] Konfiguracja konfiguracja,
            int[] wybraneWyposazenie)
        {
            konfiguracja.DataUtworzenia = DateTime.UtcNow;
            ModelState.Remove(nameof(Konfiguracja.Cena)); // cena liczona po stronie serwera
            // właściwości nawigacyjne nie przychodzą z formularza - nie mogą blokować walidacji
            ModelState.Remove(nameof(Konfiguracja.Klient));
            ModelState.Remove(nameof(Konfiguracja.Model));
            ModelState.Remove(nameof(Konfiguracja.Silnik));
            ModelState.Remove(nameof(Konfiguracja.KonfiguracjaWyposazenia));
            var distinctIds = (wybraneWyposazenie ?? Array.Empty<int>()).Distinct().ToList();

            if (ModelState.IsValid)
            {
                var (pozycjeDoZapisu, sumaWyposazenia) = await PrzygotujWyposazenieKonfiguracjiAsync(
                    konfiguracja,
                    distinctIds);

                var cenaBazowa = await ObliczCeneBazowaAsync(konfiguracja.IdModelu, konfiguracja.IdSilnika);
                konfiguracja.Cena = cenaBazowa + sumaWyposazenia;

                _context.Add(konfiguracja);
                if (pozycjeDoZapisu.Count > 0)
                {
                    _context.KonfiguracjeWyposazenia.AddRange(pozycjeDoZapisu);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await UzupelnijListyWyboruAsync(konfiguracja.IdModelu, konfiguracja.IdSilnika, konfiguracja.IdKlienta);
            await ZaladujWyposazenieDlaModeluAsync(konfiguracja.IdModelu, distinctIds);

            return View(konfiguracja);
        }

        // GET: Konfiguracje/Edit/5
        public async Task<IActionResult> Edit(int? id, int? idModelu = null)
        {
            if (id == null)
            {
                return NotFound();
            }

            var konfiguracja = await _context.Konfiguracje
                .Include(k => k.KonfiguracjaWyposazenia)
                .FirstOrDefaultAsync(k => k.IdKonfiguracji == id);

            if (konfiguracja == null)
            {
                return NotFound();
            }

            if (idModelu.HasValue)
            {
                konfiguracja.IdModelu = idModelu.Value;
            }

            var zaznaczoneIds = konfiguracja.KonfiguracjaWyposazenia
                .Select(kw => kw.IdWyposazenia)
                .ToList();

            await UzupelnijListyWyboruAsync(konfiguracja.IdModelu, konfiguracja.IdSilnika, konfiguracja.IdKlienta);
            await ZaladujWyposazenieDlaModeluAsync(konfiguracja.IdModelu, zaznaczoneIds);

            return View(konfiguracja);
        }

        // POST: Konfiguracje/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdKonfiguracji,IdModelu,IdSilnika,IdKlienta,Kolor,DataUtworzenia")] Konfiguracja konfiguracja,
            int[] wybraneWyposazenie)
        {
            if (id != konfiguracja.IdKonfiguracji)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(Konfiguracja.Cena)); // cena liczona po stronie serwera
            // właściwości nawigacyjne nie przychodzą z formularza - nie mogą blokować walidacji
            ModelState.Remove(nameof(Konfiguracja.Klient));
            ModelState.Remove(nameof(Konfiguracja.Model));
            ModelState.Remove(nameof(Konfiguracja.Silnik));
            ModelState.Remove(nameof(Konfiguracja.KonfiguracjaWyposazenia));
            var distinctIds = (wybraneWyposazenie ?? Array.Empty<int>()).Distinct().ToList();

            konfiguracja.DataUtworzenia = konfiguracja.DataUtworzenia.Kind == DateTimeKind.Utc
                ? konfiguracja.DataUtworzenia
                : DateTime.SpecifyKind(konfiguracja.DataUtworzenia, DateTimeKind.Utc);

            if (ModelState.IsValid)
            {
                try
                {
                    var starePowiazania = await _context.KonfiguracjeWyposazenia
                        .Where(kw => kw.IdKonfiguracji == id)
                        .ToListAsync();

                    _context.KonfiguracjeWyposazenia.RemoveRange(starePowiazania);

                    var (nowePozycje, sumaWyposazenia) = await PrzygotujWyposazenieKonfiguracjiAsync(
                        konfiguracja,
                        distinctIds);

                    var cenaBazowa = await ObliczCeneBazowaAsync(konfiguracja.IdModelu, konfiguracja.IdSilnika);
                    konfiguracja.Cena = cenaBazowa + sumaWyposazenia;

                    _context.Update(konfiguracja);
                    if (nowePozycje.Count > 0)
                    {
                        _context.KonfiguracjeWyposazenia.AddRange(nowePozycje);
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KonfiguracjaExists(konfiguracja.IdKonfiguracji))
                    {
                        return NotFound();
                    }
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await UzupelnijListyWyboruAsync(konfiguracja.IdModelu, konfiguracja.IdSilnika, konfiguracja.IdKlienta);
            await ZaladujWyposazenieDlaModeluAsync(konfiguracja.IdModelu, distinctIds);

            return View(konfiguracja);
        }

        // GET: Konfiguracje/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var konfiguracja = await _context.Konfiguracje
                .Include(k => k.Klient)
                .Include(k => k.Model)
                .Include(k => k.Silnik)
                .Include(k => k.KonfiguracjaWyposazenia)
                    .ThenInclude(kw => kw.Wyposazenie)
                .FirstOrDefaultAsync(m => m.IdKonfiguracji == id);

            if (konfiguracja == null)
            {
                return NotFound();
            }

            return View(konfiguracja);
        }

        // POST: Konfiguracje/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var powiazania = await _context.KonfiguracjeWyposazenia
                .Where(kw => kw.IdKonfiguracji == id)
                .ToListAsync();

            if (powiazania.Count > 0)
            {
                _context.KonfiguracjeWyposazenia.RemoveRange(powiazania);
            }

            var konfiguracja = await _context.Konfiguracje.FindAsync(id);
            if (konfiguracja != null)
            {
                _context.Konfiguracje.Remove(konfiguracja);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task<decimal> ObliczCeneBazowaAsync(int idModelu, int idSilnika)
        {
            var silnik = await _context.Silniki.FindAsync(idSilnika);
            var cenaSilnika = silnik == null ? 0m : Cennik.CenaSilnika(silnik.Paliwo, silnik.Pojemnosc);
            return Cennik.CenaModelu(idModelu) + cenaSilnika;
        }

        private bool KonfiguracjaExists(int id)
        {
            return _context.Konfiguracje.Any(e => e.IdKonfiguracji == id);
        }

        private async Task<(List<KonfiguracjaWyposazenie> Pozycje, decimal Suma)> PrzygotujWyposazenieKonfiguracjiAsync(
            Konfiguracja konfiguracja,
            List<int> distinctIds)
        {
            var pozycjeDoZapisu = new List<KonfiguracjaWyposazenie>();
            decimal sumaWyposazenia = 0m;

            if (distinctIds.Count == 0)
            {
                return (pozycjeDoZapisu, sumaWyposazenia);
            }

            var modelWyposMap = await _context.ModelWyposazenie
                .Where(mw => mw.IdModelu == konfiguracja.IdModelu)
                .ToDictionaryAsync(mw => mw.IdWyposazenia);

            var wyposazeniaZBazy = await _context.Wyposazenie
                .Where(w => distinctIds.Contains(w.IdWyposazenia))
                .ToDictionaryAsync(w => w.IdWyposazenia);

            foreach (var idWypos in distinctIds)
            {
                if (!wyposazeniaZBazy.TryGetValue(idWypos, out var wypos))
                {
                    continue;
                }

                if (modelWyposMap.TryGetValue(idWypos, out var mw))
                {
                    if (!mw.Dostepnosc)
                    {
                        continue;
                    }

                    pozycjeDoZapisu.Add(new KonfiguracjaWyposazenie
                    {
                        Konfiguracja = konfiguracja,
                        IdWyposazenia = idWypos,
                        Cena = mw.Cena
                    });
                    sumaWyposazenia += mw.Cena;
                }
                else
                {
                    pozycjeDoZapisu.Add(new KonfiguracjaWyposazenie
                    {
                        Konfiguracja = konfiguracja,
                        IdWyposazenia = idWypos,
                        Cena = wypos.Cena
                    });
                    sumaWyposazenia += wypos.Cena;
                }
            }

            return (pozycjeDoZapisu, sumaWyposazenia);
        }

        private async Task UzupelnijListyWyboruAsync(
            int? selectedModel = null,
            int? selectedSilnik = null,
            int? selectedKlient = null)
        {
            var klienci = await _context.Klienci
                .OrderBy(k => k.Nazwisko)
                .ThenBy(k => k.Imie)
                .Select(k => new
                {
                    k.Id,
                    Opis = k.Imie + " " + k.Nazwisko
                })
                .ToListAsync();

            var modele = await _context.Modele
                .OrderBy(m => m.Nazwa)
                .ThenBy(m => m.TypNadwozia)
                .Select(m => new
                {
                    m.IdModelu,
                    Opis = m.Nazwa + " (" + m.TypNadwozia + ")"
                })
                .ToListAsync();

            var silnikiRaw = await _context.Silniki
                .OrderBy(s => s.Paliwo)
                .ThenBy(s => s.Pojemnosc)
                .ThenBy(s => s.Moc)
                .ToListAsync();

            var silniki = silnikiRaw.Select(s => new
            {
                s.IdSilnika,
                Opis = $"{s.Paliwo} {s.Pojemnosc:0.0} ({s.Moc} KM, {s.SkrzyniaBieg})"
            }).ToList();

            ViewData["IdKlienta"] = new SelectList(klienci, "Id", "Opis", selectedKlient);
            ViewData["IdModelu"] = new SelectList(modele, "IdModelu", "Opis", selectedModel);
            ViewData["IdSilnika"] = new SelectList(silniki, "IdSilnika", "Opis", selectedSilnik);

            ViewBag.CenaModelu = Cennik.CenaModelu(selectedModel ?? 0);
            ViewBag.CenySilnikow = silnikiRaw.ToDictionary(
                s => s.IdSilnika,
                s => Cennik.CenaSilnika(s.Paliwo, s.Pojemnosc));
        }

        private async Task ZaladujWyposazenieDlaModeluAsync(int idModelu, IEnumerable<int> zaznaczoneIds)
        {
            var wszystkieWypos = await _context.Wyposazenie
                .Include(w => w.KategoriaWyposazenia)
                .OrderBy(w => w.IdKategorii)
                .ThenBy(w => w.Nazwa)
                .ToListAsync();

            var modelWyposMap = await _context.ModelWyposazenie
                .Where(mw => mw.IdModelu == idModelu)
                .ToDictionaryAsync(mw => mw.IdWyposazenia);

            ViewBag.PozycjeKonfiguratora = wszystkieWypos.Select(w =>
            {
                var maModelWypos = modelWyposMap.TryGetValue(w.IdWyposazenia, out var mw);
                return new
                {
                    w.IdWyposazenia,
                    w.Nazwa,
                    w.Opis,
                    Kategoria = w.KategoriaWyposazenia?.Nazwa ?? "Inne",
                    Cena = maModelWypos ? mw!.Cena : w.Cena,
                    Dostepnosc = maModelWypos ? mw!.Dostepnosc : true
                };
            }).ToList();

            ViewBag.WybraneWyposazenie = zaznaczoneIds.ToHashSet();
        }
    }
}