namespace AddisEats.Api.Common;

public static class FileErrorCodes
{
    public const string Empty = "FILE_EMPTY";
    public const string TooLarge = "FILE_TOO_LARGE";
    public const string TypeNotAllowed = "FILE_TYPE_NOT_ALLOWED";
    public const string ContentTypeNotAllowed = "CONTENT_TYPE_NOT_ALLOWED";
    public const string InvalidSignature = "FILE_SIGNATURE_INVALID";
}

public static class ErrorCatalogue
{
    public static readonly IReadOnlyDictionary<string, string> FileErrors = new Dictionary<string, string>
    {
        [FileErrorCodes.Empty] = "The upload is empty.",
        [FileErrorCodes.TooLarge] = "The upload exceeds the 5 MB file limit.",
        [FileErrorCodes.TypeNotAllowed] = "The file extension is not allowed.",
        [FileErrorCodes.ContentTypeNotAllowed] = "The declared content type does not match the allowed type.",
        [FileErrorCodes.InvalidSignature] = "The file signature does not match a supported image format."
    };
}
