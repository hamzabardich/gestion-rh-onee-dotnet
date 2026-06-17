using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASPNETCoreIdentityDemo.Data;
using RhProject1.Models;

namespace RhProject1.Controllers
{
    public class OffreEmplois1Controller : Controller
    {
        private readonly ApplicationDbContext _context;

        public OffreEmplois1Controller(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: OffreEmplois1
        public async Task<IActionResult> Index()
        {
            return View(await _context.OffresEmploi.ToListAsync());
        }

        // GET: OffreEmplois1/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offreEmploi = await _context.OffresEmploi
                .FirstOrDefaultAsync(m => m.Id == id);
            if (offreEmploi == null)
            {
                return NotFound();
            }

            return View(offreEmploi);
        }

        // GET: OffreEmplois1/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: OffreEmplois1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Titre,Description,Lieu,TypeContrat,DatePublication,Salaire,NiveauEtude,Experience,Secteur,EstActive")] OffreEmploi offreEmploi)
        {
            if (ModelState.IsValid)
            {
                offreEmploi.Id = Guid.NewGuid();
                _context.Add(offreEmploi);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(offreEmploi);
        }

        // GET: OffreEmplois1/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offreEmploi = await _context.OffresEmploi.FindAsync(id);
            if (offreEmploi == null)
            {
                return NotFound();
            }
            return View(offreEmploi);
        }

        // POST: OffreEmplois1/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Titre,Description,Lieu,TypeContrat,DatePublication,Salaire,NiveauEtude,Experience,Secteur,EstActive")] OffreEmploi offreEmploi)
        {
            if (id != offreEmploi.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(offreEmploi);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OffreEmploiExists(offreEmploi.Id))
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
            return View(offreEmploi);
        }

        // GET: OffreEmplois1/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var offreEmploi = await _context.OffresEmploi
                .FirstOrDefaultAsync(m => m.Id == id);
            if (offreEmploi == null)
            {
                return NotFound();
            }

            return View(offreEmploi);
        }

        // POST: OffreEmplois1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var offreEmploi = await _context.OffresEmploi.FindAsync(id);
            if (offreEmploi != null)
            {
                _context.OffresEmploi.Remove(offreEmploi);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OffreEmploiExists(Guid id)
        {
            return _context.OffresEmploi.Any(e => e.Id == id);
        }
    }
}
