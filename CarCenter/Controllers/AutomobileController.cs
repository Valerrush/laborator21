using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarCenter.Data;
using CarCenter.Models;

namespace CarCenter.Controllers
{
 public class AutomobileController : Controller
 {
 private readonly CarCenterContext _context;
 public AutomobileController(CarCenterContext context)
 {
 _context = context;
 }

 public async Task<IActionResult> Index()
 {
 var autos = await _context.Automobile.Include(a => a.Producator).ToListAsync();
 return View(autos);
 }

 public IActionResult Create()
 {
 ViewData["Producatori"] = _context.Producatori.ToList();
 return View();
 }

 [HttpPost]
 public async Task<IActionResult> Create(Automobil automobil)
 {
 if (!ModelState.IsValid) {
 ViewData["Producatori"] = _context.Producatori.ToList();
 return View(automobil);
 }
 _context.Automobile.Add(automobil);
 await _context.SaveChangesAsync();
 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Edit(int id)
 {
 var a = await _context.Automobile.Include(a => a.Producator).FirstOrDefaultAsync(a => a.CodAutomobil == id);
 if (a == null) return NotFound();
 ViewData["Producatori"] = _context.Producatori.ToList();
 return View(a);
 }

 [HttpPost]
 public async Task<IActionResult> Edit(int id, Automobil automobil)
 {
 if (id != automobil.CodAutomobil) return BadRequest();
 if (!ModelState.IsValid) {
 ViewData["Producatori"] = _context.Producatori.ToList();
 return View(automobil);
 }
 _context.Update(automobil);
 await _context.SaveChangesAsync();
 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> MostExpensive()
 {
 var max = await _context.Automobile.OrderByDescending(a => a.Pret).Include(a => a.Producator).FirstOrDefaultAsync();
 if (max == null) return NotFound();
 // Return the Index view but filtered to only the most expensive car
 var list = new List<Automobil> { max };
 return View("Index", list);
 }

 public async Task<IActionResult> ByProducator(int id)
 {
 var producator = await _context.Producatori.Include(p => p.Automobile).FirstOrDefaultAsync(p => p.CodProducator == id);
 if (producator == null) return NotFound();
 return View(producator);
 }
 }
}
