using System.ComponentModel.DataAnnotations;

namespace WebApplication4.ViewModel;

public class StokEkleViewModel
{
    [MaxLength(5)]
    [MinLength(2)]
    public string Kodu { get; set; }
    [EmailAddress]
    public string Adi { get; set; }
    public string? BirimAdi { get; set; }
    public string? Barkod { get; set; }
}