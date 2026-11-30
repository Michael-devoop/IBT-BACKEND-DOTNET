using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services.UserServices;

public class DemoUserService
{
    private readonly List<User> _users = new();
    private readonly object _sync = new();

    public DemoUserService(IPasswordHasher<User> hasher)
    {
        var customer = new User
        {
            Id = 1,
            FullName = "Michael Abebe",
            Phone = "0912345678",
            Role = "Customer"
        };

        customer.PasswordHash = hasher.HashPassword(customer, "Addis@123");
        _users.Add(customer);
    }
    public User? FindByPhone(string phone)
    {
        lock (_sync)
        {
            return _users.FirstOrDefault(user => user.Phone == phone);
        }
    }

    public User? FindById(int id)
    {
        lock (_sync)
        {
            return _users.FirstOrDefault(user => user.Id == id);
        }
    }

    public User? FindBySubjectId(string subjectId)
    {
        if (!Guid.TryParse(subjectId, out var parsedSubjectId))
        {
            return null;
        }

        lock (_sync)
        {
            return _users.FirstOrDefault(user => user.SubjectId == parsedSubjectId);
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
                Role = "Customer"
            };

            user.PasswordHash = hasher.HashPassword(user, password);
            _users.Add(user);
            return user;
        }
    }

}