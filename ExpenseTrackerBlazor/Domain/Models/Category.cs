namespace Domain.Models;

public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public CategoryTypes CategoryTypes { get; set; }
    public List<Operation>? Operations { get; set; }
}