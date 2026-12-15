using AddisEats.Api.Services.MenuItemServices;
using AddisEats.Api.Services.RestaurantServices;
using AddisEats.Api.Services.UserServices;
using AddisEats.Api.Services.OrderServices;
using AddisEats.Api.Services.AuthServices;
using AddisEats.Api.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Reflection;
using System.IO;
using Microsoft.OpenApi;
using AddisEats.Api.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using AddisEats.Api.Authorization;
using AddisEats.Api.Middleware;
using AddisEats.Api.Hubs;
using AddisEats.Api.Services.FileServices;
using Microsoft.AspNetCore.Http.Features;
using AddisEats.Api.Services.NotificationServices;
using AddisEats.Api.Services.HubNotificationServices;
using AddisEats.Api.Services.AiServices;
using AddisEats.Api.Models.Notifications;
using System.Threading.Channels;


var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.Services.Configure<KestrelServerOptions>(options =>
    options.Limits.MaxRequestBodySize = 6 * 1024 * 1024);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddSignalR();
builder.Services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = 5 * 1024 * 1024);
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
        new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "The request is invalid."
        });
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, _) =>
    {
        var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry)
            ? Math.Max(1, (int)Math.Ceiling(retry.TotalSeconds))
            : 60;
        context.HttpContext.Response.Headers.RetryAfter = retryAfter.ToString();
        return ValueTask.CompletedTask;
    };
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        $"auth:{context.Connection.RemoteIpAddress}", _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
    options.AddPolicy("orders", context =>
    {
        var subject = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? context.Connection.RemoteIpAddress?.ToString()
            ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter($"orders:{subject}", _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        });
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options=>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Addis Eats API",
        Version = "v1",
        Description = "Ordering and delivery API for restaurant"
    });
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);


    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Autherization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In =ParameterLocation.Header,
        Description = "Enter your JWT token only(without the 'Bearer' prefix)."

    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });

});
builder.Services.AddScoped<IMenuItemService, MenuItemService>();
builder .Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IFileStorage, FileStorage>();
builder.Services.AddScoped<IFileService>(services => services.GetRequiredService<FileStorage>());
builder.Services.AddScoped<FileStorage>();

builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<EmailTemplateRenderer>();
builder.Services.AddScoped<OrderConfirmationEmailService>();
builder.Services.AddScoped<OrderNotifier>();
builder.Services.AddScoped<OrphanedFileSweeper>();
builder.Services.AddScoped<DailyDigestSender>();
builder.Services.AddSingleton(_ => Channel.CreateBounded<NotificationJob>(new BoundedChannelOptions(256)
{
    SingleReader = true,
    SingleWriter = false,
    FullMode = BoundedChannelFullMode.Wait
}));
builder.Services.AddSingleton<NotificationJobQueue>();
builder.Services.AddScoped<ISmsSender, FileSmsSender>();
builder.Services.AddScoped<INotificationJobHandler, NotificationJobHandler>();
builder.Services.AddHostedService<NotificationWorker>();
builder.Services.AddHostedService<ScheduledNotificationJobs>();


var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
if (allowedOrigins.Length == 0)
{
    throw new InvalidOperationException("At least one CORS origin must be configured.");
}
builder.Services.AddCors(options => options.AddPolicy("frontend", policy =>
{
    policy.WithOrigins(allowedOrigins)
        .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
        .WithHeaders("Authorization", "Content-Type");
}));
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt")
    );

builder.Services.AddScoped<AuthService>();

builder.Services.AddSingleton<IPasswordHasher<User>,PasswordHasher<User>>();

builder.Services.AddScoped<DemoUserService>();

var jwt = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtOptions>()!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer= jwt.Issuer,
            
            ValidateAudience = true,
            ValidAudience=jwt.Audience,

            ValidateLifetime = true,
            ClockSkew=TimeSpan.FromSeconds(30),

            ValidateIssuerSigningKey = true,

            
           
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.SigningKey)
            )
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("VerifiedCustomer", policy =>
    {
        policy.RequireRole("Customer");
        policy.RequireClaim("verified", "true");
    });

    options.AddPolicy("VerifiedRestaurant", policy =>
    {
        policy.RequireRole("Restaurant");
        policy.RequireClaim("verified", "true");
    });

    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

});

if (string.IsNullOrWhiteSpace(jwt.SigningKey))
{
    throw new InvalidOperationException("JWT signing key must be configured outside tracked appsettings.");
}

builder.Services.AddScoped<IAuthorizationHandler, OrderOwnerHandler>();
builder.Services.AddScoped<IAuthorizationHandler, RestaurantOwnerHandler>();
builder.Services.AddScoped<IAuthorizationHandler, MenuItemOwnerHandler>();

var geminiApiKey = builder.Configuration["Gemini:ApiKey"];
if (string.IsNullOrWhiteSpace(geminiApiKey))
{
    throw new InvalidOperationException("Gemini:ApiKey must be configured outside tracked appsettings.");
}

builder.Services.AddHttpClient<IAiServices, AiServices>(client =>
{
    client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
    client.Timeout = TimeSpan.FromSeconds(15);
    client.DefaultRequestHeaders.Add("X-Goog-Api-Key", geminiApiKey);
});

var app = builder.Build();
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var error = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    var statusCode = error is Microsoft.AspNetCore.Server.Kestrel.Core.BadHttpRequestException badRequest
        ? badRequest.StatusCode
        : StatusCodes.Status500InternalServerError;
    context.Response.StatusCode = statusCode;
    context.Response.ContentType = "application/problem+json";
    await context.Response.WriteAsJsonAsync(new ProblemDetails
    {
        Status = statusCode,
        Title = statusCode == StatusCodes.Status413PayloadTooLarge
            ? "The request body exceeds the allowed size."
            : "An unexpected error occurred."
    });
}));
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<SecurityHeadersMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseCors("frontend");

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseMiddleware<RequestTimingMiddleware>();

app.UseRouting();

app.UseAuthentication();

app.UseRateLimiter();

app.UseAuthorization();

app.MapHub<OrderHub>("/hubs/orders");

app.MapControllers();

app.Run();
