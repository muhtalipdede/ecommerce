using Domain;

namespace Events.Identity;

public class UserLoggedInEvent : DomainEvent
{
    public string Email { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public UserLoggedInEvent(string email, string firstName, string lastName)
    {
        Email = email;
        FirstName = firstName;
        LastName = lastName;
    }
}