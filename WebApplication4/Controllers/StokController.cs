using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.ViewModel;

namespace WebApplication4.Controllers;

public class StokController : Controller
{
    private OrnekDbContext _context;

    public StokController(OrnekDbContext context)
    {
        _context = context;
    }

    // GET
    public IActionResult Index()
    {
        var stoklar = _context.Stok.ToList();
        var model = new StokIndexViewModel()
        {
            Stoklar = stoklar.Select(v => new StokViewModel
            {
                Adi = v.Adi,
                Barkod = v.Barkod,
                Id = v.Id,
                Kodu = v.Kodu
            }).ToList()
        };
        return View(model);
    }

    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(StokEkleViewModel model)
    {

        if (!ModelState.IsValid)
            return View(model);

        _context.Stok.Add(new Stok
        {
            Adi = model.Adi,
            Kodu = model.Kodu,
            BirimAdi = model.BirimAdi,
            Barkod = model.Barkod
        });

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Guncelle(int id)
    {
        var stok = await _context.Stok.Where(v => v.Id == id).FirstOrDefaultAsync();
        if (stok == null)
            return Redirect("/");

        var model = new StokGuncelleViewModel()
        {
            Adi = stok.Adi,
            Barkod = stok.Barkod,
            BirimAdi = stok.BirimAdi,
            Id = stok.Id,
            Kodu = stok.Kodu,
            Miktar = stok.Miktar
        };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Guncelle(StokGuncelleViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var stok = await _context.Stok.Where(v => v.Id == model.Id).FirstOrDefaultAsync();
        if (stok == null)
            return Redirect("/");
        
        stok.Adi = model.Adi;
        stok.Kodu = model.Kodu;
        stok.Barkod = model.Barkod;
        stok.BirimAdi = model.BirimAdi;
        stok.Miktar = model.Miktar;

        await _context.SaveChangesAsync();
        return RedirectToAction("Guncelle");
    }
}