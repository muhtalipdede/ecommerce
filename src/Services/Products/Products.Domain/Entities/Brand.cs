using Domain;
using Events.Products;

namespace Products.Domain.Entities;

public class Brand : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string? Logo { get; private set; }
    public string? Description { get; private set; }

    private Brand() { } // For MongoDB

    public Brand(string name, string? logo = null, string? description = null)
    {
        Name = name;
        Logo = logo;
        Description = description;
        
        BrandCreatedEvent();
    }

    public void UpdateBrand(string name, string? logo = null, string? description = null)
    {
        Name = name;
        Logo = logo;
        Description = description;
        SetUpdatedAt();
        
        BrandUpdatedEvent();
    }

    public void SetLogo(string? logo)
    {
        Logo = logo;
        SetUpdatedAt();
        
        BrandUpdatedEvent();
    }

    public void SetDescription(string? description)
    {
        Description = description;
        SetUpdatedAt();
        
        BrandUpdatedEvent();
    }

    public void BrandCreatedEvent()
    {
        AddDomainEvent(new BrandCreatedEvent(Id, Name, Logo, Description));
    }

    public void BrandUpdatedEvent()
    {
        AddDomainEvent(new BrandUpdatedEvent(Id, Name, Logo, Description));
    }
}