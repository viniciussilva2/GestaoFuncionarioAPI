using System.Text;
using GestaoFuncionario.Entities;
using GestaoFuncionario.Middleware;
using GestaoFuncionario.Repository;
using GestaoFuncionario.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var erros = context.ModelState
            .Where(item => item.Value?.Errors.Count > 0)
            .ToDictionary(
                item => item.Key,
                item => item.Value!.Errors.Select(error =>
                    string.IsNullOrWhiteSpace(error.ErrorMessage) ? "Valor inválido." : error.ErrorMessage));

        return new BadRequestObjectResult(new
        {
            mensagem = "A requisição contém dados inválidos.",
            erros
        });
    };
});
builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddScoped<FuncionarioService>();
builder.Services.AddScoped<IPasswordHasher<Funcionario>, PasswordHasher<Funcionario>>();

var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("Configure Jwt:Key com pelo menos 32 bytes usando uma variável de ambiente ou User Secrets.");
}

var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "GestaoFuncionario";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "GestaoFuncionario";
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { mensagem = "Autenticação necessária ou token inválido/expirado." });
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(new { mensagem = "Você não tem permissão para acessar este recurso." });
            }
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Gestão de Funcionários API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe o token JWT obtido no endpoint de autenticação."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var app = builder.Build();

await ProvisionarAdministradorInicialAsync(app);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

static async Task ProvisionarAdministradorInicialAsync(WebApplication app)
{
    var email = app.Configuration["BootstrapAdmin:Email"];
    var senha = app.Configuration["BootstrapAdmin:Password"];
    if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(senha))
    {
        return;
    }

    if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha) || senha.Length < 12)
    {
        throw new InvalidOperationException("Configure BootstrapAdmin:Email e BootstrapAdmin:Password (mínimo de 12 caracteres) juntos.");
    }

    await using var scope = app.Services.CreateAsyncScope();
    var repository = scope.ServiceProvider.GetRequiredService<IFuncionarioRepository>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Funcionario>>();
    var existente = await repository.ObterPorEmailAsync(email);
    if (existente is not null)
    {
        if (existente.Perfil != "Administrador")
        {
            throw new InvalidOperationException("O e-mail configurado para BootstrapAdmin já pertence a um usuário que não é Administrador.");
        }

        return;
    }

    var administrador = new Funcionario
    {
        Nome = "Administrador inicial",
        Email = email,
        SenhaHash = string.Empty,
        Perfil = "Administrador",
        Ativo = true
    };
    administrador.SenhaHash = hasher.HashPassword(administrador, senha);
    await repository.CriarAsync(administrador);
}
