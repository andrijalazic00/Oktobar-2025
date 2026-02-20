using Azure.Core;
using Castle.Components.DictionaryAdapter.Xml;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class HamburgerController : ControllerBase
{
    public IspitContext Context { get; set; }

    public HamburgerController(IspitContext context)
    {
        Context = context;
    }

    [HttpPost("DodajHamburger")]
    public async Task<ActionResult> DodajHamburger()
    {
        try
        {
            var hamburger = new Hamburger()
            {
                Naziv = $"Ham{ await Context.hamburgeri.CountAsync() + 1 }"
            };
            await Context.hamburgeri.AddAsync(hamburger);
            await Context.SaveChangesAsync();
            return Ok($"Dodat je Hamburger {hamburger.Naziv}");
        }
        catch (Exception e)
        {
            return Problem(e.Message);
        }
    }

        [HttpGet("DajHamburger/{IDHamburger}")]
    public async Task<ActionResult> DajHamburger(int IDHamburger)
    {
        try
        {
            var ovajHamburger = await Context.hamburgeri
            .Include( v => v.VezaSaSastojkom)
                .Where(p => p.ID == IDHamburger)
                    .Select(s => new
                        {
                            s.Naziv,
                            s.DebljinaBurgera,
                            s.Kupljen,
                            VezaSaSaSastojcima = Context.vezaHamburgerSatojak
                                .Include(v1 => v1.Sastojke)
                                    .Where(p => p.Hamburgera!.ID == IDHamburger)
                                        .Select( s1=> new
                                        {
                                            s1.ID,
                                            Sastojci = Context.sastojci
                                                .Where( p => p.ID == s1.Sastojke!.ID)
                                                    .Select(s2 => new
                                                    {
                                                        s2.ID,
                                                        s2.NazivSastojka,
                                                        s2.DebljinaSastojka
                                                    }).FirstOrDefault()
                                        }).ToList()
                        }).FirstOrDefaultAsync();

            if( ovajHamburger == null) return BadRequest("Ovaj Hamburger ne postoji");
            
            return Ok(ovajHamburger);
        }
        catch (Exception e)
        {
            return Problem(e.Message);
        }
    }
}
