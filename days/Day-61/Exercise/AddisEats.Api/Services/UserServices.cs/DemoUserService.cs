using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services.UserServices;

public class DemoUserService
{
    private readonly List<User> _users = new();
    private readonly object _sync = new();

    public DemoUserService(IPasswordHasher<User> hasher)
    {
        AddSeedUser(hasher, 1, "Michael Abebe", "0912345678", UserRoles.Customer, "Customer@123");
        AddSeedUser(hasher, 2, "Bole Restaurant", "0923456789", UserRoles.Restaurant, "Restaurant@123");
        AddSeedUser(hasher, 3, "Dawit Courier", "0934567890", UserRoles.Courier, "Courier@123");
    }

    private void AddSeedUser(
        IPasswordHasher<User> hasher,
        int id,
        string fullName,
        string phone,
        string role,
        string password)
    {
        var user = new User
        {
            Id = id,
            FullName = fullName,
            Phone = phone,
            Role = role
        };

        user.PasswordHash = hasher.HashPassword(user, password);
        _users.Add(user);
    }
    public User? FindByPhone(string phone)
    {
        lock (_sync)
        {
            return _users.FirstOrDefault(u => u.Phone == phone);
        }
    }

    public User? Register(string fullName, string phone, string password, IPasswordHasher<User> hasher)
    {
        lock (_sync)
        {
            if (_users.Any(user => user.Phone == phone))
            {
                return null;
            }

            var user = new User
            {
                Id = _users.Max(user => user.Id) + 1,
                FullName = fullName,
                Phone = phone,
                Role = UserRoles.Customer
            };

            user.PasswordHash = hasher.HashPassword(user, password);
            _users.Add(user);
            return user;
        }
    }

}