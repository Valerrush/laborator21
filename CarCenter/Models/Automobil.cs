namespace CarCenter.Models
{
 public class Automobil
 {
 public int CodAutomobil { get; set; }
 public string Model { get; set; } = string.Empty;
 public string Marca { get; set; } = string.Empty;
 public decimal Pret { get; set; }
 public int NrUsi { get; set; }

 // Foreign key
 public int CodProducator { get; set; }
 public Producator? Producator { get; set; }
 }
}