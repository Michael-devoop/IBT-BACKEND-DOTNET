using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services.UserServices;

public class DemoUserService
{
    public readonly List<User> _users = new();

    public DemoUserService(IPasswordHasher<User> hasher, IConfiguration configuration)
    {
        var customer = new User
        {
            Id = 1,
            FullName = "Michael Abebe",
            Phone = "0912345678",
            Role = "Customer",
            IsVerified=true
        };

        customer.PasswordHash = hasher.HashPassword(customer, GetSeedPassword(configuration, "DemoUsers:CustomerPassword"));
        _users.Add(customer);

        var customer2 = new User
        {
            Id = 2,
            FullName = " Abebe",
            Phone = "0912345610",
            Role = "Customer",
            IsVerified = true
        };


        customer2.PasswordHash = hasher.HashPassword(customer2, GetSeedPassword(configuration, "DemoUsers:CustomerPassword"));
        _users.Add(customer2);

        var customer3 = new User
        {
            Id = 3,
            FullName = "Michael Abebe",
            Phone = "0912345679",
            Role = "Customer",
            IsVerified = true
        };

        customer3.PasswordHash = hasher.HashPassword(customer3, GetSeedPassword(configuration, "DemoUsers:CustomerPassword"));
        _users.Add(customer3);

        var restaurant = new User
        {
            Id = 4,
            FullName = "Bole Restaurant",
            Phone = "0923456789",
            Role = "Restaurant",
            IsVerified = true
        };
        restaurant.PasswordHash = hasher.HashPassword(restaurant, GetSeedPassword(configuration, "DemoUsers:RestaurantPassword"));
        _users.Add(restaurant);

        var courier = new User
        {
            Id = 5,
            FullName = "Dawit Courier",
            Phone = "0934567890",
            Role = "Courier",
            IsVerified = true
        };
        courier.PasswordHash = hasher.HashPassword(courier, GetSeedPassword(configuration, "DemoUsers:CourierPassword"));
        _users.Add(courier);

        var otherRestaurant = new User
        {
            Id = 6,
            FullName = "Lucy Restaurant",
            Phone = "0945678901",
            Role = "Restaurant",
            IsVerified = true
        };
        otherRestaurant.PasswordHash = hasher.HashPassword(otherRestaurant, GetSeedPassword(configuration, "DemoUsers:RestaurantPassword"));
        _users.Add(otherRestaurant);
    }

    private static string GetSeedPassword(IConfiguration configuration, string configurationKey)
    {
        var value = configuration[configurationKey];
        return string.IsNullOrWhiteSpace(value)
            ? throw new InvalidOperationException($"Missing development seed credential configuration: {configurationKey}.")
            : value;
    }
    public User? FindByPhone(string phone)
    {
        return _users.FirstOrDefault(
            u => u.Phone == phone
            );

    }

}