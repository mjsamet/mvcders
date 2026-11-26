using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication4.Data;

public class Cari
{
    public int Id { get; set; }
    public string Kodu { get; set; }
    public string Unvan { get; set; }
    public string VKN { get; set; }

    public string? VergiDairesi { get; set; }
    public string? Adres { get; set; }
    public string? Sehir { get; set; }
    public string? Ilce { get; set; }
}