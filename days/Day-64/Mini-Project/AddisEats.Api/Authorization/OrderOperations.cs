using Microsoft.AspNetCore.Authorization.Infrastructure;

public static class OrderOperations
{
    public static readonly OperationAuthorizationRequirement Read = new()
    { Name = nameof(Read) };
    public static readonly OperationAuthorizationRequirement Cancel = new()
    { Name = nameof(Cancel) };
    public static readonly OperationAuthorizationRequirement UploadConfirmation = new()
    { Name = nameof(UploadConfirmation) };
}

public static class RestaurantOperations
{
    public static readonly OperationAuthorizationRequirement Update = new()
    { Name = nameof(Update) };
}

public static class MenuItemOperations
{
    public static readonly OperationAuthorizationRequirement Update = new()
    { Name = nameof(Update) };
    public static readonly OperationAuthorizationRequirement UploadPhoto = new()
    { Name = nameof(UploadPhoto) };
}
