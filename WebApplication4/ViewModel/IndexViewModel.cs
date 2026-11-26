using WebApplication4.Data;

namespace WebApplication4.ViewModel;

public class IndexViewModel
{
    public List<CariViewModel> Cariler { get; set; }
}

public class CariViewModel
{
    public int Id { get; set; }
    public string Kodu { get; set; }
    public string Unvani { get; set; }
}