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

