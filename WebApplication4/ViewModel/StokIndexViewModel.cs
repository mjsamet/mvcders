namespace WebApplication4.ViewModel;

public class StokIndexViewModel
{
    public List<StokViewModel> Stoklar { get; set; }
}

public class StokViewModel
{
    public int Id { get; set; }
    public string Kodu { get; set; }
    public string Adi { get; set; }
    public string Barkod { get; set; }
}