using System.Net;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Services.NotificationServices;

public sealed class OrderConfirmationTemplateRenderer
{
    private static readonly Regex Placeholder = new(@"\{\{([A-Za-z0-9]+)\}\}", RegexOptions.Compiled);
    private readonly string _templateFolder;

    public OrderConfirmationTemplateRenderer(IWebHostEnvironment environment)
    {
        _templateFolder = Path.Combine(environment.ContentRootPath, "Templates");
    }

    public async Task<(string HtmlBody, string TextBody)> RenderAsync(
        IReadOnlyDictionary<string, string> values,
        CancellationToken ct)
    {
        var htmlTemplate = await File.ReadAllTextAsync(Path.Combine(_templateFolder, "order-confirmed.en.html"), ct);
        var textTemplate = await File.ReadAllTextAsync(Path.Combine(_templateFolder, "order-confirmed.en.txt"), ct);
        return (
            Render(htmlTemplate, values, WebUtility.HtmlEncode),
            Render(textTemplate, values, StripMarkup));
    }

    private static string Render(string template, IReadOnlyDictionary<string, string> values, Func<string, string> encode)
    {
        return Placeholder.Replace(template, match =>
        {
            var key = match.Groups[1].Value;
            if (!values.TryGetValue(key, out var value))
                throw new InvalidOperationException($"Missing template value: {key}");

            return encode(value);
        });
    }

    private static string StripMarkup(string value)
    {
        return Regex.Replace(value, "<[^>]*>", string.Empty);
    }
}
