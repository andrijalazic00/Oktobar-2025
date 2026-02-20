namespace WebTemplate.Models;

public class Sastojak
{
    [Key]
    public int ID { get; set; }
    public required string NazivSastojka { get; set; }
    public float DebljinaSastojka { get; set; }=0;
    public List<VHamburgerSastojak>? VezaSaHamburgerom { get; set; } = new List<VHamburgerSastojak>();
}