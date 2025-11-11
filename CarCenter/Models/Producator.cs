namespace CarCenter.Models
{
 public class Producator
 {
 public int CodProducator { get; set; }
 public string Denumire { get; set; } = string.Empty;
 public int AnLansare { get; set; }
 public string Telefon { get; set; } = string.Empty;

 // Navigation
 public List<Automobil> Automobile { get; set; } = new();
 }
}