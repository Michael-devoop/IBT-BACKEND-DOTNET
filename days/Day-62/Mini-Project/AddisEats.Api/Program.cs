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
using AddisEats.Api.Authorization;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase;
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

var thePhoneNumber = builder.Configuration.GetValue<string>("data:Contact:Phone");
Console.WriteLine($"The Phone number is: {thePhoneNumber}");


//ADDING CORS CONFIG
builder.Services.AddCors(option =>
option.AddPolicy("frontend", policy =>
policy.WithOrigins("http://localhost:3000")//React
      .AllowAnyHeader()
      .AllowAnyMethod()
));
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

builder.Services.AddScoped<IAuthorizationHandler, OrderOwnerHandler>();
builder.Services.AddScoped<IAuthorizationHandler, RestaurantOwnerHandler>();
builder.Services.AddScoped<IAuthorizationHandler, MenuItemOwnerHandler>();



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

app.UseCors("frontend");

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseMiddleware<RequestTimingMiddleware>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
