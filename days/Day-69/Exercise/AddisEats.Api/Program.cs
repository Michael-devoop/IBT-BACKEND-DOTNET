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
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using AddisEats.Api.Authorization;
using AddisEats.Api.Middleware;
using AddisEats.Api.Services.NotificationServices;
using AddisEats.Api.Models.Notifications;
using AddisEats.Api.Services.ComplaintServices;
using AddisEats.Api.Services.AiServices;
using System.Threading.Channels;
using AddisEats.Api.Hubs;
using AddisEats.Api.Services;
using AddisEats.Api.Jobs;



var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);
builder.Services.Configure<KestrelServerOptions>(options =>
    options.Limits.MaxRequestBodySize = 2 * 1024 * 1024);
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

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddSignalR();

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
builder.Services.AddScoped<IOrderStatusNotifier, OrderStatusNotifier>();
builder.Services.AddSingleton(Channel.CreateBounded<OrderPlaced>(1000));
builder.Services.AddSingleton<IOrderPlacedEventPublisher, OrderPlacedEventPublisher>();
builder.Services.AddSingleton<IEmailSender, FileEmailSender>();
builder.Services.AddScoped<OrderConfirmationTemplateRenderer>();
builder.Services.AddSingleton<RetryingEmailSender>();
builder.Services.AddScoped<IOrderPlacedHandler, OrderPlacedHandler>();
builder.Services.AddHostedService<NotificationWorker>();
builder.Services.AddSingleton<ComplaintStore>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddSingleton(Channel.CreateBounded<ComplaintRaised>(1000));
builder.Services.AddScoped<IComplaintClassificationHandler, ComplaintClassificationHandler>();
builder.Services.AddHostedService<ComplaintClassificationWorker>();
builder.Services.AddSingleton<ConcurrencyCounter>();
builder.Services.AddHostedService<OrphanedFileSweeper>();
builder.Services.Configure<HostOptions>(options => options.ShutdownTimeout = TimeSpan.FromSeconds(30));
builder.Services.AddMemoryCache();
if (builder.Configuration.GetValue<bool>("Ai:Enabled"))
{
    builder.Services.AddHttpClient<IAiClient, HostedAiClient>(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(10);
        var baseUrl = builder.Configuration["Ai:BaseUrl"];
        if (Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseAddress))
            client.BaseAddress = baseAddress;

        var apiKey = builder.Configuration["Ai:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
    });
}
else
{
    builder.Services.AddSingleton<IAiClient, DisabledAiClient>();
}

var thePhoneNumber = builder.Configuration.GetValue<string>("data:Contact:Phone");
Console.WriteLine($"The Phone number is: {thePhoneNumber}");


var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options => options.AddPolicy("frontend", policy =>
{
    if (allowedOrigins.Length == 0)
        return;

    policy.WithOrigins(allowedOrigins)
        .WithMethods("GET", "POST", "PATCH", "DELETE", "OPTIONS")
        .WithHeaders("Authorization", "Content-Type")
        .AllowCredentials();
}));
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt")
    );

builder.Services.AddScoped<AuthService>();

builder.Services.AddSingleton<IPasswordHasher<User>,PasswordHasher<User>>();

builder.Services.AddSingleton<DemoUserService>();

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

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken)
                    && context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                    context.Token = accessToken;

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("VerifiedCustomer", policy =>
    {

        policy.RequireRole("Customer");
        policy.RequireClaim("IsVerified", "true");
    });

    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

});

builder.Services.AddScoped<IAuthorizationHandler, OrderOwnerHandler>();



var app = builder.Build();
//CUSTOM MIDDLEWARE 1

app.Use(async (context, next) =>
{
    Console.WriteLine("the request is coming in.");

    await next(context);

    Console.WriteLine("the Request is going out.");
});

// CUSTOM MIDDLEWARE 2
app.Use(async (context, next) =>
{
    Console.WriteLine("The request is still comming in .");

    await next(context);

    Console.WriteLine("The request is still comming out.");
});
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
app.UseAuthentication();
app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();
app.MapHub<OrderHub>("/hubs/orders");

app.Run();
