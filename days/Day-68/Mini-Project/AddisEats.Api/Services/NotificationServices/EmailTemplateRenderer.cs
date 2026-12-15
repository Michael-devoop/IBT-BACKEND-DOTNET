using System.Net;

namespace AddisEats.Api.Services.NotificationServices;

public class EmailTemplateRenderer
{
    private readonly IWebHostEnvironment _environment;
    public EmailTemplateRenderer(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<string> RenderHtmlAsync(string templateName, Dictionary<string , string> value,CancellationToken cancellationToken)
    {
        var templatePath = System.IO.Path.Combine(_environment.ContentRootPath, "EmailTemplates", $"{templateName}.html");

        var templat = await File.ReadAllTextAsync(templatePath, cancellationToken);
        foreach (var item in value)
        {
            var safeValue = WebUtility.HtmlEncode(item.Value);
            templat = templat.Replace($"{{{{{item.Key}}}}}", safeValue);
        }
        return templat;
    }

    public async Task<string> RenderTextAsync(string templateName, Dictionary<string, string> value, CancellationToken cancellationToken)
    {
        var templatePath = System.IO.Path.Combine(_environment.ContentRootPath, "EmailTemplates", $"{templateName}.txt");
        var templat = await File.ReadAllTextAsync(templatePath, cancellationToken);
        foreach (var item in value)
        {
       
            templat = templat.Replace($"{{{{{item.Key}}}}}", item.Value);
        }
        return templat;
    }

}