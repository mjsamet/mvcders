namespace WebApplication4.Data;

public class Fatura
{
    public Fatura()
    {
        Kalemler = new List<FaturaKalem>();
    }
    public int Id { get; set; }
    public int CariId { get; set; }
    public DateTime FaturaTarihi { get; set; }
    public string FaturaNumarasi { get; set; }
    public decimal ToplamTutar { get; set; }
    public decimal KDVMatrah { get; set; }
    public decimal KDVTutari { get; set; }
    public decimal OdenecekTutar { get; set; }
    public string Aciklama { get; set; }

    public virtual ICollection<FaturaKalem> Kalemler { get; set; }
}