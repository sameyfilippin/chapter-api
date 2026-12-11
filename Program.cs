using Chapter.API.Data;
using Chapter.API.Models;
using Chapter.API.Repositories;
using Chapter.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "Chapter API",
        Version = "v1",
        Description = "API para gerenciamento de livros."
    });

    options.AddSecurityDefinition("Bearer",
        new Microsoft.OpenApi.OpenApiSecurityScheme
        {
            Type = Microsoft.OpenApi.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Informe o token JWT obtido no login."
        });

    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            [new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                "Bearer", document)] = []
        });
});

builder.Services.AddDbContext<ChapterContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ChapterConnection")));

builder.Services.AddScoped<ILivroRepository, LivroRepository>();
builder.Services.AddScoped<LivroService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var chave = Convert.FromBase64String(
    builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Chave JWT nao configurada."));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "Chapter.API",
            ValidAudience = "Chapter.Client",
            IssuerSigningKey = new SymmetricSecurityKey(chave),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ExcluirLivros", policy =>
        policy.RequireAuthenticatedUser()
              .RequireClaim("permissao", "livros:excluir"));
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    if (builder.Configuration.GetValue<bool>("Chapter:ProtegerSenhaTeste"))
    {
        using var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ChapterContext>();

        var hasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<Usuario>>();

        var usuario = await context.Usuarios
            .SingleAsync(u => u.Email == "email@sp.br");

        Console.WriteLine("Informe a senha original do usuario de teste:");

        var senha = Console.ReadLine();

        if (!string.IsNullOrEmpty(senha) && usuario.Senha == senha)
        {
            usuario.Senha = hasher.HashPassword(usuario, senha);
            await context.SaveChangesAsync();

            Console.WriteLine("Senha protegida com sucesso.");
        }
        else
        {
            Console.WriteLine("Senha divergente ou ja protegida.");
        }

        return;
    }
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();


