namespace WebTemplate.Models;

public class VHamburgerSastojak
{
    [Key]
    public int ID { get; set; }
    public Hamburger? Hamburgera { get; set; }
    public Sastojak? Sastojke { get; set; }
}