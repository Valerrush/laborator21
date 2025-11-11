using CarCenter.Models;

namespace CarCenter.Data
{
 public static class DbInitializer
 {
 public static void Initialize(CarCenterContext context)
 {
 context.Database.EnsureCreated();

 if (context.Producatori.Any())
 {
 return; // DB already seeded
 }

 var p1 = new Producator { Denumire = "AutoLux", AnLansare =1990, Telefon = "021-123-456" };
 var p2 = new Producator { Denumire = "Speedster", AnLansare =2005, Telefon = "031-987-654" };

 var a1 = new Automobil { Model = "Model A", Marca = "AutoLux", Pret =25000m, NrUsi =4, Producator = p1 };
 var a2 = new Automobil { Model = "Model B", Marca = "AutoLux", Pret =30000m, NrUsi =2, Producator = p1 };
 var a3 = new Automobil { Model = "X1", Marca = "Speedster", Pret =45000m, NrUsi =4, Producator = p2 };

 context.AddRange(p1, p2, a1, a2, a3);
 context.SaveChanges();
 }
 }
}