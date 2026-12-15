using UniversityRentalSystem.Models;

namespace UniversityRentalSystem.Services;

public class UserService
{
    private readonly List<User> _users = new();

    public void AddUser(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (_users.Any(u => u.Id == user.Id))
        {
            throw new InvalidOperationException("User with this ID already exists.");
        }

        _users.Add(user);
    }

    public User? GetUserById(Guid id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public IReadOnlyList<User> GetAllUsers()
    {
        return _users.AsReadOnly();
    }

    public IReadOnlyList<User> GetUsersByType(Enums.UserType type)
    {
        return _users
            .Where(u => u.Type == type)
            .ToList()
            .AsReadOnly();
    }
}
