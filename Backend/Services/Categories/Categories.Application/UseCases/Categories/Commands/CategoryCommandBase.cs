namespace Categories.Application.UseCases.Categories.Commands;

public abstract class CategoryCommandBase
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}
