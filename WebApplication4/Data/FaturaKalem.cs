namespace WebApplication4.Data;

public class FaturaKalem
{
    public int Id { get; set; }
    public int FaturaId { get; set; }
    public Fatura Fatura { get; set; }
    public int StokId { get; set; }
    public decimal BirimFiyat { get; set; }
    public int Adet { get; set; }
}