using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Helpers;
using WebApplication4.ViewModel.Fatura;

namespace WebApplication4.Controllers;

public class FaturaController : Controller
{
    private OrnekDbContext _dbContext;
    private ILogger<FaturaController> _logger;

    public FaturaController(OrnekDbContext dbContext, ILogger<FaturaController> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    // GET
    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> AlisFaturasiOlustur()
    {
        try
        {
            var cariler = await  _dbContext.Cari.ToListAsync();
            ViewData[ViewDataKeys.Fatura.FaturaOlus.CarilerKey] = cariler;
            var stoklar = await _dbContext.Stok.ToListAsync();
            ViewData["stoklar"] = stoklar;
            return View();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Alış faturası oluştururken");
            return View("Error");
        }
    }

    [HttpPost]
    public async Task<IActionResult> AlisFaturasiOlustur(AlisFaturasiOlusturViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cari = await _dbContext.Cari.Where(v => v.Id == model.CariId).FirstOrDefaultAsync();
        if (cari == null)
        {
            ModelState.AddModelError("CariId", "Lütfen bir cari seçin");
            return View(model);
        }

        var stok = await _dbContext.Stok.Where(v => v.Id == model.StokId).FirstOrDefaultAsync();
        if (stok == null)
        {
            ModelState.AddModelError("StokId", "Lütfen bir stok seçin");
            return View(model);
        }

        decimal kdvOran = 0.01M;
        var kalemTutar = stok.BirimFiyat * model.StokAdet;
        var kdvTutari = kalemTutar * kdvOran;

        var fatura = new Fatura
        {
            CariId = cari.Id,
            FaturaTarihi = model.FaturaTarihi,
            FaturaNumarasi = model.FaturaNumarasi,
            KDVMatrah = kalemTutar,
            KDVTutari = kdvTutari,
            ToplamTutar = kalemTutar,
            OdenecekTutar = kalemTutar + kdvTutari,
            Aciklama = model.Aciklama
        };
        
        var kalem = new FaturaKalem
        {
            Fatura = fatura,
            StokId = stok.Id,
            BirimFiyat = stok.BirimFiyat,
            Adet = model.StokAdet
        };

        fatura.Kalemler.Add(kalem);

        _dbContext.Fatura.Add(fatura);
        //_dbContext.FaturaKalem.Add(kalem);
        await _dbContext.SaveChangesAsync();
        return Redirect("/");
    }
}