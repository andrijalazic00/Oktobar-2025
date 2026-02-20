using Castle.Components.DictionaryAdapter.Xml;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class VHamburgerSastojakController : ControllerBase
{
    public IspitContext Context { get; set; }

    public VHamburgerSastojakController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodajSastojkeBurgeru/{IDBurger}/{IDSastojak}/{Kolicina}")]
    public async Task<ActionResult> DodajSastojkeBurgeru(int IDBurger, int IDSastojak, uint Kolicina)
    {
        try
        {
            var ovajHamburger = await Context.hamburgeri.Where(p => p.ID == IDBurger).FirstOrDefaultAsync();

            if (ovajHamburger == null)
                return BadRequest("Ovaj hamburger ne postoji!");

            var ovajSastojak = await Context.sastojci.Where(p => p.ID == IDSastojak).FirstOrDefaultAsync();
            if (ovajSastojak == null)
                return BadRequest("Ovaj Sastojak ne postoji!");
            for (int i = 0; i < Kolicina; i++)
            {
                var veza = new VHamburgerSastojak()
                {
                    Hamburgera = ovajHamburger,
                    Sastojke = ovajSastojak
                };
                await Context.vezaHamburgerSatojak.AddAsync(veza);
            }
            ovajHamburger.DebljinaBurgera += ovajSastojak.DebljinaSastojka * Kolicina;
            await Context.SaveChangesAsync();
            return Ok($"Dodato: {Kolicina} {ovajSastojak.NazivSastojka}  u Hamburger {ovajHamburger.Naziv}");
        }
        catch (Exception e)
        {
            return Problem(e.Message);
        }
    }
}
