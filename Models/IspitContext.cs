namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Prodavnica> prodavnice {get; set;}
    public DbSet<Hamburger> hamburgeri { get; set; }
    public DbSet<VHamburgerSastojak> vezaHamburgerSatojak { get; set; }
    public DbSet<Sastojak> sastojci { get; set; }

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
