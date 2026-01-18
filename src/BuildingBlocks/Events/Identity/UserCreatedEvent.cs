using Domain;

namespace Events.Identity;

public class UserCreatedEvent : DomainEvent
{
    public string UserId { get; }
    public string Email { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public string PhoneNumber { get; }

    public UserCreatedEvent(string userId, string email, string firstName, string lastName, string phoneNumber)
    {
        UserId = userId;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
    }
}