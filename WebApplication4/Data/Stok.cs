namespace WebApplication4.Data;

public class Stok
{
    public int Id { get; set; }
    public string Kodu { get; set; }
    public string Adi { get; set; }
    public string? BirimAdi { get; set; }
    public string? Barkod { get; set; }
    public double Miktar { get; set; }
    public decimal BirimFiyat { get; set; }
}