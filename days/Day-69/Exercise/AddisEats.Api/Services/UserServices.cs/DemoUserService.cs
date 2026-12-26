using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using Microsoft.AspNetCore.Identity;
using System.Collections.Concurrent;

namespace AddisEats.Api.Services.UserServices;

public class DemoUserService
{
    public readonly ConcurrentDictionary<string, User> _users = new(StringComparer.Ordinal);
    private int _nextId = 6;

    public DemoUserService(IPasswordHasher<User> hasher)
    {
        var customer = new User
        {
            Id = 1,
            FullName = "Michael Abebe",
            Phone = "0912345678",
            Role = "Customer",
            IsVerified=true
        };

        customer.Password = hasher.HashPassword(customer, "Addis@123");
        _users.TryAdd(customer.Phone, customer);

        var customer2 = new User
        {
            Id = 2,
            FullName = "Almaz <script>alert('x')</script> Bekele",
            Phone = "0912345610",
            Role = "Customer",
            IsVerified = true
        };


        customer2.Password = hasher.HashPassword(customer2, "Addis@123");
        _users.TryAdd(customer2.Phone, customer2);

        var customer3 = new User
        {
            Id = 3,
            FullName = "Michael Abebe",
            Phone = "0912345679",
            Role = "Customer",
            IsVerified = true
        };

        customer3.Password = hasher.HashPassword(customer3, "Addis@123");
        _users.TryAdd(customer3.Phone, customer3);

        foreach (var owner in new[]
        {
            new User { Id = 4, FullName = "Yod Abyssinia Owner", Phone = "0912345604", Role = "RestaurantOwner", IsVerified = true },
            new User { Id = 6, FullName = "Lucy Restaurant Owner", Phone = "0912345606", Role = "RestaurantOwner", IsVerified = true }
        })
        {
            owner.Password = hasher.HashPassword(owner, "Addis@123");
            _users.TryAdd(owner.Phone, owner);
        }
    }
    public User? FindByPhone(string phone)
    {
        return _users.GetValueOrDefault(phone);

    }

    public User? Register(RegisterRequestDTO request, IPasswordHasher<User> hasher)
    {
        if (FindByPhone(request.Phone) is not null)
            return null;

        var user = new User
        {
            Id = Interlocked.Increment(ref _nextId),
            FullName = request.FullName,
            Phone = request.Phone,
            Role = "Customer",
            IsVerified = false
        };
        user.Password = hasher.HashPassword(user, request.Password);
        return _users.TryAdd(user.Phone, user) ? user : null;
    }

}