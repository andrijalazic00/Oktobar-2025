namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class SastojakController : ControllerBase
{
    public IspitContext Context { get; set; }

    public SastojakController(IspitContext context)
    {
        Context = context;
    }

    [HttpPost("DodajSastojak")]
    public async Task<ActionResult> DodajSastojak([FromBody] Sastojak sastojak)
    {
        try
        {
            var dodatSastojak = await Context.sastojci.AddAsync(sastojak);
            if (dodatSastojak == null) return BadRequest("Sastojak nije dodat");
            await Context.SaveChangesAsync();
            return Ok(sastojak);
        }
        catch (Exception e)
        {
            return Problem(e.Message);
        }
    }

    [HttpGet("DajSastojke")]
    public async Task<ActionResult> DajSastojke()
    {
        try
        {
            var listasastojaka = await Context.sastojci.ToListAsync();
            
            if(listasastojaka == null) return BadRequest("Ne postoje sastojci!");
            return Ok(listasastojaka);
        }
        catch( Exception e)
        {
            return Problem(e.Message);
        }
    }

    
    [HttpGet("DajSastojak/{IDSastojka}")]
    public async Task<ActionResult> DajSastojak(int IDSastojka)
    {
        try
        {
            var Ovajsastojak = await Context.sastojci.Where(p => p.ID == IDSastojka).FirstOrDefaultAsync();
            
            if(Ovajsastojak == null) return BadRequest("Ne postoje sastojak");
            return Ok(Ovajsastojak);
        }
        catch( Exception e)
        {
            return Problem(e.Message);
        }
    }
}
