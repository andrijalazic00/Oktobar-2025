using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Connections;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Update.Internal;
using Microsoft.IdentityModel.Tokens;

namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdavnicaController : ControllerBase
{
    public IspitContext Context { get; set; }

    public ProdavnicaController(IspitContext context)
    {
        Context = context;
    }

    [HttpPost("DodajProdavnicu/{KapacitetBurgera}")]
    public async Task<ActionResult> DodajProdavnicu(uint KapacitetBurgera)
    {
        var prodavnica = new Prodavnica()
        {
            Kapacitet = KapacitetBurgera
        };

        if (prodavnica == null)
            return BadRequest("Nema prodavnice");
        
        await Context.prodavnice.AddAsync(prodavnica);
        await Context.SaveChangesAsync();
        return Ok(prodavnica);
    }


    [HttpPost("DodajBurgerUProdavnicu/{IDProdavnica}/{IDBurger}")]
    public async Task<ActionResult> DodajBurgerUProdavnicu(int IDProdavnica, int IDBurger)
    {
        try
        {
            var uProdavnicu = await Context.prodavnice.Where(p => p.ID == IDProdavnica).FirstOrDefaultAsync();
            if(uProdavnicu == null) return BadRequest("Nema prodavnice!");

            var sastojakHleb = await Context.sastojci.Where(p => p.NazivSastojka == "Hleb").FirstOrDefaultAsync();
            if(sastojakHleb == null) return BadRequest("Hleb nije dodat u bazu!");
            
            var uHamburger = await Context.hamburgeri.Where(p => p.ID == IDBurger).FirstOrDefaultAsync();
            if(uHamburger == null) return BadRequest("Nema Hamburgera!");

            var BrojiHamburgere = await Context.hamburgeri.Where(p => p.IzProdavnice!.ID == IDProdavnica).CountAsync();

            if (uProdavnicu!.Kapacitet <= BrojiHamburgere)
                return BadRequest("Nema dovoljno mesta u prodavnici!");

            if (uHamburger.IzProdavnice != null)
                if(uHamburger.IzProdavnice.ID == uProdavnicu.ID)
                    return BadRequest("Ovaj hamburger je vec u prodavnici!");

            for (int i = 0; i < 2; i++)
            {
                var vezahs = new VHamburgerSastojak()
                {
                    Hamburgera = uHamburger,
                    Sastojke = sastojakHleb
                };
                await Context.vezaHamburgerSatojak.AddAsync(vezahs);
            }
            uHamburger.DebljinaBurgera = sastojakHleb!.DebljinaSastojka * 2;
            uHamburger.IzProdavnice = uProdavnicu;
            uProdavnicu.Hamburgeri.Add(uHamburger);
            await Context.SaveChangesAsync();
            return Ok($"{uHamburger!.Naziv} dodat je u prodavnicu {uProdavnicu!.ID}.");
        }
        catch (Exception e)
        {
            return Problem(e.Message);
        }
    }

    [HttpPut("KupiBurger/{IDBurger}")]
    public async Task<ActionResult> KupiBurger(int IDBurger, int IDProdavnica)
    {
        try
        {
            var ovajHamburger = await Context.hamburgeri.Include( p => p.IzProdavnice).Where(d => d.ID == IDBurger || d.IzProdavnice!.ID == IDProdavnica).FirstOrDefaultAsync();
            ovajHamburger!.Kupljen = true;
            var noviHamburger = new Hamburger()
            {
                Naziv = ovajHamburger!.Naziv
            };
            
            ovajHamburger.IzProdavnice = null;
            await DodajBurgerUProdavnicu(noviHamburger.ID,IDProdavnica);
            await Context.SaveChangesAsync();
            return Ok($"Kupljen je {ovajHamburger.Naziv}");
        }
        catch (Exception e)
        {
            return Problem(e.Message);
        }
    }

    [HttpGet("DajProdavnicu/{IDProdavnice}")]
    public async Task<ActionResult> DajProdavnicu(int IDProdavnice)
    {
        try
        {
            var OvaProdavnica = await Context.prodavnice
                .Include(h => h.Hamburgeri)
                    .Where( p => p.ID == IDProdavnice)
                        .Select( s => new
                            {
                                s.ID,
                                s.Kapacitet,
                                HamburgerIzProdavnice = Context.hamburgeri.Where(p => p.IzProdavnice!.ID == IDProdavnice).Select( s1 => new
                                {
                                    s1.ID,
                                    s1.Naziv,
                                    s1.Kupljen
                                }).ToList()
                            }).ToListAsync();
            
            if( OvaProdavnica == null) return BadRequest("Ova prodavnica ne postoji");
            
            return Ok(OvaProdavnica);
        }
        catch(Exception e)
        {
            return Problem(e.Message);
        }
        
    }
}
