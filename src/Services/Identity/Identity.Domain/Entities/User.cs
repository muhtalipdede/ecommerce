using Domain;
using Events.Identity;

namespace Identity.Domain.Entities;

public class User : AggregateRoot
{
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;

    private User() { }

    public User(string email, string passwordHash, string firstName, string lastName, string phoneNumber)
    {
        Email = email.ToLowerInvariant();
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
    }

    public void UserCreateEvent()
    {
        AddDomainEvent(new UserCreatedEvent(Id, Email, FirstName, LastName, PhoneNumber));
    }

    public void UserLoggedInEvent()
    {
        AddDomainEvent(new UserLoggedInEvent(Email, FirstName, LastName));
    }
}