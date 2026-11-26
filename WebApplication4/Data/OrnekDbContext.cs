using Microsoft.EntityFrameworkCore;

namespace WebApplication4.Data;

public class OrnekDbContext : DbContext
{
    public OrnekDbContext(DbContextOptions options) : base(options)
    {

    }

    public DbSet<Cari> Cari { get; set; }
    public DbSet<Stok> Stok { get; set; }
    public DbSet<Sehir> Sehir { get; set; }
    public DbSet<Ilce> Ilce { get; set; }
    public DbSet<Fatura> Fatura { get; set; }
    public DbSet<FaturaKalem> FaturaKalem { get; set; }

}