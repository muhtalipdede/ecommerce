using Domain;

namespace Events.Products;

public class CategoryCreatedEvent : DomainEvent
{
    public string CategoryId { get; }
    public string Name { get; }
    public string Slug { get; }
    public string? ParentId { get; }
    public string? Image { get; }
    public string? Description { get; }

    public CategoryCreatedEvent(string categoryId, string name, string slug, string? parentId, string? image, string? description)
    {
        CategoryId = categoryId;
        Name = name;
        Slug = slug;
        ParentId = parentId;
        Image = image;
        Description = description;
    }
}