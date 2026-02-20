using System.Xml;

namespace WebTemplate.Models;

public class Prodavnica
{
    [Key]
    public int ID { get; set; }
    public uint Kapacitet { get; set; } = 0;
    public List<Hamburger> Hamburgeri { get; set; } = new List<Hamburger>();
}