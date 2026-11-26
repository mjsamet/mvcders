using System.ComponentModel.DataAnnotations;

namespace WebApplication4.ViewModel;

public class CariEkleViewModel
{
    [Display(Name = "Cari Kodu")]
    public string Kodu { get; set; }
    [Display(Name = "Cari Ünvanı")]
    public string Unvan { get; set; }
    [Display(Name = "TC/Vergi Numarası")]
    public string VKN { get; set; }

    public string Sehir { get; set; }
    public string Ilce { get; set; }
}