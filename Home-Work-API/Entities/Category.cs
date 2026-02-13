using Microsoft.EntityFrameworkCore;
namespace WepApiFirstProject.Entities;

[Index(nameof(Name), IsUnique = true)]
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}
