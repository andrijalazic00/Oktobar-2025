namespace WebTemplate.Models;

public class Hamburger
{
    [Key]
    public int ID { get; set; }
    public required string Naziv { get; set; }
    public float DebljinaBurgera { get; set; } = 0;
    public bool  Kupljen { get; set;} = false;
    public Prodavnica? IzProdavnice { get; set; }
    public List<VHamburgerSastojak>? VezaSaSastojkom { get; set; } = new List<VHamburgerSastojak>();
}