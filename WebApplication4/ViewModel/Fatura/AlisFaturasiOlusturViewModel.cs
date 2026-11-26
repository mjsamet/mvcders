using System.ComponentModel.DataAnnotations;

namespace WebApplication4.ViewModel.Fatura;

public class AlisFaturasiOlusturViewModel
{
    [Display(Name = "Cari Seçimi")]
    public int CariId { get; set; }
    [Display(Name = "Fatura Tarihi")]
    public DateTime FaturaTarihi { get; set; }
    [Display(Name = "Fatura Numarası"), RegularExpression("^[A-Z]{3}20[0-9]{2}[0-9]{9}$")]
    public string FaturaNumarasi { get; set; }
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }
    public int StokId { get; set; }
    public int StokAdet { get; set; }
    //public List<AlisFaturasiOlusturKalemViewModel> Kalemler { get; set; }

}

public class AlisFaturasiOlusturKalemViewModel
{
    public int StokId { get; set; }
    public int Adet { get; set; }
}