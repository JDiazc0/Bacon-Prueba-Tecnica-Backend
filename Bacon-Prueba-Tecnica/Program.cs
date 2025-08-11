using Bacon_Prueba_Tecnica.Interfaces;
using Bacon_Prueba_Tecnica.Repositories;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Load environment variables
Env.Load();

// Get JWT configuration from environment variables
string jwtKey = Environment.GetEnvironmentVariable("JWT_KEY");
string jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
string jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");

// Register IHttpClientFactory with client PokeAPI
builder.Services.AddHttpClient("PokeAPI", client =>
{
    client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

// Configure db connection
string connectionString = Environment.GetEnvironmentVariable("MONGO_CONNECTION_STRING");
string databaseName = Environment.GetEnvironmentVariable("MONGO_DB_NAME");

var mongoClient = new MongoClient(connectionString);
var database = mongoClient.GetDatabase(databaseName);

// Inject database into services
builder.Services.AddSingleton(database);

// Register repositories and services
builder.Services.AddScoped<Bacon_Prueba_Tecnica.Interfaces.IUserRepository, Bacon_Prueba_Tecnica.Repositories.UserRepository>();
builder.Services.AddScoped<Bacon_Prueba_Tecnica.Services.UserService>();

builder.Services.AddScoped<Bacon_Prueba_Tecnica.Interfaces.IPokemonRepository, Bacon_Prueba_Tecnica.Repositories.PokemonRepository>();
builder.Services.AddScoped<Bacon_Prueba_Tecnica.Services.PokemonService>();

// Register the JWT authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// Add controllers and swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
