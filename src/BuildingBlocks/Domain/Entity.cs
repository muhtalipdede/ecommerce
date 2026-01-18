using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Domain;

public abstract class Entity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; protected set; } = ObjectId.GenerateNewId().ToString();
    
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; protected set; }
    
    protected void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is null || GetType() != obj.GetType())
            return false;
            
        if (ReferenceEquals(this, obj))
            return true;
            
        if (obj is Entity entity)
            return Id == entity.Id;
            
        return false;
    }
    
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}