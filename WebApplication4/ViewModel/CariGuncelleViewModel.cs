namespace WebApplication4.ViewModel;

public class CariGuncelleViewModel
{
    public int Id { get; set; }
    public string Kodu { get; set; }
    public string Unvan { get; set; }
    public string VKN { get; set; }

    public string? VergiDairesi { get; set; }
    public string? Adres { get; set; }

    public int? Sehir { get; set; }
    public int? Ilce { get; set; }
}