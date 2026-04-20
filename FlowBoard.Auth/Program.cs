using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using FlowBoard.Auth.Config;
using FlowBoard.Auth.Data;
using FlowBoard.Auth.Middleware;
using FlowBoard.Auth.Models;
using FlowBoard.Auth.Repositories;
using FlowBoard.Auth.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// ── Strongly-typed JWT settings ────────────────────────────────────────────
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

// ── Database ────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Identity (password hasher only) ────────────────────────────────────────
builder.Services.AddScoped<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();

// ── Repository & Service ───────────────────────────────────────────────────
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthServiceImpl>();

// ── Auth: JWT + Google + GitHub ────────────────────────────────────────────
var jwtSecret = builder.Configuration["Jwt:Secret"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "Bearer";
    options.DefaultChallengeScheme    = "Bearer";
})
.AddJwtBearer("Bearer", options =>
{
    var key = Encoding.UTF8.GetBytes(jwtSecret);
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey         = new SymmetricSecurityKey(key),
        ValidateIssuer           = false,
        ValidateAudience         = false,
        ClockSkew                = TimeSpan.Zero
    };
})
// ── OAuth2 — Google ─────────────────────────────────────────────────────────
.AddOAuth("Google", options =>
{
    options.ClientId     = builder.Configuration["OAuth:Google:ClientId"] ?? "";
    options.ClientSecret = builder.Configuration["OAuth:Google:ClientSecret"] ?? "";
    options.CallbackPath = "/signin-google";

    options.AuthorizationEndpoint    = "https://accounts.google.com/o/oauth2/v2/auth";
    options.TokenEndpoint             = "https://oauth2.googleapis.com/token";
    options.UserInformationEndpoint   = "https://www.googleapis.com/oauth2/v3/userinfo";

    options.Scope.Add("openid");
    options.Scope.Add("email");
    options.Scope.Add("profile");

    options.Events.OnCreatingTicket = async ctx =>
    {
        var request = new HttpRequestMessage(HttpMethod.Get, ctx.Options.UserInformationEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ctx.AccessToken);
        var response = await ctx.Backchannel.SendAsync(request);
        var user = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

        var email    = user.GetProperty("email").GetString() ?? "";
        var name     = user.TryGetProperty("name", out var n) ? n.GetString() ?? "" : email;

        ctx.Identity!.AddClaim(new Claim(ClaimTypes.Email, email));
        ctx.Identity!.AddClaim(new Claim(ClaimTypes.Name,  name));
    };
})
// ── OAuth2 — GitHub ─────────────────────────────────────────────────────────
.AddOAuth("GitHub", options =>
{
    options.ClientId     = builder.Configuration["OAuth:GitHub:ClientId"] ?? "";
    options.ClientSecret = builder.Configuration["OAuth:GitHub:ClientSecret"] ?? "";
    options.CallbackPath = "/signin-github";

    options.AuthorizationEndpoint    = "https://github.com/login/oauth/authorize";
    options.TokenEndpoint             = "https://github.com/login/oauth/access_token";
    options.UserInformationEndpoint   = "https://api.github.com/user";

    options.Scope.Add("user:email");

    options.Events.OnCreatingTicket = async ctx =>
    {
        var request = new HttpRequestMessage(HttpMethod.Get, ctx.Options.UserInformationEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ctx.AccessToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        var response = await ctx.Backchannel.SendAsync(request);
        var user = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

        var name  = user.TryGetProperty("name",  out var n) ? n.GetString() ?? "" : "";
        var email = user.TryGetProperty("email", out var e) ? e.GetString() ?? "" : "";

        ctx.Identity!.AddClaim(new Claim(ClaimTypes.Name,  name));
        ctx.Identity!.AddClaim(new Claim(ClaimTypes.Email, email));
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ── Middleware pipeline ────────────────────────────────────────────────────
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();