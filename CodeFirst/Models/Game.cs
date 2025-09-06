namespace CodeFirst.Models;

public class Game  : BaseEntity
{
    public string Name { get; set; }
    public string Platform { get; set; }
    public decimal Rating { get; set; }
}