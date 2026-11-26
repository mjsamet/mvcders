using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;

namespace WebApplication4.Controllers
{
    public class ApiController : Controller
    {
        private OrnekDbContext _dbContext;

        public ApiController(OrnekDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Ilceler(int id)
        {
            var ilceler = await _dbContext.Ilce.Where(v => v.SehirId == id).ToListAsync();
            return Json(ilceler);
        }
    }
}
