using Domain;

namespace Events.Products;

public class BrandUpdatedEvent : DomainEvent
{
    public string BrandId { get; }
    public string Name { get; }
    public string? Logo { get; }
    public string? Description { get; }

    public BrandUpdatedEvent(string brandId, string name, string? logo, string? description)
    {
        BrandId = brandId;
        Name = name;
        Logo = logo;
        Description = description;
    }
}