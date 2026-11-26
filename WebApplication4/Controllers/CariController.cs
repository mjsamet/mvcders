using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;
using WebApplication4.Helpers;
using WebApplication4.ViewModel;

namespace WebApplication4.Controllers;

public class CariController : Controller
{
    private OrnekDbContext _dbContext;

    public CariController(OrnekDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET
    public IActionResult Index()
    {
        var cariler = _dbContext.Cari.Select(v => new CariViewModel()
        {
            Id = v.Id,
            Kodu = v.Kodu,
            Unvani = v.Unvan
        }).ToList();
        var model = new IndexViewModel()
        {
            Cariler = cariler
        };
        return View(model);
    }

    public async Task<IActionResult> Ekle()
    {
        var sehirler = await _dbContext.Sehir.ToListAsync();
        ViewData[ViewDataKeys.Cari.Ekle.SehirlerKey] = sehirler;

        return View();
    }

    [HttpPost]
    public IActionResult Ekle(CariEkleViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _dbContext.Cari.Add(new Cari()
        {
            Kodu = model.Kodu,
            Unvan = model.Unvan,
            VKN = model.VKN,
            Sehir = model.Sehir,
            Ilce = model.Ilce
        });
        _dbContext.SaveChanges();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Guncelle(int id)
    {
        var cari = await _dbContext.Cari.Where(v => v.Id == id).FirstOrDefaultAsync();
        if (cari == null)
            return RedirectToAction("Index");
        var sehirler = await _dbContext.Sehir.ToListAsync();
        var ilceler = await _dbContext.Ilce.Where(v => v.SehirId == int.Parse(cari.Sehir)).ToListAsync();
        ViewData["sehirler"] = sehirler;
        ViewData["ilceler"] = ilceler;

        var model = new CariGuncelleViewModel()
        {
            Adres = cari.Adres,
            Kodu = cari.Kodu,
            Unvan = cari.Unvan,
            VergiDairesi = cari.VergiDairesi,
            VKN = cari.VKN,
            Sehir = int.Parse(cari.Sehir),
            Ilce = int.Parse(cari.Ilce)
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Guncelle(CariGuncelleViewModel model)
    {
        var cari = await _dbContext.Cari.Where(v => v.Id == model.Id).FirstOrDefaultAsync();
        if (cari == null)
            return RedirectToAction("Index");
        //bool eslesmeVar = false;
        var ilce = await _dbContext.Ilce.Where(v => v.Id == model.Ilce && v.SehirId == model.Sehir).FirstOrDefaultAsync();
        if (ilce == null)
        {
            var sehirler = await _dbContext.Sehir.ToListAsync();
            var ilceler = await _dbContext.Ilce.Where(v => v.SehirId == int.Parse(cari.Sehir)).ToListAsync();
            ViewData["sehirler"] = sehirler;
            ViewData["ilceler"] = ilceler;
            ModelState.AddModelError("Ilce", "Lütfen geçerli bir ilçe seçiniz");
            return View(model);
        }
        //if (ilce == null)
        //{
        //    eslesmeVar = false;
        //}
        //else if (ilce.SehirId == model.Sehir)
        //{
        //    eslesmeVar = true;
        //}
        //var ilceler = await _dbContext.Ilce.Where(v => v.SehirId == model.Sehir).ToListAsync();
        //bool eslesmeVar = false;
        //for (int i = 0; i < ilceler.Count; i++)
        //{
        //    var ilce = ilceler[i];
        //    if (model.Ilce == ilce.Id)
        //    {
        //        eslesmeVar = true;
        //        break;
        //    }
           
        //}

        //if (eslesmeVar == false)
        //{
            
        //}
        /////
        cari.Adres = model.Adres;
        cari.Unvan = model.Unvan;
        cari.Kodu = model.Kodu;
        cari.VergiDairesi = model.VergiDairesi;
        cari.VKN = model.VKN;
        cari.Sehir = model.Sehir.ToString();
        cari.Ilce = model.Ilce.ToString();
        await _dbContext.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    public IActionResult Json()
    {
        return Json(new
        {
            DENEME = "VERİ",
            baska = 1,
            nesne = new
            {
                a = 1,
                b = "b"
            }
        });
    }
}