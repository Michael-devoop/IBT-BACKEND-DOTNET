using AddisEats.Api.Models;
using AddisEats.Api.DTOs;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services.UserServices;

public class DemoUserService
{
    public readonly List<User> _users = new();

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
        _users.Add(customer);

        var customer2 = new User
        {
            Id = 2,
            FullName = " Abebe",
            Phone = "0912345610",
            Role = "Customer",
            IsVerified = true
        };


        customer2.Password = hasher.HashPassword(customer2, "Addis@123");
        _users.Add(customer2);

        var customer3 = new User
        {
            Id = 3,
            FullName = "Michael Abebe",
            Phone = "0912345679",
            Role = "Customer",
            IsVerified = true
        };

        customer3.Password = hasher.HashPassword(customer3, "Addis@123");
        _users.Add(customer3);

        var restaurantOwner = new User
        {
            Id = 4,
            FullName = "Restaurant Owner",
            Phone = "0912345604",
            Role = "Restaurant",
            IsVerified = true
        };
        restaurantOwner.Password = hasher.HashPassword(restaurantOwner, "Addis@123");
        _users.Add(restaurantOwner);

        var courier = new User
        {
            Id = 5,
            FullName = "Courier",
            Phone = "0912345605",
            Role = "Courier",
            IsVerified = true
        };
        courier.Password = hasher.HashPassword(courier, "Addis@123");
        _users.Add(courier);

        var otherRestaurantOwner = new User
        {
            Id = 6,
            FullName = "Other Restaurant Owner",
            Phone = "0912345606",
            Role = "Restaurant",
            IsVerified = true
        };
        otherRestaurantOwner.Password = hasher.HashPassword(otherRestaurantOwner, "Addis@123");
        _users.Add(otherRestaurantOwner);
    }
    public User? FindByPhone(string phone)
    {
        return _users.FirstOrDefault(
            u => u.Phone == phone
            );

    }

    public User? Register(RegisterRequestDTO request, IPasswordHasher<User> hasher)
    {
        if (FindByPhone(request.Phone) is not null)
            return null;

        var user = new User
        {
            Id = _users.Count == 0 ? 1 : _users.Max(existing => existing.Id) + 1,
            FullName = request.FullName,
            Phone = request.Phone,
            Role = "Customer",
            IsVerified = false
        };
        user.Password = hasher.HashPassword(user, request.Password);
        _users.Add(user);
        return user;
    }

}