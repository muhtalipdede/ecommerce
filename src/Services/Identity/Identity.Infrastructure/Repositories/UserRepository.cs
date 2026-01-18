using MongoDB.Driver;
using Identity.Domain.Entities;
using Identity.Domain.Repositories;
using EventBus.Abstractions;

namespace Identity.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _users;
    private readonly IDomainEventDispatcher _domainEventDispatcher;

    public UserRepository(IMongoDatabase database, IDomainEventDispatcher domainEventDispatcher)
    {
        _users = database.GetCollection<User>("users");
        _domainEventDispatcher = domainEventDispatcher;

        // Create indexes
        CreateIndexes();
    }

    public async Task<User?> GetByIdAsync(string id)
    {
        return await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _users.Find(u => u.Email == email.ToLowerInvariant()).FirstOrDefaultAsync();
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _users.Find(u => u.Email == email.ToLowerInvariant()).AnyAsync();
    }

    public async Task CreateAsync(User user)
    {
        await _users.InsertOneAsync(user);
        
        user.UserCreateEvent();
        await _domainEventDispatcher.DispatchEventsAsync("identity.user.created", user);
    }

    public async Task LoginAsync(User user)
    {
        user.UserLoggedInEvent();
        await _domainEventDispatcher.DispatchEventsAsync("identity.user.loggedin", user);
    }

    private void CreateIndexes()
    {
        var emailIndex = new CreateIndexModel<User>(
            Builders<User>.IndexKeys.Ascending(u => u.Email),
            new CreateIndexOptions { Unique = true });

        _users.Indexes.CreateMany(new[] { emailIndex });
    }
}