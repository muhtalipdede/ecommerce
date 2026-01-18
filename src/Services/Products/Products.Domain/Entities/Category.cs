using Domain;
using Events.Products;

namespace Products.Domain.Entities;

public class Category : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string? ParentId { get; private set; }
    public string? Image { get; private set; }
    public string? Description { get; private set; }

    private Category() { } // For MongoDB

    public Category(string name, string slug, string? parentId = null, string? image = null, string? description = null)
    {
        Name = name;
        Slug = slug;
        ParentId = parentId;
        Image = image;
        Description = description;
        
        CategoryCreatedEvent();
    }

    public void UpdateCategory(string name, string slug, string? parentId = null, string? image = null, string? description = null)
    {
        Name = name;
        Slug = slug;
        ParentId = parentId;
        Image = image;
        Description = description;
        SetUpdatedAt();
        
        CategoryUpdatedEvent();
    }

    public void SetParent(string? parentId)
    {
        ParentId = parentId;
        SetUpdatedAt();
        
        CategoryUpdatedEvent();
    }

    public void SetImage(string? image)
    {
        Image = image;
        SetUpdatedAt();
        
        CategoryUpdatedEvent();
    }

    public void SetDescription(string? description)
    {
        Description = description;
        SetUpdatedAt();
        
        CategoryUpdatedEvent();
    }

    public bool IsRootCategory()
    {
        return string.IsNullOrEmpty(ParentId);
    }

    public void CategoryCreatedEvent()
    {
        AddDomainEvent(new CategoryCreatedEvent(Id, Name, Slug, ParentId, Image, Description));
    }

    public void CategoryUpdatedEvent()
    {
        AddDomainEvent(new CategoryUpdatedEvent(Id, Name, Slug, ParentId, Image, Description));
    }
}