using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarCenter.Data;
using CarCenter.Models;

namespace CarCenter.Controllers
{
 public class ProducatoriController : Controller
 {
 private readonly CarCenterContext _context;
 public ProducatoriController(CarCenterContext context)
 {
 _context = context;
 }

 public async Task<IActionResult> Index()
 {
 return View(await _context.Producatori.Include(p => p.Automobile).ToListAsync());
 }

 public IActionResult Create()
 {
 return View();
 }

 [HttpPost]
 public async Task<IActionResult> Create(Producator producator)
 {
 if (!ModelState.IsValid) return View(producator);
 _context.Producatori.Add(producator);
 await _context.SaveChangesAsync();
 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Edit(int id)
 {
 var p = await _context.Producatori.FindAsync(id);
 if (p == null) return NotFound();
 return View(p);
 }

 [HttpPost]
 public async Task<IActionResult> Edit(int id, Producator producator)
 {
 if (id != producator.CodProducator) return BadRequest();
 if (!ModelState.IsValid) return View(producator);
 _context.Update(producator);
 await _context.SaveChangesAsync();
 return RedirectToAction(nameof(Index));
 }
 }
}
