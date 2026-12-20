namespace Categories.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // E - Entrada; S - saída
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}